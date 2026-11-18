# Progresso das aulas — atualizado em 18/11/2026

## Aula 1

1. Repositório individual público, Git independente, `.gitignore`, AGENTS na raiz e seis Issues criados. Quadro público criado e conferido: [RetroGames — Desenvolvimento individual](https://github.com/users/Adauclever/projects/1), com seis funcionalidades em Todo e dois cartões das aulas em Done. A instalação de VS Code/C# Dev Kit não foi inspecionada.
2. Seis projetos .NET 10 com referências conforme especificação, React/Vite inicial instalado e compilado. Frontend respondeu HTTP 200 em 127.0.0.1:5173. Criação inicial com pnpm; Node 22 portátil oficial, com SHA256 conferido, preparado para a validação final com npm. Node global preservado.
3. Sete tabelas criadas no MySQL 8. Os scripts contêm PK, FK padrão, NOT NULL, UNIQUE e índice em nome do jogo. A definição física é documentada em MER.md. Inspeção visual no Table Inspector do Workbench concluída pelo estudante, conforme confirmação em 08/11/2026.
4. Seis plataformas, oito gêneros, 20 jogos, 40 vínculos; um inativo, um sem estoque, usuários vazios. Confirmado no banco.
5. Consultas executadas pelo cliente MySQL no Docker. Testes confirmaram erros 1452, 1062, 1451 e 1048; preço zero aceito. Gravações de teste revertidas. Resultados anotados no SQL.
6. Sete modelos com coluna comentada por propriedade, nulabilidade e constantes de condição/perfil correspondentes aos dados inseridos.

## Aula 2

1. MySqlConnector 2.6.2, RepositoryConfig, RepositoryBase e RegistroDuplicadoException implementados. Erro 1062 convertido apenas em ExecutarGravacaoAsync. Recursos descartados com await using.
2. Connection string local em `.env` ignorado pelo Git; modelo versionado com placeholder. A consulta de identificação do servidor foi executada pelo cliente MySQL, e a porta de acesso do host é 3307.
3. PlataformaRepository e interface com sete métodos implementados.
4. JogoRepository e JogoGeneroRepository implementados; filtros, contagem e paginação no SQL. Desativação é UPDATE; sem DELETE de jogo no Repository.
5. GeneroRepository, CondicaoJogoRepository, interfaces e RepositorySet com cinco propriedades implementados.

## Evidências

- `dotnet build Backend/RetroGames.sln`: sucesso, zero avisos e erros.
- `pnpm build`: sucesso.
- `npm install` e `npm run build` com Node 22.23.4/npm 10.9.9: sucesso.
- Estrutura e dados recriados duas vezes em schemas descartáveis; banco de desenvolvimento preservado.
- `python scripts/validar_banco.py`: integridade e contagens confirmadas.
- `dotnet run --project scripts/VerificarRepositorios`: 32 verificações passaram; sem dados temporários restantes.
- `scripts/consultas/03_repositories.sql`: executado no cliente MySQL com sucesso.
- Na entrega das Aulas 1 e 2, o projeto xUnit estava preparado, sem testes de Services/Controllers. Os testes das etapas seguintes estão registrados abaixo.

As verificações automatizadas foram executadas pela linha de comando. Em 08/11/2026, o estudante confirmou a conclusão da conferência no MySQL Workbench: conexão, estrutura das tabelas, contagens, consultas das duas aulas, testes de integridade e preservação dos dados após rollback. Essa conferência manual foi informada pelo estudante; não foi executada pelo assistente. O quadro de tarefas está criado e público.

## Aula 3 — implementação e validação concluídas em 18/11/2026

1. BusinessErrors e BusinessRuleException com catálogo centralizado. Conforme decisão do estudante, os códigos e status seguem a especificação anterior: 7–13, em vez de 100–105 dos roteiros novos. Formato/faixa inválidos usam o código 3 já previsto na especificação.
2. PlataformaService: listagem, busca, normalização do nome, unicidade (incluindo concorrência), alteração ignorando o próprio id e bloqueio de exclusão com jogos.
3. GeneroService e CondicaoJogoService, cada um com interface e acesso ao RepositorySet.
4. JogoService: composição com LINQ e quatro consultas de apoio por página, filtro por gênero, validação de referências, inserção e alteração com TransactionScope, substituição de vínculos e desativação lógica. Jogos inativos não aparecem na consulta pública.

## Aula 4 — implementação e validação concluídas em 18/11/2026

1. DotNetEnv, OpenAPI e Swagger UI; injeção de dependências, RepositoryConfig singleton e repositórios/Services scoped. API na porta 5080. A inicialização sem connection string foi testada em diretório isolado e recusada com mensagem clara, preservando o .env original.
2. Envelopes, ApiModel, mapper e duas rotas GET de plataformas.
3. GlobalExceptionHandler: erros de negócio mantêm status/código; falhas inesperadas retornam 500/código 1, com detalhes somente no log. MySQL foi parado para a conferência e reiniciado com saúde confirmada.
4. Controllers, ApiModels e mappers de gêneros e condições.
5. Catálogo GET com busca, plataforma, gênero, paginação padrão 1/12, filtros combinados e detalhe com referências. Sem endpoints de gravação, autenticação ou parâmetro público para incluir inativos.

## Evidências das Aulas 3 e 4

- Solução compilada e 31 testes xUnit/Moq aprovados, sem avisos ou erros na execução final.
- 32 verificações dos Repositories aprovadas novamente.
- 12 verificações dos Services no MySQL: sucesso, desativação e rollback real de inserção/alteração após falha proposital ao gravar vínculos. Dados temporários revertidos.
- 62 verificações HTTP aprovadas pelo script `scripts/VerificarApi.ps1`: seis rotas GET, envelopes, filtros isolados/combinados, páginas sem repetição, acentuação, inativos e erros 400/404.
- Swagger aberto no navegador com as seis rotas; chamadas detalhadas verificadas por HTTP automatizado, sem simular cliques no botão Execute para cada cenário.
- Indisponibilidade do banco confirmou resposta genérica 500 e exceção completa no log da API.
- Nova migração idempotente corrigiu a codificação duplicada dos gêneros Ação e Estratégia; scripts anteriores preservados.

### Conferência do quadro

Os cartões das Aulas 1 e 2 foram conferidos anteriormente. A atualização dos cartões das Aulas 3 e 4 no GitHub Projects ainda precisa ser conferida pelo estudante; a credencial disponível não tem permissão de Projects. Essa pendência de organização não altera o resultado dos testes acima.
