# Unity 긴급 컴파일 에러 수정 스크립트
$rootPath = "C:\Users\gomgom\Desktop\project\Sproject\Assets\Scripts"

Write-Host "Fixing remaining compilation errors..." -ForegroundColor Yellow

# deprecated API 올바른 수정
$files = Get-ChildItem -Path $rootPath -Filter "*.cs" -Recurse

foreach ($file in $files) {
    $content = Get-Content $file.FullName -Raw
    $originalContent = $content
    
    # FindFirstObjectByType 수정
    if ($content -match 'FindFirstObjectByType<') {
        # 이미 수정된 것은 건드리지 않음
        continue
    }
    
    # FindObjectOfType -> FindFirstObjectByType (이미 수정됨)
    $content = $content -replace 'FindObjectOfType<(\w+)>\(\)', 'FindFirstObjectByType<$1>()'
    
    # FindObjectsOfType -> FindObjectsByType (이미 수정됨)
    if ($content -notmatch 'FindObjectsSortMode') {
        $content = $content -replace 'FindObjectsOfType<(\w+)>\(\)', 'FindObjectsByType<$1>(FindObjectsSortMode.None)'
        $content = $content -replace 'FindObjectsOfType<(\w+)>\(true\)', 'FindObjectsByType<$1>(FindObjectsInactive.Include, FindObjectsSortMode.None)'
        $content = $content -replace 'FindObjectsOfType<(\w+)>\(false\)', 'FindObjectsByType<$1>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)'
    }
    
    # 깨진 문자 제거 (안전하게)
    $content = $content -replace '\?+', ''
    
    if ($content -ne $originalContent) {
        Set-Content -Path $file.FullName -Value $content -NoNewline
        Write-Host "Fixed: $($file.Name)" -ForegroundColor Green
    }
}

Write-Host "`nDone! Please check Unity for remaining errors." -ForegroundColor Cyan
