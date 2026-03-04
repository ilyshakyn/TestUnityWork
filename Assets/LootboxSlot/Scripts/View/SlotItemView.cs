using UnityEngine;
using UnityEngine.UI;

namespace LootboxSlot.View
{
    /// <summary>
    /// Single visual item inside the slot reel.
    /// Owns its RectTransform position and displayed sprite.
    /// Knows nothing about FSM, Model or scroll logic.
    /// </summary>
    [RequireComponent(typeof(Image))]
    public sealed class SlotItemView : MonoBehaviour
    {
        private Image _image;
        private RectTransform _rectTransform;

        public RectTransform RectTransform => _rectTransform;

        /// <summary>Current local Y position of this item.</summary>
        public float LocalY
        {
            get => _rectTransform.anchoredPosition.y;
            set
            {
                var pos = _rectTransform.anchoredPosition;
                pos.y = value;
                _rectTransform.anchoredPosition = pos;
            }
        }

        private void Awake()
        {
            _image = GetComponent<Image>();
            _rectTransform = GetComponent<RectTransform>();
        }

        /// <summary>Swap the displayed sprite (called on recycle).</summary>
        public void SetSprite(Sprite sprite)
        {
            _image.sprite = sprite;
            _image.preserveAspect = true;
        }
    }
}
