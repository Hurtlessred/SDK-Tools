using System;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace Yggdrasill.Window
{
    [CreateAssetMenu(menuName = "Yggdrasill/Window/IconSet")]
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
