using System;
using UnityEngine;
using Aetherborn.Entities.Common;

namespace Aetherborn.Entities.Enemies
{
    /// <summary>
    /// Implementation of CharacterInstaller used for enemies, typed with EnemyInput
    /// Abstract class that should be overridden for specific enemy types
    /// </summary>
    [RequireComponent(typeof(EnemyRoot))]
    [RequireComponent(typeof(EnemyInputProvider))]
    public abstract class EnemyInstaller<TPoses> : CharacterInstaller<EnemyInput, TPoses>
        where TPoses : Enum
    {
        protected override void Awake()
        {
            InitializeComponents();
            DecisionInputProvider = GetComponent<EnemyInputProvider>();
            Kinematics = new CharacterKinematics();
            BehaviourController = SetupController();
        }
    }
}