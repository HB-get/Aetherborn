# Naming Standardization Plan

## Overview
This document outlines naming inconsistencies found in the Aetherborn Unity project and provides recommendations for standardization to improve code maintainability and readability.

## Current Naming Issues Identified

### 1. Inconsistent Private Field Naming
**Issue**: Mix of underscore prefixes and direct naming
- **Current**: `_inputBuffer`, `_playerInputs`, `EnteredThisFrame`
- **Recommended**: All private fields should use underscore prefix (`_fieldName`)

**Files affected**:
- `Features/Entities/Player/Modules/PlayerInputProvider.cs`
- `Features/Entities/Player/Modules/PlayerActionController.cs`
- `Features/Entities/Player/HSM/Core/State.cs`
- `Features/Entities/Player/HSM/Core/StateMachine.cs`
- `Features/Entities/Player/HSM/Core/TransitionManager.cs`

### 2. Inconsistent Stack Variable Naming
**Issue**: `_currentStateStack` vs `currentStateStack`
- **Current**: `StateMachine.cs` uses `_currentStateStack`
- **Recommended**: Should be `_stateStack` to match original field name

**Files affected**:
- `Features/Entities/Player/HSM/Core/StateMachine.cs`

### 3. Inconsistent State Machine Stack Access
**Issue**: Method name inconsistency
- **Current**: `GetHSMStack()` method name
- **Recommended**: Should be `GetPath()` to match original implementation

**Files affected**:
- `Features/Entities/Player/HSM/Core/StateMachine.cs`
- `Features/Entities/Player/Core/PlayerRoot.cs`

### 4. Inconsistent Module Priority Implementation
**Issue**: Some modules implement Priority property differently
- **Current**: Some use `public ModulePriority Priority { get; } = ModulePriority.Movement;`
- **Recommended**: Consistent implementation across all kinematics modules

**Files affected**:
- All files in `Features/Entities/Components/Kinematics/Modules/`

### 5. Inconsistent State Variable Naming
**Issue**: In `NormalAttack.cs`, there's an inconsistent variable name
- **Current**: `IAttack attack;` (lowercase)
- **Recommended**: `_attack` to follow private field convention

**Files affected**:
- `Features/Entities/Player/HSM/States/Action/NormalAttack.cs`

### 6. Inconsistent Method Naming
**Issue**: Some methods don't follow C# naming conventions
- **Current**: `GetIsAttackNew` method name
- **Recommended**: Method names should be descriptive and follow PascalCase

**Files affected**:
- `Features/Entities/Components/Contacts/Core/ContactResolver.cs`

## Recommended Naming Standards

### 1. Private Fields
- **Pattern**: `_camelCaseWithUnderscorePrefix`
- **Example**: `_inputBuffer`, `_playerInputs`, `_time`
- **Rationale**: Consistent with Unity and C# conventions

### 2. Public Properties
- **Pattern**: `PascalCase`
- **Example**: `CurrentState`, `InterruptPriority`
- **Rationale**: Standard C# property naming

### 3. Private Methods
- **Pattern**: `PascalCase`
- **Example**: `OnEnter`, `OnExit`, `OnUpdate`
- **Rationale**: Standard C# method naming

### 4. Constants
- **Pattern**: `PascalCase` (not UPPER_SNAKE_CASE as C# prefers PascalCase for const)
- **Example**: `MAX_RANGE`, `CAST_RADIUS` should become `MaxRange`, `CastRadius`
- **Rationale**: C# convention for constants

### 5. Local Variables
- **Pattern**: `camelCase`
- **Example**: `input`, `motion`, `frame`
- **Rationale**: Standard C# local variable naming

## Implementation Plan

### Phase 1: Critical Naming Issues (Week 1)
1. Standardize private field naming across all files
2. Fix StateMachine stack variable naming
3. Update method names to follow conventions

### Phase 2: Consistency Improvements (Week 2)
1. Update constant naming conventions
2. Review and standardize all module priority implementations
3. Verify all private variables follow underscore convention

### Phase 3: Verification and Testing (Week 3)
1. Verify all references are updated correctly
2. Test all functionality to ensure no breaking changes
3. Update any documentation that references renamed elements

## Specific Changes Required

### 1. StateMachine.cs Updates
```csharp
// Change from:
private Stack<State> _currentStateStack;
public string GetHSMStack()

// Change to:
private Stack<State> _stateStack;
public string GetPath()
```

### 2. NormalAttack.cs Update
```csharp
// Change from:
IAttack attack;

// Change to:
private IAttack _attack;
```

### 3. Constant Updates
```csharp
// Change from:
private const float MAX_RANGE = 3f;
private const float CAST_RADIUS = 1f;

// Change to:
private const float MaxRange = 3f;
private const float CastRadius = 1f;
```

### 4. ContactResolver.cs Update
```csharp
// Change from:
public bool GetIsAttackNew(ContactHit hit, ContactResolver other)

// Change to:
public bool IsAttackNew(ContactHit hit, ContactResolver other)
```

## Benefits of Standardization

1. **Improved Readability**: Consistent naming makes code easier to read and understand
2. **Reduced Cognitive Load**: Developers spend less time remembering different naming patterns
3. **Easier Maintenance**: Consistent patterns make it easier to modify and extend code
4. **Better Collaboration**: Standardized naming helps when multiple developers work on the project
5. **Reduced Bugs**: Consistent patterns reduce the chance of typos and referencing errors

## Risk Mitigation

- All changes will be made systematically with proper testing
- Use IDE refactoring tools to ensure all references are updated
- Maintain functionality while improving naming consistency
- Create backups before making changes
- Test all affected functionality after changes