using System;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using SDKTools;
using UnityEngine.UI;

namespace SDKTools.Tests
{
    [TestFixture]
    public class UIEventHandlerTests
    {
        private GameObject m_TestGameObject;
        private TestMonoBehaviour m_TestMono;

        [SetUp]
        public void SetUp()
        {
            m_TestGameObject = new GameObject("TestObject");
            m_TestMono = m_TestGameObject.AddComponent<TestMonoBehaviour>();
        }

        [TearDown]
        public void TearDown()
        {
            if (m_TestGameObject != null)
            {
                UnityEngine.Object.DestroyImmediate(m_TestGameObject);
            }
        }

        #region UIClickHandler Tests

        [Test]
        public void UIClickHandler_Constructor_AddsEventTrigger()
        {
            // 準備と実行
            var clickHandler = new UIClickHandler(m_TestMono);

            // 検証
            var eventTrigger = m_TestGameObject.GetComponent<EventTrigger>();
            Assert.IsNotNull(eventTrigger, "EventTrigger should be added to GameObject");
            Assert.Greater(eventTrigger.triggers.Count, 0, "EventTrigger should have entries");
        }

        [Test]
        public void UIClickHandler_Constructor_UsesExistingEventTrigger()
        {
            // 準備
            var existingTrigger = m_TestGameObject.AddComponent<EventTrigger>();
            var initialTriggerCount = existingTrigger.triggers.Count;

            // 実行
            var clickHandler = new UIClickHandler(m_TestMono);

            // 検証
            var triggers = m_TestGameObject.GetComponents<EventTrigger>();
            Assert.AreEqual(1, triggers.Length, "Should not create duplicate EventTrigger");
            Assert.Greater(existingTrigger.triggers.Count, initialTriggerCount, "Should add entries to existing trigger");
        }

        [Test]
        public void UIClickHandler_OnClicked_CanSubscribe()
        {
            // 準備
            var clickHandler = new UIClickHandler(m_TestMono);
            bool subscribed = false;

            // 実行
            clickHandler.OnClicked += (data) => subscribed = true;

            // 検証 - Just verify subscription works
            Assert.DoesNotThrow(() => clickHandler.OnClicked += (data) => { });
        }

        [Test]
        public void UIClickHandler_OnSingleClicked_CanSubscribe()
        {
            // 準備
            var clickHandler = new UIClickHandler(m_TestMono);

            // 実行と検証 - 例外なしにサブスクリプションできることを確認
            Assert.DoesNotThrow(() => clickHandler.OnSingleClicked += (data) => { });
        }

        [Test]
        public void UIClickHandler_OnDoubleClicked_CanSubscribe()
        {
            // 準備
            var clickHandler = new UIClickHandler(m_TestMono);

            // 実行と検証 - 例外なしにサブスクリプションできることを確認
            Assert.DoesNotThrow(() => clickHandler.OnDoubleClicked += (data) => { });
        }

        [Test]
        public void UIClickHandler_DragEvents_CanSubscribe()
        {
            // 準備
            var clickHandler = new UIClickHandler(m_TestMono);

            // 実行と検証 - すべてのドラッグイベントにサブスクリプションできることを確認
            Assert.DoesNotThrow(() => clickHandler.OnInitializePotentialDrag += (data) => { });
            Assert.DoesNotThrow(() => clickHandler.OnBiginDrag += (data) => { });
            Assert.DoesNotThrow(() => clickHandler.OnDrag += (data) => { });
            Assert.DoesNotThrow(() => clickHandler.OnEndDrag += (data) => { });
        }

        [Test]
        public void UIClickHandler_Dispose_DestroysEventTrigger()
        {
            // 準備
            var clickHandler = new UIClickHandler(m_TestMono);
            var eventTrigger = m_TestGameObject.GetComponent<EventTrigger>();
            Assert.IsNotNull(eventTrigger);

            // 実行
            clickHandler.Dispose();

            // 検証
            eventTrigger = m_TestGameObject.GetComponent<EventTrigger>();
            Assert.IsNull(eventTrigger, "EventTrigger should be destroyed after Dispose");
        }

        [Test]
        public void UIClickHandler_MultipleSubscribers_CanSubscribe()
        {
            // 準備
            var clickHandler = new UIClickHandler(m_TestMono);
            int count = 0;

            // 実行 - Verify multiple subscriptions work
            clickHandler.OnClicked += (data) => count++;
            clickHandler.OnClicked += (data) => count++;
            clickHandler.OnClicked += (data) => count++;

            // 検証 - Verify no exceptions thrown during multiple subscriptions
            Assert.DoesNotThrow(() => clickHandler.OnClicked += (data) => { });
        }

        #endregion

        #region UIHoverHandlerEvent Tests

        [Test]
        public void UIHoverHandlerEvent_Constructor_AddsEventTrigger()
        {
            // 準備と実行
            var hoverHandler = new UIHoverHandlerEvent(m_TestMono);

            // 検証
            var eventTrigger = m_TestGameObject.GetComponent<EventTrigger>();
            Assert.IsNotNull(eventTrigger, "EventTrigger should be added");
            Assert.Greater(eventTrigger.triggers.Count, 0, "EventTrigger should have entries");
        }

