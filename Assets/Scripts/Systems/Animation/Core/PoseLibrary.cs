using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Aetherborn.Systems.Animation
{
    /// <summary>
    /// Monobehaviour to assign a list of pose scriptableobjects to a character
    /// </summary>
    public class PoseLibrary<TPoses> : MonoBehaviour
        where TPoses : Enum
    {
        [SerializeField] private List<PoseDefinition<TPoses>> poseList = new();

        private Dictionary<TPoses, PoseDefinition<TPoses>> _poses;

        private void Awake()
        {
            _poses = poseList.ToDictionary(a => a.poseName);
        }

        public PoseDefinition<TPoses> Get(TPoses pose)
        {
            if (_poses.TryGetValue(pose, out PoseDefinition<TPoses> pose1))
            {
                return pose1;
            }

            Debug.LogError($"Pose {pose} not found.");
            return null;
        }
    }

}