# ItemsLeft

ItemsLeft affiche les quantités au format `possédé/demandé` sous les icônes de matériaux dans la fiche de construction de Valheim. Par exemple, si tu as 31 pierres et 3 noyaux de Surtling, le four à charbon affiche `31/20` pour la pierre et `3/5` pour les noyaux.

Équipe le marteau, le cultivateur, la houe ou un autre outil utilisant le menu de construction de Valheim. Le compteur suit la pièce sélectionnée ou survolée dans le menu et se met à jour avec ton inventaire. Il compte les matériaux que tu transportes.

## Installation

Installe BepInExPack Valheim sur ton profil puis importe le ZIP via **Settings → Import local mod** dans ton gestionnaire de mods. Pour une installation manuelle, copie `ItemsLeft.dll` dans `BepInEx/plugins/ItemsLeft/`. Redémarre Valheim après l'installation.

## Compilation

Définis `VALHEIM_DIR` sur le dossier du jeu et `BEPINEX_DIR` sur le dossier BepInEx du profil à utiliser. Lance `make build` pour compiler, `make` pour compiler et copier la DLL dans le profil, ou `make package` pour créer le ZIP Thunderstore dans `dist/`.
