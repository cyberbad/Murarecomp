# Murarecomp

Le lanceur suit la langue de Windows (FR, EN, DE, ES, IT, JA). Le jeu européen propose les cinq premières langues, avec repli en anglais. Le menu Langue du jeu permet de remplacer la détection. Le disque US utilise l’anglais et le disque japonais le japonais. Chaque région possède son propre dossier de sauvegarde. Une seule édition est active par dossier de données. Utilise des dossiers --data distincts pour conserver les trois compilations disponibles.

**Recompilation expérimentale pour Windows x64** · Wii EU / US / JP (RSFP99, RSFE7U, RSFJ99) · Vulkan

Murarecomp adapte [wii-recomp](https://github.com/Zontex/wii-recomp) à *Muramasa: The Demon Blade*. La première préparation compile le jeu sur ton PC à partir de ta propre copie Wii. Les lancements suivants réutilisent cette compilation.

**Ce dépôt contient les sources.** Aucun jeu, disque ou fichier de sauvegarde n’est fourni.

## Premier lancement

1. [Télécharge la version Windows](https://github.com/cyberbad/Murarecomp/releases/tag/v0.1.4) et extrais le ZIP dans un dossier accessible en écriture. Prévois 5 Go libres, un processeur x86-64-v3 et un pilote Vulkan.
2. Ouvre **Murarecomp.exe**. Clique sur **Choisir un RVZ** ou dépose ta copie Wii dans la fenêtre. Attends que « Jeu prêt » apparaisse.
3. Choisis tes réglages puis clique sur **Jouer**. Le lanceur réapparaît à la fermeture du jeu. Il utilise .NET Framework 4.8.

RecompLauncher utilise directement `wii-recomp.exe`. Pour une installation en ligne de commande, adapte le chemin dans cet exemple.

~~~powershell
.\wii-recomp.exe --prepare "--game=D:\Jeux\Muramasa.rvz"
if ($LASTEXITCODE -eq 0) { .\wii-recomp.exe --play }
~~~

F10 change les icônes pour la session en cours. En mode Auto, la manette du joueur 1 détermine les icônes. F11 change le mode d’affichage.

[Compiler le projet](BUILD.md) · [Sources des dépendances](SOURCES.md)

## Réglages et commandes

| Fonction | Réglage |
| --- | --- |
| Résolution interne | 1× à 4×, avec 2× par défaut pour les nouvelles installations. Essaie 1,5× avec la synchronisation verticale si le GPU est trop sollicité. Les illustrations gardent leur définition d’origine. |
| Affichage | Fenêtre, plein écran ou automatique selon le mode Big Picture. F11 pour basculer. |
| Icônes | Automatiques, Xbox, PlayStation ou Wii |
| Valider / Annuler | Xbox B / A · PlayStation cercle / croix |
| Quitter | Maintenir L3 et R3 pendant cinq secondes, en dehors d’une sauvegarde |

## État des tests

Les trois RVZ ont été compilés et démarrés localement. Les tests avec des manettes SDL virtuelles ont couvert les menus US et japonais et le passage du profil Xbox au profil PlayStation. Clique dans la fenêtre du jeu et valide avec B sur Xbox ou Rond sur PlayStation. F10 change uniquement les icônes. L’intégration via l’interface de RecompLauncher et les indications de touches en jeu restent à vérifier. Les formats ISO, GCZ et WBFS monofichier sont expérimentaux.

Le dossier `recompdata` contient les réglages, les sauvegardes et une copie du disque. Garde-le privé. Pour signaler un problème, indique ta configuration et les étapes pour le reproduire, sans joindre de données du jeu.

## Crédits

Projet indépendant, sans affiliation avec les éditeurs. Voir la [licence GPL-3.0-or-later](LICENSE) et les [crédits des contributeurs et dépendances](CREDITS.md).
