# Lucky Fortune – Slot Machine

A 2D slot machine game developed using **Unity 6.6** and C#. The game features three spinning reels, randomized symbols, a player credit system, and a playable WebGL build.

## Features

- Interactive 2D slot machine interface.
- Three spinning reels with randomized symbols.
- Lever animation triggered by the Spin button.
- Randomized reel outcomes.
- Player balance and spin cost system.
- Winning condition and payout system.
- Insufficient credits detection.
- WebGL build for browser-based gameplay.

## Gameplay Rules

- Starting balance: 1,000 credits.
- Spin cost: 10 credits.
- Winning payout: 100 credits.
- A win occurs when all three centre symbols match.
- Each unsuccessful spin deducts the spin cost.

## Controls

- Click the **Spin** button to play.
- Press **Space** to trigger a spin (testing control).

## Built With

- Unity 6.6
- C#
- TextMeshPro
- Unity UI System

## Project Structure

```text
LuckyFortune-Slot-Machine/
├── Assets/
│   ├── Art/
│   ├── Animations/
│   ├── Prefabs/
│   ├── Scenes/
│   ├── Scripts/
│   ├── Sounds/
│   └── UI/
├── Build/
│   └── WebGL/
├── Packages/
├── ProjectSettings/
└── README.md
```

## WebGL Build

A playable WebGL build is included in:

`Build/WebGL/`

The build can be run using a local web server or hosted on a compatible static web hosting service.

## How to Run the Project

1. Clone or download this repository.
2. Open the project using Unity Hub.
3. Use Unity 6.6 or a compatible version.
4. Open `Assets/Scenes/MainGame`.
5. Press Play to run the game.

## Developer

Developed as a Unity game development project.