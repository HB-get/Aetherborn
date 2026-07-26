using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    public struct ItemCollectedEvent : IEvent
    {
        public Object Source { get; }
        
        public string itemName;
        public int quantity;
        
        public ItemCollectedEvent(Object source, string itemName, int quantity)
        {
            Source = source;
            
            this.itemName = itemName;
            this.quantity = quantity;
        }
    }
}