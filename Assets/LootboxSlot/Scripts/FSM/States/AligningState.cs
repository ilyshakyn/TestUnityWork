using AxGrid.FSM;
using AxGrid.Model;
using LootboxSlot.Config;
using LootboxSlot.Domain;

namespace LootboxSlot.SlotFSM.States
{
    [State(StateNames.Aligning)]
    public sealed class AligningState : SlotFsmStateBase
    {
        public AligningState(SlotStateConfig config) : base(config) { }

        [Enter]
        private void OnEnter()
        {
            SetButtons(startEnabled: false, stopEnabled: false);
            SendToView(SlotSignals.ViewAlignToCenter, StateConfig.AlignDuration);
            SendToView(SlotSignals.ViewPlayStopFx);
        }

        [Bind(SlotSignals.SpinAlignDone)]
        private void OnAlignDone() => Transit(StateNames.Idle);
    }
}
