using System;
using System.Collections.Generic;

namespace Aetherborn.Core.Events
{
    public sealed class GlobalEventBus : EventBus
    {
        public static GlobalEventBus Instance { get; private set; }

        private void Awake()
        {
            if(Instance && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            
            DontDestroyOnLoad(gameObject);
        }
    }
}