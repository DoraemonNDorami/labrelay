$ErrorActionPreference = 'Stop'
$root = 'C:\GitHub\FruitStore67810288'
Set-Location $root
$sb = New-Object System.Text.StringBuilder
$n = 0
foreach ($rel in (git ls-files)) {
    if ($rel -like 'wwwroot/bootstrap/*') { continue }
    if ($rel -like '*.png' -or $rel -like '*.ico' -or $rel -like '*.map') { continue }
    $full = Join-Path $root ($rel -replace '/', '\')
    if (-not (Test-Path $full)) { continue }
    [void]$sb.AppendLine("===== FILE: $rel =====")
    [void]$sb.AppendLine((Get-Content $full -Raw))
    [void]$sb.AppendLine('===== END =====')
    $n++
}
$sb.ToString() | Set-Content -Path 'C:\Github\dump.txt' -Encoding utf8
Write-Output ("FILES=" + $n)
Write-Output ("LINES=" + (Get-Content 'C:\Github\dump.txt').Count)
Write-Output 'DUMP_OK'
