#!/usr/bin/env bash
set -euo pipefail

frontend="http://127.0.0.1:${FRONTEND_PORT:-3000}"
api="http://127.0.0.1:${API_PORT:-5000}"

page=$(curl --fail --silent --show-error --max-time 10 "$frontend/")
[[ "$page" == *"Read our docs"* ]]
asset=$(printf '%s\n' "$page" | sed -n 's|.*href="\(/_next/static/[^"]*\.css\)".*|\1|p')
[[ -n "$asset" ]]
curl --fail --silent --show-error --max-time 10 "$frontend$asset" > /dev/null
curl --fail --silent --show-error --max-time 10 "$frontend/next.svg" > /dev/null
curl --fail --silent --show-error --max-time 10 "$api/health" > /dev/null
curl --fail --silent --show-error --max-time 10 "$api/weatherforecast" > /dev/null
# This endpoint opens an authenticated connection and executes SELECT 1.
[[ "$(curl --fail --silent --show-error --max-time 10 "$api/health/ready")" == "Healthy" ]]

for service in api frontend; do
  uid=$(docker compose exec -T "$service" id -u < /dev/null)
  [[ "$uid" =~ ^[1-9][0-9]*$ ]]
  printf '%s runs as UID %s\n' "$service" "$uid"
done

printf 'Frontend, API and PostgreSQL smoke test passed.\n'
