using System;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#if UNITY_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

using static Yggdrasill.Extensions.RectTransformExtensions;

namespace Yggdrasill.Window
{
    public class UniWindowUISizeControl : UIBehaviour
    {
        public enum EModeSize
        {
            Normal,
            Mini,
        }

        public enum EModeCursol
        {
            Normal,
            Vertical,
            Horizontal,
            SlantingL,
            SlantingR,
        }

        #region Inspector

        [Header(nameof(UniWindowUISizeControl))]
        [SerializeField]
        private Graphic m_Panel = default;

        [SerializeField]
        private float m_HeightAtMini = 50f;

        [SerializeField]
        private float m_MinimumHeight = 100f;

        [SerializeField]
        private float m_MinimumWidth = 100f;

        [SerializeField]
        private GameObject m_ScrollList = default;

        [SerializeField]
        private Button m_ButtonSizeChange = default;

        [SerializeField]
        private Image m_ImageSizeChange = default;

        #endregion Inspector

        private const PointerEventData.InputButton m_ButtonType = PointerEventData.InputButton.Left;

        private ReactiveProperty<EModeSize> m_ModeSize = new ReactiveProperty<EModeSize>(EModeSize.Normal);
        public IReactiveProperty<EModeSize> ModeSize { get => m_ModeSize; }

        private ReactiveProperty<EModeCursol> m_ModeCursol = new ReactiveProperty<EModeCursol>(EModeCursol.Normal);
        public IReactiveProperty<EModeCursol> ModeCursol { get => m_ModeCursol; }

        private ReactiveCollection<object> m_CursolControlled = new ReactiveCollection<object>();

        private float m_HeightBuffer = default;

        protected override void Awake()
        {
            base.Awake();

            m_HeightBuffer = m_Panel.rectTransform.rect.height;

            m_ModeSize.Subscribe(ModeSizeChanged);
            m_ModeCursol.Subscribe(ModeCursolChanged);

            m_CursolControlled
                .ObserveCountChanged()
                .Where(x => x == 0)
                .Subscribe(_ => m_ModeCursol.Value = EModeCursol.Normal);

            m_ButtonSizeChange
                .OnClickAsObservable()
                .Subscribe(_ => SwitchModeSize());

            m_Panel
                .OnPointerEnterAsObservable()
                .Where(x => x.button == m_ButtonType)
                .Subscribe(OnPointerEnter);

            m_Panel
                .OnPointerExitAsObservable()
                .Where(x => x.button == m_ButtonType)
                .Subscribe(OnPointerExit);

            m_Panel
                .OnInitializePotentialDragAsObservable()
                .Where(x => x.button == m_ButtonType)
                .Subscribe(OnInitializePotentialDrag);

            m_Panel
                .OnBeginDragAsObservable()
                .Where(x => x.button == m_ButtonType)
                .Subscribe(OnBeginDrag);

            m_Panel
                .OnDragAsObservable()
                .Where(x => x.button == m_ButtonType)
                .Subscribe(OnDrag);

            m_Panel
                .OnEndDragAsObservable()
                .Where(x => x.button == m_ButtonType)
                .Subscribe(OnEndDrag);

            m_Panel
                .OnDisableAsObservable()
                .Subscribe(_ => OnDisabled());
        }

        protected override void Start()
        {
            m_PivotBuffer = m_Panel.rectTransform.pivot;
        }

        public void SwitchModeSize()
        {
            switch (m_ModeSize.Value)
            {
                case EModeSize.Normal:
                    m_ModeSize.Value = EModeSize.Mini;
                    break;

                case EModeSize.Mini:
                    m_ModeSize.Value = EModeSize.Normal;
                    break;
            }
        }

