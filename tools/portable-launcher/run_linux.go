package main

import (
	"fmt"
	"os"
	"syscall"
)

func runEngine(engine string, args, env []string) error {
	return syscall.Exec(engine, append([]string{engine}, args...), uniqueEnv(env))
}

func reportError(err error) {
	fmt.Fprintln(os.Stderr, err)
}
