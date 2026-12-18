# Space Invaders - Final Exam Practical (2D)

- **Name:** Ahmed Mounib
- **Student ID:** 100791126
- **Course:** INFR 3110U - Game Engine Design & Implementation
- **Engine:** Unity 6000.5.8f1, URP 2D
- **Build (Windows):** TODO: paste the GitHub Release link
- **Scene to open:** `Assets/Scenes/SampleScene`

## The game

Move the cannon and shoot the aliens before they reach you. Clearing all 55 starts a faster wave. You have 3 lives.

**Controls:** A/D or arrow keys to move, Space to shoot, R to restart, Esc to quit.

**Scene choices:** everything is made from Unity's square sprite, so it looks like the pixel art of the original. I kept the parts that make it feel like Space Invaders: five rows of aliens, four green shields that break apart, the cannon at the bottom and the score at the top. Each alien type has its own colour so the rows are easy to tell apart.

**Simplified:** no UFO, no sound, and any alien can shoot, not just the bottom ones.

## Singleton and Factory

**Singleton** (`GameManager`, `WaveManager`): makes sure there is only one of something and lets every script reach it. There is only one score and one current wave, so two copies could disagree.

**Factory** (`AlienFactory` with `SquidFactory`, `CrabFactory`, `OctopusFactory`): each factory overrides `CreateAlien()` to make its own alien. The formation has one factory per row and just asks for "an Alien". Squid, Crab and Octopus inherit from `Alien` and are worth 30, 20 and 10 points. I can change a row by swapping its factory in the Inspector.

## Observer and State

**Observer** (`GameEvents`): one script announces something and others react, without knowing about each other. When an alien is destroyed, the score goes up, the formation updates and speeds up, the wave-cleared check runs and an explosion appears. The alien itself does not know about any of them.

**State** (`PlayerStates`, used by `PlayerCannon`): the cannon is Active, Destroyed or Respawning, and each one is its own class. Only Active can shoot or be hit. This avoids a lot of if statements checking what the player is allowed to do.

## Dirty Flag and Object Pooling

**Dirty Flag** (`AlienFormation`, `HUD`): a bool that says "this changed, work it out again".
- The formation needs its left, right and bottom edges to know when to turn. That means checking every alien, so it only happens after an alien is destroyed, not on every step.
- The HUD only redraws when something changed. Losing the last life raises the event twice, but the text is still only redrawn once that frame.

**Object Pooling** (`ObjectPool`): I used my own pool instead of Unity's. Player bullets, alien bullets and explosions are made once at the start, then turned on and off. They appear all the time, so this avoids creating and destroying objects during play.

## Plugin

`InvadersPlugin.dll` is my own C++ plugin. The code is in `NativePlugin/InvadersPlugin.cpp` and Unity calls it from `InvadersPlugin.cs`. It does two things:
- **Combo:** kills within 1 second of each other are worth more, up to x5.
- **Difficulty:** works out how fast the aliens march and shoot, from the wave number and how many are left.

I used a plugin for this because the scoring and difficulty rules are only maths. They stay in one place, separate from the Unity scripts, and could be used in another game.

## Sources and AI use

### Code reused from my Coin Collector project

[Coin Collector](https://github.com/AhmedThaGreat/INFR-3110) is my INFR 3110 course project, built from the lectures and labs.

| This project | From Coin Collector | What changed |
| --- | --- | --- |
| `Singleton.cs` | `Singleton.cs` | Same code |
| `ObjectPool.cs` | `SimplePool.cs` | Makes every object at the start |
| `GameEvents.cs` | `GameEvents.cs` | New events for this game |
| `PlayerStates.cs`, `PlayerCannon.cs` | `PlayerStates.cs`, `PlayerStateMachine.cs` | New states: Active, Destroyed, Respawning |
| `AlienFactory.cs` and its child classes | `PickUpFactory.cs` | Split into one factory per alien |
| `InvadersPlugin.cpp` | `NativePlugin` combo (`RegisterCoin`) | 1 second combo, and new difficulty functions |

### References

The code was written from the lecture slides and Coin Collector. The websites explain the same patterns and were used to check and support the explanations above.

| Topic | Lecture slides | Website |
| --- | --- | --- |
| Singleton | 36-42 | [Game Programming Patterns: Singleton](https://gameprogrammingpatterns.com/singleton.html) (R. Nystrom) |
| Factory | 43-47 | [Refactoring.Guru: Factory Method](https://refactoring.guru/design-patterns/factory-method) |
| Observer | 87-102 | [Refactoring.Guru: Observer](https://refactoring.guru/design-patterns/observer) |
| State | 103-109 | [Refactoring.Guru: State](https://refactoring.guru/design-patterns/state) |
| Dirty Flag | 128-138 | [Game Programming Patterns: Dirty Flag](https://gameprogrammingpatterns.com/dirty-flag.html) (R. Nystrom) |
| Object Pooling | 139-145 | [Game Programming Patterns: Object Pool](https://gameprogrammingpatterns.com/object-pool.html) (R. Nystrom) |
| Plugin / DLL | 63-86 | [Unity Manual: Call unmanaged functions](https://docs.unity3d.com/6000.5/Documentation/Manual/plug-ins-native-invoke-unmanaged.html) and [DllImport](https://docs.unity3d.com/6000.5/Documentation/Manual/plug-ins-native-dllimport.html) |
| Alien types and points | - | [Shmups Wiki: Space Invaders](https://shmups.wiki/library/Space_Invaders) |
| Aliens speeding up | - | [IEEE Spectrum: The Secrets of Space Invaders](https://spectrum.ieee.org/space-invaders/particle-1) |

### Game assets

No art or sound was downloaded.

- **Aliens, cannon, shields, bullets and explosions:** built in this project from Unity's [Square 2D primitive](https://docs.unity3d.com/6000.5/Documentation/Manual/2DPrimitiveObjects.html). The alien shapes copy the look of the original pixel art from [Space Invaders](https://en.wikipedia.org/wiki/Space_Invaders) (Taito, 1978).
- **Text:** Unity's built-in `LegacyRuntime` font.
- **Packages:** Unity URP and 2D Sprite. The Unity Pipeline package was only used for editor automation, not in the game.
### AI Disclosure
AI helped me create the structure for the ReadME and referenced everything(I posted the links I used), and helped me fix bugs from code I brought in from the GitHub.
Ai helped me fix any bugs that I had, and provided some good sources to use, before the exam.