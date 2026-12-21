# Hologramme du vaisseau (0.5)

Le cockpit affiche ton vaisseau en hologramme 3D dans l’anneau des boucliers.

## D’où viennent les modèles

- **Par défaut** : un modèle simple dessiné pour Asterion (chasseur, ou véhicule au sol).
- **Tes propres modèles** : range des fichiers `.glb` dans `%LocalAppData%\AsterionEdge\hologrammes`, nommés comme le vaisseau dans le jeu (`anvl_hornet_f7c.glb`, `rsi_polaris.glb`…). Asterion prend le nom exact, sinon le plus proche (`drak_cutlass_black_pir` → `drak_cutlass_black`).

Ce dossier n’est jamais dans le dépôt ni dans l’installateur : Asterion le lit sur ton PC et ne le montre qu’à ton cockpit et à tes tablettes du même Wi-Fi. Les modèles compressés (meshopt) sont pris en charge.

## Ce qu’il montre

- **Inclinaison** dans les virages et **cabré / piqué** en montée et descente. Le jeu n’envoie ni tangage ni roulis : c’est calculé à partir du cap, de la vitesse et de la vitesse verticale.
- **Dégâts** : des zones brûlées rouges apparaissent sur la coque et s’étendent à mesure qu’elle baisse (un bout d’aile, le nez…), toujours aux mêmes endroits pour un vaisseau donné, jusqu’au vaisseau entièrement rouge. Éclair et secousse à chaque coup. Le jeu ne donne qu’un chiffre pour toute la coque : l’emplacement des zones est donc visuel, pas la vraie pièce touchée.
- **Boucliers** : une bulle par face (avant, arrière, gauche, droite) qui éclate en rouge quand une face tombe.
- **Saut quantique** : anneaux pendant l’alignement, qui s’emballent pendant le voyage.
- **Destruction** : le vaisseau se désintègre à 0 %.
- **Missile** : le socle clignote en rouge.
- **Boussole** : le socle tourne avec le cap, la flèche orange marque le nord.

## Si le nez est à l’envers

Appui long (1 s) sur l’hologramme : il se retourne, et Asterion s’en souvient pour ce vaisseau.

Sans WebGL (vieux moteur d’affichage), la silhouette plate d’avant reste affichée.
