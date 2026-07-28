using System;
using System.Collections.Generic;

namespace Aetherborn.Entities.Common
{
    public class ContactCooldownManager
    {
        private readonly struct CooldownKey : IEquatable<CooldownKey>
        {
            private readonly int _targetId;
            private readonly int _sourceId;
            private readonly ContactType _type;
            private readonly int _effectId;

            public CooldownKey(int targetId, int sourceId, ContactType type, int effectId)
            {
                _targetId = targetId;
                _sourceId = sourceId;
                _type = type;
                _effectId = effectId;
            }

            public bool Equals(CooldownKey other) =>
                _targetId == other._targetId &&
                _sourceId == other._sourceId &&
                _type == other._type &&
                _effectId == other._effectId;

            public override bool Equals(object obj) => obj is CooldownKey other && Equals(other);

            public override int GetHashCode()
            {
                unchecked
                {
                    int hash = 17;
                    hash = hash * 31 + _targetId;
                    hash = hash * 31 + _sourceId;
                    hash = hash * 31 + (int)_type;
                    hash = hash * 31 + _effectId;
                    return hash;
                }
            }
        }

        private readonly Dictionary<CooldownKey, float> _expiryTimes = new();
        private readonly List<CooldownKey> _expired = new();
        private float _lastCleanupTime;
        private const float CleanupInterval = 0.5f;

        public bool IsOnCooldown(int targetId, int sourceId, ContactType type, int effectId, float currentTime)
        {
            var key = new CooldownKey(targetId, sourceId, type, effectId);
            if (!_expiryTimes.TryGetValue(key, out float expiry))
            {
                return false;
            }

            if (currentTime < expiry)
            {
                return true;
            }

            _expiryTimes.Remove(key);
            return false;
        }

        public void ApplyCooldown(int targetId, int sourceId, ContactType type, float duration, int effectId, float currentTime = 0f)
        {
            if (duration <= 0f)
            {
                return;
            }

            _expiryTimes[new CooldownKey(targetId, sourceId, type, effectId)] = currentTime + duration;
        }

        public void Update(float currentTime)
        {
            if (currentTime - _lastCleanupTime < CleanupInterval)
            {
                return;
            }

            _lastCleanupTime = currentTime;

            _expired.Clear();
            foreach (KeyValuePair<CooldownKey, float> kvp in _expiryTimes)
            {
                if (kvp.Value <= currentTime)
                {
                    _expired.Add(kvp.Key);
                }
            }
            foreach (CooldownKey key in _expired)
            {
                _expiryTimes.Remove(key);
            }
        }
    }
}