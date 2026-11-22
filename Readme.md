# RetroGames

Marketplace de jogos retrô, com catálogo público e área administrativa para manutenção de plataformas e jogos.

Projeto acadêmico individual de **Adauclever Pacheco Lino**, desenvolvido conforme os roteiros da disciplina.

## Estado do projeto

| Etapa | Implementação |
| --- | --- |
| Aula 1 | Solução .NET com seis projetos, frontend React/Vite, estrutura do banco, dados de exemplo, consultas SQL e modelos de domínio. |
| Aula 2 | Base ADO.NET, repositórios de plataformas, jogos, vínculos jogo-gênero, gêneros e condições, com interfaces e `RepositorySet`. |

Aula 3: Services de plataformas, jogos, gêneros e condições, regras de negócio, composição com LINQ e transações de jogo e gêneros.

Aula 4: seis rotas GET, filtros e paginação do catálogo, envelopes de resposta, tratamento global de erros e Swagger. Autenticação, endpoints de gravação e telas do catálogo pertencem às próximas etapas; o frontend permanece no modelo inicial do Vite.

## Tecnologias e arquitetura

- .NET 10 e ASP.NET Core com controllers.
- ADO.NET com MySqlConnector 2.6.2.
- MySQL 8 com Docker Compose.
- React 19, Vite 8 e JavaScript.
- xUnit v3 e Moq para testes unitários.

A arquitetura segue o fluxo **Controller → Service → Repository → MySQL**. Os Repositories executam SQL parametrizado e consultam uma tabela por vez. As regras de negócio e a composição dos dados com LINQ pertencem ao Service.

```text
Backend/
  RetroGames.sln
  RetroGames.Model/
  RetroGames.Repository/
  RetroGames.Services/
  RetroGames.WebApi.ApiModels/
  RetroGames.WebApi/
  RetroGames.WebApi.UnitTests/
Front-end/retrogames.web/
scripts/database/
scripts/consultas/
docs/
```

## Como executar

Pré-requisitos: **.NET SDK 10**, **Node.js 22 com npm** e **Docker Desktop** iniciado. O MySQL Workbench pode ser usado para consultar e inspecionar o banco.

Clone o repositório:

```bash
git clone https://github.com/Adauclever/RetroGames-Individual.git
cd RetroGames-Individual
```

Copie `.env.example` para `.env`. No PowerShell:

```powershell
Copy-Item .env.example .env
```

Substitua as duas ocorrências de `SUA_SENHA` pela mesma senha local. O `.env` é ignorado pelo Git.

Na raiz, inicie o banco e compile a solução:

```bash
docker compose up -d --wait
dotnet build Backend/RetroGames.sln
```

O banco `retrogames_individual` estará disponível em **localhost:3307**, com usuário `root` e a senha definida no `.env`. Os scripts de estrutura e dados são executados automaticamente na primeira criação do volume.

Inicie o frontend:

```bash
cd Front-end/retrogames.web
npm ci
npm run dev
```

