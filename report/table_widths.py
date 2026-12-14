"""Chia lại độ rộng cột cho bảng Markdown kiểu pipe.

Pandoc lấy độ rộng tương đối của cột từ số dấu `-` ở dòng phân cách, nhưng chỉ khi
bảng rộng hơn `--columns`. Bảng có `|---|---|---|---|` vì thế nhận bốn cột bằng nhau,
và cột toàn định danh dài bị bóp còn một từ mỗi dòng.

Hàm dưới đây tính trọng số theo độ dài nội dung từng cột rồi viết lại dòng phân cách.
Bảng hẹp hơn ngưỡng thì để nguyên, để Word/LaTeX tự căn theo nội dung.
"""

from __future__ import annotations

import math
import re

MIN_DASHES = 3
TOTAL_DASHES = 60
MAX_CELL = 60
WORD_FACTOR = 1.15
MAX_WORD_DASHES = 14


def _split_row(line: str) -> list[str]:
    inner = line.strip()
    if inner.startswith("|"):
        inner = inner[1:]
    if inner.endswith("|"):
        inner = inner[:-1]
    return [c.strip() for c in inner.split("|")]


def _content_len(cell: str) -> int:
    text = cell.replace("`", "").replace("**", "")
    return min(len(text), MAX_CELL)


def _delimiter_cell(dashes: int, old: str) -> str:
    left = old.startswith(":")
    right = old.endswith(":")
    return (":" if left else "") + "-" * dashes + (":" if right else "")


def balance_tables(body: str, columns: int = 72) -> str:
    lines = body.splitlines()
    out: list[str] = []
    i = 0

    while i < len(lines):
        line = lines[i]
        is_header = (
            line.lstrip().startswith("|")
            and i + 1 < len(lines)
            and re.fullmatch(r"\s*\|?[\s:|-]+\|?\s*", lines[i + 1]) is not None
            and "-" in lines[i + 1]
        )
        if not is_header:
            out.append(line)
            i += 1
            continue

        header = _split_row(line)
        delimiter = _split_row(lines[i + 1])
        j = i + 2
        rows: list[list[str]] = []
        while j < len(lines) and lines[j].lstrip().startswith("|"):
            rows.append(_split_row(lines[j]))
            j += 1

        ncols = len(header)
        markdown_width = max(len(x) for x in lines[i:j])
        if ncols < 2 or len(delimiter) != ncols or markdown_width <= columns:
            out.extend(lines[i:j])
            i = j
            continue

        widths = [0] * ncols
        for row in [header] + rows:
            for k, cell in enumerate(row[:ncols]):
                widths[k] = max(widths[k], _content_len(cell))
        # Cột phải đủ rộng cho cả tiêu đề cột, và không cột nào bị bóp dưới ~8%.
        widths = [max(w, len(header[k]), 10) for k, w in enumerate(widths)]

        total = sum(widths)
        dashes = [max(5, round(TOTAL_DASHES * w / total)) for w in widths]

        # Cho c?t h?p ?? ch? cho t? d?i nh?t trong c?t, ?? Word kh?ng b? gi?a
        # t? (v? d? "WeightedEdge" b? c?t th?nh "Weig|hted|Edge").
        words = [[] for _ in range(ncols)]
        for row in [header] + rows:
            for k, cell in enumerate(row[:ncols]):
                clean = cell.replace("`", "").replace("**", "")
                words[k].extend(re.split(r"[\s/,(){}]+", clean))
        for k in range(ncols):
            longest = max((len(w) for w in words[k] if w), default=0)
            need = min(MAX_WORD_DASHES, math.ceil(longest * WORD_FACTOR))
            dashes[k] = max(dashes[k], need, 5)

        new_delim = "|" + "|".join(
            _delimiter_cell(d, old) for d, old in zip(dashes, delimiter)
        ) + "|"

        out.append(line)
        out.append(new_delim)
        i += 2

    return "\n".join(out)
