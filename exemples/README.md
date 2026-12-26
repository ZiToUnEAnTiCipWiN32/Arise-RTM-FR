# Listes RTM : déblocages du menu Zitoune

Ce dossier contient les listes à charger dans **Arise RTM** (onglet Debug)
pour refaire les déblocages du menu sans passer par le menu.

- Build d'origine : `L-C91`.
- Un fichier = un clic sur **Exécuter une liste...** : rien ne s'exécute tout seul.
- Pour tout faire d'un coup : `99_tout.txt`.

## Marche à suivre

1. RTM connecté à la console, `GTA V CONNECTÉ`, `Précontrôle : OK`.
2. Choisis le personnage : `Personnage 1 (MP0)` ou `Personnage 2 (MP1)`.
3. Coche **Enregistrer après écriture**.
4. Clique **Vérifier une liste (n'écrit rien)**, choisis le fichier, puis
   **Exécuter une liste...** et confirme.
5. Regarde le journal, puis refais le même fichier sur l'autre personnage.

Un passage complet dure environ 7 minutes.

## Quel fichier choisir

En cas de doute : `99_tout.txt` fait tout ce qui est possible en RTM.

| Fichier (stats) | Ce que ça débloque | Statut |
|---|---|---|
| `00_cooldowns.txt` (5) | Annule les temps d’attente : braquage casino, canon orbital, travail Dax, contrat d’agence. | complet |
| `01_etat_mental.txt` (1) | État mental du personnage, remis à 0. | complet |
| `02_personnage.txt` (25) | Compétences (endurance, force, conduite, tir, discrétion…), capacités, changement de genre, stats de prostitution. | complet |
| `03_apparence.txt` (749) | Coiffures, tatouages, vêtements de base et DLC, chapeaux et t-shirts. | complet |
| `04_vehicules_biens.txt` (228) | Pièces et kits LS Custom, LS Car Meet, véhicule à gagner, Arena War, boîte de nuit, jobs d’appartement. | partiel |
| `05_activites.txt` (29) | Contacts au téléphone, braquages de magasins et activités, objets à collectionner, missions yacht. | partiel |
| `06_armes.txt` (269) | Armes, compteurs de kills par arme, camouflages et parachutes. | complet |
| `07_succes.txt` (793) | Succès et médailles (435 récompenses) : braquages, casino, Cayo Perico, fin du monde, Le Contrat, arcade, école de pilotage, agents saboteurs, Kortz, victoires, véhicule, combat. | partiel |
| `08_saisonnier.txt` (62) | Halloween : 62 codes d’objets. Les autres packs saisonniers se font dans le menu. | partiel |
| `99_tout.txt` (2057) | Tout ce qui précède, en un seul fichier. | tout |

Le nombre entre parenthèses est le nombre de stats écrites par le fichier.

- **complet** : le fichier refait entièrement l'action du menu.
- **partiel** : une partie de l'action ne peut pas passer par RTM (détail
  juste après).
- **tout** : `99_tout.txt` réunit tous les fichiers en un seul.
- `reset_tout.txt` ne débloque rien : il remet tout à zéro (voir plus bas).

### Ce qui manque dans les fichiers partiels

- `04_vehicules_biens.txt` : le pack « Contenu exclusif LSC » (à faire dans le
  menu). Les recherches bunker ne passent pas du tout par RTM.
- `05_activites.txt` : 3 écritures de « Magasins et activités » (à faire dans
  le menu).
- `07_succes.txt` : 4 écritures de « Kortz » (à faire dans le menu).
- `08_saisonnier.txt` : Halloween à moitié (22 stats + 14 globales via le
  menu) ; vêtements spéciaux, Independence Day et Christmas ne passent pas du
  tout par RTM.

## Les 4 règles à retenir

1. **Deux passages** : personnage 1 puis personnage 2. Seules les stats de
   profil (`MPPLY_`) ne se font qu'une fois.
2. **Enregistrer après écriture** toujours coché, sinon rien n'est sauvegardé.
3. **RTM écrase** la valeur écrite, alors que le menu ne baisse jamais une
   stat. En cas de doute, fais d'abord **Vérifier une liste**.
4. **Changement de session** : certains ne s'affichent qu'après un changement 
de session, comme avec le menu.

## Ce que RTM ne peut pas faire du tout (utilise le menu pour ça)

- **Quatre packs faits uniquement de globales de script** : recherches bunker
  (52 écritures), vêtements spéciaux (103), Independence Day (11),
  Christmas (14).
- **Actions « session »** : leurs globales ne sont pas des stats ; elles sont à
  relancer avec le menu après chaque redémarrage du jeu (ex. « Tout débloquer
  (session) »).
- **Contenu exclusif LSC** : les globales de session, plus
  `SP_UNLOCK_EXCLUS_CONTENT` qui se fait à la main (procédure plus bas).

## Ce que les fichiers garantissent

- Les noms et les valeurs viennent du menu.
- Les types ont été mesurés en jeu : 186 INT / 249 BOOL pour les `AWD_*` ;
  9 BOOL / 19 INT pour les chapeaux et t-shirts.
