using UnityEngine;

namespace LootboxSlot.Config
{
    /// <summary>
    /// FSM timing and spin behaviour parameters.
    /// Create via: Assets > Create > LootboxSlot > Slot State Config
    /// </summary>
    [CreateAssetMenu(menuName = "LootboxSlot/Slot State Config", fileName = "SlotStateConfig")]
    public sealed class SlotStateConfig : ScriptableObject
    {
        [Header("Speed")]
        [Tooltip("Maximum scroll speed in pixels per second")]
        [SerializeField] private float _maxSpeed = 1200f;

        [Tooltip("Duration of acceleration phase in seconds")]
        [SerializeField, Range(0.1f, 5f)] private float _accelDuration = 1.2f;

        [Header("Stop Unlock")]
        [Tooltip("Seconds after Start press before Stop button becomes interactable")]
        [SerializeField, Range(0f, 10f)] private float _stopUnlockDelay = 3f;

        [Header("Stopping")]
        [Tooltip("Duration of deceleration phase in seconds")]
        [SerializeField, Range(0.1f, 5f)] private float _decelDuration = 0.9f;

        [Tooltip("Max pixels offset from snap target that is considered 'aligned'")]
        [SerializeField, Range(0.5f, 20f)] private float _alignTolerance = 2f;

        [Tooltip("Duration of the final align/snap tween in seconds")]
        [SerializeField, Range(0.05f, 1f)] private float _alignDuration = 0.25f;

        // Public read-only surface
        public float MaxSpeed       => _maxSpeed;
        public float AccelDuration  => _accelDuration;
        public float StopUnlockDelay => _stopUnlockDelay;
        public float DecelDuration  => _decelDuration;
        public float AlignTolerance => _alignTolerance;
        public float AlignDuration  => _alignDuration;

#if UNITY_EDITOR
        private void OnValidate()
        {
            _maxSpeed       = Mathf.Max(100f, _maxSpeed);
            _accelDuration  = Mathf.Max(0.1f, _accelDuration);
            _stopUnlockDelay = Mathf.Max(0f, _stopUnlockDelay);
            _decelDuration  = Mathf.Max(0.1f, _decelDuration);
            _alignTolerance = Mathf.Max(0.5f, _alignTolerance);
            _alignDuration  = Mathf.Max(0.05f, _alignDuration);
        }
#endif
    }
}
