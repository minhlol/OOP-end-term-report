#!/usr/bin/env python3
"""split-class-diagram.py — tách sơ đồ lớp tổng thể thành các sơ đồ theo gói.

Nguồn duy nhất vẫn là `diagrams/class-diagram.puml` (cổng 4 của
`scripts/check_evidence.py` kiểm đúng tệp này). Sơ đồ đó rộng 214 cm ở cỡ chữ 13 pt nên
in ra khổ A4 thì chữ chỉ còn ~1 pt. Script sinh ra `report/build/class/*.puml`: mỗi tệp
là một phần của sơ đồ gốc (một gói, hoặc một nửa gói) vẽ riêng để chữ đủ lớn khi in, và
một sơ đồ gói tóm tắt các quan hệ giữa các gói. `scripts/render-figures.ps1` vẽ chúng
thành `report/figures/class-*.png`.

    python scripts/split-class-diagram.py            # ghi report/build/class/*.puml
    python scripts/split-class-diagram.py --list     # chỉ in các nhóm và số kiểu
"""
from __future__ import annotations

import argparse
import os
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
SOURCE = ROOT / "diagrams" / "class-diagram.puml"
OUT_DIR = ROOT / "report" / "build" / "class"

PKG_RE = re.compile(r'^package\s+"([^"]+)"\s+as\s+(\w+)')
DECL_RE = re.compile(r'^(?:abstract\s+)?(?:class|interface|enum|record|struct)\s+(\w+)')
REL_RE = re.compile(r'(<\|--|<\|\.\.|\*--|o--|-->|<--|\.\.>|<\.\.|--|\.\.)')
ALIAS_RE = re.compile(r'\bas\s+(\w+)')

DOMAIN = "Domain — thực thể (15)"
SUPPORT = "Support — kiểu hỗ trợ (5)"
LAYOUT = "Layout"
IO = "Persistence & Service"
PRESENTATION = "Presentation"

# (tệp, tiêu đề, [(gói, [kiểu giữ lại] | None)]) — None là lấy cả gói.
GROUPS = [
    ("class-domain-graph", "Miền — đồ thị, cạnh, đường đi", [
        (DOMAIN, ["Graph", "Vertex", "GraphEdge", "WeightedEdge", "FlowEdge", "GraphPath",
                  "DistanceLabel"]),
    ]),
    ("class-domain-run", "Miền — tham số, kết quả, mạng thặng dư", [
        (DOMAIN, ["AlgorithmParameters", "AlgorithmRun", "ShortestPathRun", "MaxFlowRun",
                  "Augmentation", "MinimumCut", "ResidualNetwork", "ResidualArc"]),
    ]),
    ("class-support", "Kiểu hỗ trợ", [(SUPPORT, None)]),
    ("class-algorithms", "Thuật toán", [("Algorithms", None)]),
    ("class-steps", "Bước hoàn tác (Command + Observer)", [("Steps", None)]),
    ("class-layout-strategies", "Bố trí — chiến lược", [
        (LAYOUT, ["ILayoutStrategy", "RadialLayout", "LayeredLayout", "ForceDirectedLayout",
                  "AutoLayout", "GivenCoordinatesLayout", "LayoutFactory"]),
    ]),
    ("class-layout-support", "Bố trí — kết quả, tinh chỉnh, đo lường", [
        (LAYOUT, ["LayoutResult", "LayoutRefinement", "LayoutMetrics"]),
    ]),
    ("class-rendering", "Hình học vẽ", [("Rendering", None)]),
    ("class-persistence", "Lưu trữ và ngoại lệ", [(IO, None), ("Error", None)]),
    ("class-presentation", "Trình bày", [(PRESENTATION, None)]),
]

PACKAGE_LABELS = {
    DOMAIN: "Domain",
    SUPPORT: "Support",
    "Algorithms": "Algorithms",
    "Steps": "Steps",
    IO: "Persistence & Service",
    LAYOUT: "Layout",
    "Error": "Error",
    "Rendering": "Rendering",
    PRESENTATION: "Presentation",
}

# Thứ tự dùng cho sơ đồ gói: đi từ tầng trong ra tầng ngoài.
OVERVIEW_ORDER = [DOMAIN, SUPPORT, "Algorithms", "Steps", LAYOUT, "Persistence & Service",
                  "Error", "Rendering", PRESENTATION]


