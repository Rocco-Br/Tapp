#!/bin/sh
cd "$(dirname "$0")/../.."
# Network steps may fail, so the app still starts after a reboot without internet.
# shortcut: images are :latest, so a new compose.yaml can run against the previous images until CI has published; tag by commit if that bites.
git pull -q --ff-only || true
docker compose pull -q api web || true
docker compose up -d --no-build --remove-orphans && docker image prune -f > /dev/null
