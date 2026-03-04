using AxGrid.Base;
using LootboxSlot.Domain;
using UnityEngine;
using UnityEngine.UI;

namespace LootboxSlot.UI
{
    /// <summary>
    /// Optional visual feedback for slot buttons.
    /// Adds a scale-punch animation on click and a disabled-tint when not interactable.
    ///
    /// UIButtonDataBind already handles:
    ///   - Sending Settings.Fsm.Invoke("OnBtn", buttonName) on click
    ///   - Reading Model["Btn{Name}Enable"] for interactable state
    ///
    /// This component only adds polish — it is not required for logic to work.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public sealed class SlotButtonAnimator : MonoBehaviourExtBind
    {
        [SerializeField] private string     _buttonModelKey;  // e.g. "BtnStartEnable"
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

            // Scale up
            var t = 0f;
            while (t < half)
            {
                t += Time.deltaTime;
                var ratio = t / half;
                _rectTransform.localScale = _originalScale + _punchScale * ratio;
                yield return null;
            }

            // Scale back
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
