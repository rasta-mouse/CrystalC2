name     "CrystalC2"
describe "Beacon for CrystalC2"
author   "@_RastaMouse"
license  "MIT"

x86:
    load "bin/beacon.x86.o"
        make coff

    load "bin/buffer.x86.o"
        merge

    export

x64:
    load "bin/beacon.x64.o"
        make coff

    load "bin/buffer.x64.o"
        merge

    export
