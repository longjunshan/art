# Art of Sudoku

Un Sudoku pour iPhone, iPad, Mac, Windows et Android, qui explique les techniques de résolution au lieu de donner la réponse. Un renard ou un panda en pixel art vous tient compagnie.

![La page d'accueil, une chaîne dessinée par le joueur, une astuce expliquée et une leçon en mode sombre avec le thème violet](screenshots.png)

## Télécharger

La version pour iPhone et iPad est sur l'[App Store](https://apps.apple.com/fr/app/art-of-sudoku/id6762877524), en France.

Les versions pour Windows et Android sont sur la page des [versions publiées](../../releases/latest), avec les instructions d'installation.

## Fonctionnalités

- **Des grilles illimitées**, créées sur l'appareil, sur six niveaux de difficulté.
- **Des astuces pédagogiques** : l'application liste les techniques possibles, puis dessine et explique celle que vous choisissez.
- **Deux façons de saisir** : choisir la case d'abord, ou le chiffre d'abord.
- **Des leçons interactives** pour découvrir les gestes, puis les chaînes, sur une vraie grille.
- **Des chaînes à dessiner** sur la grille, pour suivre un raisonnement d'un candidat à l'autre.
- **Un compagnon** qui réagit à la partie : il réfléchit pendant une astuce, s'inquiète d'un chiffre en double et fait la fête à la fin. On le touche pour en changer ou le cacher.
- **Un score** qui dépend de la difficulté de la grille, des astuces utilisées et du temps passé.
- **Un historique** des parties, à reprendre ou à rejouer.
- **Des défis** : partagez une grille par message, et comparez vos scores.
- **La saisie de vos propres grilles**, par exemple celles d'un journal, réunies sur une page pour les retrouver.
- **Une pause** qui arrête le temps et masque la grille.
- **Une fin sans corvée** : les 9 dernières cases se remplissent seules quand elles sont évidentes.
- **Un affichage qui s'adapte** au mode clair ou sombre, et à l'orientation de l'écran.
- **Six thèmes de couleur**, avec de gros chiffres toujours bien contrastés.

## Niveaux

Chaque niveau ajoute de nouvelles techniques à celles des niveaux précédents.

| Niveau | Chiffres de départ | Techniques |
|---|---|---|
| Facile | 38 | Singletons |
| Moyen | 32 | Candidats verrouillés |
| Difficile | 28 | Paires et triplets |
| Expert | 26 | X-Wing, Skyscraper, 2-String Kite, Turbot Fish |
| Extrême | 24 | XY-Wing, W-Wing, X-Chain, Swordfish, Jellyfish |
| Diabolique | 22 | Chaînes alternées, quadruplets |

## Compiler l'application

Il faut le SDK .NET 11 et la charge de travail MAUI, ainsi que Xcode pour les appareils Apple, ou le SDK Android et le JDK 21 pour Android. La version Windows se compile sur Windows.

```bash
dotnet workload install maui
```

Lancer l'application, depuis le dossier `Art`, sur iPhone ou iPad, sur Mac, sur Android ou sur Windows :

```bash
cd Art
dotnet run -f net11.0-ios
dotnet run -f net11.0-maccatalyst
dotnet run -f net11.0-android
dotnet run -f net11.0-windows10.0.19041.0
```

S'il y a plusieurs appareils ou simulateurs, la commande demande lequel utiliser. Pour Android, la variable `JAVA_HOME` doit indiquer le dossier du JDK 21.

Lancer les tests, depuis la racine du dépôt :

```bash
dotnet test Art.Tests
```

## Organisation du code

- `Art.Core` : le modèle de la grille, la résolution, la création des grilles, l'historique et les leçons, sans dépendance à l'interface.
- `Art` : l'interface .NET MAUI.
- `Art.Tests` : les tests de `Art.Core`.

Pour ajouter une technique de résolution, il suffit d'implémenter `ITechnique` et de l'ajouter à la liste de `Solver`.

Pour ajouter une leçon, il suffit d'une grille et d'une liste d'étapes dans `Lesson`. Les tests vérifient que chaque geste est possible.

Pour publier une version, il suffit d'écrire son texte dans `.github/releases`, puis d'envoyer une étiquette Git comme `v2.1`. GitHub compile alors la version Windows et prépare un brouillon de publication. La version Android doit être signée : elle se compile à part, puis s'ajoute au brouillon.

## Assistance et confidentialité

Une question ou un problème ? [Ouvrez un ticket](../../issues).

L'application ne collecte aucune donnée : voir la [politique de confidentialité](PRIVACY_POLICY.md).

## Licence

Le code est publié sous [licence MIT](LICENSE). La police [Open Sans](https://fonts.google.com/specimen/Open+Sans) est distribuée sous [licence Apache 2.0](https://www.apache.org/licenses/LICENSE-2.0).

---

Fait en 🇫🇷 avec ❤️