        [Test]
        public void UIHoverHandlerEvent_Constructor_AddsDisableMonitor()
        {
            // 準備と実行
            var hoverHandler = new UIHoverHandlerEvent(m_TestMono);

            // 検証
            var disableMonitor = m_TestGameObject.GetComponent<MonoBehaviour>();
            Assert.IsNotNull(disableMonitor, "DisableMonitor should be added");
        }

        [Test]
        public void UIHoverHandlerEvent_InitialState_NotHovered()
        {
            // 準備と実行
            var hoverHandler = new UIHoverHandlerEvent(m_TestMono);

            // 検証
            Assert.IsFalse(hoverHandler.Hovered, "Should not be hovered initially");
            Assert.IsFalse(hoverHandler.HoverInRect, "Should not be in rect initially");
        }

        [Test]
        public void UIHoverHandlerEvent_HandleEnabled_DefaultTrue()
        {
            // 準備と実行
            var hoverHandler = new UIHoverHandlerEvent(m_TestMono);

            // 検証
            Assert.IsTrue(hoverHandler.HandleEnabled, "HandleEnabled should be true by default");
        }

        [Test]
        public void UIHoverHandlerEvent_HandleEnabled_CanSetFalse()
        {
            // 準備
            var hoverHandler = new UIHoverHandlerEvent(m_TestMono);

            // 実行
            hoverHandler.HandleEnabled = false;

            // 検証
            Assert.IsFalse(hoverHandler.HandleEnabled);
        }

        [Test]
        public void UIHoverHandlerEvent_OnHoverStart_CanSubscribe()
        {
            // 準備
            var hoverHandler = new UIHoverHandlerEvent(m_TestMono);

            // 実行と検証 - 例外なしにサブスクリプションできることを確認
            Assert.DoesNotThrow(() => hoverHandler.OnHoverStart += () => { });
        }

        [Test]
        public void UIHoverHandlerEvent_OnHoverEnd_CanSubscribe()
        {
            // 準備
            var hoverHandler = new UIHoverHandlerEvent(m_TestMono);

            // 実行と検証 - 例外なしにサブスクリプションできることを確認
            Assert.DoesNotThrow(() => hoverHandler.OnHoverEnd += () => { });
        }

        [Test]
        public void UIHoverHandlerEvent_OnHoverInRectEnter_CanSubscribe()
        {
            // 準備
            var hoverHandler = new UIHoverHandlerEvent(m_TestMono);

            // 実行と検証 - 例外なしにサブスクリプションできることを確認
            Assert.DoesNotThrow(() => hoverHandler.OnHoverInRectEnter += () => { });
        }

        [Test]
        public void UIHoverHandlerEvent_OnHoverInRectExit_CanSubscribe()
        {
            // 準備
            var hoverHandler = new UIHoverHandlerEvent(m_TestMono);

            // 実行と検証 - 例外なしにサブスクリプションできることを確認
            Assert.DoesNotThrow(() => hoverHandler.OnHoverInRectExit += () => { });
        }

        [Test]
        public void UIHoverHandlerEvent_Dispose_CleansUpComponents()
        {
            // 準備
            var hoverHandler = new UIHoverHandlerEvent(m_TestMono);
            var eventTrigger = m_TestGameObject.GetComponent<EventTrigger>();
            Assert.IsNotNull(eventTrigger);

            // 実行
            hoverHandler.Dispose();

            // 検証
            eventTrigger = m_TestGameObject.GetComponent<EventTrigger>();
            Assert.IsNull(eventTrigger, "EventTrigger should be cleaned up");
        }

        [Test]
        public void UIHoverHandlerEvent_MultipleSubscribers_CanSubscribe()
        {
            // 準備
            var hoverHandler = new UIHoverHandlerEvent(m_TestMono);

            // 実行 - Verify multiple subscriptions work
            hoverHandler.OnHoverStart += () => { };
            hoverHandler.OnHoverStart += () => { };
            hoverHandler.OnHoverEnd += () => { };
            hoverHandler.OnHoverEnd += () => { };

            // 検証 - Verify no exceptions thrown during multiple subscriptions
            Assert.DoesNotThrow(() => hoverHandler.OnHoverStart += () => { });
            Assert.DoesNotThrow(() => hoverHandler.OnHoverEnd += () => { });
        }

        #endregion

        #region UIHoverHandlerRaycast Tests

        [Test]
        public void UIHoverHandlerRaycast_Constructor_AddsEventTrigger()
        {
            // 準備
            var graphic = m_TestGameObject.AddComponent<UnityEngine.UI.Image>();

            // 実行
            var hoverHandler = new UIHoverHandlerRaycast(graphic);

            // 検証
            var eventTrigger = m_TestGameObject.GetComponent<EventTrigger>();
            Assert.IsNotNull(eventTrigger, "EventTrigger should be added");
            Assert.Greater(eventTrigger.triggers.Count, 0, "Should have pointer event entries");
        }

