using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Yggdrasill.Window
{
    [CreateAssetMenu(menuName = "Yggdrasill/Draw/UniWindowResources")]
    public class UniWindowResources : SingletonResource<UniWindowResources>
    {
        #region Inspector

        [SerializeField]
        private IconSet m_IconSet = default;

        public IconSet IconSet => m_IconSet;

        [SerializeField]
        private CursorSet m_CursorSet = default;

        public CursorSet CursorSet => m_CursorSet;

        #endregion
    }
}