using UnityEngine.EventSystems;

namespace SDKTools.DragDrop
{
    /// <summary>
    /// ドロップを受け取る UI 要素の基底クラス
    /// </summary>
    /// <typeparam name="TValue">受け取る値の型</typeparam>
    public abstract class UniDroppableBase<TValue> : UIBehaviour,
        IDroppable<TValue>,
        IDropHandler
    {
        void IDropHandler.OnDrop(PointerEventData eventData)
        {
            if (eventData.pointerDrag == null)
            {
                return;
            }

            var draggable = eventData.pointerDrag.GetComponent<IDraggable<TValue>>();
            if (draggable == null)
            {
                return;
            }

            if (CanReceive(draggable.Value))
            {
                Receive(draggable.Value);
            }
        }

        // IDroppable<TValue>
        public abstract bool CanReceive(TValue value);
        public abstract void Receive(TValue value);
    }
}
