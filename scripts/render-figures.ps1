param(
    [string]$PlantUmlJar = "",
    [double]$Scale = 2,
    [int]$DiagramDpi = 200
)

# Sinh lại toàn bộ hình trong report/figures từ nguồn của chúng:
#   - sơ đồ PlantUML: diagrams\**\*.puml  ->  report\figures\*.png
#   - sơ đồ lớp: tách từ diagrams\class-diagram.puml thành từng phần (scripts\split-class-diagram.py)
#     vì sơ đồ gộp rộng 214 cm, in ra khổ A4 thì chữ còn ~1 pt
#   - ảnh giao diện: chính chương trình render bằng --render (không chụp màn hình tay)
# Chạy từ gốc repo:  powershell -ExecutionPolicy Bypass -File scripts\render-figures.ps1
#
# PlantUML cần Java và tệp plantuml.jar; truyền đường dẫn bằng -PlantUmlJar hoặc đặt biến
# môi trường PLANTUML_JAR. Không hard-code đường dẫn máy nào trong tệp này.

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$figures = Join-Path $root "report\figures"
$diagrams = Join-Path $root "diagrams"

if (-not $PlantUmlJar) { $PlantUmlJar = $env:PLANTUML_JAR }
if (-not $PlantUmlJar -or -not (Test-Path $PlantUmlJar)) {
    throw "Thiếu plantuml.jar. Truyền -PlantUmlJar <đường-dẫn>\plantuml.jar hoặc đặt `$env:PLANTUML_JAR."
}

# 1. Sơ đồ PlantUML lẻ (dpi 200) + các phần của sơ đồ lớp.
$map = @(
    @{ Puml = "usecase.puml";              Dpi = $DiagramDpi },
    @{ Puml = "layers.puml";               Dpi = $DiagramDpi },
    @{ Puml = "sequence\run-dijkstra.puml"; Dpi = $DiagramDpi },
    @{ Puml = "sequence\undo-seek.puml";    Dpi = $DiagramDpi },
    @{ Puml = "sequence\ford-fulkerson.puml"; Dpi = $DiagramDpi },
    @{ Puml = "activity\load-graph.puml";   Dpi = $DiagramDpi }
)

foreach ($item in $map) {
    $puml = Join-Path $diagrams $item.Puml
    # -o phải là đường dẫn tuyệt đối dùng dấu "/", nếu không PlantUML ghi ảnh cạnh tệp .puml.
    $out = $figures.Replace("\", "/")
    & java -DPLANTUML_LIMIT_SIZE=32768 -jar $PlantUmlJar -charset UTF-8 -tpng `
        "-Sdpi=$($item.Dpi)" -o $out $puml
    if ($LASTEXITCODE -ne 0) { throw "PlantUML lỗi ở $($item.Puml)" }
    Write-Host "vẽ $($item.Puml)"
}

# Các phần của sơ đồ lớp: sinh lại .puml từ diagrams\class-diagram.puml rồi vẽ từng phần.
$splitDir = Join-Path $root "report\build\class"
& python (Join-Path $root "scripts\split-class-diagram.py") --out $splitDir
if ($LASTEXITCODE -ne 0) { throw "split-class-diagram.py lỗi" }

foreach ($puml in Get-ChildItem (Join-Path $splitDir "*.puml")) {
    $out = $figures.Replace("\", "/")
    & java -DPLANTUML_LIMIT_SIZE=32768 -jar $PlantUmlJar -charset UTF-8 -tpng `
        "-Sdpi=$DiagramDpi" -o $out $puml.FullName
    if ($LASTEXITCODE -ne 0) { throw "PlantUML lỗi ở $($puml.Name)" }
    Write-Host "vẽ $($puml.Name)"
}

# 2. Ảnh giao diện. Build Release (cùng mã sẽ nộp) rồi gọi nhánh --render.
& dotnet build (Join-Path $root "src\GraphLab.App\GraphLab.App.csproj") -c Release --nologo -v q
if ($LASTEXITCODE -ne 0) { throw "dotnet build lỗi" }

$exe = Join-Path $root "src\GraphLab.App\bin\Release\net10.0\GraphLab.App.exe"
$shots = @(
    @{ Out = "ui-dijkstra-start.png"; Args = "small-weighted.csv dijkstra 0 A E" },
    @{ Out = "ui-dijkstra-mid.png";   Args = "small-weighted.csv dijkstra 0.5 A E" },
    @{ Out = "ui-dijkstra.png";       Args = "small-weighted.csv dijkstra 1 A E" },
    @{ Out = "ui-ford-fulkerson.png"; Args = "flow-directed.csv ford-fulkerson 1 s t" },
    @{ Out = "ui-astar.png";          Args = "grid-consistent.csv astar 1 00 04" },
    @{ Out = "ui-dijkstra-grid.png";  Args = "grid-consistent.csv dijkstra 1 00 04" },
    @{ Out = "ui-force-grid.png";     Args = "grid-consistent.csv dijkstra 1 00 04 1 force" }
)

foreach ($shot in $shots) {
    $out = Join-Path $figures $shot.Out
    & $exe --render $out @($shot.Args.Split(" ")) --scale $Scale
    if ($LASTEXITCODE -ne 0) { throw "--render lỗi ở $($shot.Out)" }
    Write-Host "vẽ $($shot.Out)"
}

Write-Host "Xong: 6 sơ đồ + 11 sơ đồ lớp (tách từ class-diagram.puml) + 7 ảnh giao diện trong report\figures."
