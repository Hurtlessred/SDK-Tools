using UnityEngine.EventSystems;

namespace SDKTools.DragDrop
{
    /// <summary>
    /// ドラッグ可能なオブジェクトのインターフェース
    /// </summary>
    /// <typeparam name="TValue">ドラッグで運ぶ値の型</typeparam>
    public interface IDraggable<TValue>
    {
        /// <summary>ドラッグ中に運ぶ値</summary>
        TValue Value { get; }
    }

    /// <summary>
    /// ドロップ受け取り可能なオブジェクトのインターフェース
    /// </summary>
    /// <typeparam name="TValue">受け取る値の型</typeparam>
    public interface IDroppable<TValue>
    {
        /// <summary>指定の値を受け取れるか判定する</summary>
        bool CanReceive(TValue value);

        /// <summary>値を受け取る</summary>
        void Receive(TValue value);
    }
}
