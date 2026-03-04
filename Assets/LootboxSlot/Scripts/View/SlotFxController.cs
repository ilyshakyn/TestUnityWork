using AxGrid.Base;
using AxGrid.Model;
using LootboxSlot.Domain;
using UnityEngine;

namespace LootboxSlot.View
{
    /// <summary>
    /// Controls particle effects for the slot.
    /// Listens to View signals and plays the appropriate ParticleSystem.
    /// Completely decoupled from FSM and game logic.
    /// </summary>
    public sealed class SlotFxController : MonoBehaviourExtBind
    {
        [Header("Particle Systems")]
        [Tooltip("Played when the reel finishes stopping and aligns")]
        [SerializeField] private ParticleSystem _stopFx;

        [Tooltip("Optional: played on a big win result")]
        [SerializeField] private ParticleSystem _winFx;

        // ── Signal bindings ───────────────────────────────────────────────────

        [Bind(SlotSignals.ViewPlayStopFx)]
        private void OnPlayStopFx() => PlaySafe(_stopFx);

        [Bind(SlotSignals.ViewPlayWinFx)]
        private void OnPlayWinFx() => PlaySafe(_winFx);

        // ── Helpers ───────────────────────────────────────────────────────────

        private static void PlaySafe(ParticleSystem ps)
        {
            if (ps == null) return;
            ps.Stop(withChildren: true, stopBehavior: ParticleSystemStopBehavior.StopEmitting);
            ps.Play(withChildren: true);
        }
    }
}
