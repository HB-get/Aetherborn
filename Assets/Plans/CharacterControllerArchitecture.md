# Character Controller Architecture Design

## Overview
This document outlines the data architecture for a combat-focused action platformer character controller system. The architecture follows a modular approach with distinct components that work together to create responsive and flexible character behavior.

## Core Architecture Components

### 1. IDecisionInputProvider
The `IDecisionInputProvider` interface is responsible for gathering and packaging input data for the character controller. This component differs between player and enemy implementations:

#### Player Implementation
- Intercepts user input from input systems
- Packages input into standardized decision commands
- Handles input buffering and timing considerations

#### Enemy Implementation
- Uses services to gather environmental data
- Processes player position, health, and other relevant information
- Packages environmental data into decision commands

### 2. IBehaviourController
The `IBehaviourController` manages locomotion and reaction behaviors:

#### Player Implementation
- Hierarchical State Machine (HSM) approach
- Handles locomotion states (idle, moving, jumping, etc.)
- Processes reaction states (dodging, blocking, etc.)

#### Enemy Implementation
- Potentially uses HSM or GOAP (Goal-Oriented Action Planning)
- Manages AI decision-making and behavior trees
- Processes environmental data from input provider

### 3. IAbilityManager
The `IAbilityManager` controls non-locomotion actions:

- Manages attacks, casting, and interactions
- Coordinates with behavior controller for timing
- Handles cooldowns, resource management, and ability chaining

### 4. IKinematics
The `IKinematics` component handles physics resolution:

- Takes intended behavior and resolves physics updates
- Updates transform and associated data (isGrounded, velocity, etc.)
- Handles collision detection and response

### 5. IAnimation
The `IAnimation` component controls animation systems:

- Sets animations based on current state and actions
- Manages animation blending and transitions
- Coordinates with other systems for animation events

## Data Flow Architecture

```mermaid
graph TD
    A[Input System] --> B[Decision Input Provider]
    B --> C[Behaviour Controller]
    A --> D[Perception Data]
    D --> B
    C --> E[Ability Manager]
    C --> F[Animation Controller]
    E --> G[Kinematics Processor]
    F --> H[Animation Events]
    G --> I[Character Transform]
    E --> F
    G --> F
    H --> E
    H --> C
    
    style A fill:#e1f5fe
    style I fill:#f3e5f5
```

## Core Data Structures

### Decision Input Data
```csharp
public struct DecisionInput
{
    public Vector2 MovementDirection;
    public bool IsJumpPressed;
    public bool IsJumpHeld;
    public bool IsAttackPressed;
    public bool IsActionPressed;
    public bool IsDodgePressed;
    public float TimeStamp;
    public int Priority;
}
```

### Character State Data
```csharp
public struct CharacterState
{
    public bool IsGrounded;
    public bool IsMoving;
    public bool IsAttacking;
    public bool IsInAir;
    public bool IsBlocking;
    public bool IsDodging;
    public Vector3 Velocity;
    public Vector3 Position;
    public float Health;
    public float Stamina;
}
```

### Action Command Data
```csharp
public struct ActionCommand
{
    public ActionType Type;
    public float Priority;
    public float Duration;
    public bool CanInterrupt;
    public bool CanBeInterrupted;
    public Dictionary<string, object> Parameters;
}
```

### Kinematic State Data
```csharp
public struct KinematicState
{
    public Vector3 Position;
    public Vector3 Velocity;
    public Vector3 Acceleration;
    public Quaternion Rotation;
    public Vector3 AngularVelocity;
    public bool IsGrounded;
    public float GroundDistance;
    public Vector3 GroundNormal;
    public bool IsSleeping;
}
```

## Interface Definitions

### IDecisionInputProvider
```csharp
public interface IDecisionInputProvider
{
    DecisionInput GetDecisionInput(float deltaTime);
    void Initialize(CharacterConfig config);
    void Update(float deltaTime);
}
```

### IBehaviourController
```csharp
public interface IBehaviourController
{
    ActionCommand GetNextAction(DecisionInput input, CharacterState state);
    void Update(float deltaTime, DecisionInput input, CharacterState state);
    void Initialize(CharacterConfig config);
    void HandleInterrupt(ActionCommand interrupt);
}
```

### IAbilityManager
```csharp
public interface IAbilityManager
{
    void ProcessAction(ActionCommand command);
    bool CanExecuteAction(ActionCommand command, CharacterState state);
    void Update(float deltaTime);
    void Initialize(CharacterConfig config);
    void HandleAnimationEvent(string eventName);
}
```

