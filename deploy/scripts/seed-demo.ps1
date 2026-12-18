param(
    [string]$BaseUrl = "http://localhost:5116/api/v1",
    [Parameter(Mandatory = $true)][string]$Email,
    [Parameter(Mandatory = $true)][string]$Senha
)

$ErrorActionPreference = 'Stop'
$script:Headers = @{}
$script:Utf8 = [System.Text.Encoding]::UTF8

function Invoke-Sgiaa {
    param(
        [string]$Method,
        [string]$Path,
        $Body = $null
    )

    $params = @{
        Uri        = "$BaseUrl/$Path"
        Method     = $Method
        Headers    = $script:Headers
        TimeoutSec = 30
    }

    if ($null -ne $Body) {
        $json = $Body | ConvertTo-Json -Depth 10 -Compress
        $params.ContentType = 'application/json; charset=utf-8'
        $params.Body = $script:Utf8.GetBytes($json)
    }

    try {
        return Invoke-RestMethod @params
    }
    catch {
        $detail = $_.ErrorDetails.Message
        throw "Erro $Method $Path -> $($_.Exception.Message) $detail"
    }
}

function Find-ByField {
    param($List, [string]$Field, $Value)
    if ($null -eq $List) { return $null }
    return $List | Where-Object { $_.$Field -eq $Value } | Select-Object -First 1
}

function Ensure-Item {
    param(
        [string]$ListPath,
        [string]$Field,
        $Value,
        [string]$CreatePath,
        $Body
    )

    $lista = Invoke-Sgiaa -Method Get -Path $ListPath
    $existente = Find-ByField -List $lista -Field $Field -Value $Value
    if ($null -ne $existente) { return $existente }

    $criado = Invoke-Sgiaa -Method Post -Path $CreatePath -Body $Body
    Write-Host "Criado: $Field=$Value" -ForegroundColor DarkGray
    return $criado
}

function Ensure-NestedItem {
    param(
        [string]$ListPath,
        [string]$Field,
        $Value,
        [string]$CreatePath,
        $Body
    )

    $lista = Invoke-Sgiaa -Method Get -Path $ListPath
    $existente = Find-ByField -List $lista -Field $Field -Value $Value
    if ($null -ne $existente) { return $existente }

    $criado = Invoke-Sgiaa -Method Post -Path $CreatePath -Body $Body
    Write-Host "  Criado: $CreatePath | $Field=$Value" -ForegroundColor DarkGray
    return $criado
}

Write-Host "Autenticando em $BaseUrl ..." -ForegroundColor Cyan
$login = Invoke-Sgiaa -Method Post -Path 'auth/login' -Body @{ email = $Email; senha = $Senha }
$script:Headers = @{ Authorization = "Bearer $($login.accessToken)" }

# ---------------- Estrutura acadêmica ----------------
Write-Host "Estrutura acadêmica..." -ForegroundColor Cyan
$curso = Ensure-Item -ListPath 'cursos' -Field 'nome' -Value 'Desenvolvimento de Sistemas' -CreatePath 'cursos' -Body @{
    nome               = 'Desenvolvimento de Sistemas'
    cargaHorariaTotal  = 120
    descricao          = 'Curso técnico de desenvolvimento de sistemas (dados de exemplo).'
}

$modulo1 = Ensure-Item -ListPath 'modulos' -Field 'nome' -Value 'Fundamentos de Programação' -CreatePath 'modulos' -Body @{
    cursoId   = $curso.id
    nome      = 'Fundamentos de Programação'
    ordem     = 1
    descricao = 'Módulo introdutório de lógica e algoritmos.'
}

$modulo2 = Ensure-Item -ListPath 'modulos' -Field 'nome' -Value 'Banco de Dados' -CreatePath 'modulos' -Body @{
    cursoId   = $curso.id
    nome      = 'Banco de Dados'
    ordem     = 2
    descricao = 'Módulo de modelagem e administração de dados.'
}

$logica = Ensure-Item -ListPath 'disciplinas' -Field 'nome' -Value 'Lógica de Programação' -CreatePath 'disciplinas' -Body @{
    moduloId           = $modulo1.id
    nome               = 'Lógica de Programação'
    cargaHoraria       = 16
    descricao          = 'Introdução à lógica e algoritmos (dados de exemplo).'
    duracaoPadraoMinutos = 120
}

