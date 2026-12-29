# Art of Sudoku

Un Sudoku pour iPhone, iPad, Mac et Android, qui explique les techniques de résolution au lieu de donner la réponse.

![Une chaîne dessinée par le joueur, une astuce expliquée et le mode sombre](screenshots.png)

## Fonctionnalités

- **Des grilles illimitées**, créées sur l'appareil, sur six niveaux de difficulté.
- **Des astuces pédagogiques** : l'application liste les techniques possibles, puis dessine et explique celle que vous choisissez.
- **Des chaînes à dessiner** sur la grille, pour suivre un raisonnement d'un candidat à l'autre.
- **Un score** qui dépend de la difficulté de la grille, des astuces utilisées et du temps passé.
- **Un historique** des parties, à reprendre ou à rejouer.
- **Le partage d'une grille** par message, pour comparer les scores.
- **La saisie de vos propres grilles**, par exemple celles d'un journal.
- **Une pause** qui arrête le temps et masque la grille.
- **Une fin sans corvée** : les 9 dernières cases se remplissent seules quand elles sont évidentes.
- **Un mode clair et un mode sombre**, selon le réglage de l'appareil.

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

Il faut le SDK .NET 11 et la charge de travail MAUI, ainsi que Xcode pour les appareils Apple, ou le SDK Android et le JDK 21 pour Android.

```bash
dotnet workload install maui
```

Lancer l'application, depuis le dossier `Art`, sur iPhone ou iPad, sur Mac ou sur Android :

```bash
cd Art
dotnet run -f net11.0-ios
dotnet run -f net11.0-maccatalyst
dotnet run -f net11.0-android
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

## Assistance et confidentialité

Une question ou un problème ? [Ouvrez un ticket](../../issues).

L'application ne collecte aucune donnée : voir la [politique de confidentialité](PRIVACY_POLICY.md).

## Licence

Le code est publié sous [licence MIT](LICENSE). La police [Open Sans](https://fonts.google.com/specimen/Open+Sans) est distribuée sous [licence Apache 2.0](https://www.apache.org/licenses/LICENSE-2.0).
