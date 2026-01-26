namespace Aetherborn.Features.Animation
{
    /// <summary>
    /// Used by behaviour intent to trigger new animations
    /// </summary>
    public struct AnimationTrigger
    {
        public string Name;
        public int Value;
        public bool Trigger;
    }
}