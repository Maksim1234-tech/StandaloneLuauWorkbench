
Write-Host "Searching for RobloxExecutor.csproj..."

$project = Get-ChildItem -Path $PSScriptRoot `
    -Filter "RobloxExecutor.csproj" `
    -File -Recurse |
    Where-Object {
        $_.FullName -notmatch '[\\/]third_party[\\/]'
    } |
    Select-Object -First 1

if (!$project) {
    throw "RobloxExecutor.csproj was not found. Check that the C# project is uploaded to GitHub."
}

Write-Host "Found project: $($project.FullName)"

dotnet publish $project.FullName `
    -c Release `
    -r win-x64 `
    --self-contained true `
    -p:PublishSingleFile=true `
    -o (Join-Path $PSScriptRoot "dist")

if ($LASTEXITCODE -ne 0) {
    throw "RobloxExecutor.exe publish failed."
}

