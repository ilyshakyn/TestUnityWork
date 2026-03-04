using AxGrid;
using AxGrid.FSM;
using LootboxSlot.Config;
using LootboxSlot.Domain;
using UnityEngine;

namespace LootboxSlot.SlotFSM.States
{
    [State(StateNames.SpinningLocked)]
    public sealed class SpinningLockedState : SlotFsmStateBase
    {
        private float _enterTime;

        public SpinningLockedState(SlotStateConfig config) : base(config) { }

        [Enter]
        private void OnEnter()
        {
            SetButtons(startEnabled: false, stopEnabled: false);
            _enterTime = Time.realtimeSinceStartup;
        }

        [Loop(0.1f)]
        private void CheckUnlock()
        {
            if (Time.realtimeSinceStartup - _enterTime >= StateConfig.StopUnlockDelay)
                Transit(StateNames.SpinningReady);
        }
    }
}
