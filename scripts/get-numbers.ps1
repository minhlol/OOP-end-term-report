# In ra toàn bộ con số mà báo cáo dùng, từ chính máy đang chạy.
# Không sửa mã nguồn, không đọc từ tài liệu: mọi số đều sinh tại chỗ.
#
#   powershell -File scripts\get-numbers.ps1            # chỉ in ra
#   powershell -File scripts\get-numbers.ps1 -Save      # in ra và ghi docs/evidence/numbers.txt
#
# Dùng khi cần điền mục "Lần kiểm chứng độc lập" của báo cáo, hoặc kiểm lại
# xem con số trong báo cáo còn khớp máy hay không.

param([switch]$Save)

$ErrorActionPreference = 'Stop'

# Mọi tiến trình con (git, dotnet, python) đều in UTF-8. Nếu console đang ở bảng mã
# khác (máy đặt tiếng Anh dùng 437/850), chữ Việt trong đầu ra bị đọc thành ký tự rác
# rồi ghi lại vào numbers.txt — đúng lỗi một lần chạy trên máy khác đã gặp. Vì vậy ép
# bảng mã đầu ra về UTF-8 ngay từ đầu; console không cho đổi thì bỏ qua.
$utf8 = New-Object System.Text.UTF8Encoding($false)
try {
    [Console]::OutputEncoding = $utf8
} catch {
}
$OutputEncoding = $utf8
$env:PYTHONIOENCODING = 'utf-8'

$root = Split-Path -Parent $PSScriptRoot
Push-Location $root

try {
    $lines = New-Object System.Collections.Generic.List[string]

    function Add-Line([string]$text) {
        $script:lines.Add($text)
        Write-Host $text
    }

    function Add-Pair([string]$label, [string]$value) {
        Add-Line ("  {0,-26}{1}" -f $label, $value)
    }

    Add-Line "== Môi trường =="
    Add-Pair "SDK" ((& dotnet --version) | Select-Object -First 1)

    Add-Line ""
    Add-Line "== Git =="
    Add-Pair "tổng commit" (git rev-list --count HEAD).Trim()
    git --no-pager shortlog -sn --no-merges HEAD | ForEach-Object {
        if ($_ -match '^\s*(\d+)\s+(.+)$') {
            Add-Pair "commit của" ("{0} = {1}" -f $Matches[2].Trim(), $Matches[1])
        }
    }
    # Bỏ chính numbers.txt ra khỏi phép đếm: -Save ghi tệp này nên nó luôn "chưa commit"
    # ngay sau khi chạy, và con số 1 đó là của chính báo cáo chứ không phải của cây làm việc.
    $dirties = (git status --porcelain | Where-Object { $_ -notmatch 'docs/evidence/numbers\.txt$' } | Measure-Object -Line).Lines
    Add-Pair "tệp chưa commit" $dirties
    $branch = git ls-remote --heads origin 2>$null | Select-String -Pattern 'refs/heads/demo/grid-layout'
    Add-Pair "nhánh demo/grid-layout" $(if ($branch) { "có" } else { "chưa có" })

    Add-Line ""
    Add-Line "== Kiểm thử =="
    $testOut = & dotnet test tests\GraphLab.Tests --logger "trx;LogFileName=team69.trx" -v q --nologo 2>&1
    $summary = $testOut | Select-String -Pattern 'Passed!|Failed!' | Select-Object -Last 1
    if ($summary) { Add-Line ("  " + $summary.Line.Trim()) }

    Add-Line ""
    Add-Line "== Cổng kiểm minh chứng =="
    $gateOut = & python scripts\check_evidence.py 2>&1
    $gateOut | Select-String -Pattern '^\[(PASS|FAIL|SKIP)\]' | ForEach-Object {
        Add-Line ("  " + $_.Line.Trim())
    }
    $gateTotal = $gateOut | Select-String -Pattern '^Tổng:'
    if ($gateTotal) { Add-Line ("  " + $gateTotal.Line.Trim()) }

    Add-Line ""
    Add-Line "== Số liệu thuật toán (tools/ReportNumbers) =="
    & dotnet run --project tools\ReportNumbers -c Release 2>&1 | ForEach-Object {
        Add-Line ("  " + $_)
    }

    if ($Save) {
        $evidence = Join-Path $root 'docs\evidence'
        New-Item -ItemType Directory -Force -Path $evidence | Out-Null
        $path = Join-Path $evidence 'numbers.txt'
        [System.IO.File]::WriteAllLines($path, $lines, (New-Object System.Text.UTF8Encoding($false)))
        Write-Host ""
        Write-Host "Đã ghi $path"
    }
}
finally {
    Pop-Location
}
