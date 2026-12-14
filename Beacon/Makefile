CC=i686-w64-mingw32-gcc
CC_64=x86_64-w64-mingw32-gcc
CFLAGS=-O1 -fno-jump-tables -shared -Wall -Wno-pointer-arith

.PHONY: all x86 x64 clean

all: x86 x64

bin:
	mkdir -p bin

x86: bin
	$(CC) -DWIN_X86 $(CFLAGS) -c src/beacon.c   -o bin/beacon.x86.o
	$(CC) -DWIN_X86 $(CFLAGS) -c src/buffer.c   -o bin/buffer.x86.o
	$(CC) -DWIN_X86 $(CFLAGS) -c src/transport.c -o bin/transport.x86.o
	
	zip -q -j libtcp.x86.zip bin/transport.x86.o main.spec

x64: bin
	$(CC_64) -DWIN_X64 $(CFLAGS) -c src/beacon.c    -o bin/beacon.x64.o
	$(CC_64) -DWIN_X64 $(CFLAGS) -c src/buffer.c    -o bin/buffer.x64.o
	$(CC_64) -DWIN_X64 $(CFLAGS) -c src/transport.c -o bin/transport.x64.o
	
	zip -q -j libtcp.x64.zip bin/transport.x64.o main.spec

clean:
	rm -rf bin
