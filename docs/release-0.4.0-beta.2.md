# Asterion Edge v0.4.0-beta.2 — Corrigé après le premier vol

La beta.1 a été testée dans Star Citizen 5.0 (RSI Galaxy). Cette version corrige ce que ce vol a montré. Elle n’a pas encore été testée dans le jeu.

## L’écran suit ce que tu fais
**Tu t’assieds aux commandes : le cockpit s’affiche. Tu te lèves : l’écran passe tout seul sur « À pied ».** Santé, oxygène, faim, soif, température, et surtout un grand bandeau **AIR RESPIRABLE / AIR IRRESPIRABLE · CASQUE** pour savoir d’un coup d’œil si tu peux enlever ton casque. Rien à toucher, rien à régler.

## Corrigé
- **« Star Citizen must be in the foreground »** : toucher l’écran donnait la main à iCUE et le jeu refusait les ordres. Asterion rend maintenant la main au jeu avant chaque commande.
- **« Star Citizen a refusé la commande »** (autodestruction, couplage…) : si le jeu répond qu’il n’a rien fait, la touche clavier prend le relais. Noms et touches par défaut recalés sur le profil du jeu.
- **« En défaut »** remplacé par **À VÉRIFIER**, avec la raison quand le jeu permet de la connaître (arme sans énergie, armes bloquées par l’armistice, générateur de bouclier peut-être éteint). Plus d’alerte pour un voyant déjà allumé quand tu t’assieds ou quand tu es posé.

## Nouveau
- **Puissance** : uniquement l’énergie, une colonne par composant, à faire glisser du doigt. Touche la barre à ton niveau actuel une fois : les + et − suivent ensuite, et le niveau est retenu pour chaque modèle de vaisseau.
- Onglet **COMPOSANTS** : tous les systèmes, chaque arme, et les flèches de l’écran énergie du jeu.
- Onglet **MISSIONS** : mission suivie en direct, et missions de la session.
- Onglet **MON VAISSEAU**, à pied : dernier relevé du vaisseau, avec son ancienneté.
- Pastille **ALLUMÉ / MOTEURS COUPÉS / ÉTEINT** à côté du nom du vaisseau.
- **FPS jeu et FPS serveur** en haut. Dans iCUE, la valeur du jeu est celle mesurée par iCUE.

## À activer une fois dans le jeu
**Options > Comms, FOIP, VR & Head Tracking**, en bas : `Game Telemetry`, `Game Telemetry Actions`, et maintenant `Game Telemetry Debug Info` (pour les FPS) sur **Yes**.

## Ce que Star Citizen n’envoie pas
- La répartition d’énergie : les niveaux (≈) ne voient pas un changement fait dans le jeu. Retouche la barre pour les recaler.
- Le nombre de générateurs de bouclier ou de refroidisseurs, et lequel est éteint. Rien non plus sur le rayon tracteur.
- Le vaisseau quand tu n’es pas aux commandes : MON VAISSEAU n’est pas du direct.
- Les réputations.
