namespace LootboxSlot.Domain
{
    /// <summary>
    /// Centralized model key names for AxGrid Model.Set / Model.Get.
    ///
    /// UIButtonDataBind reads interactable from Model.GetBool("Btn{buttonName}Enable").
    /// So Start button interactable = "BtnStartEnable", Stop = "BtnStopEnable".
    /// </summary>
    public static class SlotModelKeys
    {
        // Button interactable flags (read by UIButtonDataBind automatically)
        public const string BtnStartEnable = "BtnStartEnable";
        public const string BtnStopEnable  = "BtnStopEnable";

        // Spin state
        public const string IsSpinning  = "Slot.IsSpinning";
        public const string CurrentSpeed = "Slot.CurrentSpeed";
        public const string TargetSpeed  = "Slot.TargetSpeed";

        // Result
        public const string ResultId = "Slot.ResultId";
    }
}
