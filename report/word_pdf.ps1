# Xuất PDF từ chính tệp .docx bằng Word: bảo đảm bản in và bản Word giống nhau
# (cùng ngắt trang, cùng bảng, cùng mục lục). Thêm số trang ở chân trang nếu chưa có.
param(
    [Parameter(Mandatory = $true)][string]$Docx,
    [Parameter(Mandatory = $true)][string]$Pdf
)

$ErrorActionPreference = 'Stop'
$word = New-Object -ComObject Word.Application
$word.Visible = $false
$word.DisplayAlerts = 0
try {
    $doc = $word.Documents.Open($Docx, [ref]$false, [ref]$false)

    foreach ($section in $doc.Sections) {
        $footer = $section.Footers.Item(1)
        if ($footer.Range.Fields.Count -eq 0) {
            $footer.Range.ParagraphFormat.Alignment = 1   # canh giữa
            $footer.Range.Text = ''
            $doc.Fields.Add($footer.Range, 33) | Out-Null  # wdFieldPage
        }
    }

    if ($doc.TablesOfContents.Count -gt 0) {
        $doc.TablesOfContents.Item(1).Update() | Out-Null
    }
    $doc.Fields.Update() | Out-Null
    $doc.Repaginate()
    $pages = $doc.ComputeStatistics(2)
    $doc.Save()

    # 17 = wdExportFormatPDF
    $doc.ExportAsFixedFormat($Pdf, 17, $false, 0, 0, 0, 0, 0, $true)
    "Word: {0} trang -> {1}" -f $pages, $Pdf
    $doc.Close(0)
}
finally {
    $word.Quit()
}
