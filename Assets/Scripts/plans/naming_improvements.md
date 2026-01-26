# Naming Improvements for Aetherborn Codebase

## Overview
This document outlines suggested naming improvements for the Aetherborn Unity project to enhance code clarity, consistency, and maintainability.

## Classes with Generic Names

### 1. `BlankUI.cs` → `UIPlaceholder.cs` or `EmptyUI.cs`
- **File**: `Features/UI/BlankUI.cs`
- **Issue**: The name "Blank" is too generic and doesn't convey purpose
- **Suggestion**: Use more descriptive names like `UIPlaceholder` or `EmptyUI`

### 2. `BlankSystem.cs` → `SystemPlaceholder.cs` or `EmptySystem.cs`
- **File**: `Features/Systems/BlankSystem.cs`
- **Issue**: The name "Blank" is too generic and doesn't convey purpose
- **Suggestion**: Use more descriptive names like `SystemPlaceholder` or `EmptySystem`

### 3. `BlankAudio.cs` → `AudioPlaceholder.cs` or `EmptyAudio.cs`
- **File**: `Features/Audio/BlankAudio.cs`
- **Issue**: The name "Blank" is too generic and doesn't convey purpose
- **Suggestion**: Use more descriptive names like `AudioPlaceholder` or `EmptyAudio`

### 4. `Test1Prop.cs` → `SampleProp.cs` or `ExampleProp.cs`
- **File**: `Features/Entities/Props/Test/Test1Prop.cs`
- **Issue**: The name "Test1" is too generic and suggests temporary code
- **Suggestion**: Use more descriptive names like `SampleProp` or `ExampleProp`

## Enum Values

### 5. `PlayerActionType` enum values
- **File**: `Features/Entities/Player/Data/PlayerActionType.cs`
- **Issue**: `InteractRequest` could be more descriptive
- **Suggestion**: Change to `InteractionRequest` for consistency

### 6. `ContacterTypes` enum values
- **File**: `Features/Entities/Components/Contacts/Data/ContacterTypes.cs`
- **Issue**: Could benefit from more specific naming
- **Suggestion**: Consider `EntityContactType` or `CollisionEntityType` for better clarity

## Method Names

### 7. `Tick()` method across multiple services
- **Files**: Various service files using `IUpdatableService`, `IFixedUpdatableService`
- **Issue**: `Tick()` is generic and doesn't clearly indicate it's an update method
- **Suggestion**: Consider `Update()` or `ProcessFrame()` for better clarity

### 8. `GetPath()` in StateMachine
- **File**: `Features/Entities/Player/HSM/Core/StateMachine.cs`
- **Issue**: The name is generic and doesn't indicate it returns the state path
- **Suggestion**: Change to `GetCurrentStatePath()` or `GetStateHierarchyPath()`

### 9. `GetIsAttackNew()` in ContactResolver
- **File**: `Features/Entities/Components/Contacts/Core/ContactResolver.cs`
- **Issue**: Method name is in question format which is unconventional
- **Suggestion**: Change to `IsAttackNew()` or `HasAttackBeenProcessed()`

## Variable Names

### 10. Generic variable names in PlayerInputProvider
- **File**: `Features/Entities/Player/Modules/PlayerInputProvider.cs`
- **Issue**: `_inputBuffer` could be more descriptive
- **Suggestion**: Consider `_playerInputBuffer` for clarity

### 11. Generic variable names in StateMachine
- **File**: `Features/Entities/Player/HSM/Core/StateMachine.cs`
- **Issue**: `_stateStack` could be more descriptive
- **Suggestion**: Consider `_activeStateStack` or `_currentStateStack`

## Interface Names

### 12. `IInputProvider<TInput>` interface
- **File**: `Features/Entities/Characters/Interfaces/IInputProvider.cs`
- **Issue**: The name is good but could be more specific
- **Suggestion**: Consider `IInputCollector<TInput>` or `IInputGatherer<TInput>`

### 13. `IActionExecutor` interface
- **File**: `Features/Entities/Characters/Interfaces/IActionExecutor.cs`
- **Issue**: The name is generic and doesn't clearly indicate its purpose
- **Suggestion**: Consider `IActionProcessor` or `IActionHandler`

## Constants

### 14. `GameLayers` constants
- **File**: `Core/Constants/GameLayers.cs`
- **Issue**: Some constants could be more descriptive
- **Suggestion**: 
  - `AttackLayer` → `AttackCollisionLayer`
  - `InteractLayer` → `InteractionLayer`
  - `InteractMask` → `InteractionLayerMask`

### 15. `InputNames` constants
- **File**: `Core/Constants/InputNames.cs`
- **Issue**: The names are good but could be more specific
- **Suggestion**: Consider prefixing with `InputAction_` for consistency

## State Machine States

### 16. State names with redundant descriptions
- **Files**: Various state files in `Features/Entities/Player/HSM/States/`
- **Issue**: Several states have comments that say "The top-level state for the hierarchical state machine, contains no logic of its own" but the class names don't reflect their purpose
- **Examples**:
  - `NoReaction.cs` → Consider `IdleReactionState` or `DefaultReactionState`
  - `NoAction.cs` → Consider `IdleActionState` or `DefaultActionState`

## Context Classes

### 17. Context class names
- **Issue**: Context classes could be more descriptive about what they contain
- **Examples**:
  - `IBehaviourContext` → `ICharacterBehaviourContext`
  - `IActionContext` → `ICharacterActionContext`
  - `IAnimationContext` → `ICharacterAnimationContext`

## Service Classes

### 18. Service class names
- **Issue**: Some service names could be more descriptive
- **Examples**:
  - `GameSettingsService` → `GamePreferencesService` or `GameConfigurationService`

## Summary

These naming improvements would enhance the codebase by:
1. Making the purpose of classes, methods, and variables more immediately clear
2. Improving consistency across the codebase
3. Reducing cognitive load when reading the code
4. Making the codebase more maintainable for current and future developers

The changes suggested maintain the existing functionality while improving readability and maintainability.