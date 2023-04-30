using UnityEngine;
using UnityEngine.UI;
using Yggdrasill.Extensions;

namespace Yggdrasill
{
    [CreateAssetMenu(menuName = "Yggdrasill/Color/ComponentColorSet")]
    public class ColorSetComponent : ScriptableObject
    {
        #region Inspector

        [Header("Background")]
        [SerializeField]
        private ColorSetUI _Background = default;

        public ColorSetUI Background => _Background;

        [SerializeField, ReadOnly]
        private Color m_BackgroundNormal = default;

        [SerializeField, ReadOnly]
        private Color m_BackgroundHighlighted = default;

        [SerializeField, ReadOnly]
        private Color m_BackgroundDisabled = default;

        [Header("Front")]
        [SerializeField]
        private ColorSetUI _Front = default;

        public ColorSetUI Front => _Front;

        [SerializeField, ReadOnly]
        private Color m_FrontNormal = default;

        [SerializeField, ReadOnly]
        private Color m_FrontHighlighted = default;

        [SerializeField, ReadOnly]
        private Color m_FrontDisabled = default;

        #endregion Inspector

        private void OnValidate()
        {
            if (_Background != null)
            {
                m_BackgroundNormal = _Background.Normal;
                m_BackgroundHighlighted = _Background.Highlighted;
                m_BackgroundDisabled = _Background.Disabled;
            }

            if (_Front != null)
            {
                m_FrontNormal = _Front.Normal;
                m_FrontHighlighted = _Front.Highlighted;
                m_FrontDisabled = _Front.Disabled;
            }
        }

        public void SetToBackground(Graphic background)
        {
            _Background.SetNormalColorTo(background);
        }

        public void SetToFront(Graphic front)
        {
            _Front.SetNormalColorTo(front);
        }
    }
}