<<<<<<< HEAD
# IGP Space Shooter
=======
# Introduction to Game Programming Project: Space Shooter Game
>>>>>>> 5fd920c1348ba74444a85a52925019d3e810ba98

IGP Space Shooter is a 2D side-scrolling space shooter game developed using Unity. The project aims to provide an engaging arcade-style experience where players navigate a spaceship, dodge or destroy incoming asteroids and enemy spacecraft, and aim for the highest score through a dynamic combo multiplier system.

## About the Project

The purpose of this project is to create a complete, playable 2D arcade shooter that demonstrates core game development principles such as parallax scrolling, object pooling/instantiation, collision detection, and user interface management. It addresses the need for a foundational framework that can be expanded into a larger, more complex game.

## Features

*   **Player Movement & Combat:** The player can control a spaceship using keyboard inputs (WASD) and shoot plasma projectiles (Spacebar) to defeat enemies.
*   **Dynamic Enemy Spawning:** Enemies, including space bats, enemy ships, and asteroids, are procedurally spawned at randomized vertical positions to keep the gameplay unpredictable.
*   **Health System:** Both the player and specific enemies feature health bars. The player's health decreases upon collision with enemies or their projectiles, while enemies display a temporary health bar when taking damage.
*   **Score and Multiplier System:** Defeating enemies grants points. The game features a combo system where rapidly killing enemies within a 2-second window increases the score multiplier.
*   **Parallax Background:** The game utilizes a layered, scrolling background (planets, stars, and space) moving at different speeds to create a sense of depth and continuous forward movement.
*   **Animated Entities & Sounds:** Incorporates muzzle flashes, shooting sounds, and directional movement animations for a more polished feel.

## Technologies Used

*   **Unity Engine** — Core game engine used for rendering, physics, and scene management.
*   **C#** — Primary programming language for scripting all game logic, mechanics, and behaviors.
*   **TextMesh Pro (TMPro)** — Used for high-quality, scalable score and multiplier UI rendering.

## Project Structure

```text
Project/
├── Assets/
│   ├── Prefabs/          # Pre-configured game objects (enemies, player, bullets)
│   ├── Scenes/           # Unity scene files (game levels and menus)
│   └── Scripts/          # C# source code for game mechanics
│       ├── PlayerKontrol.cs     # Manages player movement, health, and shooting
│       ├── DusmanKod.cs         # AI for shooting enemies
│       ├── AstreoidKod.cs       # Logic for destructible asteroids
│       ├── ArkaplanKod.cs       # Handles parallax background and enemy spawning
│       └── Skor.cs              # Singleton score and multiplier manager
```

## Technical Details

*   **Component-Based Architecture:** The game heavily relies on Unity's `MonoBehaviour` system, attaching specific logic scripts (e.g., `PlayerKontrol`, `PlazmaKod`) directly to game objects.
*   **Object Lifecycle Management:** To prevent memory leaks, instantiated objects like bullets (`PlazmaKod`, `PlazmaKodDusman`) and off-screen enemies have a defined lifetime using `Destroy(gameObject, lifetime)`.
*   **Singleton Pattern:** The `Skor.cs` script utilizes a Singleton pattern (`public static Skor _instance;`) to ensure there is only one globally accessible score manager across the game, preventing duplicate UI instances.
*   **Physics and Collision:** Collision detection is handled entirely through 2D physics triggers (`OnTriggerEnter2D`) comparing tags (e.g., "mermi", "dusman", "Player") to apply damage or destroy objects.
*   **Procedural Spawning & Parallax:** `ArkaplanKod.cs` manages an infinite background loop and sequentially instantiates obstacles and enemies from an `ArrayList` of predefined Y-coordinates based on a timer (`Time.deltaTime`).

## Installation and Execution

<<<<<<< HEAD
1.  Download and install [Unity Hub](https://unity.com/download) and a compatible Unity Editor version (recommended 2022+).
2.  Clone or download this repository to your local machine.
3.  Open Unity Hub, click on **Add**, and select the project folder (`IGP-Space-Shooter`).
4.  Open the project.
5.  In the Project window, navigate to `Assets/Scenes/` and double-click the main scene file to load it.
6.  Click the **Play** button at the top of the Unity Editor to run the game.

## Usage

*   **W, A, S, D:** Move the spaceship Up, Left, Down, and Right respectively.
*   **Spacebar:** Fire plasma projectiles.
*   **Objective:** Survive as long as possible by dodging enemy fire and destroying obstacles. Keep shooting enemies rapidly to build up your score multiplier. If the health bar reaches zero, the level will restart.

## Project Visuals or Demo

[![Project Demo Video](./gifs/igpspaceshooter.gif)](https://youtu.be/NJVrrrmKxWQ)

## Development Process

During the development process of this project, AI-assisted tools were utilized for code suggestions, bug analysis, technical research, and accelerating the development timeline. The overall project architecture, feature specification, integrations, testing, and final technical decisions were evaluated and implemented by the developer.

## Future Improvements

*   **Object Pooling:** Replace the continuous `Instantiate` and `Destroy` calls with an Object Pool pattern to improve performance and reduce garbage collection spikes.
*   **Level Progression:** Introduce distinct levels, boss fights, and increasing difficulty curves over time.
*   **Power-ups:** Add collectible items that temporarily enhance player weapons, speed, or health.
*   **Main Menu and Pause Screen:** Implement a proper UI flow for starting the game, pausing, and viewing high scores.

## Developer

* **Developer:** Muhammed Yusuf Öngel
* **Assets:** [https://assetstore.unity.com/packages/2d/characters/warped-space-shooter-181590](https://assetstore.unity.com/packages/2d/characters/warped-space-shooter-181590)
* **GitHub:** [https://github.com/MuhammedYusufOngel](https://github.com/MuhammedYusufOngel)
* **LinkedIn:** [https://www.linkedin.com/in/muhammed-yusuf-öngel-56a399302/](https://www.linkedin.com/in/muhammed-yusuf-öngel-56a399302/)
* **Portfolio:** [https://muhammedyusufongel.github.io](https://muhammedyusufongel.github.io)
=======
The images are included below as program output examples:

![Image 1](./images/image_1.png)
![Image 2](./images/image_2.png)
![Image 3](./images/image_3.png)
>>>>>>> 5fd920c1348ba74444a85a52925019d3e810ba98
