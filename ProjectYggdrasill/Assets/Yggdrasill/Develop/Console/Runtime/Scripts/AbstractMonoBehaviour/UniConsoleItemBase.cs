using Cysharp.Threading.Tasks;
using System;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.UI;

namespace Yggdrasill.Develop
{
    public abstract class UniConsoleItemBase : MonoBehaviour, IUniConsoleItem
    {
        #region Inspector

        [Header(nameof(UniConsoleItemBase))]
        [SerializeField]
        private Image m_Image = default;

        public Color Color
        {
            get => m_Image.color;
            set => m_Image.color = value;
        }

        #endregion

        private void OnDestroy()
        {
            Dispose();
        }

        #region IUniDevelopItem

        UniTask IUniConsoleItem.OnDisposing => this.OnDestroyAsObservable().ToUniTask();
        public bool Disposed => disposedValue;

        #region IDisposable Support

        private bool disposedValue = false; // 重複する呼び出しを検出するには

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    // マネージド状態を破棄します (マネージド オブジェクト)。
                    if (this != null && gameObject != null)
                    {
                        Destroy(gameObject);
                    }
                }

                // アンマネージド リソース (アンマネージド オブジェクト) を解放し、下のファイナライザーをオーバーライドします。
                // 大きなフィールドを null に設定します。

                disposedValue = true;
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

        #endregion IDisposable Support

        #endregion IUniDevelopItem
    }
}