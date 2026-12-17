# GTAVI Launcher

A simple Windows launcher that starts a configured GTA VI executable.

This repository does **not** include GTA VI or bypass game ownership. Configure the real installed game's executable path before running it.

## Configuration

Edit `launcher.json`:

```json
{
  "ExecutablePath": "C:\\Games\\GTA VI\\GTA6.exe",
  "Arguments": "",
  "WorkingDirectory": ""
}
```

## Build

```powershell
dotnet publish GTAVILauncher.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

The executable is created under `bin/Release/net8.0-windows/win-x64/publish/GTAVILauncher.exe`.
