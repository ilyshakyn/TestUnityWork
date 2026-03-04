using System;
using AxGrid.FSM;
using AxGrid.Model;
using LootboxSlot.Config;
using LootboxSlot.Domain;

namespace LootboxSlot.SlotFSM.States
{
    [State(StateNames.SpinningReady)]
    public sealed class SpinningReadyState : SlotFsmStateBase
    {
        public SpinningReadyState(SlotStateConfig config) : base(config) { }

        [Enter]
        private void OnEnter() => SetButtons(startEnabled: false, stopEnabled: true);

        [Bind(SlotSignals.OnBtn)]
        private void OnButton(string buttonName)
        {
            if (string.Equals(buttonName?.Trim(), SlotSignals.BtnNameStop, StringComparison.OrdinalIgnoreCase))
                Transit(StateNames.Decelerating);
        }
    }
}