        private void ModeSizeChanged(EModeSize eModeSize)
        {
            var icons = UniWindowResources.Instance.IconSet;

            switch (eModeSize)
            {
                case EModeSize.Normal:
                    m_Panel.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, m_HeightBuffer);
                    m_ScrollList.SetActive(true);
                    m_ImageSizeChange.sprite = icons.Reduction;
                    break;

                case EModeSize.Mini:
                    m_ScrollList.SetActive(false);
                    m_HeightBuffer = m_Panel.rectTransform.rect.height;
                    m_Panel.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, m_HeightAtMini);
                    m_ImageSizeChange.sprite = icons.Expand;
                    break;
            }
        }

        private void ModeCursolChanged(EModeCursol eModeCursol)
        {
            CursorMode mode;

#if UNITY_INPUT_SYSTEM
            mode = CursorMode.Auto;
#else
            mode = CursorMode.ForceSoftware;
#endif

            var cursors = UniWindowResources.Instance.CursorSet;

            switch (eModeCursol)
            {
                case EModeCursol.Normal:
                    Cursor.SetCursor(null, Vector2.zero, mode);
                    break;

                case EModeCursol.Vertical:
                    Cursor.SetCursor(cursors.Vertical, CalcSize(cursors.Vertical) / 2, mode);
                    break;

                case EModeCursol.Horizontal:
                    Cursor.SetCursor(cursors.Horizontal, CalcSize(cursors.Horizontal) / 2, mode);
                    break;

                case EModeCursol.SlantingL:
                    Cursor.SetCursor(cursors.SlantingL, CalcSize(cursors.SlantingL) / 2, mode);
                    break;

                case EModeCursol.SlantingR:
                    Cursor.SetCursor(cursors.SlantingR, CalcSize(cursors.SlantingR) / 2, mode);
                    break;
            }
        }

        private Vector2 CalcSize(Texture2D texture)
        {
            var size = new Vector2(texture.width, texture.height);

            // Debug.Log(size);

            return size;
        }

        private IDisposable m_MouseOver = default;

        private float m_BorderSize = 5;

        private ERectRegion m_CurrentRegion = ERectRegion.Center;

        private Vector2 m_PivotBuffer = default;

        private bool m_Dragging = false;

        private void OnPointerOver()
        {
            var border = new Border(m_BorderSize);

            Vector2 position;

#if UNITY_INPUT_SYSTEM
            if (Mouse.current == null)
            {
                Debug.LogError($"InputSystem.Mouse.current == null");
                return;
            }
            position = Mouse.current.position.ReadValue();
#else
            position = Input.mousePosition;
#endif

            m_CurrentRegion = m_Panel.rectTransform.DetectRegion(position, border);

            if (!m_Dragging)
            {
                ChangeCursolForRegion(m_CurrentRegion);
            }
        }

        private Vector2 CalcDragPivot(ERectRegion eRectRegion)
        {
            int region = (int)eRectRegion;

            float x = Mathf.FloorToInt(region % 3) / 2.0f;
            float y = Mathf.FloorToInt(region / 3) / 2.0f;

            return new Vector2(1f - x, 1f - y);
        }

        private void ChangeCursolForRegion(ERectRegion eRectRegion)
        {
            switch (m_ModeSize.Value)
            {
                case EModeSize.Normal:
                    ChangeCursolForRegionAtNormal(eRectRegion);
                    break;

                case EModeSize.Mini:
                    ChangeCursolForRegionAtMini(eRectRegion);
                    break;
            }
        }

        private void ChangeCursolForRegionAtNormal(ERectRegion eRectRegion)
        {
            switch (eRectRegion)
            {
                case ERectRegion.Center:
                    m_ModeCursol.Value = EModeCursol.Normal;
                    break;

                case ERectRegion.Top:
                case ERectRegion.Bottom:
                    m_ModeCursol.Value = EModeCursol.Vertical;
                    break;

                case ERectRegion.Left:
                case ERectRegion.Right:
                    m_ModeCursol.Value = EModeCursol.Horizontal;
                    break;

                case ERectRegion.LeftTop:
                case ERectRegion.RightBottom:
                    m_ModeCursol.Value = EModeCursol.SlantingL;
                    break;

                case ERectRegion.LeftBottom:
                case ERectRegion.RightTop:
                    m_ModeCursol.Value = EModeCursol.SlantingR;
                    break;
            }
        }

        private void ChangeCursolForRegionAtMini(ERectRegion eRectRegion)
        {
            switch (eRectRegion)
            {
                case ERectRegion.Center:
                case ERectRegion.Top:
                case ERectRegion.Bottom:
                    m_ModeCursol.Value = EModeCursol.Normal;
                    break;

                case ERectRegion.LeftBottom:
                case ERectRegion.RightBottom:
                case ERectRegion.Left:
                case ERectRegion.Right:
                case ERectRegion.LeftTop:
                case ERectRegion.RightTop:
                    m_ModeCursol.Value = EModeCursol.Horizontal;
                    break;
            }
        }

        private object m_PointerOverEvent = new object();

        private void OnPointerEnter(PointerEventData data)
        {
            m_MouseOver = this.UpdateAsObservable()
                .Subscribe(_ => OnPointerOver());

            if (!m_CursolControlled.Contains(m_PointerOverEvent))
            {
                m_CursolControlled.Add(m_PointerOverEvent);
            }
        }

        private void OnPointerExit(PointerEventData data)
        {
            EndPointerOver();
        }

        private void EndPointerOver()
        {
            DisposableHelper.DisposeAndNull(ref m_MouseOver);

            if (m_CursolControlled.Contains(m_PointerOverEvent))
            {
                m_CursolControlled.Remove(m_PointerOverEvent);
            }
        }

        private ERectRegion m_InitialRegion = ERectRegion.Center;
        private Vector2 m_InitialSize = default;
        private Vector2 m_InitialPointerPosition = default;

        private void OnInitializePotentialDrag(PointerEventData data)
        {
            m_InitialRegion = m_CurrentRegion;
            m_InitialSize = m_Panel.rectTransform.rect.size;
            m_InitialPointerPosition = data.position;
        }

        private object m_DragEvent = new object();

        private void OnBeginDrag(PointerEventData data)
        {
            if (m_InitialRegion == ERectRegion.Center) { return; }

            m_Dragging = true;

            m_PivotBuffer = m_Panel.rectTransform.pivot;
            m_Panel.rectTransform.SetPivotWithKeepingPosition(CalcDragPivot(m_InitialRegion));

            ChangeCursolForRegion(m_InitialRegion);

            if (!m_CursolControlled.Contains(m_DragEvent))
            {
                m_CursolControlled.Add(m_DragEvent);
            }
        }

        private void OnDrag(PointerEventData data)
        {
            if (m_InitialRegion == ERectRegion.Center) { return; }

            if (Mathf.Approximately(m_Panel.rectTransform.pivot.x, 0.0f))
            {
                var width = m_InitialSize.x + (data.position.x - m_InitialPointerPosition.x);

                if (width < m_MinimumWidth) { width = m_MinimumWidth; }

                m_Panel.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
            }
            else if (Mathf.Approximately(m_Panel.rectTransform.pivot.x, 1.0f))
            {
                var width = m_InitialSize.x - (data.position.x - m_InitialPointerPosition.x);

                if (width < m_MinimumWidth) { width = m_MinimumWidth; }

                m_Panel.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
            }

            if (m_ModeSize.Value == EModeSize.Normal)
            {
                if (Mathf.Approximately(m_Panel.rectTransform.pivot.y, 0.0f))
                {
                    var height = m_InitialSize.y + (data.position.y - m_InitialPointerPosition.y);

                    if (height < m_MinimumHeight) { height = m_MinimumHeight; }

                    m_Panel.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
                }
                else if (Mathf.Approximately(m_Panel.rectTransform.pivot.y, 1.0f))
                {
                    var height = m_InitialSize.y - (data.position.y - m_InitialPointerPosition.y);

                    if (height < m_MinimumHeight) { height = m_MinimumHeight; }

                    m_Panel.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
                }
            }
        }

        private void EndDrag()
        {
            m_Dragging = false;

            m_Panel.rectTransform.SetPivotWithKeepingPosition(m_PivotBuffer);

            if (m_CursolControlled.Contains(m_DragEvent))
            {
                m_CursolControlled.Remove(m_DragEvent);
            }
        }

        private void OnEndDrag(PointerEventData data)
        {
            EndDrag();
        }

        private void OnDisabled()
        {
            EndDrag();
            EndPointerOver();
        }
    }
}