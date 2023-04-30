using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Yggdrasill.Window
{
    public class UniWindowUIDragBar : UIBehaviour
    {
        #region Inspector

        [Header(nameof(UniWindowUIDragBar))]
        [SerializeField]
        private Graphic m_DragBar = default;

        [SerializeField]
        private Graphic m_DragTarget = default;

        #endregion Inspector

        private const PointerEventData.InputButton m_ButtonType = PointerEventData.InputButton.Left;

        private Vector3 m_Offset = default;

        protected override void Awake()
        {
            base.Awake();

            m_DragBar
                .OnInitializePotentialDragAsObservable()
                .Where(x => x.button == m_ButtonType)
                .Subscribe(OnInitializePotentialDrag);

            /*
            m_DragBar
                .OnBeginDragAsObservable()
                .Where(x => x.button == m_ButtonType)
                .Subscribe(OnBiginDrag);
                */

            m_DragBar
                .OnDragAsObservable()
                .Where(x => x.button == m_ButtonType)
                .Subscribe(OnDrag);
            /*
            m_DragBar
                .OnEndDragAsObservable()
                .Where(x => x.button == m_ButtonType)
                .Subscribe(OnEndDrag);
                */
        }

        private Vector3 ConvertCursorPosition(Vector2 screen)
        {
            switch (m_DragTarget.canvas.renderMode)
            {
                case RenderMode.ScreenSpaceOverlay:
                    return screen;

                case RenderMode.ScreenSpaceCamera:
                case RenderMode.WorldSpace:
                    RectTransformUtility.ScreenPointToWorldPointInRectangle(m_DragTarget.rectTransform, screen, m_DragTarget.canvas.worldCamera, out var world);
                    return world;

                default:
                    return  Vector3.zero;
            }
        }

        private void OnInitializePotentialDrag(PointerEventData data)
        {
            m_Offset = m_DragTarget.rectTransform.position - ConvertCursorPosition(data.position);
        }

        /*
        private void OnBiginDrag(PointerEventData data)
        {
        }
        */

        private void OnDrag(PointerEventData data)
        {
            var limited = CalcLimitedPointer(data.position, Screen.safeArea);

            m_DragTarget.rectTransform.position = ConvertCursorPosition(data.position) + m_Offset;
        }

        /*
        private void OnEndDrag(PointerEventData data)
        {
        }
        */

        private Vector2 CalcLimitedPointer(Vector2 pointer, Rect limitation)
        {
            if (limitation.Contains(pointer)) { return pointer; }

            if (pointer.x < limitation.xMin) { pointer.x = limitation.xMin; }
            else if (pointer.x > limitation.xMax) { pointer.x = limitation.xMax; }

            if (pointer.y < limitation.yMin) { pointer.y = limitation.yMin; }
            else if (pointer.y > limitation.yMax) { pointer.y = limitation.yMax; }

            return pointer;
        }
    }
}