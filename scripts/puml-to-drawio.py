#!/usr/bin/env python3
"""puml-to-drawio.py — chép các sơ đồ PlantUML của báo cáo sang tệp .drawio.

Tệp .puml vẫn là nguồn gốc (báo cáo dùng ảnh sinh từ đó). Tệp .drawio là bản chép để
mở và sửa tay bằng diagrams.net. Bộ chuyển này chỉ hiểu tập cú pháp mà các tệp trong
diagrams/ đang dùng (lớp, use case, thành phần, tuần tự, hoạt động), không phải bộ
chuyển PlantUML tổng quát.

    python scripts/puml-to-drawio.py              # sinh diagrams/drawio/*.drawio
    python scripts/puml-to-drawio.py -v           # in thêm số đối tượng của từng sơ đồ
"""
from __future__ import annotations

import argparse
import re
import sys
from pathlib import Path
from xml.sax.saxutils import escape

ROOT = Path(__file__).resolve().parent.parent
DIAGRAMS = ROOT / "diagrams"
OUT = DIAGRAMS / "drawio"

# Bảng màu lấy từ diagrams/graphlab-style.iuml để hình .drawio cùng tông với ảnh PNG.
INK = "#1F2A36"
ARROW = "#45566A"
BORDER = "#8FA6BD"
HEADER = "#DCE9F6"
PANEL = "#F7F9FB"
ACCENT = "#4B83B8"
ACCENT_FILL = "#E3EDF7"
NOTE_FILL = "#FFF8E1"
NOTE_BORDER = "#D9BF6E"
NOTE_STYLE = (f"shape=note;size=14;whiteSpace=wrap;html=1;fillColor={NOTE_FILL};"
              f"strokeColor={NOTE_BORDER};fontColor={INK};fontSize=11;align=left;"
              f"spacingLeft=6;spacingRight=6;")


def esc(text: str) -> str:
    return escape(text, {'"': "&quot;"})


def html_label(text: str) -> str:
    """Nhãn HTML của draw.io: xuống dòng bằng <br>, không để lọt \\n của PlantUML."""
    return esc(text).replace("\\n", "<br>").replace("\n", "<br>")


class Diagram:
    """Gom các cell của một trang .drawio rồi ghi ra mxfile."""

    def __init__(self, name: str) -> None:
        self.name = name
        self.cells: list[str] = []
        self._n = 2
        self.vertices = 0
        self.edges = 0

    def _id(self, prefix: str) -> str:
        self._n += 1
        return f"{prefix}{self._n}"

    def vertex(self, value: str, style: str, x: float, y: float, w: float, h: float,
               parent: str = "1", cid: str | None = None) -> str:
        self.vertices += 1
        cid = cid or self._id("v")
        self.cells.append(
            f'        <mxCell id="{esc(cid)}" value="{esc(value)}" style="{esc(style)}" '
            f'vertex="1" parent="{esc(parent)}">\n'
            f'          <mxGeometry x="{x:.0f}" y="{y:.0f}" width="{w:.0f}" height="{h:.0f}" as="geometry" />\n'
            f"        </mxCell>"
        )
        return cid

    def edge(self, value: str, style: str, source: str | None, target: str | None,
             points: list[tuple[float, float]] | None = None, parent: str = "1",
             source_point: tuple[float, float] | None = None,
             target_point: tuple[float, float] | None = None,
             label_x: float | None = None) -> str:
        self.edges += 1
        cid = self._id("e")
        ends = ""
        if source:
            ends += f' source="{esc(source)}"'
        if target:
            ends += f' target="{esc(target)}"'
        pts = ""
        if source_point:
            pts += f'<mxPoint x="{source_point[0]:.0f}" y="{source_point[1]:.0f}" as="sourcePoint" />'
        if target_point:
            pts += f'<mxPoint x="{target_point[0]:.0f}" y="{target_point[1]:.0f}" as="targetPoint" />'
        if points:
            inner = "".join(f'<mxPoint x="{x:.0f}" y="{y:.0f}" />' for x, y in points)
            pts += f'<Array as="points">{inner}</Array>'
        pos = f' x="{label_x:.2f}"' if label_x is not None else ""
        self.cells.append(
            f'        <mxCell id="{cid}" value="{esc(value)}" style="{esc(style)}" edge="1" '
            f'parent="{esc(parent)}"{ends}>\n'
            f'          <mxGeometry{pos} relative="1" as="geometry">{pts}</mxGeometry>\n'
            f"        </mxCell>"
        )
        return cid

    def xml(self) -> str:
        body = "\n".join(self.cells)
        page_id = re.sub(r"[^a-z0-9]+", "-", self.name.lower()).strip("-")
        return (
            '<?xml version="1.0" encoding="UTF-8"?>\n'
            '<mxfile host="app.diagrams.net" type="device">\n'
            f'  <diagram id="{esc(page_id)}" name="{esc(self.name)}">\n'
            '    <mxGraphModel dx="1200" dy="800" grid="1" gridSize="10" guides="1" tooltips="1" '
            'connect="1" arrows="1" fold="1" page="1" pageScale="1" pageWidth="1600" pageHeight="1200" '
            'math="0" shadow="0">\n'
            "      <root>\n"
            '        <mxCell id="0" />\n'
            '        <mxCell id="1" parent="0" />\n'
            f"{body}\n"
            "      </root>\n"
            "    </mxGraphModel>\n"
            "  </diagram>\n"
            "</mxfile>\n"
        )


