namespace LootboxSlot.Domain
{
    public static class SlotSignals
    {
        public const string BtnNameStart = "Start";
        public const string BtnNameStop  = "Stop";

        public const string OnBtn = "OnBtn";

        public const string SpinAccelDone            = "Spin.AccelDone";
        public const string SpinStopUnlockDelayPassed = "Spin.StopUnlockDelayPassed";
        public const string SpinDecelDone            = "Spin.DecelDone";
        public const string SpinAlignDone            = "Spin.AlignDone";

        public const string ViewSpinStart       = "View.SpinStart";
        public const string ViewSpinUpdateSpeed = "View.SpinUpdateSpeed";
        public const string ViewSpinStopRequest = "View.SpinStopRequest";
        public const string ViewAlignToCenter   = "View.AlignToCenter";
        public const string ViewPlayStopFx      = "View.PlayStopFx";
        public const string ViewPlayWinFx       = "View.PlayWinFx";
    }
}
