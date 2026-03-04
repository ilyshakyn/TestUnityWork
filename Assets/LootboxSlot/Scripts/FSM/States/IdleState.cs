using System;
using AxGrid;
using AxGrid.FSM;
using AxGrid.Model;
using LootboxSlot.Config;
using LootboxSlot.Domain;

namespace LootboxSlot.SlotFSM.States
{
    [State(StateNames.Idle)]
    public sealed class IdleState : SlotFsmStateBase
    {
        public IdleState(SlotStateConfig config) : base(config) { }

        [Enter]
        private void OnEnter() => SetButtons(startEnabled: true, stopEnabled: false);

        [Bind(SlotSignals.OnBtn)]
        private void OnButton(string buttonName)
        {
            if (string.Equals(buttonName?.Trim(), SlotSignals.BtnNameStart, StringComparison.OrdinalIgnoreCase))
                Transit(StateNames.Accelerating);
        }
    }
}
