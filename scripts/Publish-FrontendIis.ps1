[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [uri] $BackendOrigin,

    [string] $OutputDirectory = ''
)

$ErrorActionPreference = 'Stop'
$repo = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$OutputDirectory = if ([string]::IsNullOrWhiteSpace($OutputDirectory)) {
    Join-Path $repo 'artifacts\iis'
} else {
    $OutputDirectory
}
$web = Join-Path $repo 'src\Web'
$output = [System.IO.Path]::GetFullPath($OutputDirectory)
$stage = Join-Path $output 'rbbh-test-automation-front'
$zip = Join-Path $output 'rbbh-test-automation-front.zip'
$backendOriginValue = $BackendOrigin.AbsoluteUri.TrimEnd('/')
if ($BackendOrigin.Scheme -notin @('http', 'https') -or $BackendOrigin.Query -or $BackendOrigin.Fragment) {
    throw 'BackendOrigin mora biti HTTP(S) URL bez query ili fragment dijela.'
}
if (-not $stage.StartsWith($output, [System.StringComparison]::OrdinalIgnoreCase)) {
    throw 'Neispravna staging putanja.'
}

Push-Location $web
try {
    & pnpm.cmd install --frozen-lockfile
    if ($LASTEXITCODE -ne 0) { throw 'pnpm install nije uspio.' }
    & pnpm.cmd localization:build -- --environment production
    if ($LASTEXITCODE -ne 0) { throw 'Localization build nije uspio.' }
    & pnpm.cmd test
    if ($LASTEXITCODE -ne 0) { throw 'Frontend testovi nisu prošli.' }
    & pnpm.cmd build
    if ($LASTEXITCODE -ne 0) { throw 'Frontend build nije uspio.' }
    & node scripts/config/generate-runtime-config.mjs dist --same-origin --environment production --localization-manifest /localization/manifests/production.json
    if ($LASTEXITCODE -ne 0) { throw 'Runtime konfiguracija nije generisana.' }
}
finally { Pop-Location }

New-Item -ItemType Directory -Path $output -Force | Out-Null
if (Test-Path -LiteralPath $stage) { Remove-Item -LiteralPath $stage -Recurse -Force }
Copy-Item -LiteralPath (Join-Path $web 'dist') -Destination $stage -Recurse
$webConfig = Get-Content -LiteralPath (Join-Path $web 'deploy\iis\web.config') -Raw
$webConfig = $webConfig.Replace('__BACKEND_ORIGIN__', $backendOriginValue)
if ($webConfig.Contains('__BACKEND_ORIGIN__')) { throw 'Backend origin placeholder nije zamijenjen.' }
[System.IO.File]::WriteAllText(
    (Join-Path $stage 'web.config'),
    $webConfig,
    [System.Text.UTF8Encoding]::new($false))
if (Test-Path -LiteralPath $zip) { Remove-Item -LiteralPath $zip -Force }
Compress-Archive -Path (Join-Path $stage '*') -DestinationPath $zip -CompressionLevel Optimal
Write-Host "IIS paket je spreman: $zip"
