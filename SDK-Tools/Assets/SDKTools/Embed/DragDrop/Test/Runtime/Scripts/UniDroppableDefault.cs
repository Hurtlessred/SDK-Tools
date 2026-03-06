using UnityEngine;
using UnityEngine.Events;

namespace SDKTools.DragDrop
{
    /// <summary>
    /// テスト用のドロップ受け取り UI 要素
    /// </summary>
    public class UniDroppableDefault : UniDroppableBase<DragDropTestValue>
    {
        #region Inspector

        [Header(nameof(UniDroppableDefault))]
        [SerializeField]
        private UnityEvent<string> m_OnReceived = default;

        #endregion Inspector

        public override bool CanReceive(DragDropTestValue value) => value != null;

        public override void Receive(DragDropTestValue value)
        {
            Debug.Log($"[UniDroppableDefault] 受け取り: {value.Label}");
            m_OnReceived?.Invoke(value.Label);
        }
    }
}
