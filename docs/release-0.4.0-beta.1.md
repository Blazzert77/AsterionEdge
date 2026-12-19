# Asterion Edge v0.4.0-beta.1 — Vraies données du jeu

Version bêta : testée avec un faux serveur de jeu construit sur les définitions officielles, **pas encore dans Star Citizen ni dans iCUE**.

## Nouveau
- Connexion à la télémétrie officielle de Star Citizen 5.0 : états réels des portes, verrous, train, lumières, boucliers, carburants, systèmes, armes, leurres.
- Commandes officielles quand le jeu les accepte (sans touche ni fenêtre active) ; touches clavier sinon.
- Nouveau cockpit : état du vaisseau toujours visible, pages Vol, Combat, Minage, Salvage, Réglages de vol, À pied.
- Alertes : missile (leurres dans le bandeau), attaque, bouclier tombé, vaisseau très abîmé, système en défaut, oxygène, santé, à terre.
- Passage en combat réglable : Réglages → Comportement.
- Puissance : glisser du doigt pour voir les autres composants et piloter l’écran énergie du jeu.

## Première utilisation
1. Dans le jeu : **Options > Comms, FOIP, VR & Head Tracking**, en bas : `Game Telemetry` et `Game Telemetry Actions` sur **Yes**.
2. C’est tout : la passphrase est lue automatiquement.

Pour essayer sans le jeu : raccourci « Asterion Edge — Simulation », puis Réglages → Démo.

## Commandes sans touche par défaut dans le jeu
À affecter une fois dans Star Citizen, puis reprises du profil ou saisies dans Réglages → Commandes : refroidisseurs +/−, écran énergie, diagnostic et flèches d’écran, attaquant, hostile suivant.

## Limites connues
- Puissance : le jeu n’envoie pas la répartition. Les barres (≈) partent du repère « Équilibrer » et suivent seulement les ordres donnés ici.
- Le jeu ne dit pas de quel type est le missile (IR, EM, CS) : regarde ton HUD.
- Pas de pourcentage par composant, pas d’informations sur la cible.
- « Réparer tout » est masqué : le jeu refuserait une touche clavier pour cette commande.
- Couleurs constructeur désactivées au passage à cette version : l’ambre Drake se confondait avec les alertes. Réactivable dans les réglages.
