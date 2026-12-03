param(
    [string]$HostAddress = "72.61.222.250",
    [string]$UserName = "root",
    [int]$Port = 22
)

$ErrorActionPreference = "Stop"
$projectRoot = Split-Path -Parent $PSScriptRoot
$source = Join-Path $projectRoot "prototipo"
$archive = Join-Path $env:TEMP "ebd-conecta-prototipo.tar.gz"
$remoteRoot = "/var/www/ebd-conecta"
$nginxSnippet = Join-Path $PSScriptRoot "nginx-ebd-conecta.conf"
$remoteDeployScript = Join-Path $PSScriptRoot "deploy-ebd-conecta.sh"

if (-not (Test-Path $source)) {
    throw "Pasta prototipo não encontrada: $source"
}

Write-Host "Preparando arquivos..."
if (Test-Path $archive) {
    Remove-Item $archive -Force
}
& tar -czf $archive -C $source "."
if ($LASTEXITCODE -ne 0) {
    throw "Falha ao criar o arquivo de publicação."
}

$sshTarget = "${UserName}@${HostAddress}"
Write-Host "Enviando protótipo para $sshTarget..."
scp -P $Port $archive "${sshTarget}:/tmp/ebd-conecta-prototipo.tar.gz"
if ($LASTEXITCODE -ne 0) {
    throw "Falha ao enviar o protótipo."
}

scp -P $Port $nginxSnippet "${sshTarget}:/tmp/ebd-conecta-nginx.conf"
if ($LASTEXITCODE -ne 0) {
    throw "Falha ao enviar a configuração do Nginx."
}

scp -P $Port $remoteDeployScript "${sshTarget}:/tmp/deploy-ebd-conecta.sh"
if ($LASTEXITCODE -ne 0) {
    throw "Falha ao enviar o script de instalação do VPS."
}

Write-Host "Aplicando arquivos e configuração no VPS..."
ssh -p $Port $sshTarget "chmod 0755 /tmp/deploy-ebd-conecta.sh && bash /tmp/deploy-ebd-conecta.sh"
if ($LASTEXITCODE -ne 0) {
    throw "Falha ao instalar ou recarregar o VPS."
}

Remove-Item $archive -Force -ErrorAction SilentlyContinue
Write-Host "Deploy concluído: https://lsee.leoapp.cloud/ebd-conecta/" -ForegroundColor Green
