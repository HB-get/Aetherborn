using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    public readonly struct ItemCollectedEvent : IEvent
    {
        public Object Source { get; }
        
        public readonly string itemName;
        public readonly int quantity;
        
        public ItemCollectedEvent(Object source, string itemName, int quantity)
        {
            Source = source;
            
            this.itemName = itemName;
            this.quantity = quantity;
        }
    }
}