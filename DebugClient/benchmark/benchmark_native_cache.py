"""Detach a private link to a native cache without changing the seed's attributes."""

import os


def detach_readonly_link(path):
    if os.name != "nt":
        path.unlink()
        return

    import ctypes
    from ctypes import wintypes

    kernel = ctypes.WinDLL("kernel32", use_last_error=True)
    kernel.CreateFileW.argtypes = [wintypes.LPCWSTR, wintypes.DWORD, wintypes.DWORD, wintypes.LPVOID,
                                  wintypes.DWORD, wintypes.DWORD, wintypes.HANDLE]
    kernel.CreateFileW.restype = wintypes.HANDLE
    kernel.SetFileInformationByHandle.argtypes = [wintypes.HANDLE, ctypes.c_int, wintypes.LPVOID, wintypes.DWORD]
    kernel.CloseHandle.argtypes = [wintypes.HANDLE]
    delete_access, share_all, open_existing = 0x10000, 7, 3
    handle = kernel.CreateFileW(str(path), delete_access, share_all, None, open_existing, 0, None)
    if handle == wintypes.HANDLE(-1).value:
        raise ctypes.WinError(ctypes.get_last_error())
    try:
        file_disposition_info_ex = 21
        delete, posix_semantics, ignore_readonly = 1, 2, 16
        flags = wintypes.DWORD(delete | posix_semantics | ignore_readonly)
        if not kernel.SetFileInformationByHandle(handle, file_disposition_info_ex,
                                                 ctypes.byref(flags), ctypes.sizeof(flags)):
            raise ctypes.WinError(ctypes.get_last_error())
    finally:
        kernel.CloseHandle(handle)
