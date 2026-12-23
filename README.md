# Fast Games Overlay v2.1

Overlay externo para Windows com HUD de FPS ao vivo, perfis de desempenho e otimizador de PC. Funciona com **Fortnite**, **Minecraft / TLauncher** e **qualquer jogo**, sem injetar código no processo do jogo.

A interface v2.1 traz um menu escuro com barra lateral, HUD em pílula translúcida e instalador no mesmo visual.

## Recursos

- **HUD de FPS ao vivo** em pílula no canto da tela, com posição, opacidade e modo compacto ou detalhado
- **Menu F8** com painel Início (FPS, RAM, TURBO BOOST), Fortnite, Minecraft / TLauncher, Qualquer Jogo, Otimizar PC e HUD
- **Perfis em 1920x1080** com meta acima de 60 FPS (Desempenho, Médio, Alto e Personalizado)
- **Fortnite**: resolução, modo de renderização (Desempenho / DX11 / DX12), resolução 3D, limite de FPS e qualidade gráfica, gravados em `GameUserSettings.ini`
- **Minecraft / TLauncher**: `options.txt`, OptiFine (`optionsof.txt`) e flags JVM G1GC do TLauncher
- **Qualquer jogo**: prioridade de CPU, plano de energia, GPU em alto desempenho e liberação de RAM
- **Otimizar PC**: plano de energia, Modo de Jogo, Game DVR, efeitos visuais, apps em segundo plano, limpeza de `%TEMP%` e trim de RAM
- **Game Booster automático**: ao detectar um jogo, aplica prioridade, GPU de alto desempenho e encerra apps dispensáveis da lista segura
- Ícone na bandeja do Windows, com as mesmas ações do menu

## Atalhos

| Tecla | Ação |
| --- | --- |
| **F8** | Abrir ou fechar o Menu |
| **F9** | Mostrar ou esconder o contador de FPS |

## Download (recomendado)

1. Abra a aba **[Releases](https://github.com/ninezinsxz/Fast-Games-Overlay-v2.0/releases)** deste repositório
2. Baixe **`FastGamesOverlay-Setup.exe`**
3. Execute o instalador (atalho na Área de Trabalho e início com o Windows são opcionais)
4. Use **F8** para o Menu e **F9** para o FPS

O arquivo **`FastGamesOverlay.exe`** também fica disponível na Release, caso prefira a versão portátil.

Cada push em `main` (ou tag `v*`) recompila os dois `.exe` no GitHub Actions e atualiza a Release automaticamente.

## Compilar localmente

Requisitos:

- Windows
- .NET Framework 4.x (o compilador `csc.exe` em `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\`)

No PowerShell, na pasta do repositório:

```powershell
.\build.ps1
```

O script gera:

- `dist\FastGamesOverlay.exe`
- `dist\FastGamesOverlay-Setup.exe`

O instalador embute `FastGamesOverlay.exe` como recurso gerenciado com o nome `FastGamesOverlay.exe`, o mesmo lido por `GetManifestResourceStream`.

## Estrutura

```
src/FastGamesOverlay.cs         Aplicativo overlay
src/FastGamesOverlaySetup.cs    Instalador WinForms
build.ps1                       Compilação local com csc.exe
.github/workflows/build-release.yml
```

## Observações

- O HUD mede FPS pela composição do Windows (DWM), limitado à taxa do monitor. No Minecraft, use **F3** para ver o FPS interno do jogo.
- As otimizações de PC alteram configurações do usuário atual (registro HKCU, plano de energia, arquivos de configuração dos jogos). A página **Otimizar PC** inclui **Restaurar padrão**.
- Feche o jogo depois de aplicar um perfil gráfico para que as novas opções entrem em vigor na próxima abertura.
