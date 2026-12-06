package main

import (
	"errors"
	"fmt"
	"io"
	"io/fs"
	"os"
	"path/filepath"
)

// Import copies durable state into a fresh profile. Engine caches and diagnostic
// artifacts from the old installation can be regenerated in the new location.
func importProfile(source, profile string) error {
	if !filepath.IsAbs(source) {
		return fmt.Errorf("Укажите абсолютный путь к прежнему профилю: %s", source)
	}
	source, err := filepath.EvalSymlinks(source)
	if err != nil {
		return err
	}
	info, err := os.Stat(source)
	if err != nil {
		return err
	}
	if !info.IsDir() {
		return fmt.Errorf("Прежний профиль должен быть папкой: %s", source)
	}
	if _, err := os.Lstat(profile); !errors.Is(err, os.ErrNotExist) {
		if err != nil {
			return err
		}
		return fmt.Errorf("Профиль %s уже существует. Выберите новый каталог для импорта через %s", profile, dataHomeVariable)
	}

	home := filepath.Dir(profile)
	if err := os.MkdirAll(home, 0700); err != nil {
		return dataPathError(home, err)
	}
	staging, err := os.MkdirTemp(home, ".profile-")
	if err != nil {
		return dataPathError(home, err)
	}
	defer os.RemoveAll(staging)

	entries := []string{
		"saves", "logs", "settings.json", "graphics_override.cfg", "last_session.json",
		"mods", "mod_settings", "mod_load_order.json", "disabled_mods.json",
		"collections", "collection_layout.json", "catalog_servers.json", "studio",
	}
	copied := false
	for _, entry := range entries {
		input := filepath.Join(source, entry)
		if _, err := os.Lstat(input); errors.Is(err, os.ErrNotExist) {
			continue
		} else if err != nil {
			return err
		}
		if err := copyProfileEntry(input, filepath.Join(staging, entry)); err != nil {
			return err
		}
		copied = true
	}
	if !copied {
		return fmt.Errorf("В папке %s отсутствуют данные для импорта", source)
	}
	return os.Rename(staging, profile)
}

func copyProfileEntry(source, destination string) error {
	return filepath.WalkDir(source, func(path string, entry fs.DirEntry, err error) error {
		if err != nil {
			return err
		}
		relative, err := filepath.Rel(source, path)
		if err != nil {
			return err
		}
		target := filepath.Join(destination, relative)
		if entry.IsDir() {
			return os.Mkdir(target, 0700)
		}
		if !entry.Type().IsRegular() {
			return fmt.Errorf("Импорт требует обычный файл или папку: %s", path)
		}
		info, err := entry.Info()
		if err != nil {
			return err
		}
		return copyFile(path, target, 0600|info.Mode().Perm()&0100)
	})
}

func copyFile(source, target string, mode fs.FileMode) error {
	input, err := os.Open(source)
	if err != nil {
		return err
	}
	defer input.Close()
	output, err := os.OpenFile(target, os.O_WRONLY|os.O_CREATE|os.O_EXCL, mode)
	if err != nil {
		return err
	}
	_, copyErr := io.Copy(output, input)
	return errors.Join(copyErr, output.Close())
}
