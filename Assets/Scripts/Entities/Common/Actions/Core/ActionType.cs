namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// Enum for the intent for the player's action
    /// </summary>
    public enum ActionType
    {
        NoAction = 0,
        AttackStart,
        AttackWindup,
        AttackProgress,
        AttackRecover,
        AttackConclude,
        InteractAttempt,
        InteractActive,
        InteractEnd,
    }
}