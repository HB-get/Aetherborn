using System;
using System.Collections.Generic;
using UnityEngine;

namespace Aetherborn.Features.Characters
{
    public class KinematicsContext
    {
        public Transform Transform { get; set; }
        public IActionCommand Command { get; set; }
        public IKinematicsFeedback Feedback { get; set; }
        public KinematicsState State { get; set; }

        // Shared data that modules can access
        private Dictionary<Type, object> _sharedData = new Dictionary<Type, object>();

        public void SetData<T>(T data) => _sharedData[typeof(T)] = data;
        public T GetData<T>() => (T)_sharedData.TryGetValue(typeof(T), out var data) ? data : default(T);
    }
}