class Source:
    """Các khối của diagrams/class-diagram.puml: gói (kể cả gói lồng), lớp, quan hệ."""

    def __init__(self, text: str):
        self.lines = text.splitlines()
        self.header: list[str] = []
        self.relations: list[str] = []
        self.packages: dict[str, tuple[int, int]] = {}
        self.classes: dict[str, tuple[int, int]] = {}
        self._scan()

    def _block_end(self, start: int) -> int:
        depth = 0
        i = start
        while i < len(self.lines):
            depth += self.lines[i].count("{") - self.lines[i].count("}")
            if depth == 0 and i > start:
                return i
            i += 1
        raise ValueError(f"khối mở ở dòng {start + 1} không đóng")

    def _scan(self) -> None:
        for i, line in enumerate(self.lines):
            stripped = line.strip()
            m = PKG_RE.match(stripped)
            if m:
                self.packages[m.group(1)] = (i, self._block_end(i))
                continue
            m = DECL_RE.match(stripped)
            if m:
                end = self._block_end(i) if stripped.endswith("{") else i
                self.classes[m.group(1)] = (i, end)

        top = [r for r in self.packages.values()
               if not any(o[0] < r[0] < o[1] for o in self.packages.values())]
        first = min(r[0] for r in top)
        self.header = self.lines[:first]
        tail = max(r[1] for r in top) + 1
        self.relations = [l for l in self.lines[tail:] if l.strip() != "@enduml"]

    # ---- gói ----
    def types_of(self, package: str) -> list[str]:
        start, end = self.packages[package]
        nested = [(s, e) for s, e in self.packages.values() if s > start and e <= end]
        out = []
        for i in range(start, end + 1):
            if any(s <= i <= e for s, e in nested):
                continue
            m = DECL_RE.match(self.lines[i].strip())
            if m:
                out.append(m.group(1))
        return out

    def package_of(self, type_name: str) -> str | None:
        for package in self.packages:
            if type_name in self.types_of(package):
                return package
        return None

    def body_of(self, package: str, keep: set[str] | None = None) -> list[str]:
        """Khối gói, đã bỏ gói lồng; `keep` giữ lại một phần các lớp trong gói."""
        start, end = self.packages[package]
        nested = [(s, e) for s, e in self.packages.values() if s > start and e <= end]
        out = [self.lines[start]]
        i = start + 1
        while i < end:
            inner = next((e for s, e in nested if s <= i <= e), None)
            if inner is not None:
                i = inner + 1
                continue
            m = DECL_RE.match(self.lines[i].strip())
            if m and keep is not None and m.group(1) not in keep:
                i = self.classes[m.group(1)][1] + 1
                continue
            out.append(self.lines[i])
            i += 1
        out.append(self.lines[end])
        return out

    # ---- quan hệ ----
    def relation_ends(self, line: str) -> tuple[str, str] | None:
        if not REL_RE.search(line):
            return None
        left, _, right = REL_RE.split(line, maxsplit=1)
        a = re.findall(r'\b[A-Z][A-Za-z0-9_]*\b', left)
        b = re.findall(r'\b[A-Z][A-Za-z0-9_]*\b', right)
        return (a[-1], b[0]) if a and b else None

    def relations_within(self, types: set[str]) -> list[str]:
        out = []
        for line in self.relations:
            stripped = line.strip()
            if not stripped or stripped.startswith("'"):
                continue
            ends = self.relation_ends(stripped)
            if ends and ends[0] in types and ends[1] in types:
                out.append(line)
        return out

    def boundary_relations(self, types: set[str], packages: list[str]) -> list[tuple[str, str]]:
        """Quan hệ từ nhóm khác của cùng gói trỏ vào nhóm này: [(dòng quan hệ, kiểu ở ngoài)].

        Chỉ vẽ ở hình chứa đầu nhận (bên phải mũi tên) để mỗi quan hệ chỉ xuất hiện một lần.
        """
        in_package: set[str] = set()
        for package in packages:
            in_package.update(self.types_of(package))
        out = []
        for line in self.relations:
            stripped = line.strip()
            if not stripped or stripped.startswith("'"):
                continue
            ends = self.relation_ends(stripped)
            if not ends:
                continue
            a, b = ends
            if a in in_package and b in in_package and b in types and a not in types:
                out.append((line, a))
        return out

    def cross_package(self) -> dict[tuple[str, str], int]:
        counts: dict[tuple[str, str], int] = {}
        for line in self.relations:
            stripped = line.strip()
            if not stripped or stripped.startswith("'"):
                continue
            ends = self.relation_ends(stripped)
            if not ends:
                continue
            pa, pb = self.package_of(ends[0]), self.package_of(ends[1])
            if pa and pb and pa != pb:
                counts[(pa, pb)] = counts.get((pa, pb), 0) + 1
        return counts


def include_path(out_dir: Path) -> str:
    style = (ROOT / "diagrams" / "graphlab-style.iuml").resolve()
    return Path(os.path.relpath(style, out_dir.resolve())).as_posix()


def header_lines(src: Source, out_dir: Path) -> list[str]:
    out = []
    for line in src.header:
        if line.strip().startswith("!include"):
            out.append(f"!include {include_path(out_dir)}")
        else:
            out.append(line)
    return out


