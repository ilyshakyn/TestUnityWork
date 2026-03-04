using AxGrid.FSM;
using AxGrid.Model;
using LootboxSlot.Config;
using LootboxSlot.Domain;

namespace LootboxSlot.SlotFSM.States
{
    [State(StateNames.Decelerating)]
    public sealed class DeceleratingState : SlotFsmStateBase
    {
        public DeceleratingState(SlotStateConfig config) : base(config) { }

        [Enter]
        private void OnEnter()
        {
            SetButtons(startEnabled: false, stopEnabled: false);
            SendToView(SlotSignals.ViewSpinStopRequest, StateConfig.DecelDuration);
        }

        [Bind(SlotSignals.SpinDecelDone)]
        private void OnDecelDone() => Transit(StateNames.Aligning);
    }
}
