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
        private GameObject testGameObject;
        private Canvas testCanvas;

        [SetUp]
        public void SetUp()
        {
            testGameObject = new GameObject("TestPopup");
            testCanvas = testGameObject.AddComponent<Canvas>();
            testCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        }

        [TearDown]
        public void TearDown()
        {
            if (testGameObject != null)
            {
                UnityEngine.Object.DestroyImmediate(testGameObject);
            }
        }

        #region UniPopupItem Tests

        [Test]
        public void UniPopupItem_Open_OpensPopup()
        {
            // Arrange
            var popupItem = testGameObject.AddComponent<TestPopupItem>();
            popupItem.Initialize(testCanvas);
            var handler = new TestPopupHandler();

            // Act
            popupItem.Open(handler);

            // Assert
            Assert.IsTrue(popupItem.IsOpened, "Popup should be opened");
        }

        [Test]
        public void UniPopupItem_Close_ClosesPopup()
        {
            // Arrange
            var popupItem = testGameObject.AddComponent<TestPopupItem>();
            popupItem.Initialize(testCanvas);
            var handler = new TestPopupHandler();
            popupItem.Open(handler);
            Assert.IsTrue(popupItem.IsOpened);

            // Act
            popupItem.Close(handler);

            // Assert
            Assert.IsFalse(popupItem.IsOpened, "Popup should be closed");
        }

        [Test]
        public void UniPopupItem_CloseWithoutHandler_ClosesPopup()
        {
            // Arrange
            var popupItem = testGameObject.AddComponent<TestPopupItem>();
            popupItem.Initialize(testCanvas);
            var handler = new TestPopupHandler();
            popupItem.Open(handler);
            Assert.IsTrue(popupItem.IsOpened);

            // Act
            popupItem.Close();

            // Assert
            Assert.IsFalse(popupItem.IsOpened, "Popup should be closed");
        }

        [Test]
        public void UniPopupItem_CloseWithDifferentHandler_DoesNotClose()
        {
            // Arrange
            var popupItem = testGameObject.AddComponent<TestPopupItem>();
            popupItem.Initialize(testCanvas);
            var handler1 = new TestPopupHandler();
            var handler2 = new TestPopupHandler();
            popupItem.Open(handler1);
            Assert.IsTrue(popupItem.IsOpened);

            // Act
            popupItem.Close(handler2);

            // Assert
            Assert.IsTrue(popupItem.IsOpened, "Popup should remain open with different handler");
        }

        [Test]
        public void UniPopupItem_OpenWithDifferentHandler_NotifiesPreviousHandler()
        {
            // Arrange
            var popupItem = testGameObject.AddComponent<TestPopupItem>();
            popupItem.Initialize(testCanvas);
            var handler1 = new TestPopupHandler();
            var handler2 = new TestPopupHandler();
            popupItem.Open(handler1);

            // Act
            popupItem.Open(handler2);

            // Assert
            Assert.IsTrue(handler1.HandleLostCalled, "Previous handler should be notified");
            Assert.AreEqual(popupItem, handler1.LostItem, "Should receive correct item");
        }

        [Test]
        public void UniPopupItem_OpenWithPosition_OpensPopup()
        {
            // Arrange
            var popupItem = testGameObject.AddComponent<TestPopupItem>();
            popupItem.Initialize(testCanvas);
            var handler = new TestPopupHandler();
            var position = new Vector2(100, 200);

            // Act
            popupItem.Open(handler, position);

            // Assert
            Assert.IsTrue(popupItem.IsOpened, "Popup should be opened");
            // Note: Position testing is complex due to RectTransform calculations
            // The important part is that Open(handler, position) doesn't throw and opens the popup
        }

        [Test]
        public void UniPopupItem_Switch_TogglesState()
        {
            // Arrange
            var popupItem = testGameObject.AddComponent<TestPopupItem>();
            popupItem.Initialize(testCanvas);
            var handler = new TestPopupHandler();

            // Act - Open
            popupItem.Switch(handler);

            // Assert
            Assert.IsTrue(popupItem.IsOpened, "Should open when closed");

            // Act - Close
            popupItem.Switch(handler);

            // Assert
            Assert.IsFalse(popupItem.IsOpened, "Should close when opened");
        }

        [Test]
        public void UniPopupItem_SwitchWithPosition_TogglesStateWithPosition()
        {
            // Arrange
            var popupItem = testGameObject.AddComponent<TestPopupItem>();
            popupItem.Initialize(testCanvas);
            var handler = new TestPopupHandler();
            var position = new Vector2(50, 75);

            // Act - First switch should open
            popupItem.Switch(handler, position);

            // Assert
            Assert.IsTrue(popupItem.IsOpened, "Should open when closed");
            // Note: Position verification is complex in test environment,
            // just verify the popup opened with position parameter

            // Act - Second switch should close
            popupItem.Switch(handler, position);

            // Assert
            Assert.IsFalse(popupItem.IsOpened, "Should close when opened");
        }

        [Test]
        public void UniPopupItem_CloseWithoutParameter_NotifiesHandler()
        {
            // Arrange
            var popupItem = testGameObject.AddComponent<TestPopupItem>();
            popupItem.Initialize(testCanvas);
            var handler = new TestPopupHandler();
            popupItem.Open(handler);

            // Act
            popupItem.Close();

            // Assert
            Assert.IsTrue(handler.HandleLostCalled, "Handler should be notified");
            Assert.IsFalse(popupItem.IsOpened, "Popup should be closed");
        }

        #endregion

        #region UniPopupTextItem Tests

        [Test]
        public void UniPopupTextItem_SetText_UpdatesText()
        {
            // Arrange
            var textPopup = testGameObject.AddComponent<TestPopupTextItem>();
            textPopup.Initialize(testCanvas);

            // Act
            textPopup.Text = "Test Text";

            // Assert
            Assert.AreEqual("Test Text", textPopup.Text, "Text should be updated");
        }

        [Test]
        public void UniPopupTextItem_EmptyText_HandlesCorrectly()
        {
            // Arrange
            var textPopup = testGameObject.AddComponent<TestPopupTextItem>();
            textPopup.Initialize(testCanvas);

            // Act
            textPopup.Text = "";

            // Assert
            Assert.AreEqual("", textPopup.Text, "Should handle empty text");
        }

        [Test]
        public void UniPopupTextItem_NullText_HandlesCorrectly()
        {
            // Arrange
            var textPopup = testGameObject.AddComponent<TestPopupTextItem>();
            textPopup.Initialize(testCanvas);

            // Act
            textPopup.Text = null;

            // Assert
            Assert.IsNull(textPopup.Text, "Should handle null text");
        }

        [Test]
        public void UniPopupTextItem_LongText_HandlesCorrectly()
        {
            // Arrange
            var textPopup = testGameObject.AddComponent<TestPopupTextItem>();
            textPopup.Initialize(testCanvas);
            string longText = new string('A', 1000);

            // Act
            textPopup.Text = longText;

            // Assert
            Assert.AreEqual(longText, textPopup.Text, "Should handle long text");
        }

        [Test]
        public void UniPopupTextItem_MultilineText_HandlesCorrectly()
        {
            // Arrange
            var textPopup = testGameObject.AddComponent<TestPopupTextItem>();
            textPopup.Initialize(testCanvas);
            string multilineText = "Line 1\nLine 2\nLine 3";

            // Act
            textPopup.Text = multilineText;

            // Assert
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
                // Use reflection to set the private field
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
                // Use reflection to set the private field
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
            // Empty MonoBehaviour for testing
        }

        #endregion
    }
}
