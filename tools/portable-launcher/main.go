// The release entry point selects Godot's user directory before the engine starts.
package main

import (
	"errors"
	"fmt"
	"os"
	"os/exec"
	"path/filepath"
	"runtime"
	"strings"
)

const dataHomeVariable = "CTHANGOVER_DATA_HOME"

func main() {
	if err := launch(os.Args[1:]); err != nil {
		var child *exec.ExitError
		if errors.As(err, &child) {
			os.Exit(child.ExitCode())
		}
		reportError(err)
		os.Exit(1)
	}
}

func launch(args []string) error {
	self, err := os.Executable()
	if err != nil {
		return err
	}
	self, err = filepath.EvalSymlinks(self)
	if err != nil {
		return err
	}
	install := filepath.Dir(self)
	home, err := portableHome(install)
	if err != nil {
		return err
	}
	profile := filepath.Join(home, "cthangover")
	cache := filepath.Join(profile, "os_cache")
	engineName, variable, cacheVariable := platformPaths(runtime.GOOS)
	engine := filepath.Join(install, engineName)
	if info, err := os.Stat(engine); err != nil || !info.Mode().IsRegular() {
		return fmt.Errorf("Файл движка игры недоступен: %s", engine)
	}

	if len(args) > 0 && args[0] == "--import-user-data" {
		if len(args) != 2 {
			return errors.New("Использование: --import-user-data <папка прежнего профиля cthangover>")
		}
		return importProfile(args[1], profile)
	}

	if err := os.MkdirAll(cache, 0700); err != nil {
		return dataPathError(home, err)
	}
	for _, directory := range []string{profile, cache} {
		if err := checkWritable(directory); err != nil {
			return dataPathError(home, err)
		}
	}
	env := append(os.Environ(), variable+"="+home, cacheVariable+"="+cache, dataHomeVariable+"="+home)
	return runEngine(engine, args, env)
}

func platformPaths(goos string) (engine, data, cache string) {
	if goos == "windows" {
		return "cthangover-engine.exe", "APPDATA", "LOCALAPPDATA"
	}
	return "cthangover-engine.x86_64", "XDG_DATA_HOME", "XDG_CACHE_HOME"
}

func portableHome(install string) (string, error) {
	home := os.Getenv(dataHomeVariable)
	if home == "" {
		home = filepath.Join(install, "data")
	}
	if !filepath.IsAbs(home) {
		return "", fmt.Errorf("%s должен содержать абсолютный путь: %s", dataHomeVariable, home)
	}
	return filepath.Clean(home), nil
}

func checkWritable(directory string) error {
	file, err := os.CreateTemp(directory, ".write-check-*")
	if err != nil {
		return err
	}
	return errors.Join(file.Close(), os.Remove(file.Name()))
}

func dataPathError(home string, err error) error {
	return fmt.Errorf("Игра не может записать данные в %s. Выберите доступную папку установки или задайте %s.\n%w",
		home, dataHomeVariable, err)
}

func uniqueEnv(env []string) []string {
	// Linux exec accepts duplicates, and glibc getenv uses the first match.
	// Keep the last value just as os/exec does on Windows.
	seen := make(map[string]bool)
	result := make([]string, 0, len(env))
	for i := len(env) - 1; i >= 0; i-- {
		name, _, ok := strings.Cut(env[i], "=")
		if !ok || seen[name] {
			continue
		}
		seen[name] = true
		result = append(result, env[i])
	}
	return result
}
