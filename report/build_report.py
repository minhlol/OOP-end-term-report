#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""build_report.py — ghép các phần Markdown thành một tài liệu, rồi xuất DOCX.

Luồng: report/BAO-CAO.md (có {{PARTn}}) + report/parts/part*.md
       → report/build/BAO-CAO-full.md → pandoc → .docx

Không chép tay nội dung: tệp BAO-CAO.md là nguồn duy nhất của khung.

Chạy:
    python report/build_report.py            # ghép + xuất docx
    python report/build_report.py --check    # chỉ kiểm, không ghi
"""

from __future__ import annotations

import argparse
import os
import re
import shutil
import subprocess
import sys
from pathlib import Path

from table_widths import balance_tables

ROOT = Path(__file__).resolve().parent.parent
REPORT = ROOT / "report"
PARTS = REPORT / "parts"
BUILD = REPORT / "build"

# Tên phần -> tệp, theo đúng thứ tự cần chèn.
PART_FILES = {
    "PART1": PARTS / "part1.md",
    "PART2": PARTS / "part2.md",
    "PART3": PARTS / "part3.md",
    "PART4": PARTS / "part4.md",
    "PART5": PARTS / "part5.md",
    "PART5AI": PARTS / "part5-ai.md",
    "APPENDIXC": PARTS / "appendix-c.md",
    "APPENDIXD": PARTS / "appendix-d.md",
    "APPENDIXE": PARTS / "appendix-e.md",
}


def strip_h1(text: str) -> str:
    """Bỏ dòng '# Phần ...' ở đầu tệp phần, vì khung đã có tiêu đề chương."""
    lines = text.splitlines()
    out = []
    removed = False
    for line in lines:
        if not removed and line.startswith("# "):
            removed = True
            continue
        if not removed and line.strip() == "":
            out.append(line)
            continue
        out.append(line)
    body = "\n".join(out)
    # Bỏ khối trích dẫn mô tả rubric ngay sau tiêu đề (đã có trong khung).
    body = re.sub(r"\A\s*(>\s.*\n)+\s*", "", body)
    return body.lstrip("\n")


def assemble() -> tuple[str, list[str]]:
    problems: list[str] = []
    master = (REPORT / "BAO-CAO.md").read_text(encoding="utf-8")

    def repl(match: re.Match[str]) -> str:
        key = match.group(1)
        if key == "PAGEBREAK":  # ngắt trang: đổi theo định dạng xuất (xem for_docx/build_pdf)
            return match.group(0)
        path = PART_FILES.get(key)
        if path is None:
            problems.append(f"khung tham chiếu phần lạ: {{{{{key}}}}}")
            return match.group(0)
        if not path.exists():
            problems.append(f"thiếu tệp phần: {path.relative_to(ROOT)}")
            return f"\n> **[THIẾU {key}]**\n"
        return strip_h1(path.read_text(encoding="utf-8"))

    body = re.sub(r"\{\{(\w+)\}\}", repl, master)

    # Kiểm nhanh: không còn placeholder lạ (PAGEBREAK là hợp lệ, đổi ở bước xuất)
    leftover = [m for m in re.findall(r"\{\{(\w+)\}\}", body) if m != "PAGEBREAK"]
    if leftover:
        problems.append("còn placeholder: " + ", ".join(sorted(set(leftover))))

    return body, problems


def check_figures(body: str) -> list[str]:
    """Mọi ảnh tham chiếu phải tồn tại — cùng luật với cổng 8.

    Đường dẫn trong part*.md viết tương đối theo vị trí tệp đã ghép (report/build/),
    nên thử lần lượt: build/, report/, rồi gốc repo.
    """
    problems = []
    for raw in re.findall(r"!\[[^\]]*\]\(([^)\s]+)", body):
        if raw.startswith(("http://", "https://")):
            continue
        candidates = [(base / raw).resolve() for base in (BUILD, REPORT, ROOT)]
        if not any(c.exists() for c in candidates):
            problems.append(f"thiếu ảnh: {raw}")
    return problems


DOCX_PAGEBREAK = "```{=openxml}\n<w:p><w:r><w:br w:type=\"page\"/></w:r></w:p>\n```"


def for_docx(body: str) -> str:
    """Bản dành cho DOCX: trang bìa + mục lục (field của Word) + thân, ngắt trang thật.

    Trang bìa viết ở `report/docx-cover.md` (không dùng tiêu đề cấp 1, để không lọt
    vào mục lục). Mục lục là field `TOC` — Word cập nhật khi mở hoặc khi bấm F9.
    """
    cover = REPORT / "docx-cover.md"
    head = cover.read_text(encoding="utf-8") if cover.exists() else ""
    return head + "\n" + balance_tables(body.replace("{{PAGEBREAK}}", DOCX_PAGEBREAK))


def find_pandoc() -> str | None:
    exe = shutil.which("pandoc")
    if exe:
        return exe
    fallback = Path.home() / "AppData" / "Local" / "Pandoc" / "pandoc.exe"
    return str(fallback) if fallback.exists() else None


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description="Ghép và xuất báo cáo GraphLab.")
    parser.add_argument("--check", action="store_true", help="chỉ kiểm, không ghi tệp")
    parser.add_argument("--pdf", action="store_true", help="xuất thêm PDF bằng xelatex")
    args = parser.parse_args(argv)

    body, problems = assemble()
    problems += check_figures(body)

    words = len(re.findall(r"\S+", body))
    print(f"Đã ghép {len(PART_FILES)} phần · {len(body):,} ký tự · ~{words:,} từ")
    print(f"Ước lượng số trang (A4, 11pt, 1.4 dòng): ~{max(1, words // 450)} trang")

    if problems:
        print("\nVẤN ĐỀ:")
        for p in problems:
            print(f"  - {p}")
        return 1

    if args.check:
        print("\nKiểm xong: không có vấn đề.")
        return 0

    BUILD.mkdir(parents=True, exist_ok=True)
    full = BUILD / "BAO-CAO-full.md"
    full.write_text(body, encoding="utf-8", newline="\n")
    print(f"\nĐã ghi {full.relative_to(ROOT)}")

    pandoc = find_pandoc()
    if not pandoc:
        print("Không tìm thấy pandoc — bỏ qua bước DOCX.")
        return 0

    docx_src = BUILD / "BAO-CAO-docx.md"
    docx_src.write_text(for_docx(body), encoding="utf-8", newline="\n")

    pdf_src = BUILD / "BAO-CAO-pdf.md"
    pdf_src.write_text(body.replace("{{PAGEBREAK}}", "\\newpage"), encoding="utf-8", newline="\n")

    reference = REPORT / "reference.docx"
    docx = REPORT / "BAO-CAO-GraphLab.docx"
    cmd = [pandoc, str(docx_src), "-o", str(docx),
           "--from=markdown+pipe_tables-implicit_figures",
           "--resource-path", os.pathsep.join((str(BUILD), str(REPORT)))]
    if reference.exists():
        cmd += ["--reference-doc", str(reference)]
        print(f"Dùng template: {reference.relative_to(ROOT)}")
    else:
        print("Chưa có reference.docx — dùng style mặc định của pandoc.")

    result = subprocess.run(cmd, capture_output=True, text=True, encoding="utf-8", errors="replace")
    if result.returncode != 0:
        print("pandoc lỗi:", result.stderr.strip()[:600])
        return 1

    print(f"Đã ghi {docx.relative_to(ROOT)} ({docx.stat().st_size:,} bytes)")

    if args.pdf:
        return build_pdf(docx)

    return 0


def build_pdf(docx: Path) -> int:
    """Xuất PDF từ chính tệp .docx bằng Word — bản in và bản Word trùng nhau.

    Word xuống dòng được trong ô bảng (định danh dài như `GraphLab.Core/Persistence`),
    còn xelatex thì tràn cột. Không có Word (máy khác) thì quay lại xelatex.
    """
    pdf = REPORT / "BAO-CAO-GraphLab.pdf"
    script = REPORT / "word_pdf.ps1"
    if script.exists() and shutil.which("powershell"):
        result = subprocess.run(
            ["powershell", "-NoProfile", "-ExecutionPolicy", "Bypass", "-File", str(script),
             "-Docx", str(docx), "-Pdf", str(pdf)],
            capture_output=True, text=True, encoding="utf-8", errors="replace")
        if result.returncode == 0 and pdf.exists():
            print((result.stdout or "").strip() or f"Đã ghi {pdf.relative_to(ROOT)}")
            return 0
        print("Word không xuất được PDF — thử lại bằng xelatex.")
        print((result.stderr or "").strip()[:400])
    return build_pdf_latex(pdf_src)


def build_pdf_latex(full: Path) -> int:
    """Dự phòng khi máy không có Word: xuất PDF bằng xelatex từ cùng nguồn Markdown.

    Trang bìa và mục lục nằm ở `report/pdf-cover.tex` (chèn bằng --include-before-body)
    để mục lục đứng SAU trang bìa; không dùng --toc của pandoc vì nó đặt mục lục lên đầu.
    Nhược điểm đã biết: LaTeX không xuống dòng được định danh dài trong ô bảng.
    """
    pandoc = find_pandoc()
    if not pandoc:
        print("Không có Word và không có pandoc — bỏ qua PDF.")
        return 0
    pdf = REPORT / "BAO-CAO-GraphLab.pdf"
    header = REPORT / "pdf-header.tex"
    cover = REPORT / "pdf-cover.tex"
    cmd = [pandoc, str(full), "-o", str(pdf),
           "--from=markdown+pipe_tables-implicit_figures",
           "--pdf-engine=xelatex",
           "--resource-path", os.pathsep.join((str(BUILD), str(REPORT))),
           "-V", "mainfont=Times New Roman",
           "-V", "monofont=Consolas",
           "-V", "lang=vi",
           "-V", "geometry:margin=2.5cm",
           "-V", "fontsize=11pt",
           "-M", "pdftitle=GraphLab — trực quan hoá thuật toán đồ thị",
           "-M", "pdfauthor=Nhóm 69 — Đinh Thế Minh, Đoàn Việt Hùng"]
    if header.exists():
        cmd += ["--include-in-header", str(header)]
    if cover.exists():
        cmd += ["--include-before-body", str(cover)]
    result = subprocess.run(cmd, capture_output=True, text=True, encoding="utf-8", errors="replace")
    if result.returncode != 0:
        print("xelatex lỗi:", (result.stderr or "").strip()[:800])
        return 1
    if result.stderr.strip():
        warn = [ln for ln in result.stderr.splitlines() if "Missing character" in ln]
        if warn:
            print(f"cảnh báo: {len(warn)} ký tự thiếu glyph — bổ sung vào report/pdf-header.tex")
    print(f"Đã ghi {pdf.relative_to(ROOT)} ({pdf.stat().st_size:,} bytes)")
    return 0


if __name__ == "__main__":
    try:
        sys.stdout.reconfigure(encoding="utf-8")  # type: ignore[attr-defined]
    except (AttributeError, OSError):
        pass
    sys.exit(main())
