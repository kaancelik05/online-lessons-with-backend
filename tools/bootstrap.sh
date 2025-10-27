#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"

pushd "$ROOT_DIR" >/dev/null

echo "[bootstrap] pnpm bağımlılıkları yükleniyor..."
corepack enable pnpm >/dev/null 2>&1 || true
pnpm install

if command -v pnpm >/dev/null; then
  echo "[bootstrap] Playwright bağımlılıkları yükleniyor..."
  pnpm exec playwright install --with-deps || true
fi

echo "[bootstrap] .NET projeleri restore ediliyor..."
dotnet restore apps/api/OnlineLessons.sln

popd >/dev/null

echo "[bootstrap] tamamlandı."