$banco = Ensure-Item -ListPath 'disciplinas' -Field 'nome' -Value 'Banco de Dados Relacional' -CreatePath 'disciplinas' -Body @{
    moduloId           = $modulo2.id
    nome               = 'Banco de Dados Relacional'
    cargaHoraria       = 16
    descricao          = 'Modelagem relacional e SQL (dados de exemplo).'
    duracaoPadraoMinutos = 120
}

$sequencias = Invoke-Sgiaa -Method Get -Path "cursos/$($curso.id)/sequencias"
if (-not (Find-ByField -List $sequencias -Field 'disciplinaId' -Value $logica.id)) {
    Invoke-Sgiaa -Method Post -Path "cursos/$($curso.id)/sequencias" -Body @{ disciplinaId = $logica.id; ordem = 1 } | Out-Null
    Write-Host '  Criada sequência 1: Lógica de Programação'
}
if (-not (Find-ByField -List $sequencias -Field 'disciplinaId' -Value $banco.id)) {
    Invoke-Sgiaa -Method Post -Path "cursos/$($curso.id)/sequencias" -Body @{ disciplinaId = $banco.id; ordem = 2 } | Out-Null
    Write-Host '  Criada sequência 2: Banco de Dados Relacional'
}

$periodo = Ensure-Item -ListPath 'periodos-letivos' -Field 'nome' -Value '2026.2' -CreatePath 'periodos-letivos' -Body @{
    nome        = '2026.2'
    dataInicial = '2026-08-03'
    dataFinal   = '2026-12-11'
}

$turma = Ensure-Item -ListPath 'turmas' -Field 'codigo' -Value 'TDS-2026-2A' -CreatePath 'turmas' -Body @{
    codigo          = 'TDS-2026-2A'
    cursoId         = $curso.id
    dataInicio      = '2026-08-03'
    dataFim         = '2026-12-11'
    quantidadeAlunos = 30
    periodoLetivoId = $periodo.id
}

$feriado = Ensure-Item -ListPath 'feriados-recessos' -Field 'nome' -Value 'Independência do Brasil' -CreatePath 'feriados-recessos' -Body @{
    nome        = 'Independência do Brasil'
    dataInicio  = '2026-09-07'
    descricao   = 'Feriado nacional sem aula usado para demonstrar a geração do calendário.'
}

# ---------------- Instrutores e detalhes ----------------
Write-Host "Instrutores e qualificações..." -ForegroundColor Cyan
$ana = Ensure-Item -ListPath 'instrutores' -Field 'nomeCompleto' -Value 'Ana Paula Souza' -CreatePath 'instrutores' -Body @{
    nomeCompleto        = 'Ana Paula Souza'
    telefonePessoal     = '(11) 98888-1001'
    telefoneAdicional   = '(11) 3333-1001'
    emailPessoal        = 'ana.souza@exemplo.local'
    emailCorporativo    = 'ana.souza@sgiaa.local'
    escolaridade        = 'Mestrado'
    possuiCertificacoes = $true
}

$carlos = Ensure-Item -ListPath 'instrutores' -Field 'nomeCompleto' -Value 'Carlos Eduardo Lima' -CreatePath 'instrutores' -Body @{
    nomeCompleto        = 'Carlos Eduardo Lima'
    telefonePessoal     = '(11) 97777-2002'
    telefoneAdicional   = '(11) 3333-2002'
    emailPessoal        = 'carlos.lima@exemplo.local'
    emailCorporativo    = 'carlos.lima@sgiaa.local'
    escolaridade        = 'Especialista'
    possuiCertificacoes = $true
}

