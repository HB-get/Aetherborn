using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Monobehaviour to assign a list of pose scriptableobjects to a character
    /// </summary>
    public class PoseLibrary<TPoses> : MonoBehaviour
        where TPoses : Enum
    {
        [SerializeField] private List<PoseDefinition<TPoses>> _poseList = new();

        private Dictionary<TPoses, PoseDefinition<TPoses>> _poses;

        void Awake()
        {
            _poses = _poseList.ToDictionary(a => a.PoseName);
        }

        public PoseDefinition<TPoses> Get(TPoses pose)
        {
            if (!_poses.ContainsKey(pose))
            {
                Debug.LogError($"Pose {pose} not found.");
                return null;
            }
            return _poses[pose];
        }
    }

}