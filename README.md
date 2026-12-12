# Unity Boss AI & Combat Prototype

A source-code showcase from a 3D Unity game prototype developed as a two-person university team project. It focuses on a C# boss controller, state-based enemy behaviour, player combat and basic character/camera controls.

> **Repository scope:** This repository contains the C# scripts and their Unity metadata files. It does not include the original Unity scene, project settings, Animator Controller or character assets, so it is a code showcase rather than a ready-to-open playable project.

## What it demonstrates

- An enum-based boss AI state machine.
- Idle and chase behaviour controlled by the player's distance.
- Three attack states with configurable animation durations.
- An enraged phase when health reaches 50% or below, with faster movement and a different attack selection.
- Health management, damage handling and a death transition.
- Player attack detection using `Physics.OverlapSphere` and a `LayerMask`.
- Character movement using Unity's `CharacterController`.
- A smooth-follow camera using `Vector3.Lerp`.

## State machine overview

```mermaid
stateDiagram-v2
    [*] --> Idle

    Idle --> Chasing: Player enters chase range
    Idle --> Enraged: Damage leaves health at 50% or below
    Idle --> Dead: Health reaches zero

    Chasing --> Idle: Player leaves chase range
    Chasing --> Attack1: Player enters attack range
    Chasing --> Attack3: Player enters attack range
    Chasing --> Enraged: Damage leaves health at 50% or below
    Chasing --> Dead: Health reaches zero

    Attack1 --> Chasing: Attack ends with health above 50%
    Attack3 --> Chasing: Attack ends with health above 50%
    Attack1 --> Enraged: Damage leaves health at 50% or below
    Attack3 --> Enraged: Damage leaves health at 50% or below
    Attack1 --> Enraged: Attack ends with health at 50% or below
    Attack3 --> Enraged: Attack ends with health at 50% or below
    Attack1 --> Dead: Health reaches zero
    Attack2 --> Dead: Health reaches zero
    Attack3 --> Dead: Health reaches zero

    Enraged --> Idle: Player leaves chase range
    Enraged --> Attack1: Player enters attack range
    Enraged --> Attack2: Player enters attack range
    Enraged --> Dead: Health reaches zero
    Attack2 --> Enraged: Attack ends

    Dead --> [*]
```

During the normal chase phase, the boss chooses between `Attack1` and `Attack3`. In the enraged phase, it chooses between `Attack1` and `Attack2`. Damage that leaves the boss at 50% health or below switches it to `Enraged` immediately, unless it has already entered the `Dead` state.

## Animator Controller

The Unity Animator Controller organises the character and boss animation states and their transitions. The screenshot below shows the configured animation graph, including movement, attack, hit and death-related states.

![Unity Animator Controller graph](docs/screenshots/animator-controller.png)

The Animator Controller is separate from the C# boss AI state machine: the script controls gameplay behaviour, while the Animator Controller manages animation playback. The screenshot is provided as a visual reference; the original Animator Controller asset is not included in this scripts-only repository.

## Project structure

```text
Assets/
└── AIBoss/
    └── Scripts/
        ├── BossController.cs
        ├── PlayerAttack.cs
        ├── PlayerFollowCamera.cs
        └── PlayerMovement.cs
docs/
└── screenshots/
    └── animator-controller.png
```

## Script responsibilities

| Script | Responsibility |
|---|---|
| `BossController.cs` | Boss health, state transitions, distance checks, movement, attack timing and Animator parameters. |
| `PlayerAttack.cs` | Detects a player attack with a sphere overlap and applies damage to a `BossController` on the hit collider or its parent. |
| `PlayerMovement.cs` | Reads horizontal and vertical input axes and moves a `CharacterController`. |
| `PlayerFollowCamera.cs` | Smoothly follows a target transform and looks towards it. |

## Integration notes

The original project was configured with **Unity 6000.2.7f2**.

To integrate the scripts into a Unity project:

1. Copy `Assets/AIBoss/Scripts/` into the `Assets/` folder of a Unity project.
2. Add a `CharacterController` to the player object and attach `PlayerMovement`.
3. Attach `PlayerAttack` to the player, create an attack-point transform, and assign the attack point and enemy layer mask in the Inspector.
4. Attach `BossController` to the boss object. The same object must also have the Animator component used by the script. Assign the player transform and configure the boss collider.
5. Make sure the Animator Controller defines the parameters used by the scripts: `IsMoving`, `InBattle`, `Attack1`, `Attack2`, `Attack3`, `Hit` and `IsDead`.
6. Attach `PlayerFollowCamera` to the camera and assign the player transform as its target.

The boss moves directly through transform updates rather than using a `NavMeshAgent`.

## Implementation notes

- The boss uses Animator parameters and triggers to control movement, combat, damage and death animations.
- Attack states use configurable durations before transitioning back to `Chasing` or `Enraged`, depending on the boss's health.
- The scripts use an Animator on the same GameObject as `BossController`; the Animator Controller and its transitions must be configured in Unity.
- This repository focuses on the C# implementation and does not include a playable scene or the assets required to run the prototype as supplied.

## Technologies

C#, Unity, object-oriented programming, enum-based state machine, Unity Physics, Animator, CharacterController.
