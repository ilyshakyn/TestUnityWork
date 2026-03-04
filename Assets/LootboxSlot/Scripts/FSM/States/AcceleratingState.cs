using AxGrid;
using AxGrid.FSM;
using AxGrid.Model;
using LootboxSlot.Config;
using LootboxSlot.Domain;

namespace LootboxSlot.SlotFSM.States
{
    [State(StateNames.Accelerating)]
    public sealed class AcceleratingState : SlotFsmStateBase
    {
        public AcceleratingState(SlotStateConfig config) : base(config) { }

        [Enter]
        private void OnEnter()
        {
            SetButtons(startEnabled: false, stopEnabled: false);
            SendToView(SlotSignals.ViewSpinStart, StateConfig.MaxSpeed);
        }

        [Bind(SlotSignals.SpinAccelDone)]
        private void OnAccelDone() => Transit(StateNames.SpinningLocked);
    }
}