def strip_comments(text: str) -> list[str]:
    """Bỏ chú thích, mệnh đề @startuml/!include và các skinparam (đã chép thành style)."""
    out = []
    for raw in text.splitlines():
        line = raw.strip()
        if not line or line.startswith(("'", "@", "!")):
            continue
        if line.startswith("skinparam") or line == "hide empty members" or line.startswith("scale "):
            continue
        out.append(line)
    return out


# --------------------------------------------------------------------------
# Sơ đồ lớp
# --------------------------------------------------------------------------
CLASS_STYLE = (f"rounded=0;whiteSpace=wrap;html=1;fillColor={PANEL};strokeColor={BORDER};"
               f"fontColor={INK};align=left;verticalAlign=top;spacing=0;container=0;")
CLASS_DECL_RE = re.compile(
    r"^(abstract\s+)?(class|interface|enum|struct|record)?\s*(\w+)\s*(?:<<(\w+)>>)?\s*(\{)?$")
REL_RE = re.compile(
    r'^(\w+)\s*(?:"([^"]*)"\s*)?(<\|--|<\|\.\.|\*--|o--|-->|\.\.>)\s*'
    r'(?:"([^"]*)"\s*)?(\w+)\s*(?::\s*(.*))?$')


def class_label(name: str, kind: str, stereo: str | None, members: list[str]) -> str:
    tag = stereo or ("" if kind == "class" else kind)
    head = f"<i>{esc(name)}</i>" if kind == "abstract" else f"<b>{esc(name)}</b>"
    sub = f'<div style="font-size:10px">{esc(tag)}</div>' if tag else ""
    rows = "".join(f'<div style="font-size:11px;line-height:15px">{esc(m)}</div>' for m in members)
    return (
        '<table style="width:100%;border-collapse:collapse">'
        f'<tr><td style="background:{HEADER};border-bottom:1px solid {BORDER};padding:3px;'
        f'text-align:center">{head}{sub}</td></tr>'
        f'<tr><td style="padding:4px 6px;vertical-align:top">{rows}</td></tr>'
        "</table>"
    )