# Ana - currículo completo (todas as tabelas especializadas)
Ensure-NestedItem -ListPath "instrutores/$($ana.id)/formacoes" -Field 'titulo' -Value 'Licenciatura em Computação' -CreatePath "instrutores/$($ana.id)/formacoes" -Body @{
    titulo        = 'Licenciatura em Computação'
    instituicao   = 'Universidade Exemplo'
    cargaHoraria  = 3200
    dataConclusao = '2015-12-15'
    descricao     = 'Formação acadêmica de exemplo.'
} | Out-Null
Ensure-NestedItem -ListPath "instrutores/$($ana.id)/cursos" -Field 'nome' -Value 'Docência no Ensino Técnico' -CreatePath "instrutores/$($ana.id)/cursos" -Body @{
    nome          = 'Docência no Ensino Técnico'
    instituicao   = 'Instituto Exemplo'
    cargaHoraria  = 120
    dataConclusao = '2024-06-30'
    descricao     = 'Curso complementar de exemplo.'
} | Out-Null
Ensure-NestedItem -ListPath "instrutores/$($ana.id)/certificacoes" -Field 'nome' -Value 'Microsoft Certified Educator' -CreatePath "instrutores/$($ana.id)/certificacoes" -Body @{
    nome          = 'Microsoft Certified Educator'
    instituicao   = 'Microsoft'
    cargaHoraria  = 40
    dataConclusao = '2023-08-20'
    descricao     = 'Certificação de exemplo.'
} | Out-Null
Ensure-NestedItem -ListPath "instrutores/$($ana.id)/experiencias" -Field 'titulo' -Value 'Professora de Lógica de Programação' -CreatePath "instrutores/$($ana.id)/experiencias" -Body @{
    titulo      = 'Professora de Lógica de Programação'
    instituicao = 'Escola Técnica Exemplo'
    descricao   = 'Atuação docente em cursos técnicos (dados de exemplo).'
} | Out-Null
Ensure-NestedItem -ListPath "instrutores/$($ana.id)/qualificacoes" -Field 'nome' -Value 'Metodologias ativas de ensino' -CreatePath "instrutores/$($ana.id)/qualificacoes" -Body @{
    nome         = 'Metodologias ativas de ensino'
    instituicao  = 'Instituto Exemplo'
    cargaHoraria = 80
    descricao    = 'Qualificação complementar de exemplo.'
} | Out-Null

# Carlos - currículo completo
Ensure-NestedItem -ListPath "instrutores/$($carlos.id)/formacoes" -Field 'titulo' -Value 'Especialização em Banco de Dados' -CreatePath "instrutores/$($carlos.id)/formacoes" -Body @{
    titulo        = 'Especialização em Banco de Dados'
    instituicao   = 'Faculdade Exemplo'
    cargaHoraria  = 420
    dataConclusao = '2018-11-30'
    descricao     = 'Especialização de exemplo.'
} | Out-Null
Ensure-NestedItem -ListPath "instrutores/$($carlos.id)/cursos" -Field 'nome' -Value 'Administração de MySQL 8.4' -CreatePath "instrutores/$($carlos.id)/cursos" -Body @{
    nome          = 'Administração de MySQL 8.4'
    instituicao   = 'Instituto Exemplo'
    cargaHoraria  = 40
    dataConclusao = '2025-03-10'
    descricao     = 'Curso de atualização de exemplo.'
} | Out-Null
Ensure-NestedItem -ListPath "instrutores/$($carlos.id)/certificacoes" -Field 'nome' -Value 'MySQL Database Administrator' -CreatePath "instrutores/$($carlos.id)/certificacoes" -Body @{
    nome          = 'MySQL Database Administrator'
    instituicao   = 'Oracle'
    cargaHoraria  = 80
    dataConclusao = '2025-04-15'
    descricao     = 'Certificação de exemplo.'
} | Out-Null
Ensure-NestedItem -ListPath "instrutores/$($carlos.id)/experiencias" -Field 'titulo' -Value 'Administrador de Banco de Dados' -CreatePath "instrutores/$($carlos.id)/experiencias" -Body @{
    titulo      = 'Administrador de Banco de Dados'
    instituicao = 'Empresa Exemplo'
    descricao   = 'Experiência profissional em administração de dados (dados de exemplo).'
} | Out-Null
Ensure-NestedItem -ListPath "instrutores/$($carlos.id)/qualificacoes" -Field 'nome' -Value 'Modelagem de dados relacionais' -CreatePath "instrutores/$($carlos.id)/qualificacoes" -Body @{
    nome         = 'Modelagem de dados relacionais'
    instituicao  = 'Faculdade Exemplo'
    cargaHoraria = 60
    descricao    = 'Qualificação complementar de exemplo.'
} | Out-Null

