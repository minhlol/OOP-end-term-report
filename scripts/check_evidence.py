#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""check_evidence.py — 8 cổng kiểm minh chứng cho báo cáo GraphLab (nhóm 69).

Mỗi cổng trả về PASS / FAIL / SKIP. Script thoát 1 nếu có FAIL.

Hai mức ngưỡng, cố ý khác nhau:
  * Ngưỡng NỘP (luôn áp dụng): tổng ≥ 20 ca đạt, ≥ 10 ca đạt mỗi người.
  * Ngưỡng MỤC TIÊU (áp dụng khi --strict): tổng ≥ 28 ca đạt, ≥ 14 ca đạt mỗi người.
Khi chưa --strict, thiếu mục tiêu chỉ là CẢNH BÁO, không phải FAIL.

--strict còn: tính SKIP là FAIL, và coi lệch thành viên UML là FAIL (mặc định
đã là FAIL; chỉ khác ở chỗ SKIP).

Chạy:
    python scripts/check_evidence.py
    python scripts/check_evidence.py --strict
"""

from __future__ import annotations

import argparse
import re
import subprocess
import sys
import unicodedata
from collections import Counter
from pathlib import Path
from xml.etree import ElementTree as ET

PASS, FAIL, SKIP = "PASS", "FAIL", "SKIP"

# ngưỡng nộp (rubric) và ngưỡng mục tiêu (nhóm tự đặt)
MIN_TESTS, MIN_TESTS_PER_OWNER = 20, 10
TARGET_TESTS, TARGET_PER_OWNER = 28, 14
BR_COUNT = 12
MIN_COMMITS_PER_OWNER, MIN_COMMITS_TOTAL = 10, 20
OWNERS = ("Minh", "Hùng")

# Tiền tố thư viện ngoài: chỉ những tên này mới được phép "không có trong dự án".
EXTERNAL_PREFIXES = (
    "System", "Microsoft", "Avalonia", "CommunityToolkit", "Xunit",
    "SkiaSharp", "Newtonsoft", "ReactiveUI", "Moq", "FluentAssertions",
)


# --------------------------------------------------------------------------
# tiện ích
# --------------------------------------------------------------------------

def read_text(path: Path) -> str:
    try:
        return path.read_text(encoding="utf-8", errors="replace")
    except OSError:
        return ""


def norm(text: str) -> str:
    """Chuẩn hoá tên người: NFC + casefold (tránh lệch dấu tiếng Việt)."""
    return unicodedata.normalize("NFC", text).strip().casefold()


def is_build_artifact(path: Path) -> bool:
    parts = {p.lower() for p in path.parts}
    if parts & {"bin", "obj", ".git", "node_modules"}:
        return True

    # `report/build/` là bản ghép do build_report.py sinh ra từ report/parts/*.md — đó là
    # bản sao, không phải nguồn. Đếm nó sẽ nhân đôi mọi tham chiếu và mọi ảnh.
    return "report" in parts and "build" in parts


def iter_files(base: Path, patterns: tuple[str, ...]) -> list[Path]:
    if not base.exists():
        return []
    out: list[Path] = []
    for pat in patterns:
        out.extend(p for p in base.rglob(pat) if p.is_file() and not is_build_artifact(p))
    return sorted(set(out))


def strip_code(text: str) -> str:
    """Bỏ chú thích và literal để đếm ngoặc cho đúng."""
    out: list[str] = []
    i, n = 0, len(text)
    while i < n:
        ch = text[i]
        if ch == "/" and i + 1 < n and text[i + 1] == "/":
            j = text.find("\n", i)
            i = n if j < 0 else j
        elif ch == "/" and i + 1 < n and text[i + 1] == "*":
            j = text.find("*/", i + 2)
            i = n if j < 0 else j + 2
        elif ch == '"':
            i += 1
            while i < n:
                if text[i] == "\\":
                    i += 2
                    continue
                if text[i] == '"':
                    i += 1
                    break
                i += 1
        elif ch == "'":
            i += 1
            while i < n:
                if text[i] == "\\":
                    i += 2
                    continue
                if text[i] == "'":
                    i += 1
                    break
                i += 1
        else:
            out.append(ch)
            i += 1
    return "".join(out)


class Result:
    def __init__(self, index: int, title: str) -> None:
        self.index = index
        self.title = title
        self.status = PASS
        self.lines: list[str] = []
        self.note = ""

    def fail(self, msg: str) -> None:
        self.status = FAIL
        self.lines.append(msg)

    def skip(self, msg: str) -> None:
        if self.status != FAIL:
            self.status = SKIP
        self.note = msg

    def info(self, msg: str) -> None:
        self.lines.append(msg)


# --------------------------------------------------------------------------
# chỉ mục kiểu dữ liệu (tên → tệp, thân kiểu)
# --------------------------------------------------------------------------

SRC_TYPE_RE = re.compile(
    r"\b(?:public|internal)\s+"
    r"(?:(?:sealed|abstract|static|partial|readonly|unsafe|new|file)\s+)*"
    r"(class|interface|enum|record|struct)\s+(\w+)"
)


class TypeIndex:
    def __init__(self) -> None:
        self.file_of: dict[str, Path] = {}
        self.body_of: dict[str, str | None] = {}
        self.code_of: dict[Path, str] = {}

    def add_file(self, path: Path) -> None:
        raw = read_text(path)
        code = strip_code(raw)
        self.code_of[path] = code
        for m in SRC_TYPE_RE.finditer(code):
            name = m.group(2)
            self.file_of.setdefault(name, path)
            if name not in self.body_of:
                self.body_of[name] = extract_body(code, name)

    def __contains__(self, name: str) -> bool:
        return name in self.file_of

    def __len__(self) -> int:
        return len(self.file_of)

    def __iter__(self):
        return iter(self.file_of)


def extract_body(code: str, name: str) -> str | None:
    m = re.search(rf"\b(?:class|interface|enum|record|struct)\s+{re.escape(name)}\b", code)
    if not m:
        return None
    brace = code.find("{", m.end())
    semi = code.find(";", m.end())
    if brace < 0 or (0 <= semi < brace):
        return None  # record/abstract khai báo không thân
    depth = 0
    for i in range(brace, len(code)):
        if code[i] == "{":
            depth += 1
        elif code[i] == "}":
            depth -= 1
            if depth == 0:
                return code[brace:i + 1]
    return None


def build_type_index(*roots: Path) -> TypeIndex:
    index = TypeIndex()
    for root in roots:
        for path in iter_files(root, ("*.cs",)):
            index.add_file(path)
    return index


def is_external(name: str) -> bool:
    return name.split(".")[0] in EXTERNAL_PREFIXES


# --------------------------------------------------------------------------
# 1. điểm vào code của use case: thành viên phải nằm TRONG thân lớp
# --------------------------------------------------------------------------

UC_REF_RE = re.compile(r"`([A-Z][\w.]*)\.(\w+)")
MEMBER_DECL = r"\b{0}\s*(?:\(|=>|\{{|;|=)"
FILE_EXTS = {
    "cs", "csproj", "sln", "md", "json", "xlsx", "puml", "png", "txt",
    "trx", "docx", "pdf", "html", "csv", "yml", "yaml", "csproj.user",
}


def _skip_reference(type_name: str, member: str) -> bool:
    """Loại các tham chiếu không phải `Lớp.Thành viên`: tên tệp, namespace, chữ tiếng Việt."""
    if "_" in type_name:
        return True
    if member.lower() in FILE_EXTS:
        return True
    if type_name.startswith("GraphLab.") or type_name == "GraphLab":
        return True
    if any(ord(ch) > 127 for ch in type_name + member):
        return True
    return False


def check_usecase_entry_points(root: Path, types: TypeIndex) -> Result:
    r = Result(1, "Điểm vào code của use case là thành viên thật của lớp")
    report_files = iter_files(root / "report", ("*.md",))
    if not report_files:
        r.skip("chưa có report/*.md")
        return r
    if not len(types):
        r.skip("chưa có mã nguồn trong src/")
        return r

    checked, not_member, unknown_type, external, skipped = 0, [], set(), set(), 0
    for md in report_files:
        for m in UC_REF_RE.finditer(read_text(md)):
            type_name, member = m.group(1), m.group(2)
            if _skip_reference(type_name, member):
                skipped += 1
                continue
            if is_external(type_name):
                external.add(f"{type_name}.{member}")
                continue
            if type_name not in types:
                unknown_type.add(f"{type_name}.{member}")
                continue
            checked += 1
            body = types.body_of.get(type_name)
            if body is None:
                not_member.append(f"{type_name}.{member} — không đọc được thân lớp")
                continue
            if not re.search(MEMBER_DECL.format(re.escape(member)), body):
                not_member.append(
                    f"{type_name}.{member} — không phải thành viên của {type_name} "
                    f"({types.file_of[type_name].relative_to(root)})"
                )

    if unknown_type:
        r.fail(
            "tham chiếu tới kiểu không có trong dự án và không thuộc thư viện ngoài "
            "(nếu mới là dàn ý, các mục này sẽ đạt sau khi code tồn tại): "
            + ", ".join(sorted(unknown_type)[:10])
        )
    if not_member:
        r.fail(f"{len(not_member)} tham chiếu không phải thành viên của lớp:")
        r.lines.extend(f"   - {x}" for x in not_member[:15])
    if external:
        r.info("bỏ qua tham chiếu thư viện ngoài: " + ", ".join(sorted(external)[:8]))
    if skipped:
        r.info(f"bỏ qua {skipped} mẫu không phải `Lớp.Thành viên` (tên tệp, namespace, chữ Việt).")
    r.info(f"đã kiểm {checked} tham chiếu `Lớp.Thành viên` trong {len(report_files)} tệp báo cáo.")
    return r


# --------------------------------------------------------------------------
# 2. mỗi BR có ít nhất một ca kiểm thử
# --------------------------------------------------------------------------

TEST_METHOD_RE = re.compile(
    r"(?:public|private|internal)\s+(?:async\s+)?(?:Task|void)\s+(\w+)\s*\("
)
TRAIT_BR_RE = re.compile(r'\[Trait\s*\(\s*"BR"\s*,\s*"(BR\d{2})"')


def check_business_rules(root: Path) -> Result:
    r = Result(2, f"BR01–BR{BR_COUNT:02d} mỗi quy tắc có ít nhất một ca kiểm thử")
    test_files = iter_files(root / "tests", ("*.cs",))
    if not test_files:
        r.skip("chưa có tests/*.cs")
        return r

    covered: set[str] = set()
    for path in test_files:
        text = read_text(path)
        for m in TEST_METHOD_RE.finditer(text):
            covered.update(f"BR{b}" for b in re.findall(r"BR(\d{2})", m.group(1)))
        covered.update(TRAIT_BR_RE.findall(text))

    expected = {f"BR{i:02d}" for i in range(1, BR_COUNT + 1)}
    missing = sorted(expected - covered)
    if missing:
        r.fail("chưa có ca kiểm thử cho: " + ", ".join(missing))
        r.info('Quy ước: tên phương thức test chứa mã BR, hoặc [Trait("BR","BR07")].')
    r.info(f"đã phủ {len(expected & covered)}/{len(expected)} quy tắc.")
    return r


# --------------------------------------------------------------------------
# 3. số ca kiểm thử từ .trx — kể cả ca thất bại không có Owner
# --------------------------------------------------------------------------

def _local(tag: str) -> str:
    return tag.rsplit("}", 1)[-1]


def _owners_of(node) -> set[str]:
    """Đọc chủ sở hữu từ cả ba dạng TRX gặp trong thực tế."""
    owners: set[str] = set()
    for child in node.iter():
        tag = _local(child.tag)
        if tag == "Owner":
            name = (child.get("name") or "").strip()
            if name:
                owners.add(name)
        elif tag == "TestCategoryItem":
            cat = (child.get("TestCategory") or "").strip()
            if cat.lower().startswith("owner="):
                owners.add(cat.split("=", 1)[1].strip())
        elif tag == "Property":
            key = value = None
            for sub in child:
                if _local(sub.tag) == "Key":
                    key = (sub.text or "").strip()
                elif _local(sub.tag) == "Value":
                    value = (sub.text or "").strip()
            if key and value and key.lower() in {"owner", "trait"}:
                if value.lower().startswith("owner="):
                    value = value.split("=", 1)[1]
                owners.add(value.strip())
    return owners


def _match_owner(candidates: set[str]) -> str | None:
    for value in candidates:
        for owner in OWNERS:
            if norm(value) == norm(owner) or norm(value).endswith(norm(owner)):
                return owner
    return None


def check_trx(root: Path, strict: bool) -> Result:
    r = Result(3, "Số ca kiểm thử và phân chia, lấy từ .trx")
    trx_files = sorted(
        (p for p in root.rglob("*.trx") if not is_build_artifact(p)),
        key=lambda p: p.stat().st_mtime, reverse=True,
    )
    if not trx_files:
        r.skip("chưa có tệp .trx (chạy dotnet test --logger trx)")
        return r

    trx = trx_files[0]
    try:
        tree = ET.parse(trx)
    except ET.ParseError as exc:
        r.fail(f"không đọc được {trx.relative_to(root)}: {exc}")
        return r

    owner_by_id: dict[str, str] = {}
    owner_by_name: dict[str, str] = {}
    for node in tree.iter():
        if _local(node.tag) != "UnitTest":
            continue
        test_id = node.get("id") or ""
        name = node.get("name") or ""
        owner = _match_owner(_owners_of(node))
        if owner:
            if test_id:
                owner_by_id[test_id] = owner
            if name:
                owner_by_name[name] = owner

    declared_counters = None
    for node in tree.iter():
        if _local(node.tag) == "Counters":
            declared_counters = node
            break

    totals, passed = Counter(), Counter()
    failed_owned: Counter = Counter()
    failed_unowned = 0
    unowned = 0
    for node in tree.iter():
        if _local(node.tag) != "UnitTestResult":
            continue
        outcome = (node.get("outcome") or "").lower()
        owner = owner_by_id.get(node.get("testId") or "")
        if owner is None:
            # Một số ca Theory có testId không khớp UnitTest.id: tra theo tên phương thức.
            name = (node.get("testName") or "").split("(", 1)[0]
            owner = owner_by_name.get(name)
        ok = outcome == "passed"
        if owner is None:
            unowned += 1
            if not ok:
                failed_unowned += 1
            continue
        totals[owner] += 1
        if ok:
            passed[owner] += 1
        else:
            failed_owned[owner] += 1

    total = sum(totals.values())
    summary = ", ".join(f"{o}: {passed[o]}/{totals[o]} đạt" for o in OWNERS if totals[o])
    r.info(f"{trx.relative_to(root)} → tổng {total} ca có Owner; {summary}")

    if declared_counters is not None:
        declared_total = declared_counters.get("total", "?")
        declared_failed = declared_counters.get("failed", "?")
        r.info(f"Counters trong .trx: total={declared_total}, failed={declared_failed}")
        try:
            if int(declared_total) != total + unowned:
                r.fail(
                    f"lệch số ca: Counters total={declared_total} nhưng đếm được "
                    f"{total + unowned} (có Owner {total} + không Owner {unowned})"
                )
        except (TypeError, ValueError):
            pass

    # ca thất bại bị tính bất kể có Owner hay không
    if failed_owned or failed_unowned:
        detail = ", ".join(f"{o}={n}" for o, n in failed_owned.items())
        if failed_unowned:
            detail = (detail + ", " if detail else "") + f"không rõ chủ={failed_unowned}"
        r.fail(f"có ca thất bại ({detail}) — mọi ca thất bại đều chặn, kể cả không có Owner")

    if not totals:
        r.fail('không đọc được thuộc tính Owner trong .trx — thiếu [Trait("Owner", ...)]?')
        return r

    floor_total = TARGET_TESTS if strict else MIN_TESTS
    floor_owner = TARGET_PER_OWNER if strict else MIN_TESTS_PER_OWNER
    level = "mục tiêu" if strict else "nộp"

    if total < floor_total:
        r.fail(f"tổng {total} ca < ngưỡng {level} {floor_total}")
    for owner in OWNERS:
        if passed[owner] < floor_owner:
            r.fail(f"{owner} chỉ có {passed[owner]} ca đạt < ngưỡng {level} {floor_owner}")

    if not strict and (total < TARGET_TESTS or any(passed[o] < TARGET_PER_OWNER for o in OWNERS)):
        r.info(
            f"CẢNH BÁO (không chặn): chưa đạt mục tiêu {TARGET_TESTS} ca / "
            f"{TARGET_PER_OWNER} mỗi người; dùng --strict để biến thành cổng chặn."
        )
    if unowned:
        r.info(f"{unowned} ca không có Trait Owner (vẫn tính vào tổng chặn).")
    return r


# --------------------------------------------------------------------------
# 4. sơ đồ lớp: kiểu, thành viên, và hai đầu của quan hệ
# --------------------------------------------------------------------------

PUML_DECL_RE = re.compile(
    r"^(?:abstract\s+)?(?:class|interface|enum|record|struct)\s+(\"?[A-Za-z_][\w]*\"?)"
)
PUML_MEMBER_RE = re.compile(
    r"^(?:[+\-#~]\s*)?(?:static\s+|abstract\s+|virtual\s+)*([A-Za-z_]\w*)\s*(?:\(|:|=>)"
)
ARROW_RE = re.compile(
    r"(<\|--|<\|\.\.|\*--|o--|-->|<--|\.\.>|<\.\.|--|\.\.)"
)
IDENT_RE = re.compile(r"\b[A-Z][A-Za-z0-9_]*\b")


def parse_puml(text: str) -> tuple[dict[str, list[str]], list[tuple[str, str, int]]]:
    blocks: dict[str, list[str]] = {}
    relations: list[tuple[str, str, int]] = []
    current: str | None = None
    for lineno, raw in enumerate(text.splitlines(), 1):
        line = raw.strip()
        if not line or line.startswith(("'", "@", "!", "skinparam", "note", "title", "legend", "left to right")):
            continue
        m = PUML_DECL_RE.match(line)
        if m:
            name = m.group(1).strip('"')
            blocks.setdefault(name, [])
            current = name if line.rstrip().endswith("{") else None
            continue
        if line.startswith("}"):
            current = None
            continue
        if current:
            mm = PUML_MEMBER_RE.match(line)
            if mm:
                blocks[current].append(mm.group(1))
            continue
        if ARROW_RE.search(line):
            left, _, right = ARROW_RE.split(line, maxsplit=1)
            left_ids = IDENT_RE.findall(left)
            right_ids = IDENT_RE.findall(right)
            if left_ids and right_ids:
                relations.append((left_ids[-1], right_ids[0], lineno))
    return blocks, relations


def check_uml(root: Path, types: TypeIndex) -> Result:
    r = Result(4, "Sơ đồ lớp khớp mã nguồn: kiểu, thành viên và quan hệ")
    puml = root / "diagrams" / "class-diagram.puml"
    if not puml.exists():
        r.skip("chưa có diagrams/class-diagram.puml")
        return r
    if not len(types):
        r.skip("chưa có mã nguồn trong src/")
        return r

    blocks, relations = parse_puml(read_text(puml))
    in_diagram = set(blocks)
    ignore_file = root / "diagrams" / "class-diagram.ignore"
    ignored = {
        ln.strip() for ln in read_text(ignore_file).splitlines()
        if ln.strip() and not ln.strip().startswith("#")
    } if ignore_file.exists() else set()
    member_ignore_file = root / "diagrams" / "class-diagram.ignore-members"
    ignored_members = {
        ln.strip() for ln in read_text(member_ignore_file).splitlines()
        if ln.strip() and not ln.strip().startswith("#")
    } if member_ignore_file.exists() else set()

    source_types = set(types)
    missing_in_diagram = sorted(source_types - in_diagram - ignored)
    stale_in_diagram = sorted(in_diagram - source_types)
    if missing_in_diagram:
        r.fail("có trong mã nhưng thiếu trong sơ đồ: " + ", ".join(missing_in_diagram[:20]))
    if stale_in_diagram:
        r.fail("có trong sơ đồ nhưng không còn trong mã: " + ", ".join(stale_in_diagram[:20]))

    missing_members: list[str] = []
    for cls, members in blocks.items():
        body = types.body_of.get(cls)
        if body is None:
            continue
        for member in members:
            if f"{cls}.{member}" in ignored_members:
                continue
            if not re.search(MEMBER_DECL.format(re.escape(member)), body):
                missing_members.append(f"{cls}.{member}")
    if missing_members:
        r.fail(
            f"{len(missing_members)} thành viên trong sơ đồ không có trong mã: "
            + ", ".join(missing_members[:12])
        )

    known = in_diagram | source_types
    bad_ends = [
        f"dòng {ln}: {a} → {b}" for a, b, ln in relations
        if a not in known or b not in known
    ]
    if bad_ends:
        r.fail(f"{len(bad_ends)} quan hệ trỏ tới kiểu không tồn tại:")
        r.lines.extend(f"   - {x}" for x in bad_ends[:10])

    if ignored:
        r.info(f"bỏ qua {len(ignored)} kiểu theo class-diagram.ignore")
    r.info(
        f"sơ đồ {len(in_diagram)} kiểu / {sum(len(v) for v in blocks.values())} thành viên / "
        f"{len(relations)} quan hệ; mã nguồn {len(source_types)} kiểu."
    )
    return r


# --------------------------------------------------------------------------
# 5. Core không phụ thuộc trình bày
# --------------------------------------------------------------------------

def check_core_independence(root: Path) -> Result:
    r = Result(5, "GraphLab.Core không phụ thuộc Avalonia hay tầng trình bày")
    core = root / "src" / "GraphLab.Core"
    if not core.exists():
        r.skip("chưa có src/GraphLab.Core")
        return r

    forbidden = ("avalonia", "graphlab.app", "communitytoolkit.mvvm")
    hits: list[str] = []
    for path in iter_files(core, ("*.cs", "*.csproj")):
        raw = read_text(path)
        # Chú thích không phải phụ thuộc: một câu như "Core không phụ thuộc Avalonia"
        # sẽ bị bắt oan nếu quét nguyên văn.
        text = strip_code(raw) if path.suffix == ".cs" else raw
        for lineno, line in enumerate(text.splitlines(), 1):
            lowered = line.lower()
            if any(token in lowered for token in forbidden):
                hits.append(f"{path.relative_to(root)}:{lineno}: {line.strip()[:100]}")
    if hits:
        r.fail("tìm thấy phụ thuộc tầng trình bày trong Core:")
        r.lines.extend(f"   - {h}" for h in hits[:10])
    else:
        r.info("Core sạch: không Avalonia, không GraphLab.App, không CommunityToolkit.Mvvm.")
    return r


# --------------------------------------------------------------------------
# 6. không có đường dẫn tuyệt đối
# --------------------------------------------------------------------------

ABS_PATH_RE = re.compile(r"""(?:"|')([A-Za-z]:[\\/]|/(?:home|Users|root|mnt)/)""")