def render_group(src: Source, title: str, parts: list[tuple[str, list[str] | None]],
                 out_dir: Path, label_of: dict[str, str]) -> tuple[str, int, int, int]:
    body: list[str] = []
    types: set[str] = set()
    for package, keep in parts:
        if package not in src.packages:
            raise KeyError(f"không có gói {package!r} trong {SOURCE.name}")
        if keep is None:
            types.update(src.types_of(package))
        else:
            missing = [t for t in keep if t not in src.types_of(package)]
            if missing:
                raise KeyError(f"gói {package!r} không có kiểu: {', '.join(missing)}")
            types.update(keep)
        body += src.body_of(package, None if keep is None else set(keep))
    if any(keep is not None for _, keep in parts):
        body = _mark_partial(src, body, parts)
    rels = src.relations_within(types)
    boundary = src.boundary_relations(types, [package for package, _ in parts])
    stubs = sorted({t for _, t in boundary})
    stub_lines = [f"class {t} <<xem {label_of[t]}>>" for t in stubs]
    lines = [
        "' Sinh từ diagrams/class-diagram.puml bởi scripts/split-class-diagram.py — không sửa tay.",
        f"' Phần: {title}",
    ] + header_lines(src, out_dir) + body
    if stub_lines:
        lines += [""] + stub_lines
    lines += [""] + rels + [line for line, _ in boundary] + ["@enduml"]
    return "\n".join(lines) + "\n", len(types), len(rels), len(stubs)


def _mark_partial(src: Source, body: list[str], parts: list[tuple[str, list[str] | None]]) -> list[str]:
    """Ghi rõ trên nhãn gói rằng hình chỉ là một phần của gói đó."""
    out = list(body)
    for package, keep in parts:
        if keep is None:
            continue
        first = src.lines[src.packages[package][0]]
        renamed = first.replace(f'package "{package}"', f'package "{package} · một phần"')
        out = [renamed if line == first else line for line in out]
    return out


def render_overview(src: Source, out_dir: Path) -> tuple[str, int]:
    counts = src.cross_package()
    aliases = {}
    for package, label in PACKAGE_LABELS.items():
        line = src.lines[src.packages[package][0]]
        aliases[package] = ALIAS_RE.search(line).group(1)
    lines = [
        "' Sinh từ diagrams/class-diagram.puml bởi scripts/split-class-diagram.py — không sửa tay.",
        "' Sơ đồ gói: mỗi mũi tên ghi số quan hệ giữa hai gói (chi tiết ở Hình H3b–H3k).",
    ] + header_lines(src, out_dir) + ["skinparam componentStyle rectangle", ""]
    for package in OVERVIEW_ORDER:
        fill = re.search(r'#\w{6}', src.lines[src.packages[package][0]])
        color = f" {fill.group(0)}" if fill else ""
        n = len(src.types_of(package))
        lines.append(f'rectangle "{PACKAGE_LABELS[package]}\\n{n} kiểu" as {aliases[package]}{color}')
    lines.append("")
    for (pa, pb), n in sorted(counts.items(), key=lambda kv: (-kv[1], kv[0])):
        lines.append(f"{aliases[pa]} ..> {aliases[pb]} : {n}")
    lines.append("@enduml")
    return "\n".join(lines) + "\n", len(counts)


def fig_label(index: int) -> str:
    """Nhãn hình: H3a là sơ đồ gói, H3b… là các nhóm trong GROUPS."""
    return f"H3{chr(ord('b') + index)}"


def main() -> int:
    ap = argparse.ArgumentParser(description="Tách sơ đồ lớp tổng thể theo gói.")
    ap.add_argument("--out", type=Path, default=OUT_DIR, help="thư mục ghi .puml")
    ap.add_argument("--list", action="store_true", help="chỉ in danh sách nhóm")
    args = ap.parse_args()

    src = Source(SOURCE.read_text(encoding="utf-8"))
    label_of: dict[str, str] = {}
    for i, (_, _, parts) in enumerate(GROUPS):
        for package, keep in parts:
            for t in (src.types_of(package) if keep is None else keep):
                label_of[t] = fig_label(i)

    if args.list:
        for i, (name, title, parts) in enumerate(GROUPS):
            n = sum(len(src.types_of(p) if keep is None else keep) for p, keep in parts)
            print(f"{fig_label(i)}  {name:24} {n:2} kiểu  {title}")
        print(f"H3a  {'class-packages':24}  gói     Quan hệ giữa {len(src.packages)} gói")
        return 0

    args.out.mkdir(parents=True, exist_ok=True)
    total_types = 0
    for i, (name, title, parts) in enumerate(GROUPS):
        text, n_types, n_rels, n_stubs = render_group(src, title, parts, args.out, label_of)
        (args.out / f"{name}.puml").write_text(text, encoding="utf-8")
        total_types += n_types
        extra = f" · {n_stubs} kiểu mượn" if n_stubs else ""
        print(f"{fig_label(i)}  {name:24} {n_types:2} kiểu · {n_rels:2} quan hệ{extra}  ({title})")
    text, n_pairs = render_overview(src, args.out)
    (args.out / "class-packages.puml").write_text(text, encoding="utf-8")
    print(f"H3a  {'class-packages':24} {len(src.packages):2} gói  · {n_pairs:2} cặp có quan hệ")
    print(f"Tổng: {total_types} kiểu trong {len(GROUPS)} sơ đồ (nguồn: {SOURCE.relative_to(ROOT)})")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
