namespace LootboxSlot.Domain
{
    public interface ISlotReelView
    {
        void StartSpin(float maxSpeed);
        void RequestStop(float decelDuration);
        void AlignToCenter(float duration);
    }
}
