# Color Stack

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/Color-Stack/)**

A hyper-casual color-sorting puzzle built in Unity. Select colored plates/cards and shift them into matching color stacks, clearing each level by grouping every tint correctly.

## Gameplay / Features

- Level-based play with a series of level scenes in `Assets/Scenes`
- Tap-to-select and shift mechanics for moving colored plates between stacks (`Selecter`, `PlatteMaker`)
- Color tint matching with line/stack completion checks (`ColorLine`, `colortints`, `colortoplatte`)
- Win panel with next-level and restart flow (`UiManager`)
- Particle pop effects, background manager, music and sound
- Banner, interstitial and rewarded ads

## Tech Stack

- Unity 2021.3.12f1
- C#
- DOTween (Demigiant), TextMesh Pro, uGUI
- Google Mobile Ads (AdMob)

## Project Structure

- `Assets/Scripts — Selecter, PlatteMaker, ColorLine, UiManager and level loading`
- `Assets/Scenes — the level scenes`
- `Assets/Prefabs, Assets/Models, Assets/_Materials — plates and materials`
- `Assets/Sounds — audio clips`

## Getting Started

1. Clone the repository:
   ```bash
   git clone https://github.com/ahsan-rana007/Color-Stack.git
   ```
2. Open the project folder in Unity Hub with the editor version listed above.
3. Open a level scene from `Assets/Scenes` (for example `Level 1.unity`) and press Play.
4. For an Android build, switch the platform in Build Settings and configure your own signing keystore (keystores are not included in this repo).

## Notes

- AdMob IDs are replaced with placeholders — add your own before publishing.
- ProjectSettings in this archive are in Unity's binary format; if Unity prompts to upgrade/convert settings on first open, accept and re-check the product name and build scene list.
- No signing keystore is included.
