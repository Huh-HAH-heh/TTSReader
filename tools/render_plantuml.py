#!/usr/bin/env python3
"""Render every PlantUML .puml file to PNG and SVG using a PlantUML server.

No third-party Python packages are required.
Run from the repository root:
    py tools/render_plantuml.py
"""

from __future__ import annotations

import argparse
import base64
import os
import sys
import zlib
from pathlib import Path
from urllib.error import HTTPError, URLError
from urllib.request import Request, urlopen


REPO_ROOT = Path(__file__).resolve().parent.parent
DEFAULT_INPUT = REPO_ROOT / "documentation" / "diagrams"
DEFAULT_OUTPUT = DEFAULT_INPUT / "rendered"
DEFAULT_SERVER = "https://www.plantuml.com/plantuml"
USER_AGENT = "TTSReader-PlantUML-Renderer/1.0"
PNG_SIGNATURE = b"\x89PNG\r\n\x1a\n"

BASE64_TO_PLANTUML = bytes.maketrans(
    b"ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/",
    b"0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz-_",
)


def encode_plantuml(source: str) -> str:
    """Encode UTF-8 PlantUML source in the URL-safe PlantUML format."""
    # zlib.compress() adds a 2-byte zlib header and a 4-byte checksum.
    # PlantUML expects the raw DEFLATE stream between those parts.
    compressed = zlib.compress(source.encode("utf-8"))[2:-4]

    encoded = base64.b64encode(compressed).translate(BASE64_TO_PLANTUML)
    return encoded.rstrip(b"=").decode("ascii")


def render_diagram(
    source: str,
    output_format: str,
    server: str,
    timeout: int,
) -> bytes:
    token = encode_plantuml(source)
    url = f"{server.rstrip('/')}/{output_format}/{token}"

    request = Request(
        url,
        headers={
            "User-Agent": USER_AGENT,
            "Accept": "image/png" if output_format == "png" else "image/svg+xml",
        },
    )

    try:
        with urlopen(request, timeout=timeout) as response:
            payload = response.read()
            content_type = response.headers.get("Content-Type", "").lower()
    except HTTPError as exc:
        details = exc.read().decode("utf-8", errors="replace")
        raise RuntimeError(
            f"PlantUML returned HTTP {exc.code}: {details[:1000]}"
        ) from exc
    except URLError as exc:
        raise RuntimeError(f"Cannot connect to PlantUML server: {exc.reason}") from exc

    if output_format == "png":
        if not payload.startswith(PNG_SIGNATURE):
            preview = payload[:300].decode("utf-8", errors="replace")
            raise RuntimeError(
                f"Server did not return PNG (Content-Type: {content_type}). "
                f"Response: {preview}"
            )
    else:
        # PlantUML may include an XML declaration or start directly with <svg.
        if b"<svg" not in payload[:4096].lower():
            preview = payload[:300].decode("utf-8", errors="replace")
            raise RuntimeError(
                f"Server did not return SVG (Content-Type: {content_type}). "
                f"Response: {preview}"
            )

    return payload


def collect_files(input_path: Path) -> tuple[list[Path], Path]:
    if input_path.is_file():
        if input_path.suffix.lower() != ".puml":
            raise ValueError(f"Input file must have .puml extension: {input_path}")
        return [input_path], input_path.parent

    if not input_path.is_dir():
        raise FileNotFoundError(f"Input path does not exist: {input_path}")

    files = sorted(
        path for path in input_path.rglob("*.puml")
        if path.is_file()
    )
    return files, input_path


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(
        description="Generate SVG and PNG files from PlantUML source files."
    )
    parser.add_argument(
        "--input",
        type=Path,
        default=DEFAULT_INPUT,
        help=f"PUML file or directory (default: {DEFAULT_INPUT})",
    )
    parser.add_argument(
        "--output",
        type=Path,
        default=DEFAULT_OUTPUT,
        help=f"Output directory (default: {DEFAULT_OUTPUT})",
    )
    parser.add_argument(
        "--server",
        default=os.getenv("PLANTUML_SERVER", DEFAULT_SERVER),
        help="Server base URL; can also be set with PLANTUML_SERVER.",
    )
    parser.add_argument(
        "--formats",
        nargs="+",
        choices=("png", "svg"),
        default=("png", "svg"),
        help="Formats to generate (default: png svg).",
    )
    parser.add_argument(
        "--timeout",
        type=int,
        default=60,
        help="HTTP timeout in seconds (default: 60).",
    )
    return parser.parse_args()


def main() -> int:
    args = parse_args()

    try:
        files, relative_root = collect_files(args.input.resolve())
    except (ValueError, FileNotFoundError) as exc:
        print(f"ERROR: {exc}", file=sys.stderr)
        return 2

    if not files:
        print(f"No .puml files found in: {args.input}")
        return 1

    args.output.mkdir(parents=True, exist_ok=True)

    succeeded = 0
    failed = 0

    for source_path in files:
        relative_path = source_path.relative_to(relative_root)
        output_base = (args.output / relative_path).with_suffix("")
        output_base.parent.mkdir(parents=True, exist_ok=True)

        try:
            source = source_path.read_text(encoding="utf-8-sig")
        except OSError as exc:
            failed += 1
            print(f"FAIL {relative_path}: cannot read file: {exc}")
            continue

        if not source.strip():
            failed += 1
            print(f"FAIL {relative_path}: file is empty")
            continue

        for output_format in args.formats:
            target = output_base.with_name(output_base.name + f".{output_format}")
            try:
                payload = render_diagram(
                    source=source,
                    output_format=output_format,
                    server=args.server,
                    timeout=args.timeout,
                )
                target.write_bytes(payload)
                succeeded += 1
                print(f"OK   {relative_path} -> {target}")
            except (RuntimeError, OSError, ValueError) as exc:
                failed += 1
                print(f"FAIL {relative_path} [{output_format}]: {exc}")

    print()
    print(f"Finished: {succeeded} generated, {failed} failed.")
    print(f"Output directory: {args.output.resolve()}")
    return 0 if failed == 0 else 1


if __name__ == "__main__":
    raise SystemExit(main())