Acesse [localhost:5173](http://localhost:5173). Para compilar o frontend, execute `npm run build`.

Inicie a API a partir da raiz:

```bash
dotnet run --project Backend/RetroGames.WebApi --urls http://localhost:5080
```

Acesse [Swagger](http://localhost:5080/swagger) em ambiente Development.

| Método | Rota | Resultado |
| --- | --- | --- |
| GET | `/api/Plataforma` | Lista de plataformas |
| GET | `/api/Plataforma/{id}` | Detalhe da plataforma |
| GET | `/api/Genero` | Lista de gêneros |
| GET | `/api/CondicaoJogo` | Lista de condições |
| GET | `/api/Jogo` | Catálogo público paginado |
| GET | `/api/Jogo/{id}` | Detalhe do jogo ativo |

O catálogo aceita `busca`, `idPlataforma`, `idGenero`, `pagina` e `tamanhoPagina` (padrão: página 1, 12 itens). As respostas usam `responseCode`, `errorMessage` e, quando há conteúdo, `data`. Os erros de negócio seguem os códigos 7–13 da especificação de arquitetura; plataforma inexistente retorna 404/código 7 e jogo inexistente ou inativo retorna 404/código 10.

## Banco de dados

O banco contém as tabelas `tb_condicao_jogo`, `tb_perfil`, `tb_plataforma`, `tb_genero`, `tb_jogo`, `tb_jogo_genero` e `tb_usuario`.

Os dados iniciais incluem seis plataformas, oito gêneros, 20 jogos e 40 associações jogo-gênero. Há uma plataforma sem jogos, um jogo inativo e um jogo sem estoque. A tabela de usuários permanece vazia nesta etapa.

- [Estrutura e dados](scripts/database/)
- [Consultas e testes de integridade](scripts/consultas/)
- [Modelo de dados](docs/MER.md)

Os exercícios SQL da Aula 1 utilizam JOIN para consulta do modelo. Nos Repositories da Aula 2, cada consulta acessa uma única tabela.

## Verificações

Com o banco iniciado, execute na raiz:

```bash
python scripts/validar_banco.py
dotnet run --project scripts/VerificarRepositorios
```

O primeiro comando requer Python 3 e verifica consultas, restrições de integridade e recriação dos scripts em bancos descartáveis. O segundo executa 32 verificações de integração dos Repositories, incluindo filtros, paginação, gravações, duplicidade e rollback. Os dados temporários são revertidos.

A solução .NET e o frontend foram compilados com sucesso. As consultas foram verificadas pelo cliente MySQL no Docker e conferidas pelo estudante no MySQL Workbench em 08/11/2026. O acompanhamento detalhado está em [Progresso das aulas](docs/PROGRESSO_AULAS.md), e as funcionalidades previstas estão nas [Issues](https://github.com/Adauclever/RetroGames-Individual/issues).

O quadro de tarefas está no [quadro do projeto](https://github.com/users/Adauclever/projects/1), com as funcionalidades previstas e os registros de implementação das Aulas 1 e 2.

## Testes das Aulas 3 e 4

```powershell
dotnet test Backend/RetroGames.sln
dotnet run --project scripts/VerificarServicos
# Com a API em execução, em outro terminal PowerShell 7:
pwsh -File scripts/VerificarApi.ps1
```

São 31 testes unitários e 12 verificações dos Services com MySQL, incluindo reversão de gravações quando a inclusão de gêneros falha. As verificações HTTP cobrem as seis rotas, paginação, filtros, visibilidade e respostas de erro. O teste dos Services reverte os dados temporários.

O script `scripts/database/03_corrigir_acentuacao_generos.sql` corrige dois nomes de gêneros caso tenham sido importados com codificação duplicada. Ele é idempotente e integra a inicialização de novos volumes; em bancos existentes, execute-o uma vez no Workbench.

## Desenvolvimento

O projeto utiliza apoio de assistente de código conforme as diretrizes do [AGENTS.md](AGENTS.md). As verificações executadas e as limitações de cada etapa estão documentadas no repositório.

## Aulas 5 a 7

Execute o MySQL individual com `docker compose up -d database`. Configure `AdminInicial__Email` e `AdminInicial__Senha` no arquivo local `.env`. A API cria o primeiro administrador com senha em hash ao iniciar. Rode `dotnet run --project Backend/RetroGames.WebApi --launch-profile http` e consulte o Swagger na porta 5080. Para abrir o catálogo, execute `npm ci` e `npm run dev` na pasta `Front-end/retrogames.web` e abra http://localhost:5173.

No Swagger, use POST em `/api/Autenticacao/login` para iniciar a sessão. Somente administradores podem gravar plataformas e jogos. O catálogo público tem busca, filtros e 12 jogos por página. As respostas de negócio das aulas 5 a 7 usam os códigos 100 a 106.
