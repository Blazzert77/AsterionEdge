# Installer et utiliser Asterion Edge

Il faut un PC sous Windows 10 ou 11 (64 bits), Star Citizen 5.0, et un Corsair Xeneon Edge (avec iCUE) ou une tablette. Rien d’autre à installer.

## 1. Installer

1. Télécharge `AsterionEdge-Setup` sur la [page des versions](https://github.com/Blazzert77/AsterionEdge/releases/latest) et lance-le.
2. Windows peut afficher « Windows a protégé votre ordinateur », car l’installateur n’est pas signé : **Informations complémentaires**, puis **Exécuter quand même**.
3. Coche ce que tu as : **XENEON EDGE**, **tablette**, ou les deux.

Asterion tourne ensuite près de l’horloge et démarre avec Windows.

**Mettre à jour** : touche « MISE À JOUR » en haut du cockpit quand le bouton apparaît. Asterion s’occupe du reste.

Depuis une version avant la 0.4.2, installe par-dessus, tes réglages restent. Sur Xeneon, retire l’ancien widget dans iCUE et remets le nouveau, une dernière fois.

## 2. Afficher le cockpit

- **Xeneon Edge** : à la fin de l’installation, accepte l’import du widget dans iCUE, puis ajoute « Asterion Edge » sur ton écran. Si tu as raté l’étape : menu Démarrer > Asterion Edge > **Importer le widget iCUE**.
- **Tablette Android ou iPad** : la page du QR code s’ouvre toute seule. Suis le [guide tablette](https://github.com/Blazzert77/AsterionEdge/blob/main/docs/tablette.md).

## 3. Régler le jeu (une seule fois)

### Activer la télémétrie

Sans elle, le cockpit ne reçoit aucune donnée. Dans le jeu : **Options > Comms, FOIP, VR & Head Tracking**, tout en bas, mets **Game Telemetry** et **Game Telemetry Actions** sur **Yes**.

### Charger les touches

Certaines commandes n’ont aucune touche par défaut, comme les portes et les verrous. Asterion prépare un profil avec **tes touches actuelles**, plus une touche libre pour chacune de ces commandes.

1. Lance Star Citizen une première fois avec Asterion ouvert.
2. Dans le jeu : **Options > Keybindings > Advanced Controls Customization > Control Profiles**.
3. Choisis **Asterion**, coche le clavier, puis charge.

Si « Asterion » n’est pas dans la liste, relance le jeu. Tes fichiers ne sont pas modifiés par Asterion, et une copie de tes touches est gardée dans `%LocalAppData%\AsterionEdge\sauvegarde-touches`.

## 4. Jouer

Le cockpit s’affiche quand tu montes dans un vaisseau, et passe « À pied » quand tu en sors.

| Page | À quoi elle sert |
|---|---|
| Vol | Commandes courantes : portes, verrous, train, lumières, SCM / NAV |
| Combat | Boucliers, armes, leurres, brouilleurs, puissance |
| Composants | Ce qui est en panne ou endommagé |
| Missions | Contrat suivi et missions de la session |
| Minage, Salvage | Modes, modules, hauteur du sol, puissance |
| Pilotage | Aides au vol, atterrissage auto, amarrage, cargo |

- **MAINTENIR** : reste appuyé. C’est le cas pour l’éjection, l’autodestruction et le largage des volatils.
- **Leurre** : reste appuyé pour en charger plusieurs, ils partent quand tu relâches.
- **AUTO** : la page change toute seule selon la situation.

**Afficher le cockpit tout seul** : Réglages > « Afficher avec Star Citizen ». Le cockpit s’ouvre par-dessus iCUE au lancement du jeu et disparaît à sa fermeture.

## En cas de problème

- **Rien ne s’affiche** : vérifie que l’icône Asterion est près de l’horloge, sinon relance-le depuis le menu Démarrer.
- **Le cockpit reste vide** : vérifie que la télémétrie est activée (étape 3).
- **« Télémétrie pas encore activée » alors qu’elle l’est** : ouvre Asterion près de l’horloge, clique sur « Parcourir… », choisis ton dossier StarCitizen (celui qui contient LIVE), puis « Appliquer ». Ne copie jamais le dossier `AsterionEdge` d’un autre PC : il contient ses réglages et ses clés.
- **Un bouton ne fait rien** : recharge le profil de touches (étape 3). Star Citizen doit être la fenêtre active.
- **« SANS EFFET EN JEU »** : la touche est partie, mais le jeu n’a rien changé. Ton vaisseau n’a peut-être pas cette fonction.
- **Star Citizen est lancé en administrateur** : lance aussi Asterion en administrateur, sinon Windows bloque les touches.
- **Toujours bloqué** : Réglages > **Créer le journal**, ou clic droit sur l’icône Asterion > **Créer le journal à envoyer**. Le fichier est rangé dans `%LocalAppData%\AsterionEdge\journaux`, sans mot de passe ni clé.
- **Autre chose** : ouvre une [demande sur GitHub](https://github.com/Blazzert77/AsterionEdge/issues).

## Tes données

Tes données restent sur ton PC, et sur tes tablettes si tu les actives. Asterion contacte seulement GitHub, pour savoir si une nouvelle version existe et la télécharger quand tu le demandes. Pour désinstaller : menu Démarrer > Asterion Edge > Désinstaller.