# Disponibilidades
Ensure-NestedItem -ListPath "instrutores/$($ana.id)/disponibilidades" -Field 'horaInicio' -Value '18:00:00' -CreatePath "instrutores/$($ana.id)/disponibilidades" -Body @{
    diaSemana  = 1
    periodoDia = 3
    horaInicio = '18:00:00'
    horaFim    = '22:00:00'
} | Out-Null
$dispAna = Invoke-Sgiaa -Method Get -Path "instrutores/$($ana.id)/disponibilidades"
if (-not ($dispAna | Where-Object { $_.diaSemana -eq 3 -and $_.periodoDia -eq 3 })) {
    Invoke-Sgiaa -Method Post -Path "instrutores/$($ana.id)/disponibilidades" -Body @{ diaSemana = 3; periodoDia = 3; horaInicio = '18:00:00'; horaFim = '22:00:00' } | Out-Null
}
$dispCarlos = Invoke-Sgiaa -Method Get -Path "instrutores/$($carlos.id)/disponibilidades"
if (-not ($dispCarlos | Where-Object { $_.diaSemana -eq 2 -and $_.periodoDia -eq 1 })) {
    Invoke-Sgiaa -Method Post -Path "instrutores/$($carlos.id)/disponibilidades" -Body @{ diaSemana = 2; periodoDia = 1; horaInicio = '08:00:00'; horaFim = '12:00:00' } | Out-Null
}
if (-not ($dispCarlos | Where-Object { $_.diaSemana -eq 4 -and $_.periodoDia -eq 1 })) {
    Invoke-Sgiaa -Method Post -Path "instrutores/$($carlos.id)/disponibilidades" -Body @{ diaSemana = 4; periodoDia = 1; horaInicio = '08:00:00'; horaFim = '12:00:00' } | Out-Null
}

# Aptidões (Apto = 2, Pendente = 1, Não apto = 3)
function Ensure-Aptidao {
    param([int]$InstrutorId, [int]$DisciplinaId, [Nullable[int]]$StatusFinal = $null)

    $lista = Invoke-Sgiaa -Method Get -Path "instrutores/$InstrutorId/aptidoes"
    $aptidao = Find-ByField -List $lista -Field 'disciplinaId' -Value $DisciplinaId
    if ($null -eq $aptidao) {
        $aptidao = Invoke-Sgiaa -Method Post -Path "instrutores/$InstrutorId/aptidoes" -Body @{ disciplinaId = $DisciplinaId }
        Write-Host "  Criada aptidão instrutor=$InstrutorId disciplina=$DisciplinaId"
    }

    if ($null -ne $StatusFinal -and $aptidao.status -ne $StatusFinal) {
        Invoke-Sgiaa -Method Put -Path "instrutores/$InstrutorId/aptidoes/$($aptidao.id)/avaliar" -Body @{ status = $StatusFinal } | Out-Null
    }
    return $aptidao
}

Ensure-Aptidao -InstrutorId $ana.id -DisciplinaId $logica.id -StatusFinal 2 | Out-Null
Ensure-Aptidao -InstrutorId $ana.id -DisciplinaId $banco.id -StatusFinal 2 | Out-Null
Ensure-Aptidao -InstrutorId $carlos.id -DisciplinaId $logica.id -StatusFinal 1 | Out-Null
Ensure-Aptidao -InstrutorId $carlos.id -DisciplinaId $banco.id -StatusFinal 3 | Out-Null

# ---------------- Ambientes e recursos ----------------
Write-Host "Ambientes e recursos..." -ForegroundColor Cyan
$sala = Ensure-Item -ListPath 'ambientes' -Field 'nome' -Value 'Sala 101' -CreatePath 'ambientes' -Body @{
    nome             = 'Sala 101'
    capacidadeMaxima = 40
    descricao        = 'Sala de aula padrão (dados de exemplo).'
}
$lab = Ensure-Item -ListPath 'ambientes' -Field 'nome' -Value 'Laboratório de Informática' -CreatePath 'ambientes' -Body @{
    nome             = 'Laboratório de Informática'
    capacidadeMaxima = 30
    descricao        = 'Laboratório com computadores (dados de exemplo).'
}
$projetor = Ensure-Item -ListPath 'recursos' -Field 'nome' -Value 'Projetor Multimídia' -CreatePath 'recursos' -Body @{ nome = 'Projetor Multimídia' }
$computadores = Ensure-Item -ListPath 'recursos' -Field 'nome' -Value 'Computadores' -CreatePath 'recursos' -Body @{ nome = 'Computadores' }

