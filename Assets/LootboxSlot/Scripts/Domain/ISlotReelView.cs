namespace LootboxSlot.Domain
{
    /// <summary>
    /// Contract between FSM and the visual reel component.
    /// FSM depends on this abstraction — never on the concrete View.
    /// </summary>
    public interface ISlotReelView
    {
        /// <summary>Start spinning with an ease-in up to maxSpeed (px/s).</summary>
        void StartSpin(float maxSpeed);

        /// <summary>Begin ease-out deceleration over decelDuration seconds.</summary>
        void RequestStop(float decelDuration);

        /// <summary>Snap the reel so the center item aligns to viewport center.</summary>
        void AlignToCenter(float duration);
    }
}
