# Git Helper for Sproject
$gitPath = "C:\Program Files\Git\bin\git.exe"
$projectRoot = "C:\Users\gomgom\Desktop\project\Sproject"

function Show-GitStatus {
    cd $projectRoot
    Write-Host "=== Git Status ===" -ForegroundColor Cyan
    & $gitPath status
}

function Show-GitLog {
    cd $projectRoot
    Write-Host "=== Recent Commits ===" -ForegroundColor Cyan
    & $gitPath log --oneline -10
}

function Git-Backup {
    param([string]$message)
    cd $projectRoot
    Write-Host "=== Creating Backup: $message ===" -ForegroundColor Yellow
    & $gitPath add .
    & $gitPath commit -m "backup: $message"
    Write-Host "[OK] Backup created!" -ForegroundColor Green
}

function Git-Commit {
    param([string]$message)
    cd $projectRoot
    Write-Host "=== Committing: $message ===" -ForegroundColor Yellow
    & $gitPath add .
    & $gitPath commit -m "$message"
    Write-Host "[OK] Committed!" -ForegroundColor Green
}

function Git-Rollback {
    cd $projectRoot
    Write-Host "=== Rolling back to previous commit ===" -ForegroundColor Red
    & $gitPath reset --hard HEAD
    Write-Host "[OK] Rolled back!" -ForegroundColor Green
}

Write-Host @"

[Git Helper Commands]
  Show-GitStatus     - Show current status
  Show-GitLog        - Show commit history
  Git-Backup "desc"  - Create backup commit
  Git-Commit "desc"  - Create normal commit
  Git-Rollback       - Rollback to previous commit

Examples:
  Git-Backup "before combat system update"
  Git-Commit "combat system v2 complete"
  Git-Rollback
"@ -ForegroundColor Cyan
