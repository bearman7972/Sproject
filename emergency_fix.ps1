# 긴급 복구 스크립트
$rootPath = "C:\Users\gomgom\Desktop\project\Sproject\Assets\Scripts"

Write-Host "Fixing CardCombatUI.cs..." -ForegroundColor Yellow

# CardCombatUI.cs 긴급 수정
$file = "$rootPath\Combat\CardCombatUI.cs"
$content = Get-Content $file -Raw

# Line 572 수정: star.text = "??; -> star.text = "★";
$content = $content -replace 'star\.text = ".*?;', 'star.text = "★";'

# 깨진 한글 주석을 영문으로 치환
$content = $content -replace '\?�정', 'Fixed'
$content = $content -replace '\?�', '//'

# 기타 문자열 오류 수정
$content = $content -replace '"??"', '""'

Set-Content -Path $file -Value $content -NoNewline
Write-Host "CardCombatUI.cs fixed" -ForegroundColor Green

# 다른 파일들도 수정
$files = @(
    "$rootPath\Combat\CombatBugFixer.cs",
    "$rootPath\Combat\CombatStateController.cs", 
    "$rootPath\Combat\CombatUIForcer.cs",
    "$rootPath\Combat\FixedCombatLauncher.cs",
    "$rootPath\Core\StartupFix.cs",
    "$rootPath\UI\CombatSceneSetup.cs",
    "$rootPath\UI\CombatTestMode.cs",
    "$rootPath\UI\MainGameFixes.cs"
)

foreach ($f in $files) {
    if (Test-Path $f) {
        Write-Host "Fixing $(Split-Path $f -Leaf)..." -ForegroundColor Yellow
        $c = Get-Content $f -Raw
        
        # 깨진 문자 복구
        $c = $c -replace '\?�', '//'
        $c = $c -replace '"[^"]*\n[^"]*"', '""'  # 줄바꿈 있는 문자열 수정
        
        Set-Content -Path $f -Value $c -NoNewline
        Write-Host "$(Split-Path $f -Leaf) fixed" -ForegroundColor Green
    }
}

Write-Host "`nEmergency fix complete!" -ForegroundColor Cyan
