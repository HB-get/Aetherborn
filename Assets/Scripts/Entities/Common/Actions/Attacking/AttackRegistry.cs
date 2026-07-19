using UnityEngine;
using System.Collections.Generic;
using System;

namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Generic class to give a list of Attacks to in the inspector
    /// and supply a dictionary mapping Attack Type enums to their corresponding attacks
    /// </summary>
    public abstract class AttackRegistry<TAttack> : MonoBehaviour where TAttack : Enum
    {
        public List<Attack<TAttack>> attacks = new();

        private static readonly Dictionary<TAttack, IAttack> AttackDictionary = new();

        public void Awake()
        {
            foreach (Attack<TAttack> attack in attacks)
            {
                AttackDictionary[attack.attackKey] = attack;
            }
        }

        public static IAttack GetAttack(TAttack attack)
        {
            return AttackDictionary.GetValueOrDefault(attack);
        }
    }
}