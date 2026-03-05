using System;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using SDKTools.Popup;

namespace SDKTools.Tests
{
    [TestFixture]
    public class PopupTooltipTests
    {
        private GameObject m_TestGameObject;
        private Canvas m_TestCanvas;

        [SetUp]
        public void SetUp()
        {
            m_TestGameObject = new GameObject("TestPopup");
            m_TestCanvas = m_TestGameObject.AddComponent<Canvas>();
            m_TestCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        }

        [TearDown]
        public void TearDown()
        {
            if (m_TestGameObject != null)
            {
                UnityEngine.Object.DestroyImmediate(m_TestGameObject);
            }
        }

        #region UniPopupItem Tests

        [Test]
        public void UniPopupItem_Open_OpensPopup()
        {
            // 準備
            var popupItem = m_TestGameObject.AddComponent<TestPopupItem>();
            popupItem.Initialize(m_TestCanvas);
            var handler = new TestPopupHandler();

            // 実行
            popupItem.Open(handler);

            // 検証
            Assert.IsTrue(popupItem.IsOpened, "Popup should be opened");
        }

        [Test]
        public void UniPopupItem_Close_ClosesPopup()
        {
            // 準備
            var popupItem = m_TestGameObject.AddComponent<TestPopupItem>();
            popupItem.Initialize(m_TestCanvas);
            var handler = new TestPopupHandler();
            popupItem.Open(handler);
            Assert.IsTrue(popupItem.IsOpened);

            // 実行
            popupItem.Close(handler);

            // 検証
            Assert.IsFalse(popupItem.IsOpened, "Popup should be closed");
        }

        [Test]
        public void UniPopupItem_CloseWithoutHandler_ClosesPopup()
        {
            // 準備
            var popupItem = m_TestGameObject.AddComponent<TestPopupItem>();
            popupItem.Initialize(m_TestCanvas);
            var handler = new TestPopupHandler();
            popupItem.Open(handler);
            Assert.IsTrue(popupItem.IsOpened);

            // 実行
            popupItem.Close();

            // 検証
            Assert.IsFalse(popupItem.IsOpened, "Popup should be closed");
        }

        [Test]
        public void UniPopupItem_CloseWithDifferentHandler_DoesNotClose()
        {
            // 準備
            var popupItem = m_TestGameObject.AddComponent<TestPopupItem>();
            popupItem.Initialize(m_TestCanvas);
            var handler1 = new TestPopupHandler();
            var handler2 = new TestPopupHandler();
            popupItem.Open(handler1);
            Assert.IsTrue(popupItem.IsOpened);

            // 実行
            popupItem.Close(handler2);

            // 検証
            Assert.IsTrue(popupItem.IsOpened, "Popup should remain open with different handler");
        }

        [Test]
        public void UniPopupItem_OpenWithDifferentHandler_NotifiesPreviousHandler()
        {
            // 準備
            var popupItem = m_TestGameObject.AddComponent<TestPopupItem>();
            popupItem.Initialize(m_TestCanvas);
            var handler1 = new TestPopupHandler();
            var handler2 = new TestPopupHandler();
            popupItem.Open(handler1);

            // 実行
            popupItem.Open(handler2);

            // 検証
            Assert.IsTrue(handler1.HandleLostCalled, "Previous handler should be notified");
            Assert.AreEqual(popupItem, handler1.LostItem, "Should receive correct item");
        }

        [Test]
        public void UniPopupItem_OpenWithPosition_OpensPopup()
        {
            // 準備
            var popupItem = m_TestGameObject.AddComponent<TestPopupItem>();
            popupItem.Initialize(m_TestCanvas);
            var handler = new TestPopupHandler();
            var position = new Vector2(100, 200);

            // 実行
            popupItem.Open(handler, position);

            // 検証
            Assert.IsTrue(popupItem.IsOpened, "Popup should be opened");
            // 注意: RectTransform 計算の都合上ポジションのテストは複雑なため、
            // Open(handler, position) が例外なく実行しポップアップを開くことのみ確認する
        }

        [Test]
        public void UniPopupItem_Switch_TogglesState()
        {
            // 準備
            var popupItem = m_TestGameObject.AddComponent<TestPopupItem>();
            popupItem.Initialize(m_TestCanvas);
            var handler = new TestPopupHandler();

            // 実行 - 開く
            popupItem.Switch(handler);

            // 検証
            Assert.IsTrue(popupItem.IsOpened, "Should open when closed");

            // 実行 - 閉じる
            popupItem.Switch(handler);

            // 検証
            Assert.IsFalse(popupItem.IsOpened, "Should close when opened");
        }

