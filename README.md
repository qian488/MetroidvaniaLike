# Unity RPG Project

A 2D RPG game built with Unity 6, featuring a comprehensive state machine system, skill tree mechanics, and combat system.

## 🎮 Project Overview

This is a 2D side-scrolling RPG game that includes:
- **Player Character System**: Complete player controller with movement, jumping, dashing, and combat
- **Enemy AI System**: State-based enemy AI with different behaviors (idle, move, attack, battle, stunned)
- **Skill System**: Skill tree with unlockable abilities and skill management
- **Combat System**: Attack combos, counter-attacks, and status effects
- **UI System**: Health bars, skill tooltips, and skill tree interface
- **VFX System**: Visual effects for combat and abilities

## 🛠️ Technical Features

### Architecture
- **State Machine Pattern**: Clean separation of player and enemy states
- **Entity System**: Base entity class with shared functionality
- **Component-Based Design**: Modular systems for stats, combat, health, and VFX
- **Event-Driven Architecture**: Decoupled communication between systems

### Core Systems

#### Player System
- **Movement**: Smooth 2D platformer movement with air control
- **Combat**: Basic attacks, jump attacks, and counter-attacks
- **Skills**: Dash ability and skill tree progression
- **States**: Idle, Move, Jump, Fall, Wall Slide, Wall Jump, Dash, Attack, Dead

#### Enemy System
- **AI States**: Idle, Move, Attack, Battle, Dead, Stunned
- **Player Detection**: Raycast-based player detection system
- **Combat AI**: Battle state with attack patterns and retreat mechanics

#### Skill System
- **Skill Tree**: Visual skill tree with unlockable nodes
- **Skill Data**: ScriptableObject-based skill configuration
- **Skill Manager**: Handles skill unlocking and usage

#### Stat System
- **Modular Stats**: Separate stat groups for offense, defense, resources, and major stats
- **Stat Setup**: Configurable stat initialization via ScriptableObjects
- **Status Effects**: Slow effects and other status modifications

## 📁 Project Structure

```
Assets/
├── Scripts/
│   ├── Player/           # Player-specific scripts and states
│   ├── Enemy/            # Enemy AI and states
│   ├── Entity/           # Base entity system
│   ├── StateMachine/     # State machine implementation
│   ├── SkillSystem/      # Skill tree and abilities
│   ├── StatSystem/       # Character statistics
│   ├── UI/               # User interface components
│   ├── VFX/              # Visual effects
│   └── Interface/        # Common interfaces
├── Animations/           # Animation controllers and clips
├── Graphics/             # Sprites and visual assets
├── Data/                 # ScriptableObject data files
├── Prefab/               # Prefabricated game objects
└── Scenes/               # Game scenes
```

## 🎯 Key Components

### Player States
- `PlayerIdleState`: Idle animation and input handling
- `PlayerMoveState`: Horizontal movement with physics
- `PlayerJumpState`: Jump mechanics with air control
- `PlayerFallState`: Falling physics and landing detection
- `PlayerWallSlideState`: Wall sliding mechanics
- `PlayerWallJumpState`: Wall jump implementation
- `PlayerDashState`: Dash ability with cooldown
- `PlayerBasicAttackState`: Basic attack combos
- `PlayerJumpAttackState`: Air attack mechanics
- `PlayerCounterAttackState`: Counter-attack system

### Enemy States
- `EnemyIdleState`: Idle behavior and player detection
- `EnemyMoveState`: Patrol movement patterns
- `EnemyAttackState`: Attack patterns and damage dealing
- `EnemyBattleState`: Combat engagement with player
- `EnemyStunnedState`: Stunned state after counter-attack
- `EnemyDeadState`: Death animation and cleanup

### Core Systems
- `Entity`: Base class for all game entities
- `StateMachine`: Generic state machine implementation
- `EntityStats`: Character statistics management
- `EntityCombat`: Combat calculations and damage dealing
- `EntityHealth`: Health management and death handling
- `SkillBase`: Base class for all skills
- `UI_SkillTree`: Skill tree interface

## 🎮 Controls

- **Movement**: WASD or Arrow Keys
- **Jump**: Space
- **Attack**: Left Mouse Button
- **Dash**: Shift
- **Skill Tree**: Tab

## 🚀 Getting Started

### Prerequisites
- Unity 6.0.0 or later
- Visual Studio or Rider (recommended)

### Installation
1. Clone the repository
2. Open the project in Unity
3. Open the `SampleScene` in the Scenes folder
4. Press Play to start the game

### Building
1. Go to File → Build Settings
2. Select your target platform
3. Click Build

## 📋 Dependencies

- **Unity Input System**: Modern input handling
- **Universal Render Pipeline**: 2D rendering pipeline
- **Cinemachine**: Camera system (if implemented)
- **TextMeshPro**: Text rendering
- **Visual Scripting**: Node-based scripting (optional)

## 🔧 Development Notes

### State Machine Pattern
The project uses a custom state machine implementation that provides:
- Clean separation of concerns
- Easy state transitions
- Animation trigger handling
- State-specific update logic

### Entity System
All game entities inherit from the `Entity` base class, providing:
- Common movement and physics
- Collision detection
- Facing direction management
- Knockback and status effects

### Skill System
The skill system uses ScriptableObjects for data configuration:
- Easy balancing and tweaking
- Visual skill tree interface
- Modular skill implementation
- Save/load compatibility

## 🐛 Known Issues

- Some Chinese comments in code (marked with TODO for optimization)
- Player detection system could be optimized
- Skill tree UI needs polish

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## 📄 License

This project is for educational purposes. Please respect any third-party assets used.

## 📞 Contact

For questions or suggestions, please open an issue on the repository.

---

**Note**: This is a Unity 6 project. Make sure you have the correct Unity version installed to avoid compatibility issues.
