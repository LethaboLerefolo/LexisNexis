#!/usr/bin/env python3
"""
normalize.py

Reads a local CSV file of raw content records and normalizes each row into
the ContentItem shape used by the Content Metadata Manager API. Writes the
result to a single JSON file.

This script does NOT call the API. It only reads a file and writes a file.
See SOLUTION.md for how the output would be imported through the API.

Usage:
    python3 normalize.py --input sample_input.csv --output normalized_output.json
"""

import argparse
import csv
import json
import sys

ALLOWED_LANGUAGES = {"en", "fr"}
ALLOWED_STATUSES = {"draft", "published", "archived"}
DEFAULT_STATUS = "draft"
DEFAULT_LANGUAGE = "en"


def normalize_language(value):
    value = (value or "").strip().lower()
    return value if value in ALLOWED_LANGUAGES else DEFAULT_LANGUAGE


def normalize_status(value):
    value = (value or "").strip().lower()
    return value if value in ALLOWED_STATUSES else DEFAULT_STATUS


def normalize_tags(value):
    if not value:
        return []
    return [tag.strip() for tag in value.split(";") if tag.strip()]


def normalize_published_at(value):
    value = (value or "").strip()
    if not value:
        return None
    # Sample input uses YYYY-MM-DD. Turn it into a full ISO timestamp.
    return f"{value}T00:00:00Z"


def normalize_row(row):
    """Maps one raw CSV row into the ContentItem shape. Returns None if invalid."""
    external_id = (row.get("external_id") or "").strip()
    title = (row.get("title") or "").strip()

    if not external_id or not title:
        print(f"Warning: skipping row with missing externalId or title: {row}", file=sys.stderr)
        return None

    return {
        "externalId": external_id,
        "title": title,
        "language": normalize_language(row.get("lang")),
        "status": normalize_status(row.get("status")),
        "tags": normalize_tags(row.get("tags")),
        "publishedAt": normalize_published_at(row.get("published_date")),
        "body": (row.get("content") or "").strip(),
    }


def deduplicate_by_external_id(items):
    """
    If the same externalId appears more than once, keep the last occurrence.
    A dict keyed by externalId naturally does this: later rows overwrite
    earlier ones with the same key, and dict insertion order is preserved.
    """
    by_external_id = {}
    for item in items:
        by_external_id[item["externalId"]] = item
    return list(by_external_id.values())


def main():
    parser = argparse.ArgumentParser(description="Normalize a CSV file into ContentItem JSON.")
    parser.add_argument("--input", required=True, help="Path to the input CSV file.")
    parser.add_argument("--output", required=True, help="Path to write the normalized JSON output.")
    args = parser.parse_args()

    with open(args.input, "r", encoding="utf-8", newline="") as f:
        rows = list(csv.DictReader(f))

    print(f"Read {len(rows)} row(s) from '{args.input}'.")

    items = [normalize_row(row) for row in rows]
    items = [item for item in items if item is not None]

    deduplicated = deduplicate_by_external_id(items)

    with open(args.output, "w", encoding="utf-8") as f:
        json.dump(deduplicated, f, indent=2, ensure_ascii=False)

    skipped = len(rows) - len(items)
    duplicates = len(items) - len(deduplicated)
    print(f"Wrote {len(deduplicated)} normalized item(s) to '{args.output}'.")
    print(f"Skipped {skipped} invalid row(s). Merged {duplicates} duplicate externalId row(s) (kept latest).")


if __name__ == "__main__":
    main()