function Ensure-AmbienteRecurso {
    param([int]$AmbienteId, [int]$RecursoId)
    $vinculos = Invoke-Sgiaa -Method Get -Path "ambientes/$AmbienteId/recursos"
    if (-not (Find-ByField -List $vinculos -Field 'recursoId' -Value $RecursoId)) {
        Invoke-Sgiaa -Method Post -Path "ambientes/$AmbienteId/recursos" -Body @{ recursoId = $RecursoId } | Out-Null
    }
}
Ensure-AmbienteRecurso -AmbienteId $sala.id -RecursoId $projetor.id
Ensure-AmbienteRecurso -AmbienteId $lab.id -RecursoId $computadores.id
Ensure-AmbienteRecurso -AmbienteId $lab.id -RecursoId $projetor.id

# ---------------- Programações e encontros ----------------
Write-Host "Programações e geração de encontros..." -ForegroundColor Cyan
$programacoes = Invoke-Sgiaa -Method Get -Path 'programacoes'

$progLogica = $programacoes | Where-Object { $_.disciplinaId -eq $logica.id -and $_.turmaId -eq $turma.id } | Select-Object -First 1
if ($null -eq $progLogica) {
    $progLogica = Invoke-Sgiaa -Method Post -Path 'programacoes' -Body @{
        cursoId      = $curso.id
        moduloId     = $modulo1.id
        disciplinaId = $logica.id
        turmaId      = $turma.id
        instrutorId  = $ana.id
        ambienteId   = $sala.id
        dataInicial  = '2026-08-03'
        dataFinal    = '2026-08-26'
        diasSemana   = @(1, 3)
        horaInicio   = '19:00:00'
        horaFim      = '21:00:00'
    }
    Write-Host '  Criada programação de Lógica de Programação'
}

$progBanco = $programacoes | Where-Object { $_.disciplinaId -eq $banco.id -and $_.turmaId -eq $turma.id } | Select-Object -First 1
if ($null -eq $progBanco) {
    $progBanco = Invoke-Sgiaa -Method Post -Path 'programacoes' -Body @{
        cursoId      = $curso.id
        moduloId     = $modulo2.id
        disciplinaId = $banco.id
        turmaId      = $turma.id
        instrutorId  = $ana.id
        ambienteId   = $lab.id
        dataInicial  = '2026-08-31'
        dataFinal    = '2026-09-28'
        diasSemana   = @(1, 3)
        horaInicio   = '19:00:00'
        horaFim      = '21:00:00'
    }
    Write-Host '  Criada programação de Banco de Dados Relacional'
}

function Ensure-Geracao {
    param([int]$ProgramacaoId)
    $encontros = Invoke-Sgiaa -Method Get -Path "encontros?programacaoId=$ProgramacaoId"
    if (($encontros | Measure-Object).Count -gt 0) { return }

    $previa = Invoke-Sgiaa -Method Post -Path "programacoes/$ProgramacaoId/gerar-previa"
    if (-not $previa.completa) {
        Write-Warning "Prévia incompleta para programação $ProgramacaoId. Erros: $($previa.erros -join '; ') Avisos: $($previa.avisos -join '; ')"
        return
    }

    $confirmacao = Invoke-Sgiaa -Method Post -Path "programacoes/$ProgramacaoId/confirmar-geracao"
    Write-Host "  Programação ${ProgramacaoId}: $($confirmacao.encontrosGerados) encontros gerados"
}

Ensure-Geracao -ProgramacaoId $progLogica.id
Ensure-Geracao -ProgramacaoId $progBanco.id

# Marca o primeiro encontro como Realizada para gerar histórico
$encontrosLogica = Invoke-Sgiaa -Method Get -Path "encontros?programacaoId=$($progLogica.id)"
if (($encontrosLogica | Measure-Object).Count -gt 0) {
    $primeiro = $encontrosLogica | Sort-Object data, horaInicio | Select-Object -First 1
    if ($primeiro.situacao -ne 2) {
        Invoke-Sgiaa -Method Post -Path "encontros/$($primeiro.id)/situacao" -Body @{ situacao = 2 } | Out-Null
        Write-Host "  Encontro $($primeiro.id) marcado como Realizada"
    }
}

