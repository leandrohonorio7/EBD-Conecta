#!/bin/bash
set -euo pipefail

API_URL="http://127.0.0.1:8080/api/v1/auth/login"

login_test() {
  local email="$1"
  local password="$2"
  local correlation_id="00000000-0000-0000-0000-000000000001"
  local device_id="00000000-0000-0000-0000-000000000002"

  local response
  response=$(curl --silent --show-error \
    --header 'Content-Type: application/json' \
    --header "X-Correlation-Id: $correlation_id" \
    --header "X-Device-Id: $device_id" \
    --header 'X-Client-Version: 1.0.0' \
    --header 'X-Platform: web' \
    --data "{\"email\":\"$email\",\"password\":\"$password\"}" \
    "$API_URL")

  jq -r '{email:$email,status:(.status // 200),detail:(.detail // null),code:(.code // null),name:.user.displayName,role:.user.memberships[0].role,church:.user.memberships[0].churchName}' \
    --arg email "$email" <<<"$response"
}

login_test "admin@ebdconecta.local" "EBD@Admin2026!"
login_test "professor@ebdconecta.local" "EBD@Prof2026!"
login_test "lucas@ebdconecta.local" "EBD@Aluno2026!"
