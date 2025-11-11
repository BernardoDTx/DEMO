# Keycloak mapper

## Quick start (example)

Add a connection to Ditto (replace the `<client-secret>` with the correct value):

```
{
  "id": "37d48056-cb7f-4d8b-a772-188d341b7080",
  "name": "Keycloak mapping",
  "connectionType": "http-push",
  "connectionStatus": "open",
  "uri": "https://keycloak1.cogz.online:443",
  "sources": [],
  "targets": [
    {
      "address": "POST:/realms/r2u/resource-server/Resource-Server/resource",
      "topics": [
        "_/_/things/twin/events?filter=eq(_revision,1)"
      ],
      "authorizationContext": [
        "keycloak:superadmin"
      ],
      "headerMapping": {
        "content-type": "application/json"
      },
      "payloadMapping": [
        "toKeycloak"
      ]
    }
  ],
  "clientCount": 1,
  "failoverEnabled": true,
  "validateCertificates": true,
  "processorPoolSize": 1,
  "specificConfig": {
    "parallelism": "1"
  },
  "mappingDefinitions": {
    "toKeycloak": {
      "mappingEngine": "JavaScript",
      "options": {
        "outgoingScript": "const { dittoToKeycloak } = require('keycloak'); mapFromDittoProtocolMsg = dittoToKeycloak"
      }
    }
  },
  "credentials": {
    "type": "oauth-client-credentials",
    "tokenEndpoint": "https://keycloak1.cogz.online:443/realms/r2u/protocol/openid-connect/token",
    "clientId": "DigitalTwinService",
    "clientSecret": <client-secret>,
    "requestedScopes": "openid",
    "audience": null
  },
  "tags": []
}
```
