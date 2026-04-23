#!/usr/bin/env bash
set -euo pipefail

if [[ -z "${KEYCLOAK_CASHFLOW_TEST_PASSWORD:-}" ]]; then
  echo "Set KEYCLOAK_CASHFLOW_TEST_PASSWORD in your OS environment before running keycloak-bootstrap."
  exit 1
fi

ready=0
for i in $(seq 1 30); do
  if /opt/keycloak/bin/kcadm.sh config credentials \
    --server http://keycloak:8080 \
    --realm master \
    --user "$KEYCLOAK_ADMIN" \
    --password "$KEYCLOAK_ADMIN_PASSWORD" >/dev/null 2>&1; then
    ready=1
    break
  fi

  echo "Waiting for Keycloak... $i/30"
  sleep 5
done

if [[ "$ready" != "1" ]]; then
  echo "Keycloak did not become ready in time."
  exit 1
fi

/opt/keycloak/bin/kcadm.sh config credentials \
  --server http://keycloak:8080 \
  --realm master \
  --user "$KEYCLOAK_ADMIN" \
  --password "$KEYCLOAK_ADMIN_PASSWORD" >/dev/null

if ! /opt/keycloak/bin/kcadm.sh get realms/cashflow >/dev/null 2>&1; then
  /opt/keycloak/bin/kcadm.sh create realms -s realm=cashflow -s enabled=true >/dev/null
fi

swagger_client_id=$(
  /opt/keycloak/bin/kcadm.sh get clients -r cashflow -q clientId="$CASHFLOW_API_SWAGGER__OAUTHCLIENTID" --fields id --format csv --noquotes 2>/dev/null || true
)
cat > /tmp/swagger-client.json <<EOF
{
  "clientId": "$CASHFLOW_API_SWAGGER__OAUTHCLIENTID",
  "enabled": true,
  "publicClient": true,
  "standardFlowEnabled": true,
  "directAccessGrantsEnabled": false,
  "redirectUris": ["http://localhost:5000/swagger/oauth2-redirect.html"],
  "webOrigins": ["http://localhost:5000"],
  "protocol": "openid-connect"
}
EOF
if [[ -n "$swagger_client_id" ]]; then
  /opt/keycloak/bin/kcadm.sh update "clients/$swagger_client_id" -r cashflow -f /tmp/swagger-client.json >/dev/null
else
  /opt/keycloak/bin/kcadm.sh create clients -r cashflow -f /tmp/swagger-client.json >/dev/null
fi

api_client_id=$(
  /opt/keycloak/bin/kcadm.sh get clients -r cashflow -q clientId="$CASHFLOW_API_KEYCLOAK_CLIENT_ID" --fields id --format csv --noquotes 2>/dev/null || true
)
cat > /tmp/api-client.json <<EOF
{
  "clientId": "$CASHFLOW_API_KEYCLOAK_CLIENT_ID",
  "enabled": true,
  "publicClient": false,
  "secret": "$CASHFLOW_API_KEYCLOAK_CLIENT_SECRET",
  "standardFlowEnabled": false,
  "directAccessGrantsEnabled": true,
  "serviceAccountsEnabled": true,
  "protocol": "openid-connect"
}
EOF
if [[ -n "$api_client_id" ]]; then
  /opt/keycloak/bin/kcadm.sh update "clients/$api_client_id" -r cashflow -f /tmp/api-client.json >/dev/null
else
  /opt/keycloak/bin/kcadm.sh create clients -r cashflow -f /tmp/api-client.json >/dev/null
fi

worker_client_id=$(
  /opt/keycloak/bin/kcadm.sh get clients -r cashflow -q clientId="$CASHFLOW_WORKER_KEYCLOAK_CLIENT_ID" --fields id --format csv --noquotes 2>/dev/null || true
)
cat > /tmp/worker-client.json <<EOF
{
  "clientId": "$CASHFLOW_WORKER_KEYCLOAK_CLIENT_ID",
  "enabled": true,
  "publicClient": false,
  "secret": "$CASHFLOW_WORKER_KEYCLOAK_CLIENT_SECRET",
  "standardFlowEnabled": false,
  "directAccessGrantsEnabled": true,
  "serviceAccountsEnabled": true,
  "protocol": "openid-connect"
}
EOF
if [[ -n "$worker_client_id" ]]; then
  /opt/keycloak/bin/kcadm.sh update "clients/$worker_client_id" -r cashflow -f /tmp/worker-client.json >/dev/null
else
  /opt/keycloak/bin/kcadm.sh create clients -r cashflow -f /tmp/worker-client.json >/dev/null
fi

user_id=$(
  /opt/keycloak/bin/kcadm.sh get users -r cashflow -q username="$KEYCLOAK_CASHFLOW_TEST_USERNAME" --fields id --format csv --noquotes 2>/dev/null || true
)
if [[ -z "$user_id" ]]; then
  /opt/keycloak/bin/kcadm.sh create users -r cashflow -s username="$KEYCLOAK_CASHFLOW_TEST_USERNAME" -s enabled=true >/dev/null
  user_id=$(
    /opt/keycloak/bin/kcadm.sh get users -r cashflow -q username="$KEYCLOAK_CASHFLOW_TEST_USERNAME" --fields id --format csv --noquotes
  )
fi

/opt/keycloak/bin/kcadm.sh set-password -r cashflow --userid "$user_id" --new-password "$KEYCLOAK_CASHFLOW_TEST_PASSWORD" >/dev/null

echo "Provisioned realm=cashflow swagger-client=$CASHFLOW_API_SWAGGER__OAUTHCLIENTID api-client=$CASHFLOW_API_KEYCLOAK_CLIENT_ID worker-client=$CASHFLOW_WORKER_KEYCLOAK_CLIENT_ID user=$KEYCLOAK_CASHFLOW_TEST_USERNAME"
