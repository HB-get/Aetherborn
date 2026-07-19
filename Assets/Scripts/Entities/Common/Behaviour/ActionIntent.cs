namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// A component of behaviour frames, communicates intent for motion
    /// </summary>
    public struct ActionIntent
    {
        public static ActionIntent Default => new ActionIntent()
        {
            attack = null,
            type = default,
        };

        public ActionType type;

        public IAttack attack;
        public bool beginningAttack;
    }
}