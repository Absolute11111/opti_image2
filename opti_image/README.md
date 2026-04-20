# opti_image

Outil C# pour générer plusieurs résolutions d'images à partir d'un dossier local.

Principe
- Parcourir un dossier d'images (par défaut ./images)
- Pour chaque image, générer 3 résolutions : 1080p, 720p, 480p
- Exécuter deux versions : séquentielle et optimisée (Parallel.ForEachAsync)

Prérequis
- Visual Studio 2026 ou .NET SDK (net10.0)
- Package ImageSharp (déjà référencé dans le projet)

Utilisation
1. Ouvrir la solution dans Visual Studio et sélectionner le profil de lancement "opti_image" (déjà configuré).
2. Placer vos images dans le dossier `opti_image\images` (le programme crée des images d'exemple si le dossier est vide).
3. Lancer avec le triangle vert (Play) ou depuis PowerShell :

   cd C:\Users\Ibibi\source\repos\opti_image\opti_image
   dotnet run -- images output

Sorties
- `output\sequential`  : images générées en mode séquentiel
- `output\parallel`    : images générées en mode parallèle
- `output\README.md`   : résumé des résultats et temps d'exécution

Exemple de sortie console (extrait enregistré dans output/README.md)

```
[S] Processing images\1e7e933cd8bff079f341755865519304.png
[S] Processing images\862-fond_decran_dordinateur-art_fractal-lumiere-resume-effets_speciaux-1920x1080.jpg
[S] Processing images\d3880d60439d635fcbe2ea956e10f0c7.jpg
[S] Processing images\images.jpg
[S] Processing images\pngtree-surreal-moonlit-panorama-pc-wallpaper-image_16148136.jpg
Sequential run: 1950 ms
[P] Processing images\images.jpg
[P] Processing images\862-fond_decran_dordinateur-art_fractal-lumiere-resume-effets_speciaux-1920x1080.jpg
[P] Processing images\d3880d60439d635fcbe2ea956e10f0c7.jpg
[P] Processing images\1e7e933cd8bff079f341755865519304.png
[P] Processing images\pngtree-surreal-moonlit-panorama-pc-wallpaper-image_16148136.jpg
Parallel run: 1092 ms
Résumé écrit dans output/README.md

C:\Users\//\source\repos\opti_image\opti_image\bin\Debug\net10.0\opti_image.exe (processus 11020) s'est terminé avec le code 0 (0x0).
Pour fermer automatiquement la console quand le débogage s'arrête, activez Outils->Options->Débogage->Fermer automatiquement la console à l'arrêt du débogage.
Appuyez sur une touche pour fermer cette fenêtre. . .

```


