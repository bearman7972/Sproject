# Deprecated API 일괄 수정 스크립트
$rootPath = "C:\Users\gomgom\Desktop\project\Sproject\Assets\Scripts"

# 파일별로 수정
$replacements = @{
    # FindObjectOfType -> FindFirstObjectByType
    'FindObjectOfType<(\w+)>\(\)' = 'FindFirstObjectByType<$1>()'
    # FindObjectsOfType -> FindObjectsByType
    'FindObjectsOfType<(\w+)>\(\)' = 'FindObjectsByType<$1>(FindObjectsSortMode.None)'
    'FindObjectsOfType<(\w+)>\(true\)' = 'FindObjectsByType<$1>(FindObjectsInactive.Include, FindObjectsSortMode.None)'
    'FindObjectsOfType<(\w+)>\(false\)' = 'FindObjectsByType<$1>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)'
}

# 모든 .cs 파일 찾기
$csFiles = Get-ChildItem -Path $rootPath -Filter "*.cs" -Recurse

foreach ($file in $csFiles) {
    $content = Get-Content $file.FullName -Raw
    $changed = $false
    
    foreach ($pattern in $replacements.Keys) {
        if ($content -match $pattern) {
            $content = $content -replace $pattern, $replacements[$pattern]
            $changed = $true
        }
    }
    
    if ($changed) {
        Set-Content -Path $file.FullName -Value $content -NoNewline
        Write-Host "Updated: $($file.Name)"
    }
}

Write-Host "`nCompleted! Please recompile in Unity."
