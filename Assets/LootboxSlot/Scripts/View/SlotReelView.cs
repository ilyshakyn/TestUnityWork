using AxGrid;
using AxGrid.Base;
using AxGrid.Model;
using AxGrid.Path;
using LootboxSlot.Config;
using LootboxSlot.Domain;
using UnityEngine;
using UnityEngine.Pool;

namespace LootboxSlot.View
{
    public sealed class SlotReelView : MonoBehaviourExtBind, ISlotReelView
    {
        [Header("Config")]
        [SerializeField] private SlotVisualConfig _visualConfig;

        [Header("References")]
        [SerializeField] private RectTransform _viewport;
        [SerializeField] private RectTransform _itemContainer;
        [SerializeField] private SlotItemView  _itemPrefab;

        [Header("Resolution Mode")]
        [Tooltip("Fit item height to viewport so exactly Visible Item Count slots show at any resolution.")]
        [SerializeField] private bool _useViewportHeight = true;

        private SlotItemView[]            _items;
        private IObjectPool<SlotItemView> _pool;
        private float _currentSpeed;
        private float _accelDuration = 1.2f;
        private float _step;
        private float _itemHeight;
        private float _itemWidth;

        [OnAwake]
        private void Init()
        {
            ResolveLayout();

            _pool = new ObjectPool<SlotItemView>(
                createFunc:      CreateItem,
                actionOnGet:     item => item.gameObject.SetActive(true),
                actionOnRelease: item => item.gameObject.SetActive(false),
                actionOnDestroy: item => Destroy(item.gameObject),
                defaultCapacity: _visualConfig.TotalItemCount
            );

            SpawnItems();
        }

        public void SetAccelDuration(float accelDuration) => _accelDuration = accelDuration;

        private void OnRectTransformDimensionsChange()
        {
            if (_items == null) return;
            ResolveLayout();
            RebuildItems();
        }

        public void StartSpin(float maxSpeed)
        {
            _currentSpeed = 0f;

            Path = new CPath()
                .EasingCircEaseIn(_accelDuration, 0f, maxSpeed,
                    speed => _currentSpeed = speed)
                .Action(() => Settings.Fsm.Invoke(SlotSignals.SpinAccelDone));
        }

        public void RequestStop(float decelDuration)
        {
            var speedAtStop = _currentSpeed;

            Path = new CPath()
                .EasingCircEaseOut(decelDuration, speedAtStop, 0f,
                    speed => _currentSpeed = speed)
                .Action(() =>
                {
                    _currentSpeed = 0f;
                    Settings.Fsm.Invoke(SlotSignals.SpinDecelDone);
                });
        }

        public void AlignToCenter(float duration)
        {
            var snapOffset  = ComputeSnapOffset();
            var accumulated = 0f;

            Path = new CPath()
                .EasingCircEaseOut(duration, 0f, snapOffset,
                    current =>
                    {
                        ShiftAllItems(current - accumulated);
                        accumulated = current;
                    })
                .Action(() =>
                {
                    SnapExact();
                    Settings.Fsm.Invoke(SlotSignals.SpinAlignDone);
                });
        }

        [OnUpdate]
        private void Scroll()
        {
            if (_currentSpeed <= 0f) return;
            ShiftAllItems(-_currentSpeed * Time.deltaTime);
            RecycleItems();
        }

        private void ResolveLayout()
        {
            Canvas.ForceUpdateCanvases();

            var vp = GetViewport();
            if (_useViewportHeight && vp != null)
            {
                _itemHeight = vp.rect.height / _visualConfig.VisibleItemCount;
                _itemWidth  = vp.rect.width;
            }
            else
            {
                _itemHeight = _visualConfig.ItemHeight;
                _itemWidth  = _itemContainer.rect.width;
            }

            _step = _itemHeight + _visualConfig.ItemSpacing;
        }

        private RectTransform GetViewport() =>
            _viewport != null ? _viewport : _itemContainer.parent as RectTransform;

        private SlotItemView CreateItem()
        {
            var item = Instantiate(_itemPrefab, _itemContainer);
            item.RectTransform.sizeDelta = new Vector2(_itemWidth, _itemHeight);
            return item;
        }

        private void SpawnItems()
        {
            var total  = _visualConfig.TotalItemCount;
            _items     = new SlotItemView[total];
            var startY = (total / 2) * _step;

            for (var i = 0; i < total; i++)
            {
                var item = _pool.Get();
                item.RectTransform.sizeDelta = new Vector2(_itemWidth, _itemHeight);
                item.SetSprite(_visualConfig.GetRandomIcon());
                item.LocalY = startY - i * _step;
                _items[i]   = item;
            }
        }

        private void RebuildItems()
        {
            var total  = _items.Length;
            var startY = (total / 2) * _step;

            for (var i = 0; i < total; i++)
            {
                _items[i].RectTransform.sizeDelta = new Vector2(_itemWidth, _itemHeight);
                _items[i].LocalY = startY - i * _step;
            }
        }

        private void ShiftAllItems(float deltaY)
        {
            foreach (var item in _items)
                item.LocalY += deltaY;
        }

        private void RecycleItems()
        {
            var boundary = (_visualConfig.TotalItemCount / 2f) * _step;

            foreach (var item in _items)
            {
                if (item.LocalY < -boundary)
                {
                    item.LocalY = GetTopItemY() + _step;
                    item.SetSprite(_visualConfig.GetRandomIcon());
                }
            }
        }

        private float GetTopItemY()
        {
            var topY = float.MinValue;
            foreach (var item in _items)
                if (item.LocalY > topY) topY = item.LocalY;
            return topY;
        }

        // FindNearestToCenter guarantees |LocalY| <= step/2, so we negate directly.
        // SnapExact removes any floating-point residual after the tween.
        private float ComputeSnapOffset() => -FindNearestToCenter().LocalY;

        private void SnapExact()
        {
            var correction = -FindNearestToCenter().LocalY;
            if (Mathf.Abs(correction) > 0.01f)
                ShiftAllItems(correction);
        }

        private SlotItemView FindNearestToCenter()
        {
            SlotItemView nearest = null;
            var minDist = float.MaxValue;

            foreach (var item in _items)
            {
                var d = Mathf.Abs(item.LocalY);
                if (d < minDist) { minDist = d; nearest = item; }
            }

            return nearest;
        }

        [Bind(SlotSignals.ViewSpinStart)]
        private void OnSpinStart(float maxSpeed) => StartSpin(maxSpeed);

        [Bind(SlotSignals.ViewSpinStopRequest)]
        private void OnStopRequest(float decelDuration) => RequestStop(decelDuration);

        [Bind(SlotSignals.ViewAlignToCenter)]
        private void OnAlignToCenter(float duration) => AlignToCenter(duration);
    }
}
