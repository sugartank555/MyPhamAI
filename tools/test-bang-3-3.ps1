param([switch]$ChiTiet)
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
$project = Join-Path $repo 'MyPhamAI.Tests/MyPhamAI.Tests.csproj'
$results = Join-Path $repo 'artifacts/bang-3-3'
$oldAppData = $env:APPDATA
try {
    # Keep NuGet's process-local settings in the workspace for restricted environments.
    $env:APPDATA = Join-Path $repo 'tmp/test-appdata'
    New-Item -ItemType Directory -Force $results, $env:APPDATA | Out-Null
    $cache = Join-Path $env:USERPROFILE '.nuget/packages'
    $restoreLog = Join-Path $results 'restore.log'
    Write-Host 'Dang chuan bi va chay 16 test, vui long cho...'
    & dotnet restore $project --configfile (Join-Path $repo 'MyPhamAI.Tests/NuGet.Config') --source $cache --packages $cache -p:NuGetAudit=false --verbosity quiet *> $restoreLog
    if ($LASTEXITCODE -ne 0) {
        & dotnet restore $project --configfile (Join-Path $repo 'MyPhamAI.Tests/NuGet.Config') --packages $cache --verbosity quiet *> $restoreLog
        if ($LASTEXITCODE -ne 0) { Get-Content $restoreLog; exit 1 }
    }
    $trx = Join-Path $results 'bang-3-3.trx'
    # Remove only the previous report so a failed build cannot display stale test results.
    if (Test-Path -LiteralPath $trx) { Remove-Item -LiteralPath $trx }
    $runLog = Join-Path $results 'test-run.log'
    & dotnet test $project --no-restore --logger 'console;verbosity=detailed' --logger 'trx;LogFileName=bang-3-3.trx' --results-directory $results --verbosity quiet *> $runLog
    $testExit = $LASTEXITCODE
    if (-not (Test-Path -LiteralPath $trx)) { Get-Content $runLog; exit 1 }
    [xml]$report = Get-Content -LiteralPath $trx -Raw
    $rows = @($report.SelectNodes('//*[local-name()="UnitTestResult"]') | Sort-Object testName)
    $lines = [System.Collections.Generic.List[string]]::new()
    $lines.Add('MY PHAM AI - KIEM THU BANG 3.3')
    $lines.Add(('Thoi diem (UTC): ' + [DateTimeOffset]::UtcNow.ToString('yyyy-MM-dd HH:mm:ss')))
    $lines.Add('DB: SQLite tam | PayOS / DeepSeek: mo phong | IoT: phia server')
    $lines.Add('KT01-02: controller/cookie; KT03: middleware voi danh tinh gia lap')
    $lines.Add('KT10: xuat theo don, gui lap tuan tu | Chua test camera / LED vat ly')
    $lines.Add(('=' * 100))
    foreach ($row in $rows) {
        $lines.Add(('[{0,-6}] {1}' -f $row.outcome.ToUpperInvariant(), $row.testName))
        if ($ChiTiet -or $row.outcome -ne 'Passed') {
            foreach ($node in $row.SelectNodes('.//*[local-name()="StdOut" or local-name()="Message"]')) {
                $lines.Add($node.InnerText.Trim())
            }
        }
    }
    $lines.Add(('=' * 100))
    $passed = @($rows | Where-Object outcome -eq 'Passed').Count
    $failed = @($rows | Where-Object outcome -eq 'Failed').Count
    $skipped = @($rows | Where-Object outcome -eq 'NotExecuted').Count
    $lines.Add("Tong: $($rows.Count) | Passed: $passed | Failed: $failed | Skipped: $skipped")
    $lines.Add('Ket qua chi dai dien pham vi tu dong neu tren, khong thay the thu nghiem dich vu/thiet bi that.')
    $lines | Set-Content -LiteralPath (Join-Path $results 'ket-qua.txt') -Encoding UTF8
    $lines | ForEach-Object { Write-Host $_ }
    if ($rows.Count -ne 16) { Write-Error 'Khong du 16 test. Hay kiem tra test-run.log.' }
    exit $testExit
} finally {
    $env:APPDATA = $oldAppData
}