def check_absolute_paths(root: Path) -> Result:
    r = Result(6, "Không có đường dẫn tuyệt đối trong src/")
    src = root / "src"
    if not src.exists():
        r.skip("chưa có src/")
        return r

    hits: list[str] = []
    for path in iter_files(src, ("*.cs", "*.json", "*.xaml", "*.axaml", "*.csproj")):
        for lineno, line in enumerate(read_text(path).splitlines(), 1):
            if ABS_PATH_RE.search(line):
                hits.append(f"{path.relative_to(root)}:{lineno}: {line.strip()[:100]}")
    if hits:
        r.fail("phát hiện đường dẫn tuyệt đối:")
        r.lines.extend(f"   - {h}" for h in hits[:10])
    else:
        r.info("không có đường dẫn tuyệt đối.")
    return r


# --------------------------------------------------------------------------
# 7. số commit theo tác giả
# --------------------------------------------------------------------------

def check_git(root: Path) -> Result:
    r = Result(7, f"Git: ≥{MIN_COMMITS_PER_OWNER} commit/người, ≥{MIN_COMMITS_TOTAL} tổng")
    if not (root / ".git").exists():
        r.skip("chưa khởi tạo git")
        return r
    try:
        out = subprocess.run(
            ["git", "-C", str(root), "log", "--no-merges", "--format=%an"],
            capture_output=True, text=True, encoding="utf-8", errors="replace", timeout=60,
        )
    except (OSError, subprocess.SubprocessError) as exc:
        r.fail(f"không chạy được git: {exc}")
        return r
    if out.returncode != 0:
        blob = (out.stderr or "") + (out.stdout or "")
        if "does not have any commits yet" in blob or "does not have any commits" in blob:
            r.skip("repo đã khởi tạo nhưng chưa có commit nào (chưa phải lỗi)")
        else:
            r.fail(f"git log lỗi: {out.stderr.strip()[:200]}")
        return r

    counts = Counter(a.strip() for a in out.stdout.splitlines() if a.strip())
    total = sum(counts.values())
    r.info("phân bố: " + ", ".join(f"{a}={n}" for a, n in counts.most_common(6)))
    if total < MIN_COMMITS_TOTAL:
        r.fail(f"tổng {total} commit < {MIN_COMMITS_TOTAL}")
    top_two = [n for _, n in counts.most_common(2)]
    if len(top_two) < 2 or min(top_two) < MIN_COMMITS_PER_OWNER:
        r.fail(
            f"hai tác giả đóng góp nhiều nhất chỉ có {top_two}; "
            f"cần ≥{MIN_COMMITS_PER_OWNER} mỗi người"
        )
    return r


