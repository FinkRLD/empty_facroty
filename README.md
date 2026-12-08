# empty_facroty

A BepInEx 5 plugin for Nuclear Option 0.34.6. It sets production to `None` at every factory on both sides, stopping the production of aircraft, ground vehicles. It eliminates the need to manually switch each factory to “none” in the mission editor.

## Installation

1. Download [`empty_facroty.dll`](https://github.com/FinkRLD/empty_facroty/releases/latest/download/empty_facroty.dll).
2. Copy the DLL to `BepInEx\plugins` in your Nuclear Option installation folder.
3. Restart the game. To confirm the plugin loaded, look for `Factory production disabled (None).` in `BepInEx\LogOutput.log`.

For multiplayer, install the plugin on the host. To uninstall it, remove `empty_facroty.dll` from `BepInEx\plugins` and restart the game.

## Building from source

From the repository root, run this command with the path to your Nuclear Option installation. BepInEx 5 must already be installed there.

```powershell
dotnet build -c Release '-p:NuclearOptionDirectory=C:\Games\Nuclear Option'
```

The build uses the local game and BepInEx assemblies. The output is `bin/Release/netstandard2.1/empty_facroty.dll`.
