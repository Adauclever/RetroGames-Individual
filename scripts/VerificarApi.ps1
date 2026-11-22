param([string]$BaseUrl = 'http://localhost:5080')
$ErrorActionPreference = 'Stop'
$script:Verificacoes = 0
function Conferir([bool]$Condicao, [string]$Mensagem) {
    if (-not $Condicao) { throw $Mensagem }
    $script:Verificacoes++
}
function Consultar([string]$Rota, [int]$Status = 200, [int]$Codigo = 0) {
    $resposta = Invoke-WebRequest ($BaseUrl + $Rota) -SkipHttpErrorCheck
    $json = $resposta.Content | ConvertFrom-Json
    Conferir ([int]$resposta.StatusCode -eq $Status) "HTTP inesperado em $Rota"
    Conferir ($json.responseCode -eq $Codigo) "Código inesperado em $Rota"
    return $json.data
}
Conferir ((Invoke-WebRequest "$BaseUrl/swagger/index.html").StatusCode -eq 200) 'Swagger indisponível'
$descricao = Invoke-RestMethod "$BaseUrl/openapi/v1.json"
$contrato = @{
    '/api/Plataforma' = 'get','post'
    '/api/Plataforma/{id}' = 'get','put','delete'
    '/api/Jogo' = 'get','post'
    '/api/Jogo/{id}' = 'get','put','delete'
    '/api/Genero' = 'get'
    '/api/CondicaoJogo' = 'get'
    '/api/Autenticacao/login' = 'post'
    '/api/Autenticacao/logout' = 'post'
    '/api/Autenticacao/eu' = 'get'
}
foreach ($rota in $contrato.Keys) {
    foreach ($metodo in $contrato[$rota]) {
        Conferir ($metodo -in $descricao.paths.$rota.PSObject.Properties.Name) "Operação ausente em $rota ($metodo)"
    }
}
Conferir (@(Consultar '/api/Plataforma').Count -eq 6) 'Seis plataformas'
Conferir ((Consultar '/api/Plataforma/1').nome -eq 'NES') 'Detalhe da plataforma'
$null = Consultar '/api/Plataforma/99' 404 100
$generos = Consultar '/api/Genero'
Conferir ($generos.Count -eq 8 -and $generos.nome -contains 'Ação') 'Gêneros e acentuação'
Conferir (@(Consultar '/api/CondicaoJogo').Count -eq 3) 'Três condições'
$pagina = Consultar '/api/Jogo'
Conferir ($pagina.itens.Count -eq 12 -and $pagina.totalItens -eq 19 -and $pagina.totalPaginas -eq 2) 'Página padrão'
Conferir (@($pagina.itens | Where-Object { -not $_.ativo }).Count -eq 0) 'Somente ativos'
$primeira = Consultar '/api/Jogo?pagina=1&tamanhoPagina=5'
$segunda = Consultar '/api/Jogo?pagina=2&tamanhoPagina=5'
Conferir ($segunda.itens.Count -eq 5 -and @($segunda.itens.id | Where-Object { $_ -in $primeira.itens.id }).Count -eq 0) 'Páginas distintas'
Conferir ((Consultar '/api/Jogo?busca=Mario').totalItens -eq 5) 'Busca textual'
Conferir ((Consultar '/api/Jogo?idPlataforma=3').totalItens -eq 5) 'Filtro por plataforma'
Conferir ((Consultar '/api/Jogo?idGenero=1').totalItens -eq 8) 'Filtro por gênero'
Conferir ((Consultar '/api/Jogo?busca=Mario&idPlataforma=1&idGenero=1').totalItens -eq 2) 'Filtros combinados'
Conferir ((Consultar '/api/Jogo?idGenero=9999').totalItens -eq 0) 'Gênero sem jogos'
Conferir ((Consultar '/api/Jogo?incluirInativos=true').totalItens -eq 19) 'Inativos continuam ocultos'
$detalhe = Consultar '/api/Jogo/1'
Conferir ($detalhe.idPlataforma -eq 1 -and $detalhe.generos.Count -eq 2 -and $detalhe.generos[0].id -gt 0) 'Detalhe com referências'
$null = Consultar '/api/Jogo/2' 404 103
$null = Consultar '/api/Jogo/9999' 404 103
$null = Consultar '/api/Jogo?pagina=0' 400 3
$null = Consultar '/api/Jogo?tamanhoPagina=0' 400 3
$null = Consultar '/api/Jogo?pagina=abc' 400 3
Write-Output "$script:Verificacoes verificações HTTP passaram."
