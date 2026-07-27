using Aetherborn.Core.Events;
using UnityEngine;

namespace Aetherborn.Entities.Common
{
    public struct ItemCollectedEvent : IEvent
    {
        public Object Source { get; }
        
        public string ItemName { get; }
        public int Quantity { get; }
        
        public ItemCollectedEvent(Object source, string itemName, int quantity)
        {
            Source = source;
            
            ItemName = itemName;
            Quantity = quantity;
        }
    }
}