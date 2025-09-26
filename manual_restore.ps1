# 손상된 파일 수동 복구
$scriptPath = "C:\Users\gomgom\Desktop\project\Sproject\Assets\Scripts"

# 1. 손상된 파일들 백업
$damagedFiles = @(
    "Combat\CombatBugFixer.cs",
    "Combat\CombatStateController.cs",
    "Combat\CombatUIForcer.cs",
    "Combat\FixedCombatLauncher.cs",
    "Core\StartupFix.cs",
    "UI\CombatSceneSetup.cs",
    "UI\CombatTestMode.cs",
    "UI\MainGameFixes.cs"
)

foreach ($file in $damagedFiles) {
    $fullPath = "$scriptPath\$file"
    if (Test-Path $fullPath) {
        $backupPath = $fullPath -replace "\.cs$", "_DAMAGED.cs"
        if (-not (Test-Path $backupPath)) {
            Copy-Item $fullPath $backupPath
            Write-Host "Backed up: $file" -ForegroundColor Yellow
        }
    }
}

Write-Host "`nDamaged files backed up. Manual restoration needed." -ForegroundColor Red
Write-Host "Please check _DAMAGED.cs files and restore from memory or documentation." -ForegroundColor Cyan