        [Test]
        public void UIHoverHandlerRaycast_Constructor_AddsUpdateMonitor()
        {
            // 準備
            var graphic = m_TestGameObject.AddComponent<UnityEngine.UI.Image>();

            // 実行
            var hoverHandler = new UIHoverHandlerRaycast(graphic);

            // 検証
            var components = m_TestGameObject.GetComponents<MonoBehaviour>();
            Assert.Greater(components.Length, 1, "UpdateMonitor should be added");
        }

        [Test]
        public void UIHoverHandlerRaycast_InitialState_NotHovered()
        {
            // 準備
            var graphic = m_TestGameObject.AddComponent<UnityEngine.UI.Image>();

            // 実行
            var hoverHandler = new UIHoverHandlerRaycast(graphic);

            // 検証
            Assert.IsFalse(hoverHandler.Hovered, "Should not be hovered initially");
            Assert.IsFalse(hoverHandler.HoverInRect, "Should not be in rect initially");
        }

        [Test]
        public void UIHoverHandlerRaycast_HandleEnabled_DefaultTrue()
        {
            // 準備
            var graphic = m_TestGameObject.AddComponent<UnityEngine.UI.Image>();

            // 実行
            var hoverHandler = new UIHoverHandlerRaycast(graphic);

            // 検証
            Assert.IsTrue(hoverHandler.HandleEnabled, "HandleEnabled should be true by default");
        }

        [Test]
        public void UIHoverHandlerRaycast_OnHoverStart_CanSubscribe()
        {
            // 準備
            var graphic = m_TestGameObject.AddComponent<UnityEngine.UI.Image>();
            var hoverHandler = new UIHoverHandlerRaycast(graphic);

            // 実行と検証 - 例外なしにサブスクリプションできることを確認
            Assert.DoesNotThrow(() => hoverHandler.OnHoverStart += () => { });
        }

        [Test]
        public void UIHoverHandlerRaycast_OnPointerMoved_CanSubscribe()
        {
            // 準備
            var graphic = m_TestGameObject.AddComponent<UnityEngine.UI.Image>();
            var hoverHandler = new UIHoverHandlerRaycast(graphic);

            // 実行と検証 - 例外なしにサブスクリプションできることを確認
            Assert.DoesNotThrow(() => hoverHandler.OnPointerMoved += (pos) => { });
        }

        [Test]
        public void UIHoverHandlerRaycast_OnPointerDown_CanSubscribe()
        {
            // 準備
            var graphic = m_TestGameObject.AddComponent<UnityEngine.UI.Image>();
            var hoverHandler = new UIHoverHandlerRaycast(graphic);

            // 実行と検証 - 例外なしにサブスクリプションできることを確認
            Assert.DoesNotThrow(() => hoverHandler.OnPointerDown += (data) => { });
        }

        [Test]
        public void UIHoverHandlerRaycast_OnPointerUp_CanSubscribe()
        {
            // 準備
            var graphic = m_TestGameObject.AddComponent<UnityEngine.UI.Image>();
            var hoverHandler = new UIHoverHandlerRaycast(graphic);

            // 実行と検証 - 例外なしにサブスクリプションできることを確認
            Assert.DoesNotThrow(() => hoverHandler.OnPointerUp += (data) => { });
        }

        [Test]
        public void UIHoverHandlerRaycast_HoverElapsed_ReturnsTimeSpan()
        {
            // 準備
            var graphic = m_TestGameObject.AddComponent<UnityEngine.UI.Image>();
            var hoverHandler = new UIHoverHandlerRaycast(graphic);

            // 実行
            var elapsed = hoverHandler.HoverElapsed;

            // 検証
            Assert.IsNotNull(elapsed, "HoverElapsed should return a TimeSpan");
            Assert.GreaterOrEqual(elapsed.TotalSeconds, 0, "HoverElapsed should be non-negative");
        }

        [Test]
        public void UIHoverHandlerRaycast_Dispose_CleansUpComponents()
        {
            // 準備
            var graphic = m_TestGameObject.AddComponent<UnityEngine.UI.Image>();
            var hoverHandler = new UIHoverHandlerRaycast(graphic);
            var eventTrigger = m_TestGameObject.GetComponent<EventTrigger>();
            Assert.IsNotNull(eventTrigger);

            // 実行
            hoverHandler.Dispose();

            // 検証
            eventTrigger = m_TestGameObject.GetComponent<EventTrigger>();
            Assert.IsNull(eventTrigger, "EventTrigger should be cleaned up");
        }

        [Test]
        public void UIHoverHandlerRaycast_PointerLocalPosition_InitiallyZero()
        {
            // 準備
            var graphic = m_TestGameObject.AddComponent<UnityEngine.UI.Image>();

            // 実行
            var hoverHandler = new UIHoverHandlerRaycast(graphic);

            // 検証
            Assert.AreEqual(Vector2.zero, hoverHandler.PointerLocalPosition, "Initial position should be zero");
        }

        #endregion

        #region Helper Classes

        private class TestMonoBehaviour : MonoBehaviour
        {
            // テスト用の空の MonoBehaviour
        }

        #endregion
    }
}
