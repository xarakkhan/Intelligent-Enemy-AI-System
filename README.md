
# Intelligent Enemy AI System in Unity

## Project Overview

This project implements an intelligent enemy behavior system within a 3D indoor environment using Unity and C#. The system demonstrates fundamental Game AI concepts through a finite-state enemy controller capable of patrolling designated areas, detecting the player, initiating pursuit, and resuming patrol when the target is lost.

Developed as part of the **CSC495 – Game Development** course at **COMSATS University Islamabad, Abbottabad Campus**, the project integrates Unity's Navigation Mesh (NavMesh) system with animated Mixamo characters to create realistic navigation and enemy behavior.

---

## Key Features

- Intelligent enemy patrol system using multiple waypoints
- Real-time player detection based on proximity
- Dynamic chase behavior using Unity NavMeshAgent
- Automatic return-to-patrol mechanism
- Third-person player controller
- Smooth character animations (Idle, Walk, Run)
- Indoor environment with navigable rooms and corridors
- Obstacle-aware pathfinding and movement
- Unity AI Navigation integration
- Finite State Machine (FSM) based enemy logic

---

## AI Behavior Architecture

The enemy operates using a simple Finite State Machine (FSM) consisting of two primary states:

### Patrol State
The enemy continuously navigates predefined waypoints distributed across the environment.

### Chase State
When the player enters the detection radius, the enemy switches to pursuit mode and dynamically updates its path toward the player's current position.

### Return-to-Patrol Behavior
If the player successfully escapes beyond the configured lose radius, the enemy abandons pursuit and resumes its patrol route from the nearest waypoint.

---

## Technologies Used

- **Unity Engine**
- **C#**
- **Unity AI Navigation**
- **NavMesh & NavMeshAgent**
- **Mixamo Character Assets**
- **Animator Controller**
- **Character Controller Component**

---

## Gameplay Controls

| Action | Input |
|----------|--------|
| Move Forward | W |
| Move Backward | S |
| Move Left | A |
| Move Right | D |
| Sprint | Left Shift |

---

## Project Components

### Player System
- Keyboard-based movement
- Sprint functionality
- CharacterController-based collision handling
- Animation state management

### Enemy System
- Waypoint navigation
- Detection radius monitoring
- Dynamic path recalculation
- State-based AI transitions
- Obstacle avoidance through NavMesh

### Environment
- Indoor facility layout
- Multiple interconnected rooms
- Navigation corridors
- Interactive obstacles
- Optimized navigation mesh

---

## Folder Structure

```text
Assets/
├── Animations/
├── Materials/
├── Models/
│   ├── Player/
│   └── Enemy/
├── Prefabs/
├── Scenes/
├── Scripts/
├── Textures/
└── Evidence/
```

---

## Learning Objectives Demonstrated

This project demonstrates practical implementation of:

- Artificial Intelligence in Games
- Finite State Machines (FSM)
- Pathfinding and Navigation Systems
- Character Animation Systems
- Player-Enemy Interaction Logic
- Unity Navigation Technologies
- Game Environment Design

---

## Future Enhancements

Potential improvements include:

- Line-of-sight detection using raycasting
- Field-of-view based enemy perception
- Multiple enemy NPCs
- Stealth gameplay mechanics
- Alert and investigation states
- Audio-based detection system
- Advanced combat mechanics

---

## Author

**Muhammad Zarak Khan**

Department of Computer Science  
COMSATS University Islamabad, Abbottabad Campus

---

## Academic Information

**Course:** CSC495 – Game Development  
**Project Type:** Unity AI Navigation and Enemy Behavior System  
**Engine:** Unity 3D  
**Programming Language:** C#

---

## License

This repository is maintained for educational and academic purposes.