# ---------------- Usuários, perfis e permissões ----------------
Write-Host "Usuários, perfis e permissões..." -ForegroundColor Cyan
$usuarios = Invoke-Sgiaa -Method Get -Path 'usuarios'
$coordenacao = Find-ByField -List $usuarios -Field 'email' -Value 'coordenacao.exemplo@sgiaa.local'
if ($null -eq $coordenacao) {
    $coordenacao = Invoke-Sgiaa -Method Post -Path 'usuarios' -Body @{ nome = 'Coordenação Exemplo'; email = 'coordenacao.exemplo@sgiaa.local'; senha = 'Ex@123' }
    Write-Host '  Criado usuário coordenacao.exemplo@sgiaa.local'
}
$consulta = Find-ByField -List $usuarios -Field 'email' -Value 'consulta.exemplo@sgiaa.local'
if ($null -eq $consulta) {
    $consulta = Invoke-Sgiaa -Method Post -Path 'usuarios' -Body @{ nome = 'Consulta Exemplo'; email = 'consulta.exemplo@sgiaa.local'; senha = 'Ex@123' }
    Write-Host '  Criado usuário consulta.exemplo@sgiaa.local'
}

$perfis = Invoke-Sgiaa -Method Get -Path 'perfis'
$perfilCoordenacao = Find-ByField -List $perfis -Field 'nome' -Value 'Coordenação'
$perfilConsulta = Find-ByField -List $perfis -Field 'nome' -Value 'Consulta'

$perfisCoord = Invoke-Sgiaa -Method Get -Path "usuarios/$($coordenacao.id)/perfis"
if ($perfilCoordenacao -and -not (Find-ByField -List $perfisCoord -Field 'id' -Value $perfilCoordenacao.id)) {
    Invoke-Sgiaa -Method Post -Path "usuarios/$($coordenacao.id)/perfis" -Body @{ perfilId = $perfilCoordenacao.id } | Out-Null
}
$perfisCons = Invoke-Sgiaa -Method Get -Path "usuarios/$($consulta.id)/perfis"
if ($perfilConsulta -and -not (Find-ByField -List $perfisCons -Field 'id' -Value $perfilConsulta.id)) {
    Invoke-Sgiaa -Method Post -Path "usuarios/$($consulta.id)/perfis" -Body @{ perfilId = $perfilConsulta.id } | Out-Null
}

$perfilAgenda = Find-ByField -List $perfis -Field 'nome' -Value 'Gestão de Agenda'
if ($null -eq $perfilAgenda) {
    $perfilAgenda = Invoke-Sgiaa -Method Post -Path 'perfis' -Body @{ nome = 'Gestão de Agenda'; descricao = 'Perfil de exemplo com permissão de reorganização.' }
    Write-Host '  Criado perfil Gestão de Agenda'
}
$permissoes = Invoke-Sgiaa -Method Get -Path 'permissoes'
$permReorganizar = Find-ByField -List $permissoes -Field 'nome' -Value 'CALENDARIO_REORGANIZAR_PERIODOS'
if ($permReorganizar) {
    $permPerfil = Invoke-Sgiaa -Method Get -Path "perfis/$($perfilAgenda.id)/permissoes"
    if (-not (Find-ByField -List $permPerfil -Field 'id' -Value $permReorganizar.id)) {
        Invoke-Sgiaa -Method Post -Path "perfis/$($perfilAgenda.id)/permissoes" -Body @{ permissaoId = $permReorganizar.id } | Out-Null
    }
}

# ---------------- E-mail (tentativa de exemplo) ----------------
Write-Host "Histórico de e-mail..." -ForegroundColor Cyan
$emails = Invoke-Sgiaa -Method Get -Path "emails?instrutorId=$($ana.id)&programacaoId=$($progLogica.id)"
if (($emails | Measure-Object).Count -eq 0) {
    $envio = Invoke-Sgiaa -Method Post -Path 'emails/enviar' -Body @{
        instrutorId     = $ana.id
        programacaoId   = $progLogica.id
        enderecoDestino = 'ana.souza@sgiaa.local'
        assunto         = 'Programação de aulas - Lógica de Programação'
        corpo           = 'Olá Ana, segue a programação de aulas de exemplo cadastrada no SGIAA.'
        observacoes     = 'Envio de exemplo gerado pelo seed de demonstração.'
    }
    Write-Host "  Tentativa de e-mail registrada (enviado=$($envio.enviado))"
}

Write-Host "Seed de demonstração concluído." -ForegroundColor Green
