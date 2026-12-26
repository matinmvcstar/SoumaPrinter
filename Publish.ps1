$ErrorActionPreference = 'Stop'
foreach ($name in 'Web','Service','BankService') {
    $runtimes = if ($name -eq 'Web') { 'win-x64' } else { 'win-x86','win-x64' }
    foreach ($rid in $runtimes) {
        $project = Join-Path $PSScriptRoot "src/SoumaPrinter.$name/SoumaPrinter.$name.csproj"
        $outDir = Join-Path $PSScriptRoot "artifacts/$name/$rid"
        dotnet publish $project -c Release -r $rid --self-contained false -o $outDir --nologo -v quiet
        if ($LASTEXITCODE) { throw "Publish failed: $name $rid" }
        $arch = & (Join-Path $outDir "SoumaPrinter.$name.exe") --architecture
        if ($LASTEXITCODE -or "win-$arch" -ne $rid) { throw "Unexpected architecture: $name $rid $arch" }
        Write-Output "$name $rid verified: $arch"
    }
}
