using UnityEngine;

namespace SDKTools.DragDrop
{
    /// <summary>
    /// テスト用のドラッグ可能 UI 要素
    /// </summary>
    public class UniDraggableDefault : UniDraggableBase<DragDropTestValue>
    {
        #region Inspector

        [Header(nameof(UniDraggableDefault))]
        [SerializeField]
        private string m_Label = "TestValue";

        #endregion Inspector

        private DragDropTestValue m_Value;

        public override DragDropTestValue Value => m_Value;

        protected override void Awake()
        {
            base.Awake();
            m_Value = new DragDropTestValue(m_Label);
        }
    }
}
