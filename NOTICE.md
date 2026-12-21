# Mentions

Asterion Edge est un projet de fan **indépendant, non officiel**, ni approuvé ni soutenu par Roberts Space Industries ou Cloud Imperium Games. Il est gratuit.

Le Companion utilise le service de télémétrie local que RSI met à disposition des développeurs (Star Citizen 5.0). La lecture des données est une réécriture en C# d’après les schémas publics `api.proto` et `types.proto` du [Star Citizen SDK](https://github.com/cig-oss/starcitizen-sdk) (v5.0). Conditions : `LICENSES/LicenseRef-StarCitizen-Developer-Terms.txt`.

L’affichage automatique sur le Xeneon utilise Microsoft Edge WebView2 (`LICENSES/Microsoft.Web.WebView2.txt`).

Aucune icône, image ou police du jeu n’est incluse. Les symboles sont dessinés pour Asterion.

L’hologramme 3D utilise three.js et le décodeur meshoptimizer, tous deux sous licence MIT (`LICENSES/three.js-MIT.txt`, `LICENSES/meshoptimizer-MIT.txt`). Asterion n’inclut aucun modèle de vaisseau du jeu : il affiche ses propres modèles, ou ceux que tu ranges toi-même dans `%LocalAppData%\AsterionEdge\hologrammes`, qu’il lit sur ton PC et ne montre qu’à ton cockpit et à tes tablettes du même Wi-Fi. Ils ne partent jamais sur Internet.

## Tes données

Tout reste sur ce PC : le Companion lit `127.0.0.1:2942` et parle au widget sur `127.0.0.1:32147`. Ton pseudo est lu dans `Game.log` uniquement pour reconnaître tes propres armes et outils : il reste en mémoire, jamais affiché, enregistré ni envoyé. La passphrase est lue dans ton profil du jeu, jamais affichée ni journalisée. Seule connexion extérieure : la recherche de mise à jour sur GitHub (désactivable, `checkForUpdates`).

Questions : https://github.com/Blazzert77/AsterionEdge/issues
