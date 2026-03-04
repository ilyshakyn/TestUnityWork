using AxGrid;
using AxGrid.Base;
using AxGrid.FSM;
using LootboxSlot.Config;
using LootboxSlot.Domain;
using LootboxSlot.SlotFSM.States;
using LootboxSlot.View;
using UnityEngine;

namespace LootboxSlot.SlotFSM
{
    [DefaultExecutionOrder(-100)]
    public sealed class SlotFsmBootstrap : MonoBehaviourExt
    {
        [Header("Configs")]
        [SerializeField] private SlotStateConfig _stateConfig;

        [Header("View References")]
        [SerializeField] private SlotReelView _reelView;

        [OnAwake]
        private void InitFsm()
        {
            ValidateConfigs();

            Settings.Fsm = new FSM();
            Settings.Fsm.Add(new IdleState(_stateConfig));
            Settings.Fsm.Add(new AcceleratingState(_stateConfig));
            Settings.Fsm.Add(new SpinningLockedState(_stateConfig));
            Settings.Fsm.Add(new SpinningReadyState(_stateConfig));
            Settings.Fsm.Add(new DeceleratingState(_stateConfig));
            Settings.Fsm.Add(new AligningState(_stateConfig));
        }

        [OnAwake]
        private void InitModel()
        {
            Settings.Model.Set(SlotModelKeys.BtnStartEnable, true);
            Settings.Model.Set(SlotModelKeys.BtnStopEnable,  false);
            Settings.Model.Set(SlotModelKeys.IsSpinning,     false);
        }

        [OnStart]
        private void StartFsm()
        {
            _reelView?.SetAccelDuration(_stateConfig.AccelDuration);
            Settings.Fsm.Start(StateNames.Idle);
        }

        [OnUpdate]
        private void UpdateFsm() => Settings.Fsm?.Update(Time.deltaTime);

        private void ValidateConfigs()
        {
            if (_stateConfig == null)
                Debug.LogError("[SlotFsmBootstrap] SlotStateConfig is not assigned!", this);
            if (_reelView == null)
                Debug.LogError("[SlotFsmBootstrap] SlotReelView is not assigned!", this);
        }
    }
}
