using System.Diagnostics;
using UnityEngine;

namespace LootboxSlot.Domain
{
    /// <summary>
    /// Compile-time conditional logging for the LootboxSlot feature.
    ///
    /// [Conditional] strips call sites at compile time when neither symbol is
    /// defined — no runtime overhead, no scattered #if blocks throughout the codebase.
    /// </summary>
    internal static class SlotDebug
    {
        [Conditional("UNITY_EDITOR")]
        [Conditional("DEVELOPMENT_BUILD")]
        public static void Log(string message) => UnityEngine.Debug.Log(message);

        [Conditional("UNITY_EDITOR")]
        [Conditional("DEVELOPMENT_BUILD")]
        public static void LogFormat(string format, params object[] args) =>
            UnityEngine.Debug.LogFormat(format, args);
    }
}
