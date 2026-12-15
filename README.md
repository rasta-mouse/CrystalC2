## CrystalC2

CrystalC2 is a hobby C2 based on [Crystal Palace](https://tradecraftgarden.org/crystalpalace.html).  The agent is provided as a [relinkable COFF](https://tradecraftgarden.org/docs.html#relinkable) that users can instrument and weave their own evasion tradecraft into.  Users can also load Lua scripts to extend the client with new payload output types and agent commands.

The full documentation can be found on [GitBook](https://rasta-mouse.gitbook.io/crystalc2).

![CrystalC2](https://github.com/rasta-mouse/CrystalC2/blob/master/screenshot.png?raw=true)

> **Disclaimer** -- To discourage TAs from picking it up, this framework does not implement any crypto or authentication.  It is intended for use in private labs only.

## Architecture

CrystalC2 is split into three projects:

| Component | Description |
|-----------|-------------|
| **Server** | ASP.NET Core application exposing gRPC services over HTTP/2.  Manages listeners, sessions, tasks, and artefacts. Persists state to a SQLite database (`data.db`). |
| **Client** | Avalonia desktop application (Windows/Linux/macOS) that connects to the server over gRPC.  Provides the operator UI for managing listeners, interacting with sessions, generating payloads, and running Lua scripts. |
| **Agent** | The core agent, written in C, to [PICO conventions](https://tradecraftgarden.org/docs.html#picos). |

Payload generation is handled by [Crystal Palace](https://tradecraftgarden.org/crystalpalace.html), which runs as a local Java process (`crystalpalace.jar`) by the client.  It links agent COFF object files against a transport library and optional configuration to produce the final payload.

```
+--------+    gRPC/H2    +--------+     UDC2    +-------+
| Client | <-----------> | Server | <---------> | Agent |
+--------+    :50050     +--------+  :listener  +-------+
    |
    | localhost:60060
    v
+----------------+
| Crystal Palace |
+----------------+
```

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/)
- [Java JDK](https://adoptium.net/)

## Getting Started

To run from source:

### Starting the Server

```shell
dotnet run --project Server\\Server.csproj
```

The server listens for gRPC connections on `http://0.0.0.0:50050` by default.  This can be changed in `Server/appsettings.json` under `Kestrel:Endpoints:Grpc:Url`.

On startup, the server:

1. Creates the SQLite database (`data.db`) if it does not exist.
2. Restarts any listeners that were saved from a previous run.

### Connecting the Client

```shell
dotnet run --project Client\\Client.csproj
```

Launch the client and a connection dialogue will appear with three fields:

| Field | Default | Description |
|-------|---------|-------------|
| **User** | `neo` | Your operator alias, used to tag artefacts you create. |
| **Host** | `localhost` | Hostname or IP of the CrystalC2 server. |
| **Port** | `50050` | gRPC port of the server. |

Click `Connect` and away you go.