def convert_class(lines: list[str], name: str) -> Diagram:
    d = Diagram(name)
    packages: list[dict] = []
    classes: dict[str, dict] = {}
    relations: list[tuple] = []
    current_pkg = None
    current_class = None

    for line in lines:
        if current_class is not None:
            if line == "}":
                current_class = None
            else:
                current_class["members"].append(line)
            continue
        m = re.match(r'^package\s+"([^"]+)"\s+as\s+(\w+)\s*(?:#([0-9A-Fa-f]{6}))?\s*\{$', line)
        if m:
            current_pkg = {"title": m.group(1), "alias": m.group(2),
                           "color": m.group(3) or "FFFFFF", "classes": []}
            packages.append(current_pkg)
            continue
        if line == "}":
            current_pkg = None
            continue
        m = CLASS_DECL_RE.match(line)
        if m and (m.group(2) or m.group(4)):
            kind = "abstract" if m.group(1) else (m.group(2) or "class")
            entry = {"name": m.group(3), "kind": kind, "stereo": m.group(4), "members": [],
                     "id": None}
            classes[entry["name"]] = entry
            if current_pkg is not None:
                current_pkg["classes"].append(entry)
            current_class = entry if m.group(5) else None
            continue
        rel = REL_RE.match(line)
        if rel:
            relations.append((rel.group(1), rel.group(3), rel.group(5), rel.group(2),
                              rel.group(4), rel.group(6)))

    if not classes:
        raise SystemExit(f"{name}: không tìm thấy lớp nào")

    # Lớp xếp dọc trong package; các package xếp thành dải ngang, quá rộng thì xuống dải mới.
    box_w, header_h, member_h, gap = 340, 30, 15, 14
    shelf_x, shelf_y, shelf_h, max_shelf = 40, 40, 0, 3600

    for pkg in packages:
        heights = [header_h + 20 + member_h * max(len(c["members"]), 1) for c in pkg["classes"]]
        pkg_w = box_w + 40
        pkg_h = 36 + sum(h + gap for h in heights) + 10
        if shelf_x + pkg_w > max_shelf:
            shelf_x, shelf_y, shelf_h = 40, shelf_y + shelf_h + 60, 0

        pid = d.vertex(
            f'<div style="font-weight:bold">{html_label(pkg["title"])}</div>',
            f"swimlane;whiteSpace=wrap;html=1;startSize=28;rounded=1;arcSize=4;"
            f"fillColor=#{pkg['color']};swimlaneFillColor=#{pkg['color']};strokeColor={BORDER};"
            f"fontColor={INK};horizontal=1;collapsible=0;container=1;recursiveResize=0;",
            shelf_x, shelf_y, pkg_w, pkg_h, cid=f"pkg_{pkg['alias']}")

        cy = 36
        for c, h in zip(pkg["classes"], heights):
            c["id"] = f"cls_{c['name']}"
            d.vertex(class_label(c["name"], c["kind"], c["stereo"], c["members"]), CLASS_STYLE,
                     20, cy, box_w, h, parent=pid, cid=c["id"])
            cy += h + gap

        shelf_h = max(shelf_h, pkg_h)
        shelf_x += pkg_w + 50

    for owner, arrow, other, m1, m2, label in relations:
        if owner not in classes or other not in classes:
            continue
        src, dst = owner, other
        style = (f"edgeStyle=orthogonalEdgeStyle;rounded=0;html=1;strokeColor={ARROW};"
                 f"fontColor={INK};fontSize=11;")
        if arrow == "<|--":
            src, dst = other, owner
            style += "endArrow=block;endFill=0;endSize=14;"
        elif arrow == "<|..":
            src, dst = other, owner
            style += "dashed=1;endArrow=block;endFill=0;endSize=14;"
        elif arrow == "*--":
            style += "startArrow=diamond;startFill=1;startSize=14;endArrow=none;"
        elif arrow == "o--":
            style += "startArrow=diamond;startFill=0;startSize=14;endArrow=none;"
        elif arrow == "-->":
            style += "endArrow=open;endFill=0;endSize=10;"
        elif arrow == "..>":
            style += "dashed=1;endArrow=open;endFill=0;endSize=10;"

        parts = [p for p in (m1, label, m2) if p]
        d.edge(" · ".join(parts), style, classes[src]["id"], classes[dst]["id"])
    return d


