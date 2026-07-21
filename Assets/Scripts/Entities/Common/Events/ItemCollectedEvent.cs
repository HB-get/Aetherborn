using System;

namespace Aetherborn.Entities.Common
{
    public readonly struct ItemCollectedEvent
    {
        public readonly string itemName;
        public readonly int quantity;
        public ItemCollectedEvent(string itemName, int quantity)
        {
            this.itemName = itemName;
            this.quantity = quantity;
        }
    }
}