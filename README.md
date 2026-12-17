# GTAVI Launcher

A simple Windows launcher that starts `GTA6.exe` from the same directory.

This repository does **not** include GTA VI or bypass game ownership. Place the licensed game executable next to `GTAVILauncher.exe` and name it `GTA6.exe`.

The launcher has no configuration file; it always looks for `GTA6.exe` beside itself.

## Build

```powershell
dotnet publish GTAVILauncher.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

The executable is created under `bin/Release/net8.0-windows/win-x64/publish/GTAVILauncher.exe`.
