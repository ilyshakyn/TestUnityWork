using AxGrid.Base;
using UnityEngine;
using UnityEngine.UI;

namespace LootboxSlot.UI
{
    [RequireComponent(typeof(Button))]
    public sealed class SlotButtonAnimator : MonoBehaviourExtBind
    {
        [SerializeField] private string     _buttonModelKey;
        [SerializeField] private Vector3    _punchScale    = new Vector3(0.1f, 0.1f, 0f);
        [SerializeField] private float      _punchDuration = 0.12f;

        private Button        _button;
        private RectTransform _rectTransform;
        private Vector3       _originalScale;

        [OnAwake]
        private void Init()
        {
            _button        = GetComponent<Button>();
            _rectTransform = GetComponent<RectTransform>();
            _originalScale = _rectTransform.localScale;

            _button.onClick.AddListener(OnClick);
        }

        [OnDestroy]
        private void Cleanup() => _button.onClick.RemoveListener(OnClick);

        private void OnClick()
        {
            if (!_button.interactable) return;
            StopAllCoroutines();
            StartCoroutine(PunchCoroutine());
        }

        private System.Collections.IEnumerator PunchCoroutine()
        {
            var half = _punchDuration * 0.5f;

            var t = 0f;
            while (t < half)
            {
                t += Time.deltaTime;
                var ratio = t / half;
                _rectTransform.localScale = _originalScale + _punchScale * ratio;
                yield return null;
            }

            t = 0f;
            while (t < half)
            {
                t += Time.deltaTime;
                var ratio = 1f - t / half;
                _rectTransform.localScale = _originalScale + _punchScale * ratio;
                yield return null;
            }

            _rectTransform.localScale = _originalScale;
        }
    }
}