# --------------------------------------------------------------------------
# Sơ đồ use case
# --------------------------------------------------------------------------
def convert_usecase(lines: list[str], name: str) -> Diagram:
    d = Diagram(name)
    actors: list[tuple[str, str]] = []
    usecases: list[tuple[str, str]] = []
    links: list[tuple[str, str]] = []

    for line in lines:
        m = re.match(r'^actor\s+"([^"]+)"\s+as\s+(\w+)$', line)
        if m:
            actors.append((m.group(1), m.group(2)))
            continue
        m = re.match(r'^usecase\s+"([^"]+)"\s+as\s+(\w+)$', line)
        if m:
            usecases.append((m.group(1), m.group(2)))
            continue
        m = re.match(r"^(\w+)\s*-->\s*(\w+)$", line)
        if m:
            links.append((m.group(1), m.group(2)))

    ids: dict[str, str] = {}
    ay = 60
    for label, alias in actors:
        ids[alias] = d.vertex(html_label(label),
                              f"shape=umlActor;verticalLabelPosition=bottom;verticalAlign=top;"
                              f"html=1;outlineConnect=0;fillColor=#FFFFFF;strokeColor={ACCENT};"
                              f"fontColor={INK};fontSize=12;",
                              40, ay, 40, 70, cid=f"act_{alias}")
        ay += 160

    rows = (len(usecases) + 1) // 2
    frame = d.vertex(
        '<div style="font-weight:bold">GraphLab</div>',
        f"rounded=0;whiteSpace=wrap;html=1;container=1;collapsible=0;fillColor=#FFFFFF;"
        f"strokeColor={BORDER};fontColor={INK};verticalAlign=top;align=center;spacingTop=6;",
        200, 30, 760, 50 + rows * 100, cid="frame_usecase")

    for i, (label, alias) in enumerate(usecases):
        col, row = i % 2, i // 2
        ids[alias] = d.vertex(html_label(label),
                              f"ellipse;whiteSpace=wrap;html=1;fillColor={ACCENT_FILL};"
                              f"strokeColor={ACCENT};fontColor={INK};fontSize=12;",
                              50 + col * 380, 46 + row * 100, 250, 64,
                              parent=frame, cid=f"uc_{alias}")

    for a, b in links:
        if a in ids and b in ids:
            d.edge("", f"html=1;endArrow=open;endFill=0;strokeColor={ARROW};rounded=0;",
                   ids[a], ids[b])
    return d


# --------------------------------------------------------------------------
# Sơ đồ thành phần (kiến trúc tầng)
# --------------------------------------------------------------------------
def convert_component(lines: list[str], name: str) -> Diagram:
    d = Diagram(name)
    packages: list[dict] = []
    links: list[tuple[str, str, str]] = []
    notes: list[tuple[str, str]] = []
    current = None
    in_note, note_of, note_lines = False, "", []

    for line in lines:
        if in_note:
            if line == "end note":
                notes.append((note_of, " ".join(note_lines)))
                in_note, note_lines = False, []
            else:
                note_lines.append(line)
            continue
        m = re.match(r'^package\s+"([^"]+)"\s+as\s+(\w+)\s*(?:#([0-9A-Fa-f]{6}))?\s*\{$', line)
        if m:
            current = {"title": m.group(1), "alias": m.group(2),
                       "color": m.group(3) or "FFFFFF", "items": []}
            packages.append(current)
            continue
        if line == "}":
            current = None
            continue
        m = re.match(r"^\[(.+)\]$", line)
        if m and current is not None:
            current["items"].append(m.group(1))
            continue
        m = re.match(r"^note\s+\w+\s+of\s+(\w+)$", line)
        if m:
            in_note, note_of = True, m.group(1)
            continue
        m = re.match(r"^(\w+)\s*-->\s*(\w+)\s*(?::\s*(.*))?$", line)
        if m:
            links.append((m.group(1), m.group(2), m.group(3) or ""))

    ids: dict[str, str] = {}
    top_of: dict[str, float] = {}
    y = 40
    for pkg in packages:
        w = 250 * len(pkg["items"]) + 40
        pid = d.vertex(
            f'<div style="font-weight:bold">{html_label(pkg["title"])}</div>',
            f"swimlane;whiteSpace=wrap;html=1;startSize=28;rounded=1;arcSize=4;"
            f"fillColor=#{pkg['color']};swimlaneFillColor=#{pkg['color']};strokeColor={BORDER};"
            f"fontColor={INK};horizontal=1;collapsible=0;",
            400, y, w, 100, cid=f"pkg_{pkg['alias']}")
        ids[pkg["alias"]] = pid
        top_of[pkg["alias"]] = y
        for i, item in enumerate(pkg["items"]):
            d.vertex(html_label(item),
                     f"rounded=1;whiteSpace=wrap;html=1;fillColor={ACCENT_FILL};"
                     f"strokeColor={ACCENT};fontColor={INK};fontSize=12;",
                     20 + i * 250, 40, 230, 46, parent=pid)
        y += 170

    for a, b, label in links:
        if a in ids and b in ids:
            d.edge(label, f"edgeStyle=orthogonalEdgeStyle;rounded=1;html=1;strokeColor={ARROW};"
                          f"fontColor={INK};fontSize=11;endArrow=open;endFill=0;", ids[a], ids[b])

    # `note bottom of p3` / `note top of p3`: đặt ghi chú bên trái package được nhắc tới.
    for alias, text in notes:
        ny = top_of.get(alias, 60) + (110 if alias else 0)
        d.vertex(html_label(text), NOTE_STYLE, 40, ny, 300, 90)
    return d


