# LuauModule — Visual Studio / MSBuild version (no CMake)

This is the Visual Studio project for the standalone Luau DLL. It does not use CMake.
It does not inject into or attach to Roblox.

## Requirements

- Visual Studio 2022 with **Desktop development with C++**
- x64 build tools / Windows SDK
- Official Luau headers and matching x64 static libraries

## Dependency layout

Place an official Luau source checkout here:

`third_party/luau/`

Place matching prebuilt libraries here:

`third_party/luau/lib/x64/`

Required libraries:
- `Luau.VM.lib`
- `Luau.Compiler.lib`
- `Luau.Ast.lib`
- `Luau.Common.lib`

The headers are expected in the standard official Luau source tree:
`VM/include`, `Compiler/include`, `Ast/include`, and `Common/include`.

**Important:** this Visual Studio project builds LuauModule.dll, but it does not build
the Luau dependency libraries. Obtain/build those matching libraries separately.
The original Luau project commonly documents CMake for building its libraries; if
you require absolutely no CMake anywhere, you need a compatible prebuilt Luau
library package. Do not mix libraries and headers from different Luau revisions.

## Build the DLL

1. Open `LuauModule.sln` in Visual Studio 2022.
2. Select `Release` and `x64`.
3. If your Luau paths differ, edit `LuauPaths.props`:
   - `LuauRoot` = root of the Luau checkout
   - `LuauLibDir` = folder containing the four `.lib` files
4. Build > Build Solution.

Output:
`bin\Release\LuauModule.dll`

## API

See `include/ModuleAPI.h`. The host calls `Luau_Create`, `Luau_Execute`, and
`Luau_Destroy`. The DLL exposes a standalone Luau VM, not Roblox engine APIs.
