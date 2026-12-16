$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$module = Join-Path $root 'LuauModule_VS'
$app = Join-Path $root 'RobloxExecutor\RobloxExecutor'
$luauRoot = Join-Path $root 'third_party\luau'
$luauLib = Join-Path $luauRoot 'lib\x64'

Write-Host 'Standalone Luau Workbench - Windows x64 build' -ForegroundColor Cyan

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'Install the .NET 8 SDK first.'
}
$msbuild = Get-Command msbuild -ErrorAction SilentlyContinue
if (-not $msbuild) {
    $vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
    if (Test-Path $vswhere) {
        $vs = & $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -property installationPath
        if ($vs) { $msbuildPath = Join-Path $vs 'MSBuild\Current\Bin\MSBuild.exe' }
    }
    if (-not $msbuildPath -or -not (Test-Path $msbuildPath)) {
        throw 'Install Visual Studio 2022 with Desktop development with C++ (MSBuild v143 + Windows SDK).'
    }
} else { $msbuildPath = $msbuild.Source }

$requiredLibs = @('Luau.VM.lib','Luau.Compiler.lib','Luau.Ast.lib','Luau.Common.lib')
foreach ($lib in $requiredLibs) {
    if (-not (Test-Path (Join-Path $luauLib $lib))) {
        throw "Missing $lib in $luauLib. Add matching prebuilt official Luau x64 libraries and headers under third_party\luau."
    }
}
if (-not (Test-Path (Join-Path $luauRoot 'VM\include\lua.h'))) {
    throw 'Missing official Luau headers under third_party\luau.'
}

& $msbuildPath (Join-Path $module 'LuauModule.sln') /m /p:Configuration=Release /p:Platform=x64
if ($LASTEXITCODE -ne 0) { throw 'LuauModule.dll build failed.' }

& dotnet publish (Join-Path $app 'RobloxExecutor.csproj') -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o (Join-Path $root 'dist')
if ($LASTEXITCODE -ne 0) { throw 'RobloxExecutor.exe publish failed.' }

Copy-Item (Join-Path $module 'bin\Release\LuauModule.dll') (Join-Path $root 'dist\LuauModule.dll') -Force
Write-Host "Build complete: $root\dist\RobloxExecutor.exe" -ForegroundColor Green
Write-Host "DLL: dist\LuauModule.dll" -ForegroundColor Green
