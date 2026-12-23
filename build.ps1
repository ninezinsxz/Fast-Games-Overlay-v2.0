# Compila o Fast Games Overlay v2.1 e o instalador com o csc.exe do .NET Framework 4.x.
# Uso (Windows):  .\build.ps1
# Saída: dist\FastGamesOverlay.exe  e  dist\FastGamesOverlay-Setup.exe

$ErrorActionPreference = "Stop"

$Root = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $Root

$CscCandidates = @(
    "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe",
    "C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe"
)

$Csc = $CscCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $Csc) {
    throw "csc.exe do .NET Framework 4.x não encontrado. Instale o .NET Framework 4.x e tente novamente."
}

$SrcOverlay = Join-Path $Root "src\FastGamesOverlay.cs"
$SrcSetup   = Join-Path $Root "src\FastGamesOverlaySetup.cs"
$DistDir    = Join-Path $Root "dist"
$OutOverlay = Join-Path $DistDir "FastGamesOverlay.exe"
$OutSetup   = Join-Path $DistDir "FastGamesOverlay-Setup.exe"

if (-not (Test-Path $SrcOverlay)) { throw "Fonte ausente: $SrcOverlay" }
if (-not (Test-Path $SrcSetup))   { throw "Fonte ausente: $SrcSetup" }

New-Item -ItemType Directory -Force -Path $DistDir | Out-Null
if (Test-Path $OutOverlay) { Remove-Item $OutOverlay -Force }
if (Test-Path $OutSetup)   { Remove-Item $OutSetup -Force }

Write-Host "Compilador: $Csc"
Write-Host "Compilando FastGamesOverlay.exe..."

# /codepage:65001 preserva acentos UTF-8 (os fontes não têm BOM).
# System.Core é necessário para HashSet<T>.
# Argumentos vão em array com strings entre aspas para o PowerShell expandir
# caminhos e não tratar a vírgula de /resource: como operador de array.
$overlayArgs = @(
    "/nologo",
    "/optimize+",
    "/codepage:65001",
    "/utf8output",
    "/target:winexe",
    "/platform:anycpu",
    "/out:$OutOverlay",
    "/r:System.dll",
    "/r:System.Core.dll",
    "/r:System.Drawing.dll",
    "/r:System.Windows.Forms.dll",
    "$SrcOverlay"
)
& $Csc @overlayArgs

if ($LASTEXITCODE -ne 0) {
    throw "Falha ao compilar FastGamesOverlay.exe (csc exit $LASTEXITCODE)."
}

if (-not (Test-Path $OutOverlay) -or ((Get-Item $OutOverlay).Length -le 0)) {
    throw "dist\FastGamesOverlay.exe não foi gerado ou está vazio."
}

Write-Host "Compilando FastGamesOverlay-Setup.exe (recurso embutido: FastGamesOverlay.exe)..."

# O identificador após a vírgula precisa ser exatamente "FastGamesOverlay.exe",
# o mesmo nome lido por GetManifestResourceStream em FastGamesOverlaySetup.cs.
$setupArgs = @(
    "/nologo",
    "/optimize+",
    "/codepage:65001",
    "/utf8output",
    "/target:winexe",
    "/platform:anycpu",
    "/out:$OutSetup",
    "/r:System.dll",
    "/r:System.Drawing.dll",
    "/r:System.Windows.Forms.dll",
    "/resource:$OutOverlay,FastGamesOverlay.exe",
    "$SrcSetup"
)
& $Csc @setupArgs

if ($LASTEXITCODE -ne 0) {
    throw "Falha ao compilar FastGamesOverlay-Setup.exe (csc exit $LASTEXITCODE)."
}

$Required = @($OutOverlay, $OutSetup)
foreach ($File in $Required) {
    if (-not (Test-Path $File)) {
        throw "Arquivo não gerado: $File"
    }
    $Size = (Get-Item $File).Length
    if ($Size -le 0) {
        throw "Arquivo gerado está vazio: $File"
    }
    Write-Host ("OK  {0}  ({1} bytes)" -f $File, $Size)
}

Write-Host "Compilação concluída."
