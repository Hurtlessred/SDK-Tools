# SDKTools コーディングルール

このファイルは Claude Code が新規スクリプト作成・編集時に参照するコーディング規約です。

## 1. Namespace

- ルート: `SDKTools`
- モジュールに対応した階層構造を使用する
  - 例: `SDKTools.Extensions`, `SDKTools.Develop`, `SDKTools.Popup`, `SDKTools.DataFlow`, `SDKTools.CombinedCollider`

## 2. 命名規則

| 対象 | スタイル | 例 |
|------|---------|-----|
| クラス名 | PascalCase | `CombinedColliderManager`, `FlowManagerBase<T>` |
| インターフェース | `I` プレフィックス + PascalCase | `IUniConsole`, `IFlowManager<T>` |
| MonoBehaviour クラス | `Uni` プレフィックス + PascalCase | `UniDrawCamera`, `UniConsoleUIText` |
| 拡張クラス（static class） | `[対象型]Extensions` | `CameraExtensions`, `RectTransformExtensions` |
| メソッド名 | PascalCase（動詞始まり推奨） | `RegisterAsSender`, `TryGetValue` |
| パブリックプロパティ | PascalCase | `MaxItemCount`, `IsExist` |
| プライベートフィールド | `m_` プレフィックス + PascalCase | `m_Image`, `m_CombinedColliders` |
| 静的プライベートフィールド | `s_` プレフィックス + PascalCase | `s_Instance`, `s_WarningDone` |
| ローカル変数 | camelCase | `result`, `initialValue` |
| メソッドパラメータ | camelCase | `registerer`, `screenPoint` |
| 型パラメータ | `T` 始まり PascalCase | `TValue`, `TData` |
| 定数（Editor スクリプト） | UPPER_SNAKE_CASE | `IMPORT_DLL_FOLDER_PATH_KEY` |

## 3. ファイル・クラス構造

- 波括弧スタイル: **Allman スタイル**（開き括弧を新行に置く）
- インデント: **4スペース**
- `using` 文の順序: System 系 → UnityEngine 系 → 独自 namespace
- 大きなクラスは `#region` / `#endregion` でセクション分割する
  - 主なセクション名の例: `Inspector`, `Static`, `Interface`, `Unity`

```csharp
using System;
using System.Collections.Generic;
using UnityEngine;
using SDKTools;

namespace SDKTools.SomeModule
{
    public class ExampleClass : MonoBehaviour
    {
        #region Inspector
        [SerializeField]
        private int m_Value = default;
        #endregion

        #region Interface
        void ISomeInterface.Method()
        {
        }
        #endregion
    }
}
```

## 4. アクセス修飾子

- フィールドは原則 `private`
- Inspector 公開フィールドは `[SerializeField] private` を使用（`public` フィールドは使わない）
- 継承を意図するメソッド/フィールドは `protected`
- `internal` は使用しない
- `public` はクラス・インターフェース・公開 API のみに限定

## 5. Unity 固有パターン

- Inspector 公開フィールド:
  ```csharp
  [SerializeField]
  private SomeType m_Field = default;
  ```
- Header Attribute はクラス名を引数に使用:
  ```csharp
  [Header(nameof(ClassName))]
  [SerializeField]
  private SomeType m_Field = default;
  ```
- 必須コンポーネント: `[RequireComponent(typeof(T))]`
- Editor 専用コード: `#if UNITY_EDITOR` / `#endif` で囲む
- `OnValidate()` は必ず `#if UNITY_EDITOR` 内で実装する:
  ```csharp
  #if UNITY_EDITOR
  protected virtual void OnValidate()
  {
      if (m_Field == null)
      {
          m_Field = GetComponentInChildren<SomeType>();
      }
  }
  #endif
  ```
- ScriptableObject のシングルトンは `SingletonResource<T>` を継承して実装する

## 6. コメント・ドキュメント

- コメント言語: **日本語に統一**
- パブリック API には XML ドキュメントコメント (`///`) を付与する:
  ```csharp
  /// <summary>
  /// クラス/メソッドの説明
  /// </summary>
  /// <typeparam name="T">型パラメータの説明</typeparam>
  /// <param name="value">パラメータの説明</param>
  /// <returns>戻り値の説明</returns>
  ```
- 複数行コメント `/* */` は使用しない（`//` で統一）
- インラインコメントは複雑なロジックにのみ付与する

## 7. 設計パターン

- **インターフェース実装**: 明示的実装（Explicit Interface Implementation）を活用する
  ```csharp
  bool ISomeInterface.Method(SomeType arg)
  {
      return m_Field.DoSomething(arg);
  }
  ```
- **ジェネリック**: 型安全性を確保するために積極的に活用する（`EventBus<T>`, `FlowManagerBase<TValue>` 等）
- **Dispose パターン**: `IDisposable` 実装時は標準パターンに従う
  ```csharp
  private bool disposedValue = false;

  protected virtual void Dispose(bool disposing)
  {
      if (!disposedValue)
      {
          if (disposing) { /* マネージドリソースの解放 */ }
          disposedValue = true;
      }
  }

  public void Dispose()
  {
      Dispose(true);
  }
  ```
- **Singleton**: `StaticHolder<T>` または `SingletonResource<T>` の既存基底クラスを活用する
- **Setter/Getter 分離**: 静的マネージャーへのアクセスは `[Module]ManagerSetter` / `[Module]ManagerGetter` の静的クラスに分離する
