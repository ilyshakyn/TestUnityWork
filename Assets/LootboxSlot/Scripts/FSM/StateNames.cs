namespace LootboxSlot.SlotFSM
{
    /// <summary>
    /// Internal FSM state name constants.
    /// Known ONLY inside the FSM layer — no other layer references these strings.
    /// </summary>
    internal static class StateNames
    {
        internal const string Idle           = "Slot.Idle";
        internal const string Accelerating   = "Slot.Accelerating";
        internal const string SpinningLocked = "Slot.SpinningLocked";
        internal const string SpinningReady  = "Slot.SpinningReady";
        internal const string Decelerating   = "Slot.Decelerating";
        internal const string Aligning       = "Slot.Aligning";
    }
}
