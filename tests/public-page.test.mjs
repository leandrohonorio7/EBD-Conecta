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
