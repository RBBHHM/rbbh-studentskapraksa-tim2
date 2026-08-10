#!/bin/bash

# Pokreni Keycloak u pozadini
/opt/keycloak/bin/kc.sh start-dev &
KC_PID=$!

echo ">>> Čekam 20s da se Keycloak inicijalizira..."
sleep 20

echo ">>> Pokušavam isključiti SSL za master realm..."
for i in $(seq 1 10); do
  /opt/keycloak/bin/kcadm.sh config credentials \
    --server http://localhost:8080 \
    --realm master \
    --user "${KC_BOOTSTRAP_ADMIN_USERNAME:-admin}" \
    --password "${KC_BOOTSTRAP_ADMIN_PASSWORD:-admin}" 2>/dev/null && break
  echo ">>> Pokušaj $i nije uspio, čekam još 5s..."
  sleep 5
done

/opt/keycloak/bin/kcadm.sh update realms/master -s sslRequired=none
echo ">>> SSL isključen za master realm. Keycloak je spreman na http://localhost:8080"

wait $KC_PID
