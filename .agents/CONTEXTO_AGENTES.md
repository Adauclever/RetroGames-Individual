# Contexto do RetroGames individual

Responsável: Adauclever Pacheco Lino.
Repositório: https://github.com/Adauclever/RetroGames-Individual
Pasta: C:\Users\adauc\OneDrive\Documentos\RetroGames-Individual
Branch main, Git independente do projeto de grupo. Seguir AGENTS.md e a especificação do professor.

## Estado em 18/11/2026

Aulas 1 e 2 implementadas e verificadas; conferência manual do Workbench informada pelo estudante em 08/11/2026.
Aula 3: quatro Services/interfaces, BusinessErrors/BusinessRuleException, composição LINQ, regras e transações.
Aula 4: API de leitura com seis rotas GET, filtros/paginação, mappers, envelopes, handler global e Swagger em localhost:5080/swagger (Development).
Decisão expressa do estudante: códigos 7–13 da especificação antiga, referências inválidas de jogos HTTP 400. Não trocar por 100–105. Validação de formato/faixa usa o código 3 existente.
Sem autenticação ou gravação HTTP: pertencem às próximas aulas. Frontend permanece o template Vite.

Banco Docker MySQL8 em localhost:3307, schema retrogames_individual. .env ignorado contém segredo; nunca imprimir ou versionar. Scripts iniciais só rodam em volume novo. Migração 03 corrige apenas dois nomes de gêneros com codificação duplicada; já aplicada no banco local.

Validação final: 31 testes unitários, 32 verificações de Repositories, 12 de Services com rollback real e 62 HTTP aprovados. Falta de configuração e banco indisponível também testados. Swagger aberto no navegador; testes de rotas executados por HTTP automatizado.

Quadro público: https://github.com/users/Adauclever/projects/1. Cartões das Aulas 3 e 4 precisam de conferência/atualização manual: credencial Git sem escopo Projects. Não afirmar que o quadro foi atualizado. Consultar docs/PROGRESSO_AULAS.md.
