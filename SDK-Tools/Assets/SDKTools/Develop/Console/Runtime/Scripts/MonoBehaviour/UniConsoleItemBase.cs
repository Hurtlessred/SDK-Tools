using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SDKTools.Develop
{
    public abstract class UniConsoleItemBase : MonoBehaviour, IUniConsoleItem
    {
        #region Interface

        private List<(string, IUniConsole)> m_UniConsole = new List<(string, IUniConsole)>();

        void IUniConsoleItem.OnRegistered(string name, IUniConsole console)
        {
            m_UniConsole.Add((name, console));
        }

        void IUniConsoleItem.OnUnregistered(string name, IUniConsole console)
        {
            m_UniConsole.Remove((name, console));
        }

        private bool m_DisposedValue = false; // 重複する呼び出しを検出するには

        protected virtual void Dispose(bool disposing)
        {
            if (!m_DisposedValue)
            {
                if (disposing)
                {
                    // マネージド状態を破棄します (マネージド オブジェクト)。
                    if (this != null && gameObject != null)
                    {
                        using (Utility.RentCopyedCollection(m_UniConsole, out var copied))
                        {
                            for (int i = 0; i < copied.Length; i++)
                            {
                                (string name, IUniConsole console) = copied[i];

                                console.RequestUnregister(name, this);
                            }
                        }

                        Destroy(gameObject);
                    }
                }

                // アンマネージド リソース (アンマネージド オブジェクト) を解放し、下のファイナライザーをオーバーライドします。
                // 大きなフィールドを null に設定します。

                m_DisposedValue = true;
            }
        }

        // 上の Dispose(bool disposing) にアンマネージド リソースを解放するコードが含まれる場合にのみ、ファイナライザーをオーバーライドします。
        // ~UniMessageUIItemBase() {
        //   // このコードを変更しないでください。クリーンアップ コードを上の Dispose(bool disposing) に記述します。
        //   Dispose(false);
        // }

        // このコードは、破棄可能なパターンを正しく実装できるように追加されました。
        public void Dispose()
        {
            // このコードを変更しないでください。クリーンアップ コードを上の Dispose(bool disposing) に記述します。
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        #endregion Interface

        #region Inspector

        [Header(nameof(UniConsoleItemBase))]
        [SerializeField]
        private Image m_Image = default;

        public Color Color
        {
            get => m_Image.color;
            set => m_Image.color = value;
        }

        #endregion Inspector

        private void OnDestroy()
        {
            Dispose();
        }
    }
}