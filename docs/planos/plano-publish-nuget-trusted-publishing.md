# Plano de ação: corrigir o publish do FiscalCore no nuget.org

Criado em 2026-12-05. **Status (2026-12-05): resolvido.** Política recriada (`github-actions-fiscalcore`, glob `FiscalCore`, environment vazio); rerun do `47532937172` verde (login OIDC ok, push 409 ignorado por `--skip-duplicate`); política permanente (Active, vinculada a repo IDs `#6052106`/`#208377148`). Fase 3 não foi necessária. Limpeza no PR #39 (mergeado, `012e8fb`; run da `main` `47576753367` verde). Chave vencida apagada no nuget.org. Primeira publicação real via OIDC: 2.4.0 (PR #40, run `47577034661`), validada no nuget.org em 2026-12-05. Nada pendente.

## Situação

| Item | Estado |
|---|---|
| Workflow | `.github/workflows/publish_domain.yml` usa Trusted Publishing (`NuGet/login@v1`, `user: laranja22`), com login e push só no `push` da `main` (merge do PR #37, `c6ad3c4`) |
| Falha | Run `47532937172`, passo `NuGet login (OIDC)`: `Token exchange failed (HTTP 401) ... No matching trust policy owned by user 'laranja22' was found.` Repetiu no rerun, então não é atraso de propagação |
| Usuário | `laranja22` é conta pessoal e dona do pacote. O `user` está certo |
| Causa provável | Algum campo da política não casa com o token OIDC do GitHub (repositório, workflow ou environment) |
| Pacote | Nada foi publicado. A última versão no nuget.org é a `2.3.0`, igual ao `<Version>` da `main` |
| Prazo | A política fica ativa por **7 dias** a partir da criação e se torna permanente no primeiro uso bem-sucedido |
| Pyre | Não depende do pacote: usa o submódulo por `ProjectReference` (`develop` em `c6ad3c4`, PR 468). Este plano só afeta quem consome o FiscalCore pelo NuGet |

## O que o GitHub envia no token (push na `main`)

| Claim | Valor |
|---|---|
| `repository_owner` | `Laranjeiras` |
| `repository` | `Laranjeiras/FiscalCore` |
| `job_workflow_ref` | `Laranjeiras/FiscalCore/.github/workflows/publish_domain.yml@refs/heads/main` |
| `environment` | nenhum (o job não declara `environment:`) |

## Fase 1: conferir a política no nuget.org (você)

1. Abra nuget.org logado como `laranja22`, clique no usuário e depois em **Trusted Publishing**.
2. Abra a política do `FiscalCore` e confira campo a campo:
   - [ ] **Repository Owner** = `Laranjeiras` (só o nome; sem `https://github.com/`)
   - [ ] **Repository** = `FiscalCore` (sem o dono e sem URL)
   - [ ] **Workflow File** = `publish_domain.yml` (só o nome do arquivo; sem `.github/workflows/`, sem URL, sem `blob/main`). **Suspeito principal.**
   - [ ] **Environment** = vazio
   - [ ] **Package owner** = `laranja22`
3. Se algum campo divergir, edite. Se a tela não permitir edição, apague a política e crie de novo com os valores acima. O prazo de 7 dias recomeça.

## Fase 2: validar (eu, na volta)

1. Rodar de novo o job que falhou, sem commit:
   ```
   gh run rerun 47532937172 --repo Laranjeiras/FiscalCore --failed
   ```
2. Critério de sucesso:
   - `NuGet login (OIDC)`: success
   - `Push to NuGet`: success com `FiscalCore.2.3.0.nupkg` ignorado por já existir (`--skip-duplicate`)
3. Conferir no nuget.org se a política deixou de mostrar "Use within 7 day(s)".
   - Se o aviso continuar, o primeiro uso talvez exija publicar de fato. Nesse caso, PR com `<Version>2.4.0</Version>` em `FiscalCore/FiscalCore.csproj`; o merge publica a 2.4.0, que já traz os campos do Simples Nacional (NT 2026.005).

## Fase 3: se a Fase 2 ainda der 401

**3a. Diagnóstico.** PR temporário que imprime os claims do token antes do login. Os claims não são segredo, o token em si não é impresso:
```yaml
    - name: Debug OIDC claims (temporário)
      if: github.event_name == 'push'
      run: |
        TOKEN=$(curl -sS -H "Authorization: bearer $ACTIONS_ID_TOKEN_REQUEST_TOKEN" "$ACTIONS_ID_TOKEN_REQUEST_URL&audience=https://www.nuget.org" | jq -r .value)
        echo "$TOKEN" | cut -d. -f2 | tr '_-' '/+' | base64 -d 2>/dev/null | jq '{repository_owner, repository, job_workflow_ref, environment, ref}'
```
Comparar o resultado com a política, campo a campo, e remover o passo depois.

**3b. Contingência.** Se o prazo de 7 dias apertar ou o Trusted Publishing não fechar, voltar para API key clássica:
1. nuget.org → API Keys → **Create**: nome `github-actions-fiscalcore`, 365 dias, scope *Push new packages and package versions*, glob `FiscalCore`.
2. `gh secret set FISCALCORE_API_KEY --repo Laranjeiras/FiscalCore` e colar a chave quando o comando pedir. Nunca colar a chave no chat.
3. PR trocando o passo de login por `--api-key ${{ secrets.FISCALCORE_API_KEY }}` no `Push to NuGet` e mantendo o `if: github.event_name == 'push'`.
4. Anotar o vencimento na agenda: a chave anterior ficou vencida por um mês (403 desde 07/11) sem ninguém perceber.

## Fase 4: limpeza, depois do primeiro publish verde

- [x] `gh secret delete FISCALCORE_API_KEY --repo Laranjeiras/FiscalCore`
- [x] `gh secret delete FISCALCORE_SERVICOS_API_KEY` e apagar `.github/workflows/publish_servicos.yml` (PR #39)
- [x] `NUGET_SERVER` não era usado por nenhum workflow: apagado
- [x] Apagar a chave vencida em nuget.org → API Keys (manual)
- [x] `CLAUDE.md` do FiscalCore: seção CI/CD atualizada para OIDC e push só na `main` (PR #39)
- [x] `actions/checkout` e `actions/setup-dotnet` v4 → v5 (Node 20 descontinuado) (PR #39)

## Ponto de atenção permanente

A política está vinculada ao **nome do arquivo** `publish_domain.yml`. Renomear o workflow quebra a publicação sem aviso até o próximo merge.