# --------------------------------------------------------------------------
# Sơ đồ tuần tự
# --------------------------------------------------------------------------
def convert_sequence(lines: list[str], name: str) -> Diagram:
    d = Diagram(name)
    participants: list[tuple[str, str, bool]] = []
    events: list[tuple] = []
    autonumber = False
    i = 0
    while i < len(lines):
        line = lines[i]
        i += 1
        if line == "autonumber":
            autonumber = True
            continue
        m = re.match(r'^(actor|participant)\s+"?([^"]+?)"?\s+as\s+(\w+)$', line)
        if m:
            participants.append((m.group(2), m.group(3), m.group(1) == "actor"))
            continue
        if line.startswith(("activate ", "deactivate ")):
            continue
        m = re.match(r"^note\s+(right|left)(?:\s+of\s+(\w+))?\s*$", line)
        if m:
            body = []
            while i < len(lines) and lines[i] != "end note":
                body.append(lines[i])
                i += 1
            i += 1
            events.append(("note", m.group(1), m.group(2), "\n".join(body)))
            continue
        m = re.match(r"^note\s+(right|left)(?:\s+of\s+(\w+))?\s*:\s*(.+)$", line)
        if m:
            events.append(("note", m.group(1), m.group(2), m.group(3)))
            continue
        m = re.match(r"^loop\s*(.*)$", line)
        if m:
            events.append(("loop_start", m.group(1)))
            continue
        if line == "end":
            events.append(("loop_end",))
            continue
        m = re.match(r"^==\s*(.+?)\s*==$", line)
        if m:
            events.append(("section", m.group(1)))
            continue
        m = re.match(r"^(\w+)\s*(-->|->)\s*(\w+)\s*(?::\s*(.*))?$", line)
        if m:
            events.append(("msg", m.group(1), m.group(3), m.group(4) or "", m.group(2) == "-->"))

    if not participants:
        raise SystemExit(f"{name}: không tìm thấy participant nào")

    x0, step, box_w, box_h, top = 60, 210, 150, 46, 40
    px: dict[str, float] = {}
    ids: dict[str, str] = {}
    for idx, (label, alias, is_actor) in enumerate(participants):
        x = x0 + idx * step
        px[alias] = x + box_w / 2
        style = (f"shape=umlActor;verticalLabelPosition=top;verticalAlign=bottom;html=1;"
                 f"fillColor=#FFFFFF;strokeColor={ACCENT};fontColor={INK};" if is_actor else
                 f"rounded=1;whiteSpace=wrap;html=1;fillColor={HEADER};strokeColor={ACCENT};"
                 f"fontColor={INK};fontSize=12;")
        ids[alias] = d.vertex(html_label(label), style, x, top, box_w, box_h, cid=f"p_{alias}")

    right_edge = px[participants[-1][1]] + box_w / 2 + 40
    left_edge = x0 - 30
    msg_style = (f"html=1;endArrow=block;endFill=1;endSize=8;strokeColor={ARROW};"
                 f"fontColor={INK};fontSize=11;labelBackgroundColor=#FFFFFF;rounded=0;")
    ret_style = (f"html=1;endArrow=open;endFill=0;dashed=1;strokeColor={ARROW};"
                 f"fontColor={INK};fontSize=11;labelBackgroundColor=#FFFFFF;rounded=0;")

    y = top + box_h + 30
    messages: list[tuple] = []
    loops: list[tuple[float, float, str]] = []
    open_loop: tuple[float, str] | None = None
    number = 0

    for ev in events:
        kind = ev[0]
        if kind == "section":
            y += 20
            d.vertex(f'<div style="font-weight:bold">{html_label(ev[1])}</div>',
                     f"rounded=1;whiteSpace=wrap;html=1;fillColor={ACCENT_FILL};strokeColor={ACCENT};"
                     f"fontColor={INK};fontSize=12;arcSize=30;",
                     left_edge, y, right_edge - left_edge, 28)
            y += 48
        elif kind == "loop_start":
            open_loop = (y - 6, ev[1])
            y += 34
        elif kind == "loop_end":
            if open_loop:
                loops.append((open_loop[0], y + 4, open_loop[1]))
                open_loop = None
            y += 16
        elif kind == "msg":
            y += 44
            number += 1
            label = ev[3]
            if autonumber:
                label = f"{number}. {label}" if label else f"{number}"
            messages.append((ev[1], ev[2], label, ev[4], y))
        elif kind == "note":
            side, anchor, text = ev[1], ev[2], ev[3]
            h = 18 * max(len(text.splitlines()), 1) + 24
            if anchor and anchor in px:
                nx = px[anchor] + 30 if side == "right" else px[anchor] - 250
            else:
                nx = right_edge + 20
            y += h + 14
            d.vertex(html_label(text), NOTE_STYLE, nx, y - h - 2, 240, h)

    bottom = y + 40
    for alias, x in px.items():
        anchor = d.vertex("", "text;html=1;opacity=0;", x - 1, bottom, 2, 2, cid=f"b_{alias}")
        d.edge("", f"html=1;endArrow=none;dashed=1;strokeColor={BORDER};", ids[alias], anchor)

    for top_y, bottom_y, title in loops:
        d.vertex(html_label(title),
                 f"rounded=0;whiteSpace=wrap;html=1;dashed=1;fillColor=none;strokeColor={ACCENT};"
                 f"fontColor={INK};fontSize=11;align=left;verticalAlign=top;spacingLeft=8;spacingTop=4;",
                 left_edge, top_y, right_edge - left_edge, max(bottom_y - top_y, 70))

    for src, dst, label, is_return, my in messages:
        style = ret_style if is_return else msg_style
        if src == dst:
            # Lời gọi chính mình: vòng nhỏ sang phải rồi quay lại đường sống; nhãn đặt trên vòng.
            x = px[src]
            d.edge(html_label(label), style + "verticalAlign=bottom;", None, None,
                   source_point=(x, my), target_point=(x, my + 26),
                   points=[(x + 100, my), (x + 100, my + 26)])
        else:
            d.edge(html_label(label), style, ids[src], ids[dst],
                   points=[(px[src], my), (px[dst], my)])
    return d


