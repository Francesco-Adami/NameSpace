# README ObserverPattern

# How to use this Observer Pattern

### 📁 Folder Structure

📁 ObserverPattern
├─ 📁 Examples
│    ├─ 📄 PlayerController.cs
│    ├─ 📄 PlayerNarratorSystem.cs
│    └─ 📄 UIHud.cs
├─ 📄 EnumActions.cs
├─ 📄 IObserver.cs
└─ 📄 Subject.cs

---

## 📄 Main Scripts

### 1. Subject.cs

The script must be inherited by any Object or Manager that needs to notify observers about state changes or performed actions.

### Functions:

- `RegisterObserver(IObserver observer)`
    
    Called by observers that want to listen to this Object / Manager.
    
- `UnregisterObserver(IObserver observer)`
    
    Called by observers that no longer want to listen.
    
- `Notify<T>(T action) where T : System.Enum`
    
    Notifies all registered observers that a specific action has occurred.
    

### 2. IObserver.cs

```csharp
public interface IObserver
{
    public void OnNotify<T>(T action) where T : System.Enum;
}
```

### 3. EnumActions.cs

This script defines all the `enum` types used to represent actions or state changes that can be observed.

These enums are used as parameters in the `Notify<T>(T action)` method of the observer system.

---

## 📄 Examples

This package includes two scripts that implement the `IObserver` interface:

**`UIHud.cs`** and **`PlayerNarratorSystem.cs`**.

### Observer Requirements

- Every script that implements `IObserver` **must register to at least one subject** to receive notifications.
- Each `IObserver` implementation **must define** the method:
    
    `void OnNotify<T>(T action)`
    
    where `T` is an `enum` representing the action type.
    

### Responsibilities

- Handle incoming actions within the `OnNotify<T>` method.
- React accordingly based on the specific `enum` value received.

```csharp
public void OnNotify<T>(T action) where T : Enum
{
    //Debug.Log($"Narrator received {action.GetType()}: {action}");

    if (action is PlayerAction playerAction)
    {
        HandlePlayerAction(playerAction);
    }
    else
    {
        Debug.LogWarning($"Narrator received unsupported action type: {action.GetType()}");
    }
}

// HANDLER METHODS
private void HandlePlayerAction(PlayerAction playerAction)
{
    switch (playerAction)
    {
        case PlayerAction.Spawn:
            Debug.Log("Player has spawned.");
            break;
        case PlayerAction.Move:
            Debug.Log("Player is moving.");
            break;
        default:
            Debug.LogWarning($"Unknown PlayerAction: {playerAction}");
            break;
    }
}
```

The script **`PlayerController.cs`** implements the **`Subject`** role in the observer pattern.

### Behavior

Whenever an action occurs that should notify observers, the script must call:

```csharp
Notify(ActionType);
```

Where `ActionType` is the specific `enum` value representing the action to broadcast.

### Example:

```csharp
Notify(PlayerActions.Jumped);
```

This informs all registered observers that the player has performed a jump.