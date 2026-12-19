# Asterion sur tablette

Il faut Asterion installé sur le PC qui fait tourner Star Citizen, et une tablette sur le même Wi-Fi.

1. Sur le PC : menu Démarrer > Asterion Edge > **Connecter une tablette**, puis **Activer les tablettes**. Si Windows le demande, autorise Asterion sur les réseaux privés.
2. **Créer un QR code**, puis scanne-le avec l’appareil photo de la tablette et ouvre le lien.
3. **Android** (7 ou plus) : installe l’application proposée par la page, puis touche « Ouvrir Asterion ». Android demande d’autoriser l’installation, car elle ne vient pas du Play Store.
4. **iPad** (iPadOS 16.2 ou plus) : dans Safari, Partager > **Sur l’écran d’accueil**. Pour que l’écran reste allumé : Réglages > Luminosité et affichage > Verrouillage auto. > Jamais.

Sur Android, le moteur d’affichage (Android System WebView) doit être à jour dans le Play Store.

## Si ça ne s’ouvre pas
- Même Wi-Fi sur les deux appareils, pas de réseau « invité ».
- Un VPN sur le PC ou la tablette peut bloquer le réseau local.
- Pare-feu Windows : autorise SC-Xeneon-Companion sur les réseaux privés. Port utilisé : 32148.
- L’adresse du PC a changé : refais un QR code.

## Sécurité
- Coupé par défaut. Seuls les appareils qui ont scanné un QR code de ton PC peuvent se connecter, et seulement depuis ton réseau.
- Le QR code est une clé : ne le partage pas. Il expire au bout de 15 minutes s’il n’est pas utilisé. « Retirer » coupe une tablette.
- La clé ne circule jamais sur le réseau, mais l’affichage passe en clair sur ton Wi-Fi, comme beaucoup d’appareils de la maison. Utilise un Wi-Fi protégé par mot de passe.
- Tes données ne partent pas sur Internet.

## Fabriquer l’application Android
`tablet/android/build.sh <clé.jks> <fichier du mot de passe> <sortie.apk>`. La clé de signature ne doit jamais être publiée.
