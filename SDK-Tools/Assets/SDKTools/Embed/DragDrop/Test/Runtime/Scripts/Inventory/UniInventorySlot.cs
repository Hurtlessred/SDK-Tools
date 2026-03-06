using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SDKTools.DragDrop
{
    /// <summary>
    /// インベントリスロット。ドラッグ元とドロップ先の両方を兼ねる。
    /// </summary>
    public class UniInventorySlot : UIBehaviour,
        IDraggable<InventoryItemStack>,
        IDroppable<InventoryItemStack>,
        IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
    {
        #region Inspector

        [Header(nameof(UniInventorySlot))]
        [SerializeField]
        private Image m_ItemIcon = default;

        [SerializeField]
        private TMP_Text m_CountText = default;

        [SerializeField]
        private InventoryItemDefinition m_InitialItemDefinition = default;

        [SerializeField]
        private int m_InitialCount = 0;

        #endregion Inspector

        private InventoryItemStack m_Stack;

        /// <summary>現在保持しているアイテムスタック（空スロットは null）</summary>
        public InventoryItemStack Stack => m_Stack;

        // IDraggable<InventoryItemStack>
        InventoryItemStack IDraggable<InventoryItemStack>.Value => m_Stack;

        protected override void Awake()
        {
            base.Awake();

            if (m_InitialItemDefinition != null && m_InitialCount > 0)
            {
                m_Stack = new InventoryItemStack(m_InitialItemDefinition, m_InitialCount);
            }

            UpdateView();
        }

        /// <summary>
        /// スタックをセットしてビューを更新する
        /// </summary>
        public void SetStack(InventoryItemStack stack)
        {
            m_Stack = stack;
            UpdateView();
        }

        /// <summary>
        /// スタックをクリアしてビューを更新する
        /// </summary>
        public void ClearStack()
        {
            m_Stack = null;
            UpdateView();
        }

        private void UpdateView()
        {
            if (m_Stack == null)
            {
                if (m_ItemIcon != null)
                {
                    m_ItemIcon.enabled = false;
                }

                if (m_CountText != null)
                {
                    m_CountText.text = string.Empty;
                }
            }
            else
            {
                if (m_ItemIcon != null)
                {
                    m_ItemIcon.enabled = true;
                    m_ItemIcon.sprite = m_Stack.Definition.Icon;
                }

                if (m_CountText != null)
                {
                    m_CountText.text = m_Stack.Count.ToString();
                }
            }
        }

        #region ドラッグハンドラ

        void IBeginDragHandler.OnBeginDrag(PointerEventData eventData)
        {
            // 空スロットからのドラッグをキャンセル
            if (m_Stack == null)
            {
                eventData.pointerDrag = null;
            }
        }

        void IDragHandler.OnDrag(PointerEventData eventData)
        {
            // オブジェクト自体は移動しない
        }

        void IEndDragHandler.OnEndDrag(PointerEventData eventData)
        {
            // 何もしない
        }

        #endregion ドラッグハンドラ

        #region ドロップハンドラ

        void IDropHandler.OnDrop(PointerEventData eventData)
        {
            var sourceSlot = eventData.pointerDrag?.GetComponent<UniInventorySlot>();
            if (sourceSlot == null || sourceSlot == this)
            {
                return;
            }

            var incoming = sourceSlot.Stack;
            if (incoming == null)
            {
                return;
            }

            var droppable = (IDroppable<InventoryItemStack>)this;
            if (!droppable.CanReceive(incoming))
            {
                return;
            }

            if (m_Stack == null)
            {
                // 空スロット → 全量移動
                SetStack(incoming);
                sourceSlot.ClearStack();
            }
            else
            {
                // 同アイテム → マージ（超過分はソーススロットに残す）
                int overflow = m_Stack.TryAdd(incoming.Count);
                UpdateView();

                if (overflow <= 0)
                {
                    sourceSlot.ClearStack();
                }
                else
                {
                    incoming.SetCount(overflow);
                    sourceSlot.UpdateView();
                }
            }
        }

        // IDroppable<InventoryItemStack>
        bool IDroppable<InventoryItemStack>.CanReceive(InventoryItemStack value)
        {
            if (value == null)
            {
                return false;
            }

            // 空スロットは何でも受け取れる
            if (m_Stack == null)
            {
                return true;
            }

            // 同じアイテムかつ満杯でなければ受け取れる
            return m_Stack.Definition == value.Definition && !m_Stack.IsFull;
        }

        // 実ロジックは OnDrop に集約しているため空実装
        void IDroppable<InventoryItemStack>.Receive(InventoryItemStack value) { }

        #endregion ドロップハンドラ

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            if (m_ItemIcon == null)
            {
                m_ItemIcon = GetComponentInChildren<Image>();
            }

            if (m_CountText == null)
            {
                m_CountText = GetComponentInChildren<TMP_Text>();
            }
        }
#endif
    }
}
