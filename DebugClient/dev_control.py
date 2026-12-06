"""Control a running Cthangover process under the same OS user."""

import argparse
import errno
import io
import json
import os
import socket
import sys
import tempfile
import time
from pathlib import Path

if __package__:
    from .dev_control_commands import BUILTIN_STRATEGIES, positive_pid, raw_request
else:
    from dev_control_commands import BUILTIN_STRATEGIES, positive_pid, raw_request

LIMIT = 16 * 1024 * 1024


class PipeUnavailable(ConnectionError):
    """The process was unreachable before a command was sent."""


DISCOVERY_ENV = "CTHANGOVER_DEV_DISCOVERY"


def discovery_path(override=None):
    """Resolve the host's discovery pointer: explicit flag, then the environment, then the OS default.

    A host may publish its pointer inside the game tree (``res://``), which no OS default can guess; the
    flag exists so such a run stays reachable without exporting an environment variable.
    """
    if override:
        return Path(override)
    environment = os.environ.get(DISCOVERY_ENV)
    if environment:
        return Path(environment)
    if os.name == "nt":
        base = Path(os.environ.get("APPDATA") or (Path.home() / "AppData" / "Roaming"))
        return base / "cthangover" / "dev_host.json"
    base = Path(os.environ.get("XDG_DATA_HOME") or (Path.home() / ".local" / "share"))
    return base / "godot" / "app_userdata" / "cthangover" / "dev_host.json"


def pipe_name(pid, discovery=None):
    """Use the endpoint the host published for this instance, falling back to the legacy per-pid name.

    The kind is an open string owned by the transport (``pipe`` today); comparison is case-insensitive so
    the client keeps talking to builds that still advertise the capitalised legacy value.
    """
    legacy = f"cthangover-dev-{pid}"
    try:
        pointer = json.loads(discovery_path(discovery).read_text(encoding="utf-8"))
    except (OSError, ValueError):
        return legacy
    if pointer.get("pid") != pid:
        return legacy
    for transport in pointer.get("transports") or []:
        kind = (transport.get("kind") or "").lower()
        if kind == "pipe" and transport.get("address"):
            return transport["address"]
    return legacy


def open_pipe(name, timeout):
    deadline = time.monotonic() + timeout
    while True:
        remaining = deadline - time.monotonic()
        try:
            if os.name == "nt":
                return open(r"\\.\pipe" + "\\" + name, "r+b", buffering=0)

            endpoint = socket.socket(socket.AF_UNIX)
            try:
                endpoint.settimeout(max(0.01, min(remaining, 0.25)))
                endpoint.connect(str(Path(tempfile.gettempdir()) / ("CoreFxPipe_" + name)))
                endpoint.settimeout(None)
                return endpoint
            except BaseException:
                endpoint.close()
                raise
        except OSError as error:
            # Windows can report EINVAL while the last instance is disconnecting.
            retryable = (errno.ENOENT, errno.EBUSY, errno.EINVAL) if os.name == "nt" else (
                errno.ENOENT, errno.ECONNREFUSED, errno.EAGAIN)
            remaining = deadline - time.monotonic()
            if remaining <= 0 or (error.errno not in retryable and not isinstance(error, TimeoutError)):
                raise PipeUnavailable(str(error)) from error
            time.sleep(min(0.05, remaining))


def _encode_request(payload):
    message = json.dumps(payload, ensure_ascii=False, allow_nan=False).encode("utf-8") + b"\n"
    if len(message) > 64 * 1024:
        raise ValueError("Command exceeds 64 KiB.")
    return message


def _reader(pipe):
    return io.BufferedReader(pipe) if os.name == "nt" else pipe.makefile("rb")


def _exchange(pipe, reader, message):
    if os.name == "nt":
        if pipe.write(message) != len(message):
            raise OSError("The command was only partially written.")
    else:
        pipe.sendall(message)
    line = reader.readline(LIMIT)
    if not line.endswith(b"\n"):
        raise ValueError("Incomplete or oversized response.")
    return json.loads(line)


