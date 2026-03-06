using UnityEngine;

namespace SDKTools.DragDrop
{
    /// <summary>
    /// インベントリアイテムの定義（ScriptableObject）
    /// </summary>
    [CreateAssetMenu(menuName = "SDKTools/DragDrop/InventoryItemDefinition")]
    public class InventoryItemDefinition : ScriptableObject
    {
        #region Inspector

        [Header(nameof(InventoryItemDefinition))]
        [SerializeField]
        private string m_ItemId = default;

        [SerializeField]
        private int m_MaxStackCount = 99;

        [SerializeField]
        private Sprite m_Icon = default;

        #endregion Inspector

        /// <summary>アイテムID</summary>
        public string ItemId => m_ItemId;

        /// <summary>スタック上限数</summary>
        public int MaxStackCount => m_MaxStackCount;

        /// <summary>アイテムアイコン</summary>
        public Sprite Icon => m_Icon;
    }
}
