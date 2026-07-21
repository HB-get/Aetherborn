namespace Aetherborn.Core.Input
{
    public readonly struct FreeLookEvent
    {
        public readonly bool isFreeLook;
        
        public FreeLookEvent(bool isFreeLook)
        {
            this.isFreeLook = isFreeLook;
        }
    }
}