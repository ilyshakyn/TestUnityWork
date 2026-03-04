using UnityEngine;
using UnityEngine.UI;

namespace LootboxSlot.View
{
    [RequireComponent(typeof(Image))]
    public sealed class SlotItemView : MonoBehaviour
    {
        private Image _image;
        private RectTransform _rectTransform;

        public RectTransform RectTransform => _rectTransform;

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

        public void SetSprite(Sprite sprite)
        {
            _image.sprite = sprite;
            _image.preserveAspect = true;
        }
    }
}
