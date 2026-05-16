#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")/../../smartdesk-ai"
if [ -x ".venv/bin/uvicorn" ]; then
  .venv/bin/uvicorn app.main:app --host 0.0.0.0 --port 8000
else
  uvicorn app.main:app --host 0.0.0.0 --port 8000
fi
