using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Yggdrasill.Extensions;

namespace Yggdrasill
{
    public class UIColorChanger : UIBehaviour
    {
        private enum EHoverType
        {
            Hovered,
            HoverInRect,
        }

        private enum ECurrentVisibility
        {
            Uninitialized,
            Show,
            Hide,
        }

        private enum ECurrentColor
        {
            Uninitialized,
            Normal,
            Highlighted,
            Disabled,
        }

        #region

        [SerializeField]
        private Selectable m_Selectable = default;

        [SerializeField]
        private Graphic m_RectHighlight = default;

        [SerializeField]
        private Graphic m_RectAppear = default;

        [SerializeField]
        private EHoverType m_HoverTypeAppear = EHoverType.Hovered;

        [SerializeField]
        private bool m_NomalColorEnabled = true;

        [SerializeField]
        private bool m_HighlightedColorEnabled = true;

        [SerializeField]
        private bool m_DisabledColorEnabled = true;

        [SerializeField]
        private List<Graphic> m_ImageToAppear = default;

        [SerializeField]
        private List<Graphic> m_ColorChangeBackground = default;

        [SerializeField]
        private List<Graphic> m_ColorChangeFront = default;

        [SerializeField]
        private ColorSetComponent m_DefaultColorSet = default;

        [SerializeField, ReadOnly]
        private ColorSetComponent m_ComponentColorSet = default;

        public ColorSetComponent ComponentColorSet
        {
            get => m_ComponentColorSet;
            set
            {
                m_ComponentColorSet = value;
                m_CurrentColor = ECurrentColor.Uninitialized;
                UpdateColor();
            }
        }

        [SerializeField, ReadOnly]
        private bool m_Appeared = false;

        [SerializeField, ReadOnly]
        private bool m_Highlighted = false;

        [SerializeField, ReadOnly]
        private ECurrentVisibility m_CurrentVisibility = ECurrentVisibility.Uninitialized;

        [SerializeField, ReadOnly]
        private ECurrentColor m_CurrentColor = ECurrentColor.Uninitialized;

        #endregion

        private IUIHoverHandler m_HoverHandlerAppear;
        private IUIHoverHandler m_HoverHandlerHighlight;

        protected override void Awake()
        {
            base.Awake();

            if (m_RectHighlight == null)
            {
                //Debug.LogWarning($"m_RectHighlight is null : {name}", this);

                m_HoverHandlerHighlight = null;
            }
            else
            {
                m_HoverHandlerHighlight = new UIHoverHandlerRaycast(m_RectHighlight);
            }

            if (m_RectAppear == null)
            {
                //Debug.LogWarning($"m_RectAppear is null : {name}", this);

                m_HoverHandlerAppear = null;
                m_Appeared = true;
                Show();
            }
            else
            {
                m_HoverHandlerAppear = new UIHoverHandlerRaycast(m_RectAppear);
                m_Appeared = false;
                Hide();
            }

            if (m_ComponentColorSet == null)
            {
                ResetColorSet();
            }

            if (m_CurrentColor == ECurrentColor.Uninitialized)
            {
                SetColorNormal();
            }
        }

        protected override void Start()
        {
            base.Start();

            UpdateColor();

            if (m_HoverHandlerHighlight != null)
            {
                m_HoverHandlerHighlight.OnHoverStart.Subscribe(_ => EnterHighlightAndUpdate()).AddTo(this);
                m_HoverHandlerHighlight.OnHoverEnd.Subscribe(_ => ExitHighlightAndUpdate()).AddTo(this);
            }

            if (m_HoverHandlerAppear != null)
            {
                switch (m_HoverTypeAppear)
                {
                    case EHoverType.Hovered:
                        m_HoverHandlerAppear.OnHoverStart.Subscribe(_ => EnterAppearAndUpdate()).AddTo(this);
                        m_HoverHandlerAppear.OnHoverEnd.Subscribe(_ => ExitAppearAndUpdate()).AddTo(this);
                        break;

                    case EHoverType.HoverInRect:
                        m_HoverHandlerAppear.OnHoverInRectEnter.Subscribe(_ => EnterAppearAndUpdate()).AddTo(this);
                        m_HoverHandlerAppear.OnHoverInRectExit.Subscribe(_ => ExitAppearAndUpdate()).AddTo(this);
                        break;
                }
            }

            if (m_Selectable != null)
            {
                m_Selectable.ObserveEveryValueChanged(x => x.interactable).Subscribe(_ => UpdateColor()).AddTo(this);
            }
        }