# --------------------------------------------------------------------------
# Sơ đồ hoạt động
# --------------------------------------------------------------------------
def parse_activity(lines: list[str]) -> list[dict]:
    """Dựng cây sự kiện cho cú pháp hoạt động đang dùng: start/stop, :việc;,
    if(đk) then (nhãn) … else (nhãn) … endif, while(đk) is (nhãn) … endwhile (nhãn), note."""
    root: list[dict] = []
    current = root
    parents: list[list[dict]] = []
    blocks: list[dict] = []
    i = 0
    while i < len(lines):
        line = lines[i]
        i += 1
        if line == "start":
            current.append({"kind": "start"})
            continue
        if line == "stop":
            current.append({"kind": "stop"})
            continue
        m = re.match(r"^:(.+);$", line)
        if m:
            current.append({"kind": "action", "text": m.group(1).replace("\\n", "\n")})
            continue
        m = re.match(r"^if\s*\((.+)\)\s*then\s*\((.+)\)$", line)
        if m:
            node = {"kind": "if", "cond": m.group(1), "then_label": m.group(2),
                    "then": [], "else_label": "", "else": []}
            current.append(node)
            parents.append(current)
            blocks.append(node)
            current = node["then"]
            continue
        m = re.match(r"^else\s*\((.+)\)$", line)
        if m:
            node = blocks[-1]
            node["else_label"] = m.group(1)
            current = node["else"]
            continue
        if line == "endif":
            blocks.pop()
            current = parents.pop()
            continue
        m = re.match(r"^while\s*\((.+)\)\s*is\s*\((.+)\)$", line)
        if m:
            node = {"kind": "while", "cond": m.group(1), "yes_label": m.group(2),
                    "body": [], "no_label": "không"}
            current.append(node)
            parents.append(current)
            blocks.append(node)
            current = node["body"]
            continue
        m = re.match(r"^endwhile\s*\((.+)\)$", line)
        if m:
            node = blocks.pop()
            node["no_label"] = m.group(1)
            current = parents.pop()
            continue
        m = re.match(r"^note\s+\w+\s*:\s*(.+)$", line)
        if m:
            current.append({"kind": "note", "text": m.group(1).replace("\\n", "\n")})
            continue
        if line.startswith("note"):
            body = []
            while i < len(lines) and lines[i] != "end note":
                body.append(lines[i])
                i += 1
            i += 1
            current.append({"kind": "note", "text": "\n".join(body)})
    return root


