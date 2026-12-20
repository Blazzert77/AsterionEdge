# Mentions

Asterion Edge est un projet de fan **indépendant, non officiel**, ni approuvé ni soutenu par Roberts Space Industries ou Cloud Imperium Games. Il est gratuit.

Le Companion utilise le service de télémétrie local que RSI met à disposition des développeurs (Star Citizen 5.0). La lecture des données est une réécriture en C# d’après les schémas publics `api.proto` et `types.proto` du [Star Citizen SDK](https://github.com/cig-oss/starcitizen-sdk) (v5.0). Conditions : `LICENSES/LicenseRef-StarCitizen-Developer-Terms.txt`.

L’affichage automatique sur le Xeneon utilise Microsoft Edge WebView2 (`LICENSES/Microsoft.Web.WebView2.txt`).

Aucune icône, image ou police du jeu n’est incluse. Les symboles sont dessinés pour Asterion.

## Tes données

Tout reste sur ce PC : le Companion lit `127.0.0.1:2942` et parle au widget sur `127.0.0.1:32147`. Ton pseudo n’est pas lu. La passphrase est lue dans ton profil du jeu, jamais affichée ni journalisée. Seule connexion extérieure : la recherche de mise à jour sur GitHub (désactivable, `checkForUpdates`).

Questions : https://github.com/Blazzert77/AsterionEdge/issues
