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

## Implementação .NET + PWA

```powershell
dotnet restore .\EBD-Conecta.slnx
dotnet build .\EBD-Conecta.slnx
dotnet test .\EBD-Conecta.slnx
```

O ambiente local pode ser iniciado com Docker Compose:

```powershell
docker compose -f docker-compose.dev.yml --env-file .env up -d --build
```

Endpoints locais:

- PWA: http://localhost:5173
- API: http://localhost:8080
- Swagger: http://localhost:8080/swagger
- Health: http://localhost:8080/api/v1/health
- Seq: http://localhost:5341
- Dozzle: http://localhost:8081

## API em desenvolvimento

O artefato inicial da API fica em `public/`. Os testes unitários usam Node.js sem dependências externas:

```powershell
& "C:\Program Files\nodejs\node.exe" --test tests/*.test.mjs
```

A branch `develop` ativa `.github/workflows/develop-deploy.yml`:

1. Push ou pull request para `develop` executa os testes unitários.
2. Pull requests apenas validam os testes.
3. Push aprovado na `develop` cria um artefato tar, envia o conteúdo por SSH e publica em `/var/www/ebd-conecta`.
4. O workflow confirma o Nginx e verifica `https://lsee.leoapp.cloud/ebd-conecta/`.

Para o deploy via GitHub Actions, configure no repositório:

- Secret: `VPS_SSH_PRIVATE_KEY`
- Variables: `VPS_HOST=72.61.222.250`, `VPS_PORT=22`, `VPS_USER=root`