def convert_activity(lines: list[str], name: str) -> Diagram:
    d = Diagram(name)
    tree = parse_activity(lines)
    gap = 40

    flow = (f"html=1;endArrow=open;endFill=0;strokeColor={ARROW};fontColor={INK};"
            f"fontSize=11;edgeStyle=orthogonalEdgeStyle;rounded=1;")

    def shape(kind: str, text: str, x: float, y: float) -> tuple[str, float]:
        if kind == "action":
            h = 30 + 17 * max(len(text.splitlines()), 1)
            cid = d.vertex(html_label(text), f"rounded=1;whiteSpace=wrap;html=1;fillColor={ACCENT_FILL};"
                                             f"strokeColor={ACCENT};fontColor={INK};fontSize=12;arcSize=20;",
                           x, y, 230, h)
            return cid, y + h
        if kind == "decision":
            cid = d.vertex(html_label(text), f"rhombus;whiteSpace=wrap;html=1;fillColor={PANEL};"
                                             f"strokeColor={ACCENT};fontColor={INK};fontSize=12;",
                           x, y, 210, 84)
            return cid, y + 84
        if kind in ("start", "stop"):
            cid = d.vertex("", "ellipse;html=1;fillColor=#1F6FB2;strokeColor=#1F6FB2;",
                           x + 100, y, 30, 30)
            return cid, y + 30
        raise ValueError(kind)

    def layout(items: list[dict], x: float, y: float, prev: str | None,
               pending_label: str = "") -> tuple[str | None, str | None, float]:
        """Trả về (id nút đầu, id nút cuối, đáy) của một dãy sự kiện."""
        first: str | None = None
        last: str | None = prev
        label_for_next = pending_label

        for item in items:
            kind = item["kind"]
            if kind == "note":
                h = 17 * max(len(item["text"].splitlines()), 1) + 24
                d.vertex(html_label(item["text"]), NOTE_STYLE, x + 560, y - 8, 240, h)
                continue

            if kind in ("start", "stop", "action"):
                cid, bottom = shape(kind, item.get("text", ""), x, y)
                if first is None:
                    first = cid
                if last is not None:
                    d.edge(html_label(label_for_next), flow, last, cid, label_x=-0.85)
                    label_for_next = ""
                last = None if kind == "stop" else cid
                y = bottom + gap

            elif kind == "if":
                cid, bottom = shape("decision", item["cond"], x, y)
                if first is None:
                    first = cid
                if last is not None:
                    d.edge(html_label(label_for_next), flow, last, cid, label_x=-0.85)
                    label_for_next = ""
                y_branch = bottom + gap
                t_first, t_last, t_y = layout(item["then"], x + 300, y_branch, None)
                e_first, e_last, e_y = layout(item["else"], x - 300, y_branch, None)
                if t_first:
                    d.edge(html_label(item["then_label"]), flow, cid, t_first, label_x=-0.85)
                if e_first:
                    d.edge(html_label(item["else_label"] or "không"), flow, cid, e_first, label_x=-0.85)
                merge_y = max(t_y, e_y)
                merge = d.vertex("", f"ellipse;html=1;fillColor=#FFFFFF;strokeColor={ACCENT};",
                                 x + 96, merge_y, 16, 16)
                if t_last:
                    d.edge("", flow, t_last, merge)
                if e_last:
                    d.edge("", flow, e_last, merge)
                if t_first is None and not t_last:
                    d.edge(html_label(item["then_label"]), flow, cid, merge, label_x=-0.85)
                if not e_first and not e_last:
                    d.edge(html_label(item["else_label"] or "không"), flow, cid, merge, label_x=-0.85)
                last = merge
                y = merge_y + 16 + gap

            elif kind == "while":
                cid, bottom = shape("decision", item["cond"], x, y)
                if first is None:
                    first = cid
                if last is not None:
                    d.edge(html_label(label_for_next), flow, last, cid, label_x=-0.85)
                    label_for_next = ""
                y_body = bottom + gap
                b_first, b_last, b_y = layout(item["body"], x + 300, y_body, None)
                if b_first:
                    d.edge(html_label(item["yes_label"]), flow, cid, b_first, label_x=-0.85)
                if b_last:
                    d.edge("", flow, b_last, cid,
                           points=[(x + 430, b_y), (x + 430, bottom - 10)])
                y = max(b_y, bottom) + gap
                last = cid
                label_for_next = item["no_label"]

        return first, last, y

    layout(tree, 400, 40, None)
    return d


