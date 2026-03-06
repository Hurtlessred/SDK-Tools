using UnityEngine;

namespace SDKTools.DragDrop
{
    /// <summary>
    /// インベントリのアイテムスタック（同一アイテムの複数個のまとまり）
    /// </summary>
    public class InventoryItemStack
    {
        /// <summary>アイテム定義</summary>
        public InventoryItemDefinition Definition { get; }

        /// <summary>現在の個数</summary>
        public int Count { get; private set; }

        /// <summary>スタック上限</summary>
        public int MaxCount => Definition.MaxStackCount;

        /// <summary>スタックが満杯かどうか</summary>
        public bool IsFull => Count >= MaxCount;

        /// <summary>追加可能な残り個数</summary>
        public int FreeSpace => MaxCount - Count;

        public InventoryItemStack(InventoryItemDefinition definition, int count)
        {
            Definition = definition;
            Count = Mathf.Clamp(count, 0, definition.MaxStackCount);
        }

        /// <summary>
        /// 指定数をスタックに追加する。上限を超えた分を戻り値で返す。
        /// </summary>
        /// <param name="amount">追加する個数</param>
        /// <returns>上限を超えて追加できなかった個数</returns>
        public int TryAdd(int amount)
        {
            int addable = Mathf.Min(amount, FreeSpace);
            Count += addable;
            return amount - addable;
        }

        /// <summary>
        /// 個数を直接設定する（上限・0 の範囲でクランプ）
        /// </summary>
        /// <param name="count">設定する個数</param>
        public void SetCount(int count)
        {
            Count = Mathf.Clamp(count, 0, MaxCount);
        }
    }
}
