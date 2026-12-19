# Asterion Edge v0.4.0-beta.7 — Maintenant sur tablette

Portes, leurres et profil de touches sont validés dans Star Citizen. La tablette, la charge des leurres et le nouveau verrouillage des portes ont été testés en simulation, pas encore dans le jeu ni sur une vraie tablette.

## Nouveau : tablette Android et iPad
Même cockpit, mise en page dédiée, en paysage ou en portrait. Connexion par QR code, sur le même Wi-Fi que le PC. Voir le [guide tablette](tablette.md).

## Vaisseau
- **Leurres** : reste appuyé pour en charger plusieurs, ils partent quand tu relâches.
- **Mode NAV** : leurres et brouilleurs disparaissent, puisque le jeu les coupe. Carte, caméra et mode prennent leur place.
- **Verrouillage des portes** : le jeu ignore sa commande « basculer ». Asterion utilise « verrouiller » et « déverrouiller ». Le profil de touches est à recharger une fois. Si le jeu ne réagit pas, le bouton le dit.

## Des touches pour tout, sans perdre les tiennes
Sur la version du jeu testée, l’API officielle a refusé toutes les commandes. Celles qui marchaient passaient par leur touche clavier ; portes, verrous et émotes n’en ont aucune par défaut.

- Asterion prépare tout seul un profil **Asterion** : tes touches actuelles, plus une touche libre pour chaque commande qui n’en a pas.
- Tes fichiers ne sont pas modifiés. Une copie de tes touches est gardée dans `%LocalAppData%\AsterionEdge\sauvegarde-touches`.
- Reste à le charger une fois, dans le jeu : **Options > Keybindings > Advanced Controls Customization > Control Profiles > Asterion**, pour le clavier. Asterion te le rappelle à l’écran.

## À pied
- L’écran passe tout seul sur « À pied » quand tu te lèves.
- Bandeau d’air permanent : vert respirable, orange respirable avec un danger, rouge non respirable.
- Message de 8 secondes dans la barre du haut quand l’air change : température à partir de 45 °C, froid à partir de −20 °C, radiations. Il ne couvre aucun bouton et se ferme en le touchant.

## Changé
- **Puissance** : plus de niveaux affichés, le jeu ne les envoie pas. À la place, l’état réel allumé ou éteint, à toucher pour basculer armes, moteurs et boucliers.
- Armes : le vrai modèle, regroupé quand il y en a plusieurs. « À VÉRIFIER » indique le mode NAV ou l’alimentation coupée.
- FPS jeu et FPS serveur séparés.
- « VOIR MES COMPOSANTS » ferme aussi l’alerte.
- « Écran du jeu » retiré.

## Ce que Star Citizen n’envoie pas
« Réparer tout » n’accepte aucune touche clavier et n’est pas proposé par l’API : le bouton est retiré.

Dégâts par partie (nez, ailes, propulseurs), coque et blindage séparés, incendies, emplacement des armes, niveaux d’énergie. Rien de tout ça n’est affiché. Le pourcentage au centre est l’état global du vaisseau.
