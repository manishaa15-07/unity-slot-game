# Installs what the project needs, then opens it. Safe to run again.
$ErrorActionPreference = 'Stop'
$editors = "$env:ProgramFiles\Unity\Hub\Editor"

function Find-Editor {
    Get-ChildItem $editors -Directory -Filter '6000.*' -ErrorAction SilentlyContinue |
        Where-Object { Test-Path "$($_.FullName)\Editor\Unity.exe" } |
        Sort-Object { [version]($_.Name -replace '[a-z].*$') } | Select-Object -Last 1
}

if (-not (Get-Command winget -ErrorAction SilentlyContinue)) {
    throw "winget is missing. Install 'App Installer' from the Microsoft Store, then run this again."
}

Write-Host "1/4 Unity Hub"
if (-not (Test-Path "$env:ProgramFiles\Unity Hub\Unity Hub.exe")) { winget install -e --id Unity.UnityHub }

Write-Host "2/4 Unity CLI"
$unity = "$env:LOCALAPPDATA\Unity\bin\unity.exe"
if (-not (Test-Path $unity)) { Invoke-RestMethod https://unity.com/install.ps1 | Invoke-Expression }
if (-not (Test-Path $unity)) { $unity = (Get-Command unity).Source }

Write-Host "3/4 Unity 6 LTS with Web build support (large download)"
$editor = Find-Editor
if (-not $editor) { & $unity install lts -m webgl }
elseif (-not (Test-Path "$($editor.FullName)\Editor\Data\PlaybackEngines\WebGLSupport")) {
    & $unity install-modules -e $editor.Name -m webgl
}
$editor = Find-Editor
if (-not $editor) { throw "Unity 6 not found in $editors. Install it from Unity Hub, then run this again." }

Write-Host "4/4 Python (to serve the WebGL build)"
if (-not (Get-Command py -ErrorAction SilentlyContinue)) { winget install -e --id Python.Python.3.12 }

Start-Process "$env:ProgramFiles\Unity Hub\Unity Hub.exe"
Read-Host "Sign in to Unity Hub and activate a free Personal licence, then press Enter"
Start-Process "$($editor.FullName)\Editor\Unity.exe" -ArgumentList "-projectPath `"$PSScriptRoot`""
