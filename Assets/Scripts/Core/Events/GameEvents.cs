using System;
using UnityEngine;

namespace Aetherborn.Core.Events
{
    /// <summary>
    /// Game-wide events for communication between non-coupled systems
    /// </summary>
    public static class GameEvents
    {
        public static void PlayerHealthChanged(int newHealth) => OnPlayerHealthChanged?.Invoke(newHealth);
        public static event Action<int> OnPlayerHealthChanged;

        public static void PlayerDied() => OnPlayerDied?.Invoke();
        public static event Action OnPlayerDied;

        public static void ItemCollected(string itemName) => OnItemCollected?.Invoke(itemName);
        public static event Action<string> OnItemCollected;
    }
}