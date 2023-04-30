using System;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace Yggdrasill.Window
{
    [CreateAssetMenu(menuName = "Yggdrasill/Window/CursorSet")]
    public class CursorSet : ScriptableObject
	{
        #region Inspector

        [Header(nameof(CursorSet))]
        [SerializeField]
        private Texture2D m_SpriteHorizontal = default;

        [SerializeField]
        private Texture2D m_SpriteVertical = default;

        [SerializeField]
        private Texture2D m_SpriteSlantingL = default;

        [SerializeField]
        private Texture2D m_SpriteSlantingR = default;

        public Texture2D Horizontal  => m_SpriteHorizontal;
        public Texture2D Vertical => m_SpriteVertical;
        public Texture2D SlantingL => m_SpriteSlantingL;
        public Texture2D SlantingR => m_SpriteSlantingR;

        #endregion Inspector
    }
}
