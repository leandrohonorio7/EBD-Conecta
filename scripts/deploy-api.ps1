param(
    [string]$HostAddress = "72.61.222.250",
    [string]$UserName = "root",
    [int]$Port = 22
)

$ErrorActionPreference = "Stop"
$projectRoot = Split-Path -Parent $PSScriptRoot
$source = Join-Path $projectRoot "public"
$archive = Join-Path $env:TEMP "ebd-conecta-api.tar.gz"
$targetScript = Join-Path $PSScriptRoot "deploy-ebd-conecta-api.sh"

if (-not (Test-Path $source)) {
    throw "Pasta public não encontrada: $source"
}

& tar -czf $archive -C $source "."
if ($LASTEXITCODE -ne 0) {
    throw "Falha ao criar o artefato de publicação."
}

$sshTarget = "${UserName}@${HostAddress}"
scp -P $Port $archive "${sshTarget}:/tmp/ebd-conecta-api.tar.gz"
if ($LASTEXITCODE -ne 0) { throw "Falha ao enviar o artefato." }

scp -P $Port $targetScript "${sshTarget}:/tmp/deploy-ebd-conecta-api.sh"
if ($LASTEXITCODE -ne 0) { throw "Falha ao enviar o script de deploy." }

ssh -p $Port $sshTarget "chmod 0755 /tmp/deploy-ebd-conecta-api.sh && bash /tmp/deploy-ebd-conecta-api.sh"
if ($LASTEXITCODE -ne 0) { throw "Falha ao publicar no VPS." }

Remove-Item $archive -Force -ErrorAction SilentlyContinue
