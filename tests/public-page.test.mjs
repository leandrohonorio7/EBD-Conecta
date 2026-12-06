import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import test from "node:test";

const pagePath = new URL("../public/index.html", import.meta.url);

test("a página pública existe e usa UTF-8 em português", async () => {
  const html = await readFile(pagePath, "utf8");

  assert.match(html, /<meta charset="utf-8">/);
  assert.match(html, /<html lang="pt-BR">/);
});

test("a página mostra o estado da publicação", async () => {
  const html = await readFile(pagePath, "utf8");

  assert.match(html, /<h1>EBD Conecta API<\/h1>/);
  assert.match(html, /data-testid="deploy-status"/);
  assert.match(html, /Publicação automática configurada/);
});

test("envios multipart não recebem Content-Type application/json", async () => {
  const authPath = new URL("../src/EBDConecta.Pwa/src/auth.ts", import.meta.url);
  const authSource = await readFile(authPath, "utf8");

  assert.match(authSource, /options\.body\s*&&\s*!\(options\.body\s+instanceof\s+FormData\)/);
});

test("o ambiente de desenvolvimento persiste fotos em volume dedicado", async () => {
  const composePath = new URL("../docker-compose.dev.yml", import.meta.url);
  const compose = await readFile(composePath, "utf8");

  assert.match(compose, /profile-photos:\/app\/storage\/profile-photos/);
  assert.match(compose, /\n  profile-photos:\s*(?:\n|$)/);
});

test("todos os GUIDs fixos do seed são válidos", async () => {
  const seederPath = new URL("../src/EBDConecta.Api/Auth/DatabaseSeeder.cs", import.meta.url);
  const seeder = await readFile(seederPath, "utf8");
  const values = [...seeder.matchAll(/Guid\.Parse\("([^"]+)"\)/g)].map(match => match[1]);

  for (const value of values) {
    assert.equal(value.length, 36, `GUID inválido no seed: ${value}`);
  }
});

test("seed inclui os usuários solicitados e o perfil Superintendente", async () => {
  const seederPath = new URL("../src/EBDConecta.Api/Auth/DatabaseSeeder.cs", import.meta.url);
  const seeder = await readFile(seederPath, "utf8");

  assert.match(seeder, /MembershipRole\.Superintendente/);
  assert.match(seeder, /leandrohonorio7@gmail\.com/);
  assert.match(seeder, /shirley177@gmail\.com/);
  assert.match(seeder, /brunodebritosampaio@gmail\.com/);
});

test("PWA possui prompt de instalação e ícones distintos", async () => {
  const appPath = new URL("../src/EBDConecta.Pwa/src/App.tsx", import.meta.url);
  const appSource = await readFile(appPath, "utf8");
  const modalPath = new URL("../src/EBDConecta.Pwa/src/ReactionModal.tsx", import.meta.url);
  const modalSource = await readFile(modalPath, "utf8");

  assert.match(appSource, /beforeinstallprompt/);
  assert.match(appSource, /👍/);
  assert.match(appSource, /🙏/);
  assert.match(modalSource, /👍/);
  assert.match(modalSource, /🙏/);
});
