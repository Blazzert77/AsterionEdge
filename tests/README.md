# Tests
- `dotnet run --project tests -- Mappings/4.10.json` et `dotnet run --project tests-controls` : lancés par `scripts/build.ps1`.
- `cockpit-ui.test.cjs`, `protocol.test.cjs` : Companion lancé avec `--simulate --data <dossier de test>`.
- `telemetry-e2e.test.cjs` : `mock/fake-game.cjs` lancé avec `SC_PROTO=<sdk>/crates/sc-telemetry-proto/proto`, un processus nommé StarCitizen, `SC_ATTRIBUTES=<profil de test>/attributes.xml`. Ne jamais l’utiliser avec le vrai profil : le test réécrit ce fichier.
- `tablet.test.cjs` : Companion lancé avec `--simulate`, accès réseau coupé au départ, `ws` dans NODE_PATH.
