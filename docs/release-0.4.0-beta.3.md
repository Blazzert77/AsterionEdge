# Asterion Edge v0.4.0-beta.3 — Des touches pour tout

Corrigé après le deuxième essai dans le jeu. Cette version n’a pas encore été testée dans Star Citizen.

## Corrigé
- **Portes, verrous, émotes refusés** : sur la version du jeu testée, l’API officielle a refusé toutes les commandes. Celles qui marchaient passaient par leur touche clavier. Le [profil de touches Asterion](touches-asterion.md) en donne une à celles qui n’en avaient pas.
- Après trois refus, Asterion passe directement par le clavier, et un bouton sans touche affiche « À LIER ».
- **FPS jeu** et **FPS serveur** sont séparés. La mesure d’iCUE est écartée quand elle est incohérente avec celle du jeu.
- Armes « À VÉRIFIER » : l’alimentation coupée et le mode NAV sont maintenant indiqués.

## Changé
- **Puissance** : plus de niveaux affichés, le jeu ne les envoie pas. À la place, l’état réel allumé ou éteint, à toucher pour basculer les armes, les moteurs et les boucliers.
- Onglet Composants : boutons Couper / Allumer pour ces trois systèmes. Radar, survie et quantum n’ont aucune commande directe dans le jeu : ils se règlent sur l’écran du vaisseau.
- **Réparer tout** à côté d’AUTO.
- Le pourcentage au centre est l’état global du vaisseau. Le jeu n’envoie ni la coque ni le blindage séparément.
