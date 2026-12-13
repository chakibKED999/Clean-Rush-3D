# Clean Rush

**Clean Rush is a single-player 3D cleanup game for Windows.** You play as Pip, a little robot with a sprout on its head and a rubber duck on its vacuum. Your job is to collect **78 pieces of litter across six missions**, from a crab-infested beach to a city full of flying saucers.

![Pip on the beach with a crab, a lighthouse and the Clean Rush title menu](Art/Cover.png)

[Watch 37 seconds of gameplay](https://github.com/chakibKED999/Clean-Rush-3D/raw/refs/heads/main/CleanRush-Gameplay.mp4) · [Controls](#controls) · [Run the game](#run-the-game)

## How to play

Find every piece of litter to unlock the next mission. Walk over nearby trash or aim the vacuum to pull it in from a distance. Look back as you go and you'll see starfish, flowers and chalk drawings where the litter used to be.

- **Choose your view.** Start in first person to line up the vacuum. Switch to third person at any time to see what's sneaking up behind Pip.
- **Follow the gold dots.** The radar shows litter in gold, enemies in red and traps in orange. Scan for a five-second hint. The last three pieces are highlighted automatically.
- **Make a splash.** Spray water to stun a troublemaker. Every third pickup also sends a wave of bubbles out from the spot you just cleaned, stunning nearby enemies.
- **Protect your five hearts.** Enemy hits and ground traps each cost one heart. Jump over traps and collect heart refills along the way. If you run out of hearts, retry the current mission.

Each mission is worth **three stars**. Earn one for cleaning the whole area, one for meeting the target time and one for finishing without taking a hit. You can keep playing after the target time passes. The game saves your unlocked missions, best times and star records locally.

## The six missions

| Location | Mission | Litter | Target | What to watch for |
| --- | --- | ---: | ---: | --- |
| <img src="Art/Cards/Beach.png" alt="Beach" width="165"> | **Pinch Point** | 9 | 0:55 | When a crab raises both claws, step out of its path. |
| <img src="Art/Cards/Forest.png" alt="Forest" width="165"> | **Acorn Acres** | 11 | 1:10 | Watch for giant acorns rolling between the trees. |
| <img src="Art/Cards/Jungle.png" alt="Jungle" width="165"> | **Hopscotch Ruins** | 13 | 1:20 | Frogs leap at your last position. Keep moving. |
| <img src="Art/Cards/River.png" alt="River" width="165"> | **Quackwater** | 14 | 1:35 | Pick a bridge and dodge the ducks in sunglasses. |
| <img src="Art/Cards/Falls.png" alt="Waterfalls" width="165"> | **Fizzy Falls** | 15 | 1:40 | Storm clouds dive at Pip, and the shallow pool slows you down. |
| <img src="Art/Cards/City.png" alt="City" width="165"> | **Orbit Plaza** | 16 | 1:50 | Sidestep the purple goo that aliens fire from their saucers. |

## Controls

| Action | Keyboard and mouse |
| --- | --- |
| Move | `WASD` or `ZQSD` |
| Look around | Mouse or arrow keys |
| Vacuum litter | Hold left mouse button |
| Spray water | Right mouse button |
| Scan for litter | `E` |
| Switch camera | `V` or `C` |
| Jump | `Space` |
| Sprint | `Shift` |
| Pause, retry or adjust look sensitivity | `Esc` |
| Mute music and sound effects | `M` |
| Confirm | `Enter` |
| Toggle fullscreen in the Unity build | `Alt` + `Enter` |

## How we built it

| Tool | What we used it for |
| --- | --- |
| **Unity 2022.3.62f3** | One Unity scene loads all six missions. Unity handles 3D rendering, input, audio playback and the Windows build. |
| **C#** | Player movement, camera switching, enemy behavior, collisions, scoring and saves. The game also generates the music, squeaks and splashes in C#. |
| **Blender 5.3** | Low-poly models for Pip, the creatures, props and environments. Markers in each level define where litter, enemies, traps and hearts appear. |
| **Python and Pillow** | Blender scripts generate and export the 3D assets. Pillow combines the interface artwork, icons, lettering and mission cards into one texture. |

The interface uses **Lilita One** and **Nunito**. Their SIL Open Font Licenses are included in `Art/Fonts`.

## Run the game

**On Windows**, extract the full game package and open `CleanRush.exe`. Keep `CleanRush_Data` and the other files beside the executable. Choose **Play** to start or **Missions** to revisit an unlocked area.

**From the Unity project**, follow these steps.

1. In Unity Hub, add the folder containing `Assets`, `Packages` and `ProjectSettings`. Open it with **Unity 2022.3.62f3**.
2. Open `Assets/Scenes/CleanRush.unity` or choose **Clean Rush → Open game**. Press **Play**. The exported models are included, so you can run the game without installing Blender.
3. To build for Windows, choose **Clean Rush → Check campaign**, then **Clean Rush → Build Windows x64**. The build appears in `Builds/UnityWindows`.

<details>
<summary><strong>Editing levels and testing the game</strong></summary>

### Level design

Select **Clean Rush** in the Unity Hierarchy. Pick a mission under **Entry** and choose **Frame level** to inspect the layout. Set **Entry** back to **Title** before building.

The `Art` folder contains six editable Blender environments and `Cast.blend` for the characters and props. The [Blender guide](Art/README.md) explains how to move markers and export changes.

### Code and tests

- `Assets/CleanRush/Core` contains the game rules, camera logic, animation, interface and audio synthesis.
- `Assets/CleanRush/Runtime` and `Assets/Editor` connect the game to Unity and provide the editor tools.
- `Player` contains a separate Windows player built with .NET Framework 4.8 and OpenGL. It uses the same C# gameplay code and exported models.
- `Tests` covers mission completion at 30, 60 and 144 frames per second, enemy attacks, jumping, healing, retries and saved progress.

Run these checks from the project root in PowerShell. The C# tests use the .NET SDK and .NET Framework. The asset checks use Python 3 and Blender 5.3.

```powershell
.\Tools\build.ps1 -Test
python Tools/check_assets.py
blender -b --factory-startup --python-exit-code 1 -P Tools/check_blender.py
```

Run the Unity build with `--capture-tour` to save the title screen and both camera views of every mission in a `Tour` folder beside the executable. This uses a temporary profile.

</details>
