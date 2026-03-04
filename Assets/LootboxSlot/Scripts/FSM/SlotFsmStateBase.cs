using AxGrid;
using AxGrid.FSM;
using LootboxSlot.Config;
using LootboxSlot.Domain;

namespace LootboxSlot.SlotFSM
{
    public abstract class SlotFsmStateBase : FSMState
    {
        protected readonly SlotStateConfig StateConfig;

        protected SlotFsmStateBase(SlotStateConfig stateConfig)
        {
            StateConfig = stateConfig;
        }

        protected void SetButtons(bool startEnabled, bool stopEnabled)
        {
            Settings.Model.Set(SlotModelKeys.BtnStartEnable, startEnabled);
            Settings.Model.Set(SlotModelKeys.BtnStopEnable,  stopEnabled);
        }

        protected void Transit(string stateName)
        {
            SlotDebug.LogFormat("[FSM] {0} -> {1}", Parent.CurrentStateName, stateName);
            Parent.Change(stateName);
        }

        protected void SendToView(string signal) =>
            Settings.Model.EventManager.Invoke(signal);

        protected void SendToView<T>(string signal, T arg) =>
            Settings.Model.EventManager.Invoke(signal, arg);
    }
}
