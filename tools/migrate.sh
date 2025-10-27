#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
API_DIR="$ROOT_DIR/apps/api"

pushd "$API_DIR" >/dev/null

dotnet ef database update \
  --project src/OnlineLessons.Infrastructure \
  --startup-project src/OnlineLessons.Api

popd >/dev/null
