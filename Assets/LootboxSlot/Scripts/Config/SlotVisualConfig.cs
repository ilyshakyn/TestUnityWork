using UnityEngine;

namespace LootboxSlot.Config
{
    [CreateAssetMenu(menuName = "LootboxSlot/Slot Visual Config", fileName = "SlotVisualConfig")]
    public sealed class SlotVisualConfig : ScriptableObject
    {
        [Header("Reel Layout")]
        [Tooltip("Height of a single slot item in pixels")]
        [SerializeField, Range(50f, 600f)] private float _itemHeight = 200f;

        [Tooltip("Vertical gap between items in pixels")]
        [SerializeField, Range(0f, 100f)] private float _itemSpacing = 10f;

        [Tooltip("Number of items visible in the viewport at once (should be odd for clear center)")]
        [SerializeField, Range(1, 7)] private int _visibleItemCount = 3;

        [Tooltip("Extra items kept outside viewport for seamless recycling (top + bottom)")]
        [SerializeField, Range(1, 4)] private int _bufferItemCount = 2;

        [Header("Icons")]
        [Tooltip("Sprite pool used to fill reel items. Will be shuffled randomly.")]
        [SerializeField] private Sprite[] _icons = System.Array.Empty<Sprite>();

        public float ItemHeight      => _itemHeight;
        public float ItemSpacing     => _itemSpacing;
        public int   VisibleItemCount => _visibleItemCount;
        public int   BufferItemCount  => _bufferItemCount;

        public float ItemStep => _itemHeight + _itemSpacing;

        public int TotalItemCount => _visibleItemCount + _bufferItemCount * 2;

        public System.ReadOnlySpan<Sprite> Icons => _icons;

        public Sprite GetRandomIcon() =>
            _icons is { Length: > 0 } ? _icons[Random.Range(0, _icons.Length)] : null;

#if UNITY_EDITOR
        private void OnValidate()
        {
            _itemHeight   = Mathf.Max(10f, _itemHeight);
            _itemSpacing  = Mathf.Max(0f,  _itemSpacing);
        }
#endif
    }
}