### IKinematicsProcessor
```csharp
public interface IKinematicsProcessor
{
    KinematicState ProcessKinematics(ActionCommand command, CharacterState currentState, float deltaTime);
    void Initialize(CharacterConfig config);
    void Update(float deltaTime);
}
```

### ICharacterAnimation
```csharp
public interface ICharacterAnimation
{
    void SetAnimationState(CharacterState state, ActionCommand command);
    void TriggerAnimationEvent(string eventName);
    void Update(float deltaTime);
    void Initialize(CharacterConfig config);
    bool IsAnimationComplete(string animationName);
}
```

## Character Root Class

The `CharacterRoot` class orchestrates all components:

```csharp
public class CharacterRoot : MonoBehaviour
{
    [SerializeField] private CharacterConfig config;
    
    private IDecisionInputProvider inputProvider;
    private IBehaviourController behaviourController;
    private IAbilityManager abilityManager;
    private IKinematicsProcessor kinematicsProcessor;
    private ICharacterAnimation animationController;
    
    private CharacterState currentState;
    private KinematicState kinematicState;
    
    private void Awake()
    {
        InitializeComponents();
    }
    
    private void InitializeComponents()
    {
        // Initialize all components with the config
        inputProvider.Initialize(config);
        behaviourController.Initialize(config);
        abilityManager.Initialize(config);
        kinematicsProcessor.Initialize(config);
        animationController.Initialize(config);
    }
    
    private void Update()
    {
        float deltaTime = Time.deltaTime;
        
        // 1. Get decision input
        DecisionInput input = inputProvider.GetDecisionInput(deltaTime);
        
        // 2. Get next action from behavior controller
        ActionCommand action = behaviourController.GetNextAction(input, currentState);
        
        // 3. Process action through ability manager
        abilityManager.ProcessAction(action);
        
        // 4. Process kinematics
        kinematicState = kinematicsProcessor.ProcessKinematics(action, currentState, deltaTime);
        
        // 5. Update transform based on kinematic state
        UpdateTransform(kinematicState);
        
        // 6. Update animation
        animationController.SetAnimationState(currentState, action);
        
        // 7. Update all components
        inputProvider.Update(deltaTime);
        behaviourController.Update(deltaTime, input, currentState);
        abilityManager.Update(deltaTime);
        kinematicsProcessor.Update(deltaTime);
        animationController.Update(deltaTime);
        
        // 8. Update character state
        UpdateCharacterState();
    }
    
    private void UpdateTransform(KinematicState state)
    {
        transform.position = state.Position;
        transform.rotation = state.Rotation;
    }
    
    private void UpdateCharacterState()
    {
        // Update character state based on kinematic state and other factors
        currentState.IsGrounded = kinematicState.IsGrounded;
        currentState.Position = kinematicState.Position;
        currentState.Velocity = kinematicState.Velocity;
        // Additional state updates...
    }
}
```

## Player-Specific Implementation

### Player Input Provider
```csharp
public class PlayerInputProvider : IDecisionInputProvider
{
    private IInputService inputService;
    
    public DecisionInput GetDecisionInput(float deltaTime)
    {
        return new DecisionInput
        {
            MovementDirection = inputService.GetMovementVector(),
            IsJumpPressed = inputService.IsJumpPressed(),
            IsJumpHeld = inputService.IsJumpHeld(),
            IsAttackPressed = inputService.IsAttackPressed(),
            IsActionPressed = inputService.IsActionPressed(),
            IsDodgePressed = inputService.IsDodgePressed(),
            TimeStamp = Time.time,
            Priority = 1
        };
    }
    
    public void Initialize(CharacterConfig config)
    {
        inputService = ServiceLocator.Get<IInputService>();
    }
    
    public void Update(float deltaTime) { }
}
```

### Player Ability Manager
```csharp
public class PlayerAbilityManager : IAbilityManager
{
    private List<IAbility> abilities;
    private Dictionary<AbilityType, IAbility> abilityMap;
    
    public void ProcessAction(ActionCommand command)
    {
        if (abilityMap.TryGetValue(command.Type, out IAbility ability))
        {
            if (CanExecuteAction(command, currentState))
            {
                ability.Execute(command);
            }
        }
    }
    
    public bool CanExecuteAction(ActionCommand command, CharacterState state)
    {
        if (abilityMap.TryGetValue(command.Type, out IAbility ability))
        {
            return ability.CanExecute(state, command.Parameters);
        }
        return false;
    }
    
    public void Initialize(CharacterConfig config)
    {
        // Initialize abilities based on config
        abilities = new List<IAbility>();
        abilityMap = new Dictionary<AbilityType, IAbility>();
        
        foreach (var abilityConfig in config.Abilities)
        {
            var ability = AbilityFactory.Create(abilityConfig);
            abilities.Add(ability);
            abilityMap[ability.Type] = ability;
        }
    }
    
    public void Update(float deltaTime) 
    {
        foreach (var ability in abilities)
        {
            ability.Update(deltaTime);
        }
    }
    
    public void HandleAnimationEvent(string eventName) { }
}
```

