#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")/../../smartdesk-web"
npm run dev