        private CompositeDisposableHandler m_Handler = new CompositeDisposableHandler();

        protected virtual void OnApplicationFocus(bool focus)
        {
            UpdateColor();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            m_Handler.DisposeAll();
        }

        private void EnterHighlightAndUpdate()
        {
            m_Highlighted = true;
            UpdateColor();
        }

        private void ExitHighlightAndUpdate()
        {
            m_Highlighted = false;
            UpdateColor();
        }

        private void EnterAppearAndUpdate()
        {
            m_Appeared = true;
            UpdateColor();
        }

        private void ExitAppearAndUpdate()
        {
            m_Appeared = false;
            UpdateColor();
        }

        private void UpdateColor()
        {
            if (m_Selectable != null && !m_Selectable.interactable)
            {
                SetColorDisabled();

                Hide();
            }
            else
            {
                if (m_Highlighted)
                {
                    SetColorHighlighted();
                }
                else
                {
                    SetColorNormal();
                }

                if (m_Appeared)
                {
                    Show();
                }
                else
                {
                    Hide();
                }
            }
        }

        private void Show()
        {
            if (m_CurrentVisibility == ECurrentVisibility.Show) { return; }

            m_CurrentVisibility = ECurrentVisibility.Show;

            m_ImageToAppear.ForEach(x => x.enabled = true);
        }

        private void Hide()
        {
            if (m_CurrentVisibility == ECurrentVisibility.Hide) { return; }

            m_CurrentVisibility = ECurrentVisibility.Hide;

            m_ImageToAppear.ForEach(x => x.enabled = false);
        }

        private void SetColorNormal()
        {
            if (!m_NomalColorEnabled) { return; }
            if (m_CurrentColor == ECurrentColor.Normal) { return; }

            m_CurrentColor = ECurrentColor.Normal;

            if (ComponentColorSet == null) { return; }

            m_ColorChangeBackground.ForEach(x => x.color = ComponentColorSet.Background.Normal);
            m_ColorChangeFront.ForEach(x => x.color = ComponentColorSet.Front.Normal);
        }

        private void SetColorHighlighted()
        {
            if (!m_HighlightedColorEnabled) { return; }
            if (m_CurrentColor == ECurrentColor.Highlighted) { return; }

            m_CurrentColor = ECurrentColor.Highlighted;

            if (ComponentColorSet == null) { return; }

            m_ColorChangeBackground.ForEach(x => x.color = ComponentColorSet.Background.Highlighted);
            m_ColorChangeFront.ForEach(x => x.color = ComponentColorSet.Front.Highlighted);
        }

        private void SetColorDisabled()
        {
            if (!m_DisabledColorEnabled) { return; }
            if (m_CurrentColor == ECurrentColor.Disabled) { return; }

            m_CurrentColor = ECurrentColor.Disabled;

            if (ComponentColorSet == null) { return; }

            m_ColorChangeBackground.ForEach(x => x.color = ComponentColorSet.Background.Disabled);
            m_ColorChangeFront.ForEach(x => x.color = ComponentColorSet.Front.Disabled);
        }

        public void ResetColorSet()
        {
            m_CurrentColor = ECurrentColor.Uninitialized;

            ComponentColorSet = m_DefaultColorSet;
        }
    }
}