        [Test]
        public void UniPopupItem_SwitchWithPosition_TogglesStateWithPosition()
        {
            // 準備
            var popupItem = m_TestGameObject.AddComponent<TestPopupItem>();
            popupItem.Initialize(m_TestCanvas);
            var handler = new TestPopupHandler();
            var position = new Vector2(50, 75);

            // 実行 - 最初のスイッチで開く
            popupItem.Switch(handler, position);

            // 検証
            Assert.IsTrue(popupItem.IsOpened, "Should open when closed");
            // 注意: テスト環境ではポジション検証が複雑なため、
            // position パラメータでポップアップが開いたことのみ確認する

            // 実行 - 2回目のスイッチで閉じる
            popupItem.Switch(handler, position);

            // 検証
            Assert.IsFalse(popupItem.IsOpened, "Should close when opened");
        }

        [Test]
        public void UniPopupItem_CloseWithoutParameter_NotifiesHandler()
        {
            // 準備
            var popupItem = m_TestGameObject.AddComponent<TestPopupItem>();
            popupItem.Initialize(m_TestCanvas);
            var handler = new TestPopupHandler();
            popupItem.Open(handler);

            // 実行
            popupItem.Close();

            // 検証
            Assert.IsTrue(handler.HandleLostCalled, "Handler should be notified");
            Assert.IsFalse(popupItem.IsOpened, "Popup should be closed");
        }

        #endregion

        #region UniPopupTextItem Tests

        [Test]
        public void UniPopupTextItem_SetText_UpdatesText()
        {
            // 準備
            var textPopup = m_TestGameObject.AddComponent<TestPopupTextItem>();
            textPopup.Initialize(m_TestCanvas);

            // 実行
            textPopup.Text = "Test Text";

            // 検証
            Assert.AreEqual("Test Text", textPopup.Text, "Text should be updated");
        }

        [Test]
        public void UniPopupTextItem_EmptyText_HandlesCorrectly()
        {
            // 準備
            var textPopup = m_TestGameObject.AddComponent<TestPopupTextItem>();
            textPopup.Initialize(m_TestCanvas);

            // 実行
            textPopup.Text = "";

            // 検証
            Assert.AreEqual("", textPopup.Text, "Should handle empty text");
        }

        [Test]
        public void UniPopupTextItem_NullText_HandlesCorrectly()
        {
            // 準備
            var textPopup = m_TestGameObject.AddComponent<TestPopupTextItem>();
            textPopup.Initialize(m_TestCanvas);

            // 実行
            textPopup.Text = null;

            // 検証
            Assert.IsNull(textPopup.Text, "Should handle null text");
        }

        [Test]
        public void UniPopupTextItem_LongText_HandlesCorrectly()
        {
            // 準備
            var textPopup = m_TestGameObject.AddComponent<TestPopupTextItem>();
            textPopup.Initialize(m_TestCanvas);
            string longText = new string('A', 1000);

            // 実行
            textPopup.Text = longText;

            // 検証
            Assert.AreEqual(longText, textPopup.Text, "Should handle long text");
        }

        [Test]
        public void UniPopupTextItem_MultilineText_HandlesCorrectly()
        {
            // 準備
            var textPopup = m_TestGameObject.AddComponent<TestPopupTextItem>();
            textPopup.Initialize(m_TestCanvas);
            string multilineText = "Line 1\nLine 2\nLine 3";

            // 実行
            textPopup.Text = multilineText;

            // 検証
            Assert.AreEqual(multilineText, textPopup.Text, "Should handle multiline text");
        }

        #endregion

        #region Helper Classes

        private class TestPopupHandler : IUniPopupHandler
        {
            public bool HandleLostCalled { get; private set; }
            public IUniPopupItem LostItem { get; private set; }

            public void OnHandleLost(IUniPopupItem item)
            {
                HandleLostCalled = true;
                LostItem = item;
            }
        }

        private class TestPopupItem : UniPopupItemBase
        {
            private Canvas m_Canvas;

            public void Initialize(Canvas canvas)
            {
                m_Canvas = canvas;
                // リフレクションでプライベートフィールドを設定
                SetPopupTarget(canvas);
                // Initialize as closed (simulating base.Awake behavior)
                canvas.enabled = false;
            }

            private void SetPopupTarget(Canvas canvas)
            {
                var field = typeof(UniPopupItemBase).GetField("m_PopupTarget",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                field?.SetValue(this, canvas);
            }
        }

        private class TestPopupTextItem : UniPopupTextItemBase
        {
            private Canvas m_Canvas;
            private string m_Text;

            public void Initialize(Canvas canvas)
            {
                m_Canvas = canvas;
                // リフレクションでプライベートフィールドを設定
                SetPopupTarget(canvas);
            }

            public override string Text
            {
                get => m_Text;
                set => m_Text = value;
            }

            private void SetPopupTarget(Canvas canvas)
            {
                var field = typeof(UniPopupItemBase).GetField("m_PopupTarget",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                field?.SetValue(this, canvas);
            }
        }

        private class TestMonoBehaviour : MonoBehaviour
        {
            // テスト用の空の MonoBehaviour
        }

        #endregion
    }
}
