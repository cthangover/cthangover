package main

import (
	"fmt"
	"os"
	"os/exec"
	"syscall"
	"unsafe"
)

func runEngine(engine string, args, env []string) error {
	command := exec.Command(engine, args...)
	command.Env = env
	command.Stdin, command.Stdout, command.Stderr = os.Stdin, os.Stdout, os.Stderr
	return command.Run()
}

func reportError(err error) {
	if _, writeError := fmt.Fprintln(os.Stderr, err); writeError == nil {
		return
	}
	text, _ := syscall.UTF16PtrFromString(err.Error())
	title, _ := syscall.UTF16PtrFromString("Cthangover")
	dialog := syscall.NewLazyDLL("user32.dll").NewProc("MessageBoxW")
	dialog.Call(0, uintptr(unsafe.Pointer(text)), uintptr(unsafe.Pointer(title)), 0x10)
}
