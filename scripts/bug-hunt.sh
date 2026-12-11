#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT"

DOTNET_BIN="${DOTNET_BIN:-$(command -v dotnet 2>/dev/null || true)}"
if [ -z "$DOTNET_BIN" ] && [ -n "${DOTNET_ROOT:-}" ] && [ -x "$DOTNET_ROOT/dotnet" ]; then
  DOTNET_BIN="$DOTNET_ROOT/dotnet"
fi
if [ -z "$DOTNET_BIN" ] && [ -x "$HOME/.dotnet/dotnet" ]; then
  DOTNET_BIN="$HOME/.dotnet/dotnet"
fi
if [ -z "$DOTNET_BIN" ] && [ -x "/usr/share/dotnet/dotnet" ]; then
  DOTNET_BIN="/usr/share/dotnet/dotnet"
fi
if [ -z "$DOTNET_BIN" ]; then
  echo "dotnet SDK not found. Install .NET 8 SDK or set DOTNET_BIN." >&2
  exit 2
fi
export DOTNET_BIN

exec "$DOTNET_BIN" run --project "$ROOT/tools/BugHunt/BugHunt.csproj" -c Release -- "$@"
