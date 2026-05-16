#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")/../../smartdesk-api"
dotnet run --project src/SmartDesk.Api --no-launch-profile --urls http://localhost:5000
