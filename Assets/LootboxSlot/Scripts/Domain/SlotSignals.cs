namespace LootboxSlot.Domain
{
    /// <summary>
    /// Centralized event/signal names for AxGrid Settings.Invoke / EventManager.
    ///
    /// UIButtonDataBind sends: Settings.Fsm.Invoke("OnBtn", buttonName)
    /// So FSM states listen for "OnBtn" with a string argument.
    /// </summary>
    public static class SlotSignals
    {
        // UIButtonDataBind -> FSM  (buttonName values)
        public const string BtnNameStart = "Start";
        public const string BtnNameStop  = "Stop";

        // FSM receives this from UIButtonDataBind click
        public const string OnBtn = "OnBtn";

        // FSM internal flow
        public const string SpinAccelDone            = "Spin.AccelDone";
        public const string SpinStopUnlockDelayPassed = "Spin.StopUnlockDelayPassed";
        public const string SpinDecelDone            = "Spin.DecelDone";
        public const string SpinAlignDone            = "Spin.AlignDone";

        // FSM -> View (visual commands)
        public const string ViewSpinStart       = "View.SpinStart";
        public const string ViewSpinUpdateSpeed = "View.SpinUpdateSpeed";
        public const string ViewSpinStopRequest = "View.SpinStopRequest";
        public const string ViewAlignToCenter   = "View.AlignToCenter";
        public const string ViewPlayStopFx      = "View.PlayStopFx";
        public const string ViewPlayWinFx       = "View.PlayWinFx";
    }
}
