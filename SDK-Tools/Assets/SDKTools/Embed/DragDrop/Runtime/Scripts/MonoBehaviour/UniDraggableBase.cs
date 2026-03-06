using UnityEngine.EventSystems;

namespace SDKTools.DragDrop
{
    /// <summary>
    /// ドラッグ可能な UI 要素の基底クラス
    /// </summary>
    /// <typeparam name="TValue">ドラッグで運ぶ値の型</typeparam>
    public abstract class UniDraggableBase<TValue> : UIBehaviour,
        IDraggable<TValue>,
        IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        // IDraggable<TValue>
        public abstract TValue Value { get; }

        void IBeginDragHandler.OnBeginDrag(PointerEventData eventData)
        {
            OnBeginDragInternal(eventData);
        }

        void IDragHandler.OnDrag(PointerEventData eventData)
        {
            OnDragInternal(eventData);
        }

        void IEndDragHandler.OnEndDrag(PointerEventData eventData)
        {
            OnEndDragInternal(eventData);
        }

        // サブクラスで拡張可能なフック
        protected virtual void OnBeginDragInternal(PointerEventData eventData) { }
        protected virtual void OnDragInternal(PointerEventData eventData) { }
        protected virtual void OnEndDragInternal(PointerEventData eventData) { }
    }
}
