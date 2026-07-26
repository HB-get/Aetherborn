namespace Aetherborn.Entities.Common
{
    /// <summary>
    /// A component of behaviour frames, communicates intent for motion
    /// </summary>
    public class ActionIntent
    {
        public ActionType Type { get; set; }

        public AttackKey Attack { get; set; }
        public float Progress { get; set; }
        
        public void Reset()
        {
            Type = ActionType.NoAction;
            Attack = AttackKey.None;
            Progress = 0f;
        }
    }
}