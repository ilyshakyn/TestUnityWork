using System.Diagnostics;

namespace LootboxSlot.Domain
{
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
