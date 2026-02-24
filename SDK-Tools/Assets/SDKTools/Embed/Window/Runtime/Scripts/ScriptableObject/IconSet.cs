using System;
using System.Collections.Generic;
using UnityEngine;

namespace SDKTools.Window
{
    [CreateAssetMenu(menuName = "SDKTools/Window/IconSet")]
    public class IconSet : ScriptableObject
    {
        #region Inspector

        [Header(nameof(IconSet))]

        [SerializeField]
        private Sprite m_SpriteReduction = default;

        [SerializeField]
        private Sprite m_SpriteExpand = default;

        public Sprite Reduction => m_SpriteReduction;
        public Sprite Expand => m_SpriteExpand;

        #endregion Inspector
    }
}
