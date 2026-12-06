package main

import (
	"errors"
	"os"
	"path/filepath"
	"testing"
)

func TestImportProfilePublishesStateOnce(t *testing.T) {
	root := t.TempDir()
	source := filepath.Join(root, "legacy")
	target := filepath.Join(root, "install", "data", "cthangover")
	for _, name := range []string{"saves/game/slot_1.json", "logs/cthangover.log", "settings.json", "shader_cache/temp", "vulkan/cache"} {
		path := filepath.Join(source, name)
		if err := os.MkdirAll(filepath.Dir(path), 0700); err != nil {
			t.Fatal(err)
		}
		if err := os.WriteFile(path, []byte(name), 0600); err != nil {
			t.Fatal(err)
		}
	}

	if err := importProfile(source, target); err != nil {
		t.Fatal(err)
	}
	for _, name := range []string{"saves/game/slot_1.json", "logs/cthangover.log", "settings.json"} {
		for _, folder := range []string{source, target} {
			got, err := os.ReadFile(filepath.Join(folder, name))
			if err != nil || string(got) != name {
				t.Fatalf("profile entry %s in %s: %q, %v", name, folder, got, err)
			}
		}
	}
	for _, name := range []string{"shader_cache", "vulkan"} {
		if _, err := os.Stat(filepath.Join(target, name)); !errors.Is(err, os.ErrNotExist) {
			t.Fatalf("imported generated data %s: %v", name, err)
		}
	}
	if err := importProfile(source, target); err == nil {
		t.Fatal("import accepted an existing profile")
	}
}
