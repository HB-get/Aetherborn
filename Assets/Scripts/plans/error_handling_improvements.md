# Error Handling Improvements Plan

## Overview
This document outlines missing error handling patterns found in the Aetherborn Unity project and provides recommendations for implementing robust error handling to prevent runtime crashes and improve debugging capabilities.

## Current Error Handling Issues Identified

### 1. Missing Null Checks
**Issue**: Several critical areas lack proper null checks, which could lead to NullReferenceException crashes

**Files affected**:
- `Features/Entities/Player/Modules/PlayerInputProvider.cs`
  - Line 36: `_inputBuffer == null` check exists but only returns default input
  - Line 46: `_playerInputs == null` check exists but doesn't prevent crashes elsewhere

- `Features/Entities/Player/Core/PlayerRoot.cs`
  - No null checks for context or modules before use

- `Features/Cameras/ThirdPersonCamera.cs`
  - Line 48-53: Proper null check exists for `follow` transform
  - Line 135-142: Proper null check exists for `player` transform

### 2. Missing Try-Catch Blocks
**Issue**: No exception handling for potentially dangerous operations

**Files affected**:
- `Core/Services/Core/ServiceManager.cs`
  - No error handling around service initialization
  - No error handling around service registration

- `Core/Services/Core/ServiceLocator.cs`
  - Throws InvalidOperationException without logging
  - No error handling for service retrieval failures

### 3. Insufficient Error Recovery
**Issue**: When errors occur, the system doesn't attempt to recover gracefully

**Files affected**:
- `Features/Entities/Characters/Core/CharacterInstaller.cs`
  - Line 65-92: Uses Debug.LogError but continues execution which could cause further issues

- `Core/Bootstrap/Bootstrapper.cs`
  - No error handling if service initialization fails

### 4. Missing Input Validation
**Issue**: Methods accept parameters without validating them

**Files affected**:
- `Features/Entities/Player/HSM/Core/State.cs`
  - Line 28-30: ArgumentNullException check exists for State.Configure method

- `Features/Entities/Player/HSM/Core/StateMachine.cs`
  - Line 30: ArgumentNullException check exists for constructor

### 5. Inadequate Logging
**Issue**: Current logging is insufficient for debugging complex issues

**Files affected**:
- Multiple files use `Debug.Log` instead of a structured logging system
- Error messages lack context and correlation IDs

## Recommended Error Handling Improvements

### 1. Null Safety Patterns
**Implementation**: Add comprehensive null checks with appropriate error handling

```csharp
// Recommended pattern:
public void SomeMethod(Component component)
{
    if (component == null)
    {
        Debug.LogError($"Component is null in {nameof(SomeMethod)}", this);
        return; // or throw exception depending on severity
    }
    
    // Continue with method logic
}
```

### 2. Service Registration Error Handling
**Implementation**: Add error handling to service management

```csharp
// In ServiceManager.CompleteRegistration():
try 
{
    foreach (var service in _instance._services.GetAll().OfType<IAsyncInitialisableService>().ToList())
    {
        yield return service.AsyncInitialise();
    }
}
catch (Exception ex)
{
    Debug.LogError($"Failed to initialize service: {ex.Message}", this);
    // Optionally implement fallback behavior
}
```

### 3. Structured Exception Handling
**Implementation**: Replace simple Debug.Log with proper exception handling

```csharp
// Recommended pattern:
try
{
    // Potentially dangerous operation
    var service = ServiceManager.GetService<SomeService>();
    if (service == null)
    {
        throw new InvalidOperationException("Required service not found");
    }
    service.DoWork();
}
catch (InvalidOperationException ex)
{
    Debug.LogError($"Service operation failed: {ex.Message}", this);
    // Implement fallback behavior
}
catch (Exception ex)
{
    Debug.LogError($"Unexpected error: {ex}", this);
    // Log full exception for debugging
}
```

### 4. Input Validation
**Implementation**: Add parameter validation to public methods

```csharp
// Recommended pattern:
public void RegisterService<T>(IService service) where T : class
{
    if (service == null)
    {
        throw new ArgumentNullException(nameof(service), "Service cannot be null");
    }
    
    // Continue with registration logic
}
```

### 5. Graceful Degradation
**Implementation**: Implement fallback behaviors when errors occur