class PipeSession:
    """Read report requests in sequence over one scoped same-user pipe."""

    def __init__(self, pid, discovery=None, *, connect_timeout=2.0, timings=False):
        self.name = pipe_name(pid, discovery)
        self.timeout = connect_timeout
        self.timings = timings
        self.pipe = None
        self.reader = None
        self.connected_at = 0.0
        self.connect_ms = 0.0
        self.opens = 0
        self.supports_large_chunks = False

    def _connect(self):
        started = time.perf_counter()
        self.pipe = open_pipe(self.name, self.timeout)
        self.reader = _reader(self.pipe)
        self.connect_ms += (time.perf_counter() - started) * 1000
        self.opens += 1
        self.connected_at = time.monotonic()

    def request(self, payload):
        message = _encode_request({**payload, "keep_connection": True, **({"io_timing": True} if self.timings else {})})
        if self.pipe is not None and time.monotonic() - self.connected_at >= 4:
            self.close()
        if self.pipe is None:
            self._connect()
        try:
            response = _exchange(self.pipe, self.reader, message)
        except (OSError, ValueError):
            self.close()
            raise
        if response.get("connection_open"):
            self.supports_large_chunks = True
        else:
            self.close()
        return response

    def read_report(self, _pid, payload):
        """Read a protocol result using the callback signature of the report consumers."""
        reply = self.request(payload)
        if not reply["ok"]:
            raise RuntimeError(reply.get("error") or reply.get("result") or "DebugHost rejected the request")
        return reply["result"]

    def close(self):
        if self.reader is not None:
            self.reader.close()
            self.reader = None
        if self.pipe is not None:
            self.pipe.close()
            self.pipe = None

    def __enter__(self):
        self._connect()
        return self

    def __exit__(self, *_error):
        self.close()


def request(pid, payload, discovery=None, *, connect_timeout=2.0):
    name = pipe_name(pid, discovery)
    message = _encode_request(payload)
    with open_pipe(name, connect_timeout) as pipe, _reader(pipe) as reader:
        return _exchange(pipe, reader, message)


def build_parser(strategies=BUILTIN_STRATEGIES):
    """Construct a client with the supplied command strategies."""
    parser = argparse.ArgumentParser(description=__doc__, allow_abbrev=False)
    parser.add_argument("--pid", type=positive_pid, required=True, help="PID of the running game.")
    add_connect_timeout(parser)
    parser.add_argument(
        "--discovery",
        metavar="PATH",
        help="Discovery document to resolve the endpoint (overrides "
             f"{DISCOVERY_ENV}; defaults to the per-user profile document).",
    )
    subparsers = parser.add_subparsers(metavar="COMMAND", required=True)
    for strategy in strategies:
        strategy.register(subparsers)
    return parser


def add_connect_timeout(parser):
    parser.add_argument("--connect-timeout", metavar="SECONDS", type=float, default=5.0,
                        help="Wait for the game's local pipe before sending the command (default 5 seconds).")


def main(argv=None, strategies=BUILTIN_STRATEGIES):
    """Parse one invocation, send it and return the command's exit status."""
    argv = sys.argv[1:] if argv is None else argv
    if argv and argv[0].lstrip("+-").isdigit():
        parser = argparse.ArgumentParser(description=__doc__, allow_abbrev=False)
        parser.add_argument("pid", type=positive_pid)
        parser.add_argument("json", help="JSON object, or '-' to read it from stdin.")
        parser.add_argument("--discovery", metavar="PATH", help="Discovery document to resolve the endpoint.")
        add_connect_timeout(parser)
        args = parser.parse_args(argv)
        make_request = raw_request
    else:
        parser = build_parser(strategies)
        args = parser.parse_args(argv)
        make_request = args.strategy.request

    timeout = args.connect_timeout
    if not 0 <= timeout <= 120:
        parser.error("--connect-timeout must be between 0 and 120 seconds.")
    del args.connect_timeout
    payload = {}
    try:
        payload = make_request(args)
        answer = request(args.pid, payload, args.discovery, connect_timeout=timeout)
    except PipeUnavailable as error:
        parser.exit(2, f"No reachable DebugHost pipe for PID {args.pid}; command not sent. {error}\n")
    except (OSError, ValueError) as error:
        operation = payload.get("operation_id")
        recovery = (f"\nCheck operation.status with operation_id {operation} before retrying."
                    if operation and payload.get("command") != "operation.status" else "")
        parser.exit(2, f"{error}{recovery}\n")
    print(json.dumps(answer, ensure_ascii=False, indent=2))
    return 0 if answer.get("ok") else 1


if __name__ == "__main__":
    sys.exit(main())