- Une stat présente dans plusieurs actions est écrite à la valeur la plus haute
  du menu, pour qu'un fichier lancé après un autre ne la fasse pas baisser.
- Les lignes `AWD_*` sont placées en fin de fichier.

## Cas particuliers (attendus, pas des bugs)

- **`MPPLY_AWD_FM_CR_MISSION_SCORE`** : le jeu refuse `100` (relu `0`) et remet
  la stat à `0` en moins d'une minute. Le `discordant` sur cette ligne est
  normal. Les 3 autres MPPLY AWD tiennent (test du 30/11).
- **Chapeaux et t-shirts** (`03_apparence.txt`) : 9 codes sortent en `pbool`
  et sont relus par RTM ; les 19 en `pint` ne le sont pas, vérifie-les à la
  garde-robe. Pour un déblocage vérifié d'un coup (56/56), utilise l'action
  « Chapeaux et t-shirts » du menu.
- **Avertissement « stats de progression »** : à la vérification, RTM signale
  les drapeaux de braquages `05_activites.txt` (2), `07_succes.txt` (25), `99_tout.txt` (27) parce que leur nom contient
  `HEIST_`, `_FLOW` ou `GANGOPS_`. Ce sont les déblocages que le menu écrit
  lui-même ; les écrire peut modifier les invitations de Lester et Simeon sur
  le personnage. Ces lignes sont volontaires : ne les retire pas.

  Liste complète :

  - `MP_FM_VEH_TX1`
  - `MP_YACHT_MISSION_FLOW`
  - `MP_HEIST_START`
  - `MP_HEIST_END`
  - `MP_CUTSCENE_MID_PRISON`
  - `MP_CUTSCENE_MID_HUMANE`
  - `MP_CUTSCENE_MID_NARC`
  - `MP_CUTSCENE_MID_ORNATE`
  - `MP_HEIST_PLANNING_DONE_PRINT`
  - `MP_HEIST_PLANNING_DONE_HELP_0`
  - `MP_HEIST_PLANNING_DONE_HELP_1`
  - `MP_HEIST_PRE_PLAN_DONE_HELP_0`
  - `MP_HEIST_CUTS_DONE_FINALE`
  - `MP_HEIST_CUTS_DONE_ORNATE`
  - `MP_HEIST_CUTS_DONE_PRISON`
  - `MP_HEIST_CUTS_DONE_BIOLAB`
  - `MP_HEIST_CUTS_DONE_NARCOTIC`
  - `MP_HEIST_CUTS_DONE_TUTORIAL`
  - `MP_VCM_FLOW_CS_RSC_SEEN`
  - `MP_VCM_FLOW_CS_BWL_SEEN`
  - `MP_VCM_FLOW_CS_MTG_SEEN`
  - `MP_VCM_FLOW_CS_OIL_SEEN`
  - `MP_VCM_FLOW_CS_DEF_SEEN`
  - `MP_VCM_FLOW_CS_FIN_SEEN`
  - `MP_GANGOPS_FLOW_MISSION_PROG`
  - `MP_GANGOPS_FLOW_BITSET_MISS0`
  - `MP_VCM_FLOW_PROGRESS`

## Remise à zéro (`reset_tout.txt`)

Mêmes noms que `99_tout.txt`, remis à `0` / `false` : 2030
écritures, sauf les 27 drapeaux de progression (laissés intacts
exprès, pour ne pas toucher braquages ni invitations).

- Réversible : relancer `99_tout.txt` remet tout à l'état débloqué.
- Ce n'est pas un compte neuf : argent, RP, biens, tenues enregistrées et
  prologue ne bougent pas ; le jeu peut recalculer certains drapeaux au
  chargement.
- Testé le 30/11 sur MP0 et MP1 : 2 030 écrites, 0 échec, 1 `discordant`
  passager sur `MPx_AWD_GUNMAN` (le jeu ré-accorde cet award pendant le run ;
  il retombe à 0 ensuite).
- Procédure identique (Vérifier → Exécuter → Enregistrer), Personnage 1 puis 2.

## `SP_UNLOCK_EXCLUS_CONTENT` (contenu exclusif LSC)

Cette stat n'est pas dans les fichiers : RTM ne sait pas faire un OR. À faire à
la main, une seule fois (la stat est partagée, pas par personnage).

1. Onglet Debug → **Nom exact** → tape `SP_UNLOCK_EXCLUS_CONTENT`.
2. Clique **Lire int** et note la valeur.
3. Calcule `valeur | 0x7E` :

   | Lue | À écrire |
   |---:|---:|
   | 0 | 126 |
   | 1 | 127 |
   | 2 | 126 |
   | 64 | 126 |
   | 128 | 254 |
   | 129 | 255 |

4. **Écrire int** avec le résultat, **Enregistrer après écriture** coché.
5. Si la valeur lue est déjà `126` ou plus avec les bits voulus, ne réécris rien.

N'écris pas `126` sans lire : si des bits au-dessus de `0x7E` sont déjà à 1
(ex. `128`), tu les perdrais — RTM écrase.