```csharp
// Recommended pattern:
public T GetService<T>() where T : class
{
    try
    {
        if (!_registrationPhaseCompleted)
        {
            throw new InvalidOperationException($"Cannot retrieve {typeof(T).Name}: Registration phase not completed");
        }

        if (_services.TryGetValue(typeof(T), out var service))
        {
            return (T)service;
        }

        // Log the missing service and potentially return a default implementation
        Debug.LogWarning($"Service of type {typeof(T).Name} not found. Using default behavior.");
        return default(T); // or throw exception depending on criticality
    }
    catch (Exception ex)
    {
        Debug.LogError($"Error retrieving service {typeof(T).Name}: {ex.Message}", this);
        throw; // Re-throw if this is a critical error
    }
}
```

## Implementation Plan

### Phase 1: Critical Error Handling (Week 1)
1. Add null checks to all critical paths that could cause crashes
2. Implement error handling in service registration and retrieval
3. Add parameter validation to public APIs

### Phase 2: Comprehensive Error Handling (Week 2)
1. Add try-catch blocks around potentially dangerous operations
2. Implement structured logging with error context
3. Add graceful degradation fallbacks

### Phase 3: Testing and Validation (Week 3)
1. Test error scenarios to ensure proper handling
2. Verify that error handling doesn't impact performance significantly
3. Update documentation to reflect error handling patterns

## Specific Error Handling Improvements

### 1. CharacterInstaller.cs Improvements
```csharp
// Current implementation just logs and returns false
// Recommended: Add more robust error handling
protected override bool ValidateSetup()
{
    try
    {
        if (CConfig == null)
        {
            Debug.LogError($"{name}: Config missing");
            return false;
        }
        
        if (DecisionInputProvider == null)
        {
            Debug.LogError($"{name}: No DecisionInputProvider found");
            return false;
        }
        
        // Add more validation as needed
        return true;
    }
    catch (Exception ex)
    {
        Debug.LogError($"Validation failed for {name}: {ex.Message}", this);
        return false;
    }
}
```

### 2. ServiceLocator.cs Improvements
```csharp
// Add more detailed error information
public TService Get<TService>() where TService : class
{
    if (!_registrationPhaseCompleted)
    {
        var errorMsg = $"Cannot retrieve {typeof(TService).Name}: Registration phase not completed";
        Debug.LogError(errorMsg, this);
        throw new InvalidOperationException(errorMsg);
    }

    if (_services.TryGetValue(typeof(TService), out var service))
    {
        return (TService)service;
    }

    var allRegisteredServices = string.Join(", ", _services.Keys.Select(t => t.Name));
    var errorMessage = $"Service of type {typeof(TService).Name} has not been registered. " +
                      $"Available services: [{allRegisteredServices}]";
    
    Debug.LogError(errorMessage, this);
    throw new InvalidOperationException(errorMessage);
}
```

### 3. Bootstrapper.cs Improvements
```csharp
// Add error handling around service initialization
private IEnumerator BootstrapServices()
{
    try
    {
        while (!ServiceManager.IsReady)
        {
            yield return null;
        }

        var inputService = new InputService();
        ServiceManager.RegisterService<InputService>(inputService);

        var pauseService = new PauseService();
        pauseService.Configure(inputService);
        ServiceManager.RegisterService<PauseService>(pauseService);

        var preferencesService = new GameSettingsService();
        ServiceManager.RegisterService<GameSettingsService>(preferencesService);

        yield return StartCoroutine(ServiceManager.CompleteRegistration());
    }
    catch (Exception ex)
    {
        Debug.LogError($"Failed to bootstrap services: {ex.Message}", this);
        // Implement fallback behavior or show error screen
    }
}
```

### 4. PlayerInputProvider.cs Improvements
```csharp
// Add more comprehensive null checks
public PlayerInput Collect()
{
    if (_inputBuffer == null)
    {
        Debug.LogError("_inputBuffer is null in PlayerInputProvider.Collect()", this);
        return new PlayerInput(); // Return safe default
    }

    // Continue with existing logic
    var input = new PlayerInput()
    {
        Impulse = Impulse,
        Buffer = _inputBuffer,
        // ... rest of initialization
    };

    Impulse = Impulse.Default;
    return input;
}
```

## Benefits of Improved Error Handling

1. **Increased Stability**: Prevents crashes from null reference exceptions and other common errors
2. **Better Debugging**: Provides more detailed error information for troubleshooting
3. **Graceful Degradation**: System continues to function even when individual components fail
4. **Improved User Experience**: Prevents hard crashes and provides better error feedback
5. **Easier Maintenance**: Clear error messages help identify and fix issues faster
6. **Reduced Support Burden**: Fewer crashes mean fewer support requests

## Risk Mitigation

- All error handling additions will be tested thoroughly
- Performance impact of try-catch blocks will be measured and minimized
- Error handling won't mask legitimate bugs that need to be fixed
- Fallback behaviors will be designed to maintain core functionality
- Logging levels will be configurable for different deployment scenarios