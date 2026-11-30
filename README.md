# TP1 Modélisation Géométrique - Polyèdres et Quadriques

Ce dépôt contient les scripts C# réalisés sur Unity dans le cadre du TP1 de modélisation géométrique.
L'objectif étant de générer des objets simples sur Unity sans s'aider des outils natifs du moteur qui permettent de le faire.

## Fonctionnalités implémentées
Chaque exercice pourra être retrouvé dans la scène pour l'empty object, ainsi que dans `Assets\MyAssets\Scripts\` pour les scripts reliés.

Exercice 1 : Plan paramétrable (`ex1PlanTriangle.cs`)
- Génération d'une grille à partir d'un `nbLignes` et d'un `nbColonnes` définit par l'utilisateur.

Exercice 2 : Cylindre fermé (`ex2Cylindre.cs`)
- Modélisation d'un cylindre paramétré par son `rayon`, sa `hauteur` et son `nbMeridiens`.
- Fermeture des extrémités (sup et inf) par des disques reliés à un sommet central.

Exercice 3 : Sphère (`ex3Sphere.cs`)
- Modélisation d'une sphère paramétrée par son `rayon`, son `nbParalleles` et son `nbMeridiens` via les coordonnées sphériques.

Exercice 4 : Cône (`ex4Cone.cs`)
- Modélisation d'un cône paramétré par son `rayon` de base, sa `hauteur` totale, sa `hauteurTroncature` et son `nbMeridiens`.
- Si `hauteurTroncature` == `hauteur`, le cône est complet, sinon il est tronqué et fermé par un disque supérieur.

## Prérequis et installation
- moteur : Unity 6000.3.25f1 (Unity 6) recommandée

## Lancer le projet sur votre machine
1. Cloner ce dépôt
```bash
git clone <https://github.com/VEli0t/modelisation-geometrique-TD1>
```
2. Ouvrir le projet via Unity Hub
3. Ouvrir la scène principale dans le dossier `Assets\Scenes\SampleScene.unity`
4. Lancer le mode Play

## Auteur
- VEYRET Eliot - Master2 informatique GAMAGORA - Université Lumière Lyon 2
