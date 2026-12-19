# Nouveautés de la version 0.4.0

La version 0.3.4 devinait l’état du vaisseau. Celle-ci lit les vraies données que Star Citizen 5.0 envoie.

Portes, leurres, lumières, modes et puissance ont été essayés dans le jeu. Les pages Minage et Salvage et la tablette ont été testées en simulation : si quelque chose cloche, dis-le dans les [issues](https://github.com/Blazzert77/AsterionEdge/issues).

## Problèmes connus, corrigés dans la prochaine version
- **Verrouiller ou déverrouiller les portes** ne marche pas encore : le bouton affiche « SANS EFFET EN JEU ». L’état affiché, lui, est le bon.
- Pendant un voyage quantum, les moteurs peuvent être annoncés en état critique à tort.

## Nouveau cockpit, vraies données
- Boucliers par face, état global, carburant, quantum, boost, portes, verrous, train, lumières et composants en direct.
- Alertes missile, attaque et panne. Elles ne couvrent pas les commandes et se ferment d’un doigt.
- Pages Combat, Composants et Missions. La page change toute seule selon la situation.

## Minage, salvage, pilotage
- Hauteur du sol, vitesse de montée ou de descente, gravité et mode du siège sur ces trois pages.
- Panneau Puissance sur Minage et Salvage.
- Les boutons Mode minage, Mode salvage et Scan affichent leur état réel.
- Les têtes gauche et droite et leur écart n’apparaissent que sur le Vulture.
- Pilotage : atterrissage auto, chargement cargo, amarrage, verrous des ports, contacter la cible. Frein spatial et ping suivent le doigt.
- Les commandes que le vaisseau n’a pas (VTOL, configuration) sont masquées.
- Combat : tir panique de leurres et groupe d’armes actif. Ping du serveur en haut. Alerte de surdose à pied.
- Un bouton qui ne change rien dans le jeu affiche « SANS EFFET EN JEU ».

## Nouveau : tablette Android et iPad
Même cockpit, mise en page dédiée, en paysage ou en portrait. Connexion par QR code, sur le même Wi-Fi que le PC. Voir le [guide tablette](https://github.com/Blazzert77/AsterionEdge/blob/main/docs/tablette.md).

## Vaisseau
- **Leurres** : reste appuyé pour en charger plusieurs, ils partent quand tu relâches.
- **Mode NAV** : leurres et brouilleurs disparaissent, puisque le jeu les coupe. Carte, caméra et mode prennent leur place.

## Des touches pour tout, sans perdre les tiennes
Sur la version du jeu testée, l’API officielle a refusé toutes les commandes. Celles qui marchaient passaient par leur touche clavier ; portes, verrous et émotes n’en ont aucune par défaut.

- Asterion prépare tout seul un profil **Asterion** : tes touches actuelles, plus une touche libre pour chaque commande qui n’en a pas.
- Tes fichiers ne sont pas modifiés. Une copie de tes touches est gardée dans `%LocalAppData%\AsterionEdge\sauvegarde-touches`.
- Reste à le charger une fois, dans le jeu : **Options > Keybindings > Advanced Controls Customization > Control Profiles > Asterion**, pour le clavier. Asterion te le rappelle à l’écran.

## À pied
- L’écran passe tout seul sur « À pied » quand tu te lèves.
- Bandeau d’air permanent : vert respirable, orange respirable avec un danger, rouge non respirable.
- Message de 8 secondes dans la barre du haut quand l’air change : température à partir de 45 °C, froid à partir de −20 °C, radiations. Il ne couvre aucun bouton et se ferme en le touchant.

## Puissance et armes
- Puissance : armes, moteurs et boucliers s’allument ou s’éteignent au doigt, avec + et −.
- Armes : le vrai modèle, regroupé quand il y en a plusieurs. « À VÉRIFIER » indique le mode NAV ou l’alimentation coupée.
- FPS du jeu, FPS du serveur et ping en haut.

## Ce que Star Citizen n’envoie pas
Rien de tout ça n’est donc affiché :
- puissance du laser, qualité et charge du rocher, remplissage de la soute ;
- dégâts par partie, coque et blindage séparés, incendies, emplacement des armes, niveaux d’énergie.

« Réparer tout » n’a ni touche ni commande officielle. Le pourcentage au centre est l’état global du vaisseau.
