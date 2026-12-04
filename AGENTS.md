# AGENTS.md - Diretrizes de desenvolvimento da EBD Conecta

Este arquivo define os padrões obrigatórios para novas funcionalidades desenvolvidas neste repositório.

## Diretrizes gerais

- Leia primeiro os arquivos relacionados, a arquitetura existente e os testes antes de editar.
- Faça alterações cirúrgicas e mantenha o comportamento existente.
- Não execute uma varredura automática ampla do projeto em cada tarefa. Só faça outra varredura completa quando o usuário solicitar explicitamente.
- Prefira reutilizar componentes, helpers, entidades e padrões existentes antes de criar abstrações novas.
- Não introduza dependencias quando uma solução simples já atende ao requisito.
- Não persista dados pessoais desnecessarios nem exponha informacoes privadas em respostas da API.

## Arquitetura

- Backend: ASP.NET Core, Entity Framework Core, PostgreSQL e Npgsql.
- Frontend: React, TypeScript, Vite, Tailwind CSS e PWA.
- Dominio: regras de negocio pertencem a entidades ou servicos de dominio.
- API: controllers usam records de DTO, Entity Framework com `AsNoTracking()` em consultas somente leitura e validacoes explicitas.
- Multi-tenant: toda consulta de dados deve considerar `ChurchId` e o escopo da igreja autenticada.
- Frontend: mantenha o contrato tipado em `auth.ts`, modulos pequenos e componentes separados em arquivos próprios.

## Backend

- Valide entrada antes de consultar ou persistir dados.
- Retorne `ProblemDetails` coerente com status HTTP 400, 401, 404, 409 ou 422 conforme o caso.
- Inclua `X-Correlation-Id`, `X-Device-Id`, `X-Client-Version`, `X-Platform` e `Idempotency-Key` conforme o middleware existente.
- Use cancelamento com `CancellationToken`.
- Evite consultas dentro de loops e consultas desnecessariamente carregando entidades inteiras.
- Use `AsNoTracking()` em endpoints de leitura.
- Use transacoes ou invariantes claros quando houver varias entidades relacionadas.
- Nunca confie em `Content-Type`; valide assinatura ou formato real para arquivos.
- Limite tamanho e tipo de uploads.
- Mantenha IDs aleatorios fora de nomes de arquivos enviados pelo usuario.

## Frontend

- Nao use `window.alert` para estados de produto que exigem modal, navegacao ou acessibilidade.
- Componentes novos devem ser responsivos, acessiveis e funcionarem em viewport mobile.
- Modais devem usar `role="dialog"`, `aria-modal`, titulo associado e foco inicial.
- Escape, backdrop e botao de fechar devem ter comportamento previsivel.
- Ao fechar, devolva o foco ao elemento acionador.
- Bloqueie rolagem do fundo quando houver modal.
- Todas as acoes tocaveis devem possuir area minima proxima de 44 px.
- Exiba estados de carregamento, sucesso, vazio e erro.
- Preserve o formato de datas e textos em portugues-BR.
- Para `FormData`, nao defina `Content-Type: application/json`; deixe o navegador criar o boundary.
- Para corpos JSON, mantenha o header `application/json`.
- Use `classId` real da turma, nunca `churchId`, em operacoes de conteudo por turma.

## PWA e arquivos

- Mantenha manifesto, service worker e icones instalaveis.
- O volume Docker persistente deve ser usado para fotos no MVP.
- Qualquer adaptador futuro de armazenamento deve ser abstrato, sem acoplar controllers ao disco.
- Para uploads, valide tamanho, tipo declarado e assinatura do arquivo.
- Nao rastreie arquivos gerados, builds ou dependencias.

## Testes

- Toda nova funcionalidade precisa de testes unitarios e/ou integrados cobrindo a logica critica.
- Cobertura da nova funcionalidade deve ser superior a 80% por linhas e branches.
- Testes devem verificar sucesso, erro, autorizacao, privacidade e casos de borda relevantes.
- Use nomes objetivos e testes isolados, determinísticos e rapidos.
- Nao teste constantes triviais ou implementacao de framework.
- O PWA deve executar `npm run test:coverage` antes do merge.
- O backend deve executar `dotnet test` com unitarios e integrados.
- Corrija falhas antes do commit; nao considere o trabalho finalizado com testes falhando.

## Performance

- Use consultas projetadas para endpoints que nao precisam da entidade completa.
- Evite N+1, loops com chamadas ao banco e buscas repetidas.
- Use indices para colunas filtradas frequentemente, mas nao adicione indice sem evidência de uso.
- Prefira atualizar uma entidade carregada e salvar uma vez.
- Nao carregue listas inteiras no frontend se a API puder paginar ou filtrar.
- Cache somente dados que sejam seguros, invalidaveis e com beneficio real.

## Git e entrega

- Trabalhe na branch `develop` para desenvolvimento normal.
- Atualize a branch antes de iniciar o trabalho.
- Não sobrescreva nem reverta alterações nao relacionadas.
- Inclua no commit o Co-authored-by exigido pelo ambiente.
- So finalize depois de:
  1. build e testes passando;
  2. cobertura da funcionalidade acima de 80%;
  3. commit criado;
  4. push de `develop`;
  5. pipeline de develop concluido;
  6. merge de `develop` em `master`;
  7. push de `master`;
  8. pipeline de master concluir a publicação no VPS.
- Confirme os pipelines pelo GitHub Actions e nao presuma sucesso pelo push.

## Auditoria do projeto

- Esta diretiva foi criada após uma auditoria inicial unica.
- Não escaneie novamente todo o projeto automaticamente em novas tarefas.
- Faça auditoria ampla somente por solicitação explícita do usuário.
