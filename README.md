# GTAVI Launcher

A simple Windows launcher that starts a configured GTA VI executable.

This repository does **not** include GTA VI or bypass game ownership. Place the licensed game executable next to `GTAVILauncher.exe` and name it `GTA6.exe`, or edit `launcher.json` with your own path.

## Configuration

```json
{
  "ExecutablePath": "GTA6.exe",
  "Arguments": "",
  "WorkingDirectory": ""
}
```

Relative paths are resolved from the launcher directory. Absolute Windows paths are also supported:

```json
{
  "ExecutablePath": "C:\\Games\\GTA VI\\GTA6.exe",
  "Arguments": "",
  "WorkingDirectory": "C:\\Games\\GTA VI"
}
```

## Build

```powershell
dotnet publish GTAVILauncher.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

The executable is created under `bin/Release/net8.0-windows/win-x64/publish/GTAVILauncher.exe`.