## Enemy-Specific Implementation

### Enemy Input Provider
```csharp
public class EnemyInputProvider : IDecisionInputProvider
{
    private Transform playerTransform;
    private CharacterState playerState;
    private IPerceptionService perceptionService;
    
    public DecisionInput GetDecisionInput(float deltaTime)
    {
        // Gather environmental data
        Vector3 playerDirection = Vector3.zero;
        float distanceToPlayer = float.MaxValue;
        
        if (playerTransform != null)
        {
            playerDirection = (playerTransform.position - transform.position).normalized;
            distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
        }
        
        return new DecisionInput
        {
            MovementDirection = playerDirection,
            IsJumpPressed = ShouldJump(distanceToPlayer),
            IsAttackPressed = ShouldAttack(distanceToPlayer),
            IsActionPressed = ShouldUseAbility(distanceToPlayer),
            IsDodgePressed = ShouldDodge(),
            TimeStamp = Time.time,
            Priority = GetPriorityBasedOnThreat()
        };
    }
    
    private bool ShouldAttack(float distance)
    {
        // Logic based on enemy type and distance
        return distance < config.AttackRange;
    }
    
    private bool ShouldJump(float distance)
    {
        // Logic for when enemy should jump
        return distance < config.JumpRange && kinematicState.IsGrounded;
    }
    
    public void Initialize(CharacterConfig config)
    {
        perceptionService = ServiceLocator.Get<IPerceptionService>();
        playerTransform = perceptionService.GetPlayerTransform();
    }
    
    public void Update(float deltaTime) 
    {
        // Update enemy-specific state
        if (playerTransform != null)
        {
            playerState = perceptionService.GetPlayerState();
        }
    }
}
```

## Data Contracts and Validation

### Character Configuration
```csharp
[Serializable]
public class CharacterConfig
{
    public float MoveSpeed = 5f;
    public float JumpForce = 10f;
    public float Gravity = -9.81f;
    public float MaxHealth = 100f;
    public float MaxStamina = 100f;
    public List<AbilityConfig> Abilities = new List<AbilityConfig>();
    public AnimationConfig AnimationConfig = new AnimationConfig();
    public PhysicsConfig PhysicsConfig = new PhysicsConfig();
    
    // Validation method
    public void Validate()
    {
        if (MoveSpeed <= 0) throw new ArgumentException("MoveSpeed must be positive");
        if (JumpForce <= 0) throw new ArgumentException("JumpForce must be positive");
        if (MaxHealth <= 0) throw new ArgumentException("MaxHealth must be positive");
    }
}
```

### Ability Configuration
```csharp
[Serializable]
public class AbilityConfig
{
    public AbilityType Type;
    public float Cooldown = 0f;
    public float Duration = 0f;
    public float Cost = 0f;
    public string AnimationName = "";
    public List<EffectConfig> Effects = new List<EffectConfig>();
}
```

## Performance Considerations

1. **Object Pooling**: Use object pooling for frequently created/destroyed objects like ActionCommand
2. **Component Updates**: Only update components when necessary based on state changes
3. **Data Locality**: Keep related data together to improve cache performance
4. **Fixed Updates**: Use FixedUpdate for physics-related updates
5. **Event Systems**: Use event systems for communication between components to reduce coupling

## Extensibility Points

1. **New Ability Types**: Extend AbilityType enum and implement new IAbility classes
2. **New Behavior Patterns**: Implement new IBehaviourController patterns (HSM, GOAP, etc.)
3. **Animation Systems**: Support different animation systems (Legacy, Mecanim, Playables)
4. **Input Methods**: Support different input providers (VR, gamepad, keyboard/mouse)
5. **Physics Systems**: Support different physics implementations (Unity Physics, custom)

## Error Handling and Debugging

1. **State Validation**: Validate state transitions and data integrity
2. **Component Health Checks**: Monitor component health and performance
3. **Logging System**: Implement logging for debugging and performance analysis
4. **Debug Visualization**: Provide debug visualization for kinematic states and decision making
5. **Recovery Mechanisms**: Implement recovery from invalid states