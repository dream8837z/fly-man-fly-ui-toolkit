<#
  UI 툴킷을 게임 프로젝트에 붙인다.
  - game-overlay\Assets 의 파일을 게임 Assets 로 복사한다. 이미 있는 파일은 덮어쓰지 않고 건너뛴다.
  - -WithPrimeTween 을 주면 Packages\manifest.json 에 PrimeTween(무료, npm 레지스트리)을 추가한다. 바꾸기 전에 manifest.json.bak 을 만든다.
  - -Update 를 주면 툴킷 파일 중 내용이 바뀐 것만 새것으로 바꾼다(예전 버전을 이미 붙인 경우).
    바꾸기 전 파일은 게임 폴더의 .uikit-backup\<시각>\ 에 그대로 보관한다. 툴킷에 없는 파일은 건드리지 않는다.
  - -WhatIf 를 주면 무엇을 할지 보여 주기만 한다.

  예)
    powershell -ExecutionPolicy Bypass -File .\ui-toolkit\apply.ps1 -WhatIf
    powershell -ExecutionPolicy Bypass -File .\ui-toolkit\apply.ps1
    powershell -ExecutionPolicy Bypass -File .\ui-toolkit\apply.ps1 -Update -WhatIf
    powershell -ExecutionPolicy Bypass -File .\ui-toolkit\apply.ps1 -Game "D:\다른경로\game" -WithPrimeTween
#>
param(
    [string]$Game = "$env:USERPROFILE\Extra-Booster\.claude\worktrees\game-ui-physics-improvements-f91bdf\game",
    [switch]$WithPrimeTween,
    [string]$PrimeTweenVersion = "1.5.3",
    [switch]$Update,
    [switch]$WhatIf
)
$ErrorActionPreference = "Stop"
$src = Join-Path $PSScriptRoot "game-overlay\Assets"

if (-not (Test-Path (Join-Path $Game "Assets"))) {
    Write-Host "게임 폴더를 찾지 못했습니다: $Game" -ForegroundColor Red
    Write-Host "-Game 으로 Assets 폴더가 들어 있는 경로를 지정하세요."
    exit 1
}
$dstAssets = Join-Path $Game "Assets"

$copied = 0; $updated = 0; $skipped = @()
$backup = Join-Path $Game (".uikit-backup\" + (Get-Date -Format "yyyyMMdd-HHmmss"))
Get-ChildItem -Path $src -Recurse -File | ForEach-Object {
    $rel = $_.FullName.Substring($src.Length).TrimStart('\', '/')
    $dst = Join-Path $dstAssets $rel
    if (Test-Path $dst) {
        $same = (Get-FileHash $dst -Algorithm SHA256).Hash -eq (Get-FileHash $_.FullName -Algorithm SHA256).Hash
        if ($same -or -not $Update) { if (-not $same) { $skipped += $rel }; return }
        if ($WhatIf) { Write-Host "[새것으로 바꿀 예정] $rel"; $updated++; return }
        $bk = Join-Path $backup $rel
        New-Item -ItemType Directory -Path (Split-Path $bk -Parent) -Force | Out-Null
        Copy-Item $dst $bk
        Copy-Item $_.FullName $dst -Force
        $updated++
        return
    }
    if ($WhatIf) { Write-Host "[복사 예정] $rel"; $copied++; return }
    $dir = Split-Path $dst -Parent
    if (-not (Test-Path $dir)) { New-Item -ItemType Directory -Path $dir -Force | Out-Null }
    Copy-Item $_.FullName $dst
    $copied++
}
$verb = if ($WhatIf) { "복사 예정" } else { "복사함" }
Write-Host "$verb : $copied 개, 새것으로 바꿈: $updated 개, 내용이 달라 건너뜀: $($skipped.Count) 개"
$skipped | Select-Object -First 20 | ForEach-Object { Write-Host "  건너뜀: $_" -ForegroundColor DarkYellow }
if ($skipped.Count -gt 0) { Write-Host "  → 예전 툴킷을 붙였던 거라면 -Update 로 새것으로 바꿀 수 있습니다(바꾸기 전 파일은 백업)." }
if ($updated -gt 0 -and -not $WhatIf) { Write-Host "  바꾸기 전 파일 백업: $backup" }

if ($WithPrimeTween) {
    $manifest = Join-Path $Game "Packages\manifest.json"
    if (-not (Test-Path $manifest)) { Write-Host "manifest.json 이 없습니다: $manifest" -ForegroundColor Red; exit 1 }
    $json = Get-Content $manifest -Raw -Encoding UTF8 | ConvertFrom-Json
    $changed = $false
    if (-not $json.dependencies.PSObject.Properties["com.kyrylokuzyk.primetween"]) {
        $json.dependencies | Add-Member -NotePropertyName "com.kyrylokuzyk.primetween" -NotePropertyValue $PrimeTweenVersion
        $changed = $true
    }
    if (-not $json.PSObject.Properties["scopedRegistries"]) {
        $json | Add-Member -NotePropertyName "scopedRegistries" -NotePropertyValue @()
    }
    $hasNpm = @($json.scopedRegistries | Where-Object { $_.scopes -contains "com.kyrylokuzyk" }).Count -gt 0
    if (-not $hasNpm) {
        $json.scopedRegistries = @($json.scopedRegistries) + [pscustomobject]@{
            name = "npm"; url = "https://registry.npmjs.org/"; scopes = @("com.kyrylokuzyk")
        }
        $changed = $true
    }
    if (-not $changed) { Write-Host "PrimeTween 은 이미 설정돼 있습니다." }
    elseif ($WhatIf) { Write-Host "[변경 예정] manifest.json 에 PrimeTween $PrimeTweenVersion 추가" }
    else {
        Copy-Item $manifest "$manifest.bak" -Force
        $text = $json | ConvertTo-Json -Depth 20
        [System.IO.File]::WriteAllText($manifest, $text, (New-Object System.Text.UTF8Encoding $false))
        Write-Host "manifest.json 에 PrimeTween $PrimeTweenVersion 추가 (백업: manifest.json.bak)"
    }
}
Write-Host "끝. Unity 를 열면 새 파일을 가져옵니다(Import)."
