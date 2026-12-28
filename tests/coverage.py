#!/usr/bin/env python3
import os
import re
import subprocess
import sys
import tempfile
import xml.etree.ElementTree as ElementTree
from collections import defaultdict
from pathlib import Path

LINE_TARGET = 95.0
BRANCH_TARGET = 90.0
LEAST_COVERED = 15
ROOT = Path(__file__).resolve().parent.parent
PROJECT = ROOT / "tests" / "GameHub.Shared.Tests"
SHARED = "Assets/Shared/"


def collect(folder):
    command = ["dotnet", "test", str(PROJECT), "--collect", "XPlat Code Coverage",
               "--settings", str(PROJECT / "coverage.runsettings"), "--results-directory", folder]
    if subprocess.run(command, check=False).returncode != 0:
        print("::warning::Some shared tests failed, the coverage may be incomplete")

    return next(Path(folder).rglob("coverage.cobertura.xml"), None)


def read(report):
    tree = ElementTree.parse(report).getroot()
    sources = [source.text or "" for source in tree.iter("source")]
    files = defaultdict(dict)
    for item in tree.iter("class"):
        path = item.get("filename").replace("\\", "/")
        if SHARED not in path:
            path = next((full for full in (f"{source}/{path}" for source in sources) if SHARED in full), "")
        if not path:
            continue

        lines = files[path.split(SHARED, 1)[1].lstrip("/")]
        for line in item.iterfind("lines/line"):
            covered, total = map(int, re.search(r"\((\d+)/(\d+)\)", line.get("condition-coverage", "(0/0)")).groups())
            number = int(line.get("number"))
            hit, best, most = lines.get(number, (False, 0, 0))
            lines[number] = (hit or int(line.get("hits")) > 0, max(best, covered), max(most, total))

    return files


def total(files):
    lines = [line for file in files for line in file.values()]
    return sum(hit for hit, _, _ in lines), len(lines), sum(line[1] for line in lines), sum(line[2] for line in lines)


def percent(covered, count):
    return 100.0 * covered / count if count else 100.0


def row(name, counts):
    lines, line_count, branches, branch_count = counts
    return f"| {name} | {percent(lines, line_count):.1f}% | {percent(branches, branch_count):.1f}% | {line_count - lines} |"


def table(title, rows):
    return [f"| {title} | Lines | Branches | Lines missed |", "| --- | ---: | ---: | ---: |", *rows, ""]


def main():
    with tempfile.TemporaryDirectory() as folder:
        report = Path(sys.argv[1]) if len(sys.argv) > 1 else collect(folder)
        if report is None or not report.exists():
            print("::warning::No coverage report was produced")
            return

        files = read(report)

    if not files:
        print("::warning::The coverage report has no shared file")
        return

    areas = defaultdict(list)
    for path, lines in files.items():
        areas[path.split("/")[0]].append(lines)

    everything = total(files.values())
    least = sorted(files, key=lambda path: total([files[path]])[0] - total([files[path]])[1])[:LEAST_COVERED]
    least = [path for path in least if total([files[path]])[0] < total([files[path]])[1]]
    summary = ["## Shared code coverage", ""]
    summary += table("Area", [row("**All**", everything)] + [row(area, total(areas[area])) for area in sorted(areas)])
    if least:
        summary += ["### Files with the most missed lines", ""]
        summary += table("File", [row(f"`{path}`", total([files[path]])) for path in least])

    text = "\n".join(summary)
    print(text)
    if "GITHUB_STEP_SUMMARY" in os.environ:
        with open(os.environ["GITHUB_STEP_SUMMARY"], "a", encoding="utf-8") as output:
            output.write(text)

    for name, value, target in (("Line", percent(*everything[:2]), LINE_TARGET), ("Branch", percent(*everything[2:]), BRANCH_TARGET)):
        if value < target:
            print(f"::warning::{name} coverage of the shared code is {value:.1f}%, below the target of {target:.0f}%")


if __name__ == "__main__":
    main()
