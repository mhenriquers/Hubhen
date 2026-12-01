# Hubhen — Progresso

Hub pessoal de sites e projetos, em C#.

## Decisões
- **Stack:** ASP.NET Core Razor Pages (.NET 10 LTS) + EF Core + SQLite
- **Página pública:** grade de cards pequenos (título + descrição curta); clicar abre o link do projeto em nova aba
- **Sem** seção "sobre mim", **sem** integrações externas
- **Painel admin** (`/Admin`) com login para cadastrar/editar/remover/ocultar/ordenar projetos
- **Admin** criado pelo terminal (`set-admin`), senha guardada com hash no banco
- **Domínio/hospedagem:** ainda não definidos

## Tarefas
- [x] Instalar .NET 10 SDK
- [x] Criar projeto Razor Pages (`src/Hubhen`)
- [x] Modelo `Project` + `AdminUser` + banco SQLite (migração `InitialCreate`)
- [x] Página pública com os cards
- [x] Login do admin (cookie, limite de 10 tentativas/min por IP)
- [x] Painel admin: criar, editar, excluir, ocultar, subir/descer
- [x] Visual (CSS escuro, minimalista, responsivo)
- [x] Build sem erros/avisos
- [x] Commit inicial do código
- [x] Enviar o repositório para o GitHub
- [x] Banco SQLite em pasta persistente na Azure (`%HOME%/data`)
- [ ] Criar conta na Azure (decidido: Azure, não Vercel — Vercel não roda C# nem guarda o SQLite)
- [ ] Publicar no Azure App Service (plano gratuito) com deploy automático via GitHub
- [ ] Criar seu usuário admin no site publicado
- [ ] Testar o site publicado (login, cadastro, ordem, ocultar)
- [ ] Cadastrar os 2 portfólios
- [ ] Domínio próprio (futuro — exige plano pago na Azure)

## Plano de publicação
Este PC não roda o site localmente: o **Smart App Control** do Windows bloqueia DLLs
compiladas localmente, e decidimos não desligá-lo. Por isso o site vai direto para a
hospedagem, que compila e roda o projeto.

- **Hospedagem:** Azure App Service, plano gratuito (conferir as condições atuais ao configurar)
- **Endereço inicial:** `*.azurewebsites.net`
- **Atualizações:** cada push no GitHub publica automaticamente
- **Projetos:** cadastrados pelo painel `/Admin` no site publicado (não precisa mexer em código)

## Como rodar localmente (em uma máquina sem o bloqueio)
```bash
cd src/Hubhen
dotnet run -- set-admin SEU_USUARIO SUA_SENHA   # cria/atualiza o admin (senha >= 8 caracteres)
dotnet run                                      # sobe o site
```
- Site: endereço mostrado no terminal (ex.: http://localhost:5xxx)
- Painel: `/Admin`
- O banco fica em `src/Hubhen/App_Data/hubhen.db` (fora do git)

## Estrutura
- `Data/` — modelos (`Project`, `AdminUser`) e `AppDbContext`
- `Pages/Index` — página pública
- `Pages/Admin/` — Login, Logout, Index (lista), Edit (criar/editar)
- `wwwroot/css/site.css` — visual
- `Migrations/` — migrações do banco
