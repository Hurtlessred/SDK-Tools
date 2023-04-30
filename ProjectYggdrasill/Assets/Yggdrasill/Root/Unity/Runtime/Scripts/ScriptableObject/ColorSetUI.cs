using UnityEngine;
using UnityEngine.UI;

namespace Yggdrasill
{
    [CreateAssetMenu(menuName = "Yggdrasill/Color/UIColorSet")]
    public class ColorSetUI : ScriptableObject
    {
        [SerializeField]
        private Color _Normal = Color.gray;

        public Color Normal => _Normal;

        [SerializeField]
        private Color _Highlighted = Color.gray;

        public Color Highlighted => _Highlighted;

        [SerializeField]
        private Color _Disabled = Color.gray;

        public Color Disabled => _Disabled;

        public void SetColor(Color normal, Color highlighted, Color disabled)
        {
            _Normal = normal;
            _Highlighted = highlighted;
            _Disabled = disabled;
        }

        public void SetNormalColorTo(Graphic graphic)
        {
            graphic.color = _Normal;
        }

        public void SetHighlightedColorTo(Graphic graphic)
        {
            graphic.color = _Highlighted;
        }

        public void SetDisabledColorTo(Graphic graphic)
        {
            graphic.color = _Disabled;
        }
    }
}