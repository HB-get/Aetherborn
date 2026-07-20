namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// A component of behaviour frames, communicates intent for motion
    /// </summary>
    public struct ActionIntent
    {
        public static ActionIntent Default => new ()
        {
            type = default,
            attack = AttackKey.None,
            progress = 0f,
        };

        public ActionType type;

        public AttackKey attack;
        public float progress;
    }
}