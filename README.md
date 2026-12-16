# Standalone Luau Workbench (Windows x64)

This is a standalone Luau editor and native Luau runtime DLL. It does **not** attach to Roblox, inject into the Roblox process, or expose Roblox client APIs.

## Included

- `RobloxExecutor/RobloxExecutor`: .NET 8 Windows Forms editor (`RobloxExecutor.exe` when published)
- `LuauModule_VS`: Visual Studio 2022 C++ DLL project (`LuauModule.dll`)
- `build-windows.ps1`: one-command Windows build and packaging script

## Required build dependencies

1. Windows 10/11 x64.
2. .NET 8 SDK.
3. Visual Studio 2022 Build Tools or IDE with **Desktop development with C++**, MSBuild v143, and Windows SDK.
4. Matching official Luau headers and prebuilt x64 static libraries. Put the Luau source/header tree at `third_party\luau\` and the `.lib` files in `third_party\luau\lib\x64\`:
   - `Luau.VM.lib`
   - `Luau.Compiler.lib`
   - `Luau.Ast.lib`
   - `Luau.Common.lib`

The header and library files must come from the same Luau revision. This package intentionally does not bundle third-party Luau binaries.

## Build

Open PowerShell in this folder and run:

```powershell
Set-ExecutionPolicy -Scope Process Bypass
.\build-windows.ps1
```

The script builds the DLL with MSBuild, publishes the editor as a self-contained single-file x64 executable, then places both files in `dist\`.

## Notes

- The editor uses `LuauModule.dll` directly through its C ABI.
- The DLL creates an isolated standalone Luau VM. It does not simulate Roblox services or game objects.
- This source package has not been compiled or runtime-tested in this Linux environment. The build script checks for the required Windows toolchain and Luau libraries and stops with a clear error if any are missing.
