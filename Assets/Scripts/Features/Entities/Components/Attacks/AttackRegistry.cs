using UnityEngine;
using System.Collections.Generic;
using System;

namespace Aetherborn.Features.Entities
{
    /// <summary>
    /// Generic class to give a list of Attacks to in the inspector
    /// and supply a dictionary mapping Attack Type enums to their corresponding attacks
    /// </summary>
    public abstract class AttackRegistry<TAttack> : MonoBehaviour where TAttack : Enum
    {
        public List<Attack<TAttack>> Attacks = new();

        private static Dictionary<TAttack, IAttack> _attackDictionary = new();

        public void Awake()
        {
            foreach (var attack in Attacks)
            {
                _attackDictionary[attack.AttackKey] = attack;
            }
        }

        public static IAttack GetAttack(TAttack attack)
        {
            if (_attackDictionary.TryGetValue(attack, out var value))
            {
                return value;
            }

            return null;
        }
    }
}