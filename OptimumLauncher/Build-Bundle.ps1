$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$destination = Join-Path $root 'Runtime\optimum-exporter'
if (Test-Path $destination) { throw "The exporter already exists at $destination. Move it before building a replacement." }
$staging = Join-Path $root ('_buildcheck\optimum-bundle-' + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $staging -Force | Out-Null
$oldTemp = $env:TEMP
$oldTmp = $env:TMP
try {
	$env:TEMP = $staging
	$env:TMP = $staging
	$archive = Join-Path $staging 'ovms.zip'
	$url = 'https://github.com/openvinotoolkit/model_server/releases/download/v2026.4.1/ovms_windows_2026.4.1_python_on.zip'
	Write-Host 'Downloading the OVMS Python runtime...'
	Invoke-WebRequest -Uri $url -OutFile $archive
	$expected = 'aa79a0ae3b858356ba550978e397a8e8876a9d2706ffe4041b1dfd3f32cb8ce4'
	if ((Get-FileHash $archive -Algorithm SHA256).Hash -ne $expected) { throw 'OVMS archive hash verification failed.' }
	Add-Type -AssemblyName System.IO.Compression.FileSystem
	[IO.Compression.ZipFile]::ExtractToDirectory($archive, (Join-Path $staging 'unpacked'))
	$pythonSource = Join-Path $staging 'unpacked\ovms\python'
	if (-not (Test-Path (Join-Path $pythonSource 'python.exe'))) { throw 'The archive does not contain the expected Python runtime.' }
	Copy-Item $pythonSource $destination -Recurse
	$python = Join-Path $destination 'python.exe'
	Write-Host 'Installing the Optimum export stack (this requires several GB and internet access)...'
	& $python -m pip install --no-cache-dir --prefer-binary -r (Join-Path $PSScriptRoot 'requirements.txt')
	if ($LASTEXITCODE -ne 0) { throw "Optimum dependency installation failed (exit $LASTEXITCODE). Remove the incomplete $destination before retrying." }
	$scripts = Join-Path $destination 'Scripts'
	& dotnet publish (Join-Path $PSScriptRoot 'OptimumLauncher.csproj') -c Release -o $scripts --no-self-contained
	if ($LASTEXITCODE -ne 0) { throw "Optimum launcher build failed (exit $LASTEXITCODE)." }
	& (Join-Path $scripts 'optimum-cli.exe') export openvino --help
	if ($LASTEXITCODE -ne 0) { throw "Optimum launcher check failed (exit $LASTEXITCODE)." }
	Write-Host "Bundled exporter prepared at $destination."
}
finally {
	$env:TEMP = $oldTemp
	$env:TMP = $oldTmp
	if (Test-Path $staging) { Remove-Item -LiteralPath $staging -Recurse -Force }
}