# --------------------------------------------------------------------------
# 8. ảnh được tham chiếu tồn tại
# --------------------------------------------------------------------------

IMG_RE = re.compile(r"!\[[^\]]*\]\(([^)\s]+)")


def check_figures(root: Path) -> Result:
    r = Result(8, "Mọi ảnh được tham chiếu trong báo cáo tồn tại")
    report_files = iter_files(root / "report", ("*.md",))
    if not report_files:
        r.skip("chưa có report/*.md")
        return r

    missing: list[str] = []
    total = 0
    for md in report_files:
        for raw in IMG_RE.findall(read_text(md)):
            if raw.startswith(("http://", "https://", "data:")):
                continue
            total += 1
            candidate = (md.parent / raw).resolve()
            if not candidate.exists():
                candidate = (root / raw).resolve()
            if not candidate.exists():
                missing.append(f"{md.relative_to(root)} → {raw}")
    if missing:
        r.fail(f"{len(missing)} ảnh không tìm thấy:")
        r.lines.extend(f"   - {m}" for m in missing[:10])
    r.info(f"đã kiểm {total} tham chiếu ảnh.")
    return r


# --------------------------------------------------------------------------
# điều phối
# --------------------------------------------------------------------------

def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description="Kiểm minh chứng báo cáo GraphLab.")
    parser.add_argument(
        "--strict", action="store_true",
        help="tính SKIP là FAIL và nâng ngưỡng test lên mục tiêu 28 ca / 14 mỗi người",
    )
    parser.add_argument("--root", default=None, help="thư mục gốc repo (mặc định: cha của scripts/)")
    args = parser.parse_args(argv)

    root = Path(args.root).resolve() if args.root else Path(__file__).resolve().parent.parent
    types = build_type_index(root / "src" / "GraphLab.Core", root / "src" / "GraphLab.App")

    results = [
        check_usecase_entry_points(root, types),
        check_business_rules(root),
        check_trx(root, args.strict),
        check_uml(root, types),
        check_core_independence(root),
        check_absolute_paths(root),
        check_git(root),
        check_figures(root),
    ]

    print(f"Kiểm minh chứng — {root}  ({'STRICT' if args.strict else 'nộp'})")
    print("=" * 72)
    for res in results:
        print(f"[{res.status}] {res.index}. {res.title}")
        for line in res.lines:
            print(f"        {line}")
        if res.status == SKIP and res.note:
            print(f"        (bỏ qua: {res.note})")
        print()

    fails = sum(1 for r in results if r.status == FAIL)
    skips = sum(1 for r in results if r.status == SKIP)
    passes = len(results) - fails - skips
    print("=" * 72)
    print(f"Tổng: {passes} PASS · {fails} FAIL · {skips} SKIP")
    print(
        f"Ngưỡng: test {'28/14 (mục tiêu)' if args.strict else '20/10 (nộp)'} · "
        f"commit 20/10 · BR {BR_COUNT} · 8 cổng"
    )

    if fails or (args.strict and skips):
        print("KẾT LUẬN: KHÔNG ĐẠT")
        return 1
    print("KẾT LUẬN: ĐẠT")
    return 0


if __name__ == "__main__":
    try:
        sys.stdout.reconfigure(encoding="utf-8")  # type: ignore[attr-defined]
    except (AttributeError, OSError):
        pass
    sys.exit(main())
