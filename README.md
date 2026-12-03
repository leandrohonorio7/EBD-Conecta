# EBD-Conecta

## Visualização pública

- GitHub Pages: https://leandrohonorio7.github.io/EBD-Conecta/
- VPS Hostinger: https://lsee.leoapp.cloud/ebd-conecta/

## VPS

Os scripts de publicação usam o VPS já configurado pelo projeto LSEE:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\deploy-vps.ps1
```

O protótipo é instalado em `/var/www/ebd-conecta` e servido pelo Nginx em `/ebd-conecta/` no domínio `lsee.leoapp.cloud`. Para abrir uma sessão SSH:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\conectar-vps.ps1
```
