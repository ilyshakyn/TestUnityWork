using AxGrid.Base;
using AxGrid.Model;
using LootboxSlot.Domain;
using UnityEngine;

namespace LootboxSlot.View
{
    public sealed class SlotFxController : MonoBehaviourExtBind
    {
        [Header("Particle Systems")]
        [Tooltip("Played when the reel finishes stopping and aligns")]
        [SerializeField] private ParticleSystem _stopFx;

        [Tooltip("Optional: played on a big win result")]
        [SerializeField] private ParticleSystem _winFx;

        [Bind(SlotSignals.ViewPlayStopFx)]
        private void OnPlayStopFx() => PlaySafe(_stopFx);

        [Bind(SlotSignals.ViewPlayWinFx)]
        private void OnPlayWinFx() => PlaySafe(_winFx);

        private static void PlaySafe(ParticleSystem ps)
        {
            if (ps == null) return;
            ps.Stop(withChildren: true, stopBehavior: ParticleSystemStopBehavior.StopEmitting);
            ps.Play(withChildren: true);
        }
    }
}
