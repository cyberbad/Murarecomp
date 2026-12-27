# Murarecomp

**Recompilation expérimentale pour Windows x64** · Wii Europe `RSFP99` · Vulkan

Murarecomp adapte [wii-recomp](https://github.com/Zontex/wii-recomp) à *Muramasa: The Demon Blade*. La première préparation compile le jeu sur ton PC à partir de ta propre copie européenne. Les lancements suivants réutilisent cette compilation.

**Ce dépôt contient les sources.** Aucun jeu, disque ou fichier de sauvegarde n’est fourni. La publication sur RecompLauncher est en préparation.

## Premier lancement

1. Prépare un dossier Windows en suivant [le guide de compilation](BUILD.md).
2. Dans RecompLauncher, active les outils développeur et ajoute ce dossier comme build local. Le [manifeste](recomplauncher.json) doit se trouver à côté de `wii-recomp.exe`.
3. Sélectionne ta copie RVZ européenne et laisse la compilation se terminer. Prévois au moins 5 Go libres, un processeur x86-64-v3 et un pilote Vulkan.

Pour lancer le jeu sans RecompLauncher, suis les [commandes de test](BUILD.md#local-smoke-test).

## Réglages et commandes

| Fonction | Réglage |
| --- | --- |
| Résolution interne | 1× à 4×, avec 3× par défaut. Les illustrations gardent leur définition d’origine. |
| Affichage | Fenêtre, plein écran ou automatique selon le mode Big Picture. F11 pour basculer. |
| Icônes | Automatiques, Xbox, PlayStation ou Wii |
| Valider / Annuler | Xbox B / A · PlayStation cercle / croix |
| Quitter | Maintenir L3 et R3 pendant deux secondes, en dehors d’une sauvegarde |

## État des tests

La préparation du RVZ européen et le démarrage en fenêtre et en plein écran ont été testés en ligne de commande. L’intégration via l’interface de RecompLauncher et les indications de touches en jeu restent à vérifier. Les formats ISO, GCZ et WBFS monofichier sont expérimentaux.

Le dossier `recompdata` contient les réglages, les sauvegardes et une copie du disque. Garde-le privé. Pour signaler un problème, indique ta configuration et les étapes pour le reproduire, sans joindre de données du jeu.

## Crédits

Projet indépendant, sans affiliation avec les éditeurs. Voir la [licence GPL-3.0-or-later](LICENSE) et les [crédits des contributeurs et dépendances](CREDITS.md).
