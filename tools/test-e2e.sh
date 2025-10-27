#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"

pushd "$ROOT_DIR" >/dev/null

if ! pnpm --version >/dev/null 2>&1; then
  echo "pnpm bulunamadı. corepack enable pnpm çalıştırmayı deneyin." >&2
  exit 1
fi

pnpm nx e2e web-e2e "${@}" || {
  echo "E2E testleri başarısız oldu" >&2
  exit 1
}

popd >/dev/null
