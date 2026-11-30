# Workshop — Le trou de Donut County avec les Render Features URP

> **Pitch** : le joueur déplace un trou dans le sol et doit avaler les objets alentour pour grandir. Plus le trou grandit, plus il peut avaler de gros objets.
> **Le trick** : le trou n'est pas un vrai trou. C'est un simple disque qui écrit dans le **stencil buffer** ; le sol n'est ensuite dessiné que là où le stencil n'a pas été marqué, ce qui crée l'illusion d'un trou qui se déplace.
>
> Inspiration : [trailer de Donut County](https://www.youtube.com/watch?v=er2DMi6NUwE)

## Objectifs pédagogiques

À la fin du workshop, les participants savent :

- expliquer ce qu'est le **stencil buffer** et comment s'en servir pour masquer une partie de l'écran ;
- configurer des **Render Objects** (Renderer Features URP) : filtrage par layer, événement de rendu, override du stencil ;
- retirer des layers du rendu opaque par défaut du **Universal Renderer** pour les confier à des passes dédiées ;
- combiner l'illusion visuelle avec une **astuce physique** (changement de layer + matrice de collision) pour que les objets « tombent » réellement dans le trou ;
- déboguer l'ordre des passes avec le **Frame Debugger**.

## Prérequis

- Unity **6000.6.11f1** (Unity 6), URP **17.6**, ProBuilder (déjà dans le manifest).
- Bases de C# et de l'éditeur Unity (layers, colliders, Rigidbody).
- Optionnel : [DOTween](https://assetstore.unity.com/packages/tools/animation/dotween-hotween-v2-27676) (gratuit) pour l'animation de croissance du trou. Il n'est pas versionné : à importer depuis l'Asset Store.

## Le dépôt

Dépôt public : https://github.com/arnaudjopart/TAU26-DonutCountyHoleSystem

| Branche | Contenu |
| --- | --- |
| `main` | Projet de départ : scène, modèles, matériaux, layers et scripts squelettes. Aucune Renderer Feature, le shader de masque et la logique de bascule de layer sont à écrire. |
| `result` | Projet complet, solution du workshop. `git diff main result` montre exactement ce qu'il faut faire. |

## Contenu du projet

| Élément | Rôle |
| --- | --- |
| `Assets/Scenes/SampleScene.unity` | Scène du workshop : sol, objets à avaler, trou (masque + bordure + tuyau). |
| `Assets/Graphics/UniversalRenderPipelineAsset_Renderer.asset` | Universal Renderer : c'est ici qu'on ajoute les Renderer Features. |
| `Assets/Graphics/Materials/Mask.shader` (`Custom/Mask`) | Shader minimal du disque-masque (`ZWrite Off`). |
| `Mask.mat`, `Custom_Mask.mat` | Matériaux du disque-masque. |
| `Hole.mat`, `Ground.mat`, `Pink/Blue/Orange.mat` | Matériaux URP Lit du trou, du sol et des objets. |
| `Assets/Graphics/3D/Table.asset` | Mesh ProBuilder d'un objet « gros » à avaler plus tard. |
| `InputController.cs` | Raycast souris → déplace le trou en douceur (`SmoothDamp`) sur le plan Y = 0. |
| `PhysicLayerSwitch.cs` | Trigger sur la zone du trou : bascule les objets dans le layer `Hole` s'ils sont assez petits, et les remet dans leur layer en sortant. |
| `SizeRange.cs` | Taille d'un objet (entier) comparée au seuil du trou. |
| `GrowthSignal.cs` | Trigger au fond du tuyau : quand un objet tombe, le trou grandit. |
| `Hole.cs` | Agrandit le trou (DOTween `DOScale` + `Ease.OutBounce`) et augmente le seuil de taille. |

### Layers utilisés

| # | Layer | Contenu |
| --- | --- | --- |
| 6 | `Mask` | Le disque-masque (écrit le stencil). |
| 7 | `SeeThrough` | Le sol (dessiné seulement hors du masque). |
| 8 | `Hole` | La bordure et le tuyau du trou + les objets en train d'être avalés. |
| 9 | `Ground` | Les objets posés sur le sol (attention : nom trompeur, ce sont les objets, pas le sol). |

## Déroulé (≈ 3 h)

### 1. Découverte et analyse (15 min)

- Visionner le trailer, observer le trou : il se déplace, les objets tombent dedans, il grandit.
- Question à la salle : *comment faire un trou mobile dans un sol sans modifier le mesh en temps réel ?*
- Ouvrir `SampleScene` sur la branche `main`, lancer le Play : le trou bouge, mais le sol est opaque et rien ne tombe.

### 2. Rappels : pipeline de rendu et stencil buffer (20 min)

- Ordre de rendu URP : opaques, skybox, transparents, et les **Render Pass Events** (`BeforeRenderingOpaques`, `AfterRenderingOpaques`…).
- Le stencil buffer : un entier 8 bits par pixel, une valeur de référence, une fonction de comparaison (`Always`, `Equal`, `NotEqual`…) et une opération (`Keep`, `Replace`…).
- Principe du trick en 2 passes :
  1. le disque écrit `1` dans le stencil (sans écrire la profondeur) ;
  2. le sol n'est dessiné que là où le stencil est **différent de 1**.

### 3. Le shader du masque (15 min)

Dans `Mask.shader`, écrire une passe qui **n'écrit pas dans le depth buffer** pour ne pas cacher l'intérieur du trou :

```hlsl
Shader "Custom/Mask"
{
    Properties {}
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        Pass { ZWrite Off }
    }
}
```

Variante à discuter : ajouter `ColorMask 0` pour que le disque n'écrive **que** dans le stencil.

### 4. Renderer Feature n°1 : « Mask » (20 min)

Sur `UniversalRenderPipelineAsset_Renderer` → *Add Renderer Feature* → **Render Objects** :

| Paramètre | Valeur |
| --- | --- |
| Name | `Mask` |
| Event | `BeforeRenderingOpaques` |
| Queue / Layer Mask | Opaque / `Mask` |
| Stencil | Override ✔, Value `1`, Compare `Always`, Pass `Replace` |

### 5. Retirer les layers du rendu par défaut (10 min)

Dans le même renderer, enlever `Mask` et `SeeThrough` de **Opaque Layer Mask** (et du **Prepass Layer Mask**). Sinon ces objets sont dessinés deux fois : une fois normalement, une fois par la feature, et l'effet disparaît.

### 6. Renderer Feature n°2 : « SeeThrough » (20 min)

Deuxième **Render Objects**, placée **après** `Mask` dans la liste :

| Paramètre | Valeur |
| --- | --- |
| Name | `SeeThrough` |
| Event | `BeforeRenderingOpaques` |
| Queue / Layer Mask | Opaque / `SeeThrough` |
| Stencil | Override ✔, Value `1`, Compare `NotEqual`, Pass `Keep` |

Résultat : le sol est découpé par le disque, on voit la bordure et le tuyau du layer `Hole` à travers. Ouvrir le **Frame Debugger** pour vérifier l'ordre des passes et les états de stencil.

### 7. L'astuce physique (30 min)

L'illusion visuelle ne suffit pas : le sol a toujours un collider. On joue donc sur les layers physiques.

- **Matrice de collision** (*Project Settings → Physics*) : `Ground` (objets) entre en collision avec `Default`, `SeeThrough` (le sol) et `Hole` ; `Hole` n'entre **pas** en collision avec `SeeThrough` ni `Default`.
- Compléter `PhysicLayerSwitch` :
  - `OnTriggerEnter` : si l'objet n'a pas de `SizeRange`, ou si `m_size <= m_sizeThreshold`, le passer dans `m_holeLayer` → il traverse le sol et tombe dans le tuyau ;
  - `OnTriggerExit` : le remettre dans `m_defaultLayer`.

### 8. Faire grandir le trou (20 min)

- `GrowthSignal` : un trigger au fond du tuyau appelle `Hole.Expand()`.
- `Hole.Expand()` : agrandit le trou (`transform.DOScale(scale * m_growthFactor, .3f).SetEase(Ease.OutBounce)`) et incrémente `m_sizeThreshold`. Sans DOTween : simple `transform.localScale *= m_growthFactor` ou une coroutine.
- Régler les `SizeRange` des objets (cubes, sphères, table) pour créer une progression.

### 9. Pour aller plus loin (15 min + bonus)

- Remplacer les Render Objects par une **ScriptableRendererFeature** écrite à la main avec l'API **Render Graph** (Unity 6).
- Plusieurs trous simultanés (valeurs de stencil différentes).
- Ombre portée à l'intérieur du trou, effet de bord (outline) avec une 3e passe.
- Animation des objets qui tombent (rotation, son, particules).

## Points de vigilance

- L'ordre des Renderer Features dans la liste compte : `Mask` doit être avant `SeeThrough`.
- Un layer oublié dans l'Opaque Layer Mask = effet cassé : premier réflexe, le Frame Debugger.
- Le projet compile sans DOTween (l'appel est commenté dans `Hole.cs`) ; l'importer pour l'animation de rebond.
