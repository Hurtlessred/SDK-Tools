using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;


namespace SDKTools
{
    /// <summary>
    /// 2つの辞書を結合した読み取り専用辞書
    /// </summary>
    /// <typeparam name="TKey">辞書のキーの型</typeparam>
    /// <typeparam name="TValue">辞書の値の型</typeparam>
    public sealed class CombinedDictionary<TKey, TValue> : IReadOnlyDictionary<TKey, TValue>
    {
        private readonly IReadOnlyDictionary<TKey, TValue> _first;
        private readonly IReadOnlyDictionary<TKey, TValue> _second;

        public CombinedDictionary(IReadOnlyDictionary<TKey, TValue> first,
                                  IReadOnlyDictionary<TKey, TValue> second)
        {
            _first = first ?? throw new ArgumentNullException(nameof(first));
            _second = second ?? throw new ArgumentNullException(nameof(second));
        }

        /// <summary>
        /// 結合された全てのキーを取得します
        /// </summary>
        public IEnumerable<TKey> Keys => _first.Keys.Concat(_second.Keys);

        /// <summary>
        /// 結合された全ての値を取得します
        /// </summary>
        public IEnumerable<TValue> Values => _first.Values.Concat(_second.Values);

        // 同じキーが両方にある場合は _first を優先
        /// <summary>
        /// 指定したキーが含まれているかどうかを確認します
        /// </summary>
        /// <param name="key">確認するキー</param>
        /// <returns>キーが含まれている場合はtrue、それ以外はfalse</returns>
        public bool ContainsKey(TKey key) => _first.ContainsKey(key) || _second.ContainsKey(key);

        /// <summary>
        /// 指定したキーに関連付けられた値の取得を試みます
        /// </summary>
        /// <param name="key">値を取得するキー</param>
        /// <param name="value">取得された値</param>
        /// <returns>値が見つかった場合はtrue、それ以外はfalse</returns>
        public bool TryGetValue(TKey key, out TValue value)
        {
            if (_first.TryGetValue(key, out value))
                return true;
            return _second.TryGetValue(key, out value);
        }

        public TValue this[TKey key]
            => _first.TryGetValue(key, out var value) ? value : _second[key];

        /// <summary>
        /// 結合された辞書の要素数を取得します
        /// </summary>
        public int Count => _first.Count + _second.Count; // ★ 重複はカウントに含まれる

        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
            => _first.Concat(_second).GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