def main(argv: list[str] | None = None) -> int:
    # Bảng mã console của Windows không phải UTF-8: in chữ Việt sẽ ném lỗi nếu không đặt lại.
    try:
        sys.stdout.reconfigure(encoding="utf-8", errors="replace")
    except (AttributeError, ValueError):
        pass
    parser = argparse.ArgumentParser(description="Chép sơ đồ PlantUML sang .drawio")
    parser.add_argument("-v", "--verbose", action="store_true")
    args = parser.parse_args(argv)

    OUT.mkdir(parents=True, exist_ok=True)
    jobs = [
        (DIAGRAMS / "class-diagram.puml", convert_class),
        (DIAGRAMS / "usecase.puml", convert_usecase),
        (DIAGRAMS / "layers.puml", convert_component),
        (DIAGRAMS / "sequence" / "run-dijkstra.puml", convert_sequence),
        (DIAGRAMS / "sequence" / "undo-seek.puml", convert_sequence),
        (DIAGRAMS / "sequence" / "ford-fulkerson.puml", convert_sequence),
        (DIAGRAMS / "activity" / "load-graph.puml", convert_activity),
    ]
    for path, fn in jobs:
        lines = strip_comments(path.read_text(encoding="utf-8"))
        diagram = fn(lines, path.stem)
        target = OUT / f"{path.stem}.drawio"
        target.write_text(diagram.xml(), encoding="utf-8", newline="\n")
        if args.verbose:
            print(f"{target.relative_to(ROOT)}: {diagram.vertices} nút, {diagram.edges} cạnh")
        else:
            print(f"đã ghi {target.relative_to(ROOT)}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
