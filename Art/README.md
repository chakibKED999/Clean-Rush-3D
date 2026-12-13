# Blender art and map editing

The six level files have collections for the walkable area, horizon and gameplay markers. The markers are Blender empties. Their custom property `rush_marker` determines the role. Use **Material** for the solid viewport color. The palette comes from each material's **Viewport Display > Color**.

| Marker | What to edit |
| --- | --- |
| `start` | One per level. Pip faces positive Blender Y. |
| `trash` | Duplicate and move one for an extra piece. The game counts these automatically. |
| `enemy` | Starting point and home of a roaming enemy. The mission specifies the species. |
| `heal` | One heart refill. |
| `block` | A round solid footprint. Size sets the collision radius. Move it with its prop. |
| `canopy` | A circle at the lowest branch or awning, used by the third-person camera. |
| `trap` | A red jump hazard. Keep its original display size so the artwork matches. |
| `mist` | Falling spray. Vertical position gives height and display size controls width. |

The playable floor is horizontal. Keep pickups and spawns within 16 metres of the center along both axes. The river crossing and shallow pool footprints live in `Game.cs`. If you change either bank, update `Dry` or `Pool` too. In Blender, X and Y are ground coordinates and Z is height. The exporter converts these to game coordinates X, Z and Y respectively.

## Export a manual edit

Save the edited Blender file first. From the Unity project folder, use the following PowerShell commands, adjusting the installation path if needed.

```powershell
$blender = 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe'
& $blender -b Art/Beach.blend --python-exit-code 1 -P Art/build.py -- export
& $blender -b Art/Cast.blend --python-exit-code 1 -P Art/build.py -- export
.\Tools\build.ps1 -Test
```

Each command with `-- export` writes only the matching runtime pack in `Assets/CleanRush/Resources`. Unity will reimport the pack. The Windows player embeds it at build time. Your Blender files belong in `Art` so Unity can open the project without invoking Blender.

In `Cast.blend` keep the `rush_model` property on each animated part. The object origin is its pivot. The exporter ignores sheet positions for these models and applies their rotations and scales. Modifiers are evaluated. Stage animation is driven in `Stage.cs`. Environment meshes are baked together per level.

## Regenerate from the Python models

`meshkit.py` provides mesh helpers and the exporter. `cast.py` defines the actors and props. `islands.py` builds the levels. The following generation commands **overwrite the corresponding .blend files** as well as their packs. Save any manual edits elsewhere before using them.

```powershell
& $blender -b --factory-startup --python-exit-code 1 -P Art/build.py -- cast
& $blender -b --factory-startup --python-exit-code 1 -P Art/build.py -- 0
& $blender -b --factory-startup --python-exit-code 1 -P Art/build.py
```

Use numbers 0 through 5 for Beach, Forest, Jungle, River, Falls and City. Omitting the final selector rebuilds all seven files. The compressed CR03 files contain an ASCII marker list and triangle positions with baked per-face colors.

## Refresh the mission cards and UI

The game ships with an atlas and both font licenses. Regeneration uses Python 3 with Pillow and FreeType. The desktop player's `--cards` command renders the levels with a wide camera. Wait for the command to finish before regenerating the atlas.

```powershell
.\Tools\build.ps1
Start-Process -FilePath .\Builds\CleanRush.exe -ArgumentList '--cards', 'Art\Cards' -WindowStyle Hidden -Wait
python Art/atlas.py
.\Tools\build.ps1 -Test
```

The atlas packs the wordmark, HUD icons, level cards and type. After changing the logo's dimensions, adjust its sprite rectangle in `Core/Hud.cs`.

