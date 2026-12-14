name     "TCP C2"
describe "Demo/debug transport library for CrystalC2"
author   "@_RastaMouse" 
license  "MIT"

defval "%host" "C2 callback IP"
defval "%port" "C2 callback port"

x86:
    load "transport.x86.o"
        merge

        pack $host "z" %host
        patch "_gServer" $host
        
        pack $port "l" %port
        patch "_gPort" $port

x64:
    load "transport.x64.o"
        merge

        pack $host "z" %host
        patch "gServer" $host
        
        pack $port "l" %port
        patch "gPort" $port
