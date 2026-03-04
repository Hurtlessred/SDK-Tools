using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#if UNITY_INPUT_SYSTEM

using UnityEngine.InputSystem;

#endif

using static SDKTools.Extensions.RectTransformExtensions;

namespace SDKTools.Window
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
        private GameObject m_Contents = default;

        [SerializeField]
        private Button m_ButtonSizeChange = default;

        [SerializeField]
        private Image m_ImageSizeChange = default;

        #endregion Inspector

        private const PointerEventData.InputButton m_ButtonType = PointerEventData.InputButton.Left;

        private EModeSize m_ModeSize = EModeSize.Normal;
        public EModeSize ModeSize
        { get => m_ModeSize; set { if (m_ModeSize != value) { m_ModeSize = value; ModeSizeChanged(value); } } }

        private EModeCursol m_ModeCursol = EModeCursol.Normal;
        public EModeCursol ModeCursol
        { get => m_ModeCursol; set { if (m_ModeCursol != value) { m_ModeCursol = value; ModeCursolChanged(value); } } }

        private int m_CursolControlledCount = 0;

        private float m_HeightBuffer = default;

        protected override void Awake()
        {
            base.Awake();

            m_HeightBuffer = m_Panel.rectTransform.rect.height;

            // Initialize mode values
            ModeSizeChanged(m_ModeSize);
            ModeCursolChanged(m_ModeCursol);

            // Button click event
            m_ButtonSizeChange.onClick.AddListener(() => SwitchModeSize());

            // Add EventTrigger for panel events
            var eventTrigger = m_Panel.gameObject.GetComponent<EventTrigger>();
            if (eventTrigger == null)
            {
                eventTrigger = m_Panel.gameObject.AddComponent<EventTrigger>();
            }

            // OnPointerEnter
            var pointerEnterEntry = new EventTrigger.Entry
            {
                eventID = EventTriggerType.PointerEnter
            };
            pointerEnterEntry.callback.AddListener((data) =>
            {
                if (data is PointerEventData pointerData && pointerData.button == m_ButtonType)
                {
                    OnPointerEnter(pointerData);
                }
            });
            eventTrigger.triggers.Add(pointerEnterEntry);

            // OnPointerExit
            var pointerExitEntry = new EventTrigger.Entry
            {
                eventID = EventTriggerType.PointerExit
            };
            pointerExitEntry.callback.AddListener((data) =>
            {
                if (data is PointerEventData pointerData && pointerData.button == m_ButtonType)
                {
                    OnPointerExit(pointerData);
                }
            });
            eventTrigger.triggers.Add(pointerExitEntry);

            // OnInitializePotentialDrag
            var initializeDragEntry = new EventTrigger.Entry
            {
                eventID = EventTriggerType.InitializePotentialDrag
            };
            initializeDragEntry.callback.AddListener((data) =>
            {
                if (data is PointerEventData pointerData && pointerData.button == m_ButtonType)
                {
                    OnInitializePotentialDrag(pointerData);
                }
            });
            eventTrigger.triggers.Add(initializeDragEntry);

            // OnBeginDrag
            var beginDragEntry = new EventTrigger.Entry
            {
                eventID = EventTriggerType.BeginDrag
            };
            beginDragEntry.callback.AddListener((data) =>
            {
                if (data is PointerEventData pointerData && pointerData.button == m_ButtonType)
                {
                    OnBeginDrag(pointerData);
                }
            });
            eventTrigger.triggers.Add(beginDragEntry);

            // OnDrag
            var dragEntry = new EventTrigger.Entry
            {
                eventID = EventTriggerType.Drag
            };
            dragEntry.callback.AddListener((data) =>
            {
                if (data is PointerEventData pointerData && pointerData.button == m_ButtonType)
                {
                    OnDrag(pointerData);
                }
            });
            eventTrigger.triggers.Add(dragEntry);

            // OnEndDrag
            var endDragEntry = new EventTrigger.Entry
            {
                eventID = EventTriggerType.EndDrag
            };
            endDragEntry.callback.AddListener((data) =>
            {
                if (data is PointerEventData pointerData && pointerData.button == m_ButtonType)
                {
                    OnEndDrag(pointerData);
                }
            });
            eventTrigger.triggers.Add(endDragEntry);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            OnDisabled();
        }

        protected override void Start()
        {
            m_PivotBuffer = m_Panel.rectTransform.pivot;
        }

        public void SwitchModeSize()
        {
            switch (m_ModeSize)
            {
                case EModeSize.Normal:
                    ModeSize = EModeSize.Mini;
                    break;

                case EModeSize.Mini:
                    ModeSize = EModeSize.Normal;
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
                    m_Contents.SetActive(true);
                    m_ImageSizeChange.sprite = icons.Reduction;
                    break;

                case EModeSize.Mini:
                    m_Contents.SetActive(false);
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

        private bool m_MouseOverActive = false;

        private float m_BorderSize = 5;

        private ERectRegion m_CurrentRegion = ERectRegion.Center;

        private Vector2 m_PivotBuffer = default;

        private bool m_Dragging = false;

        protected void Update()
        {
            if (m_MouseOverActive)
            {
                OnPointerOver();
            }
        }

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
            switch (m_ModeSize)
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
                    ModeCursol = EModeCursol.Normal;
                    break;

                case ERectRegion.Top:
                case ERectRegion.Bottom:
                    ModeCursol = EModeCursol.Vertical;
                    break;

                case ERectRegion.Left:
                case ERectRegion.Right:
                    ModeCursol = EModeCursol.Horizontal;
                    break;

                case ERectRegion.LeftTop:
                case ERectRegion.RightBottom:
                    ModeCursol = EModeCursol.SlantingL;
                    break;

                case ERectRegion.LeftBottom:
                case ERectRegion.RightTop:
                    ModeCursol = EModeCursol.SlantingR;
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
                    ModeCursol = EModeCursol.Normal;
                    break;

                case ERectRegion.LeftBottom:
                case ERectRegion.RightBottom:
                case ERectRegion.Left:
                case ERectRegion.Right:
                case ERectRegion.LeftTop:
                case ERectRegion.RightTop:
                    ModeCursol = EModeCursol.Horizontal;
                    break;
            }
        }

        private bool m_PointerOverEventActive = false;

        private void OnPointerEnter(PointerEventData data)
        {
            m_MouseOverActive = true;

            if (!m_PointerOverEventActive)
            {
                m_PointerOverEventActive = true;
                m_CursolControlledCount++;
            }
        }

        private void OnPointerExit(PointerEventData data)
        {
            EndPointerOver();
        }

        private void EndPointerOver()
        {
            m_MouseOverActive = false;

            if (m_PointerOverEventActive)
            {
                m_PointerOverEventActive = false;
                m_CursolControlledCount--;

                if (m_CursolControlledCount <= 0)
                {
                    m_CursolControlledCount = 0;
                    ModeCursol = EModeCursol.Normal;
                }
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

        private bool m_DragEventActive = false;

        private void OnBeginDrag(PointerEventData data)
        {
            if (m_InitialRegion == ERectRegion.Center) { return; }

            m_Dragging = true;

            m_PivotBuffer = m_Panel.rectTransform.pivot;
            m_Panel.rectTransform.SetPivotWithKeepingPosition(CalcDragPivot(m_InitialRegion));

            ChangeCursolForRegion(m_InitialRegion);

            if (!m_DragEventActive)
            {
                m_DragEventActive = true;
                m_CursolControlledCount++;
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

            if (m_ModeSize == EModeSize.Normal)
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

            if (m_DragEventActive)
            {
                m_DragEventActive = false;
                m_CursolControlledCount--;

                if (m_CursolControlledCount <= 0)
                {
                    m_CursolControlledCount = 0;
                    ModeCursol = EModeCursol.Normal;
                }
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