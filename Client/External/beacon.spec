x86:
    load "beacon.x86.o"
        make coff +optimize
        
    pack $sleep "bi" 0xb8 %sleep
    intrinsic "___getSleep" $sleep
    
    pack $jitter "bi" 0xb8 %jitter
    intrinsic "___getJitter" $jitter
        
    pack $exit "bi" 0xb8 %exit
    intrinsic "___getExitFunc" $exit

    run %transport
    
    export
    
x64:
    load "beacon.x64.o"
        make coff +optimize
    
    pack $sleep "bi" 0xb8 %sleep
    intrinsic "__getSleep" $sleep
    
    pack $jitter "bi" 0xb8 %jitter
    intrinsic "__getJitter" $jitter
        
    pack $exit "bi" 0xb8 %exit
    intrinsic "__getExitFunc" $exit

    run %transport
    
    export
