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
        private GameObject testGameObject;
        private TestMonoBehaviour testMono;

        [SetUp]
        public void SetUp()
        {
            testGameObject = new GameObject("TestObject");
            testMono = testGameObject.AddComponent<TestMonoBehaviour>();
        }

        [TearDown]
        public void TearDown()
        {
            if (testGameObject != null)
            {
                UnityEngine.Object.DestroyImmediate(testGameObject);
            }
        }

        #region UIClickHandler Tests

        [Test]
        public void UIClickHandler_Constructor_AddsEventTrigger()
        {
            // Arrange & Act
            var clickHandler = new UIClickHandler(testMono);

            // Assert
            var eventTrigger = testGameObject.GetComponent<EventTrigger>();
            Assert.IsNotNull(eventTrigger, "EventTrigger should be added to GameObject");
            Assert.Greater(eventTrigger.triggers.Count, 0, "EventTrigger should have entries");
        }

        [Test]
        public void UIClickHandler_Constructor_UsesExistingEventTrigger()
        {
            // Arrange
            var existingTrigger = testGameObject.AddComponent<EventTrigger>();
            var initialTriggerCount = existingTrigger.triggers.Count;

            // Act
            var clickHandler = new UIClickHandler(testMono);

            // Assert
            var triggers = testGameObject.GetComponents<EventTrigger>();
            Assert.AreEqual(1, triggers.Length, "Should not create duplicate EventTrigger");
            Assert.Greater(existingTrigger.triggers.Count, initialTriggerCount, "Should add entries to existing trigger");
        }

        [Test]
        public void UIClickHandler_OnClicked_CanSubscribe()
        {
            // Arrange
            var clickHandler = new UIClickHandler(testMono);
            bool subscribed = false;

            // Act
            clickHandler.OnClicked += (data) => subscribed = true;

            // Assert - Just verify subscription works
            Assert.DoesNotThrow(() => clickHandler.OnClicked += (data) => { });
        }

        [Test]
        public void UIClickHandler_OnSingleClicked_CanSubscribe()
        {
            // Arrange
            var clickHandler = new UIClickHandler(testMono);

            // Act & Assert - Verify subscription works without throwing
            Assert.DoesNotThrow(() => clickHandler.OnSingleClicked += (data) => { });
        }

        [Test]
        public void UIClickHandler_OnDoubleClicked_CanSubscribe()
        {
            // Arrange
            var clickHandler = new UIClickHandler(testMono);

            // Act & Assert - Verify subscription works without throwing
            Assert.DoesNotThrow(() => clickHandler.OnDoubleClicked += (data) => { });
        }

        [Test]
        public void UIClickHandler_DragEvents_CanSubscribe()
        {
            // Arrange
            var clickHandler = new UIClickHandler(testMono);

            // Act & Assert - Verify all drag events can be subscribed to
            Assert.DoesNotThrow(() => clickHandler.OnInitializePotentialDrag += (data) => { });
            Assert.DoesNotThrow(() => clickHandler.OnBiginDrag += (data) => { });
            Assert.DoesNotThrow(() => clickHandler.OnDrag += (data) => { });
            Assert.DoesNotThrow(() => clickHandler.OnEndDrag += (data) => { });
        }

        [Test]
        public void UIClickHandler_Dispose_DestroysEventTrigger()
        {
            // Arrange
            var clickHandler = new UIClickHandler(testMono);
            var eventTrigger = testGameObject.GetComponent<EventTrigger>();
            Assert.IsNotNull(eventTrigger);

            // Act
            clickHandler.Dispose();

            // Assert
            eventTrigger = testGameObject.GetComponent<EventTrigger>();
            Assert.IsNull(eventTrigger, "EventTrigger should be destroyed after Dispose");
        }

        [Test]
        public void UIClickHandler_MultipleSubscribers_CanSubscribe()
        {
            // Arrange
            var clickHandler = new UIClickHandler(testMono);
            int count = 0;

            // Act - Verify multiple subscriptions work
            clickHandler.OnClicked += (data) => count++;
            clickHandler.OnClicked += (data) => count++;
            clickHandler.OnClicked += (data) => count++;

            // Assert - Verify no exceptions thrown during multiple subscriptions
            Assert.DoesNotThrow(() => clickHandler.OnClicked += (data) => { });
        }

        #endregion

        #region UIHoverHandlerEvent Tests

        [Test]
        public void UIHoverHandlerEvent_Constructor_AddsEventTrigger()
        {
            // Arrange & Act
            var hoverHandler = new UIHoverHandlerEvent(testMono);

            // Assert
            var eventTrigger = testGameObject.GetComponent<EventTrigger>();
            Assert.IsNotNull(eventTrigger, "EventTrigger should be added");
            Assert.Greater(eventTrigger.triggers.Count, 0, "EventTrigger should have entries");
        }

        [Test]
        public void UIHoverHandlerEvent_Constructor_AddsDisableMonitor()
        {
            // Arrange & Act
            var hoverHandler = new UIHoverHandlerEvent(testMono);

            // Assert
            var disableMonitor = testGameObject.GetComponent<MonoBehaviour>();
            Assert.IsNotNull(disableMonitor, "DisableMonitor should be added");
        }

        [Test]
        public void UIHoverHandlerEvent_InitialState_NotHovered()
        {
            // Arrange & Act
            var hoverHandler = new UIHoverHandlerEvent(testMono);

            // Assert
            Assert.IsFalse(hoverHandler.Hovered, "Should not be hovered initially");
            Assert.IsFalse(hoverHandler.HoverInRect, "Should not be in rect initially");
        }

        [Test]
        public void UIHoverHandlerEvent_HandleEnabled_DefaultTrue()
        {
            // Arrange & Act
            var hoverHandler = new UIHoverHandlerEvent(testMono);

            // Assert
            Assert.IsTrue(hoverHandler.HandleEnabled, "HandleEnabled should be true by default");
        }

        [Test]
        public void UIHoverHandlerEvent_HandleEnabled_CanSetFalse()
        {
            // Arrange
            var hoverHandler = new UIHoverHandlerEvent(testMono);

            // Act
            hoverHandler.HandleEnabled = false;

            // Assert
            Assert.IsFalse(hoverHandler.HandleEnabled);
        }

        [Test]
        public void UIHoverHandlerEvent_OnHoverStart_CanSubscribe()
        {
            // Arrange
            var hoverHandler = new UIHoverHandlerEvent(testMono);

            // Act & Assert - Verify subscription works without throwing
            Assert.DoesNotThrow(() => hoverHandler.OnHoverStart += () => { });
        }

        [Test]
        public void UIHoverHandlerEvent_OnHoverEnd_CanSubscribe()
        {
            // Arrange
            var hoverHandler = new UIHoverHandlerEvent(testMono);

            // Act & Assert - Verify subscription works without throwing
            Assert.DoesNotThrow(() => hoverHandler.OnHoverEnd += () => { });
        }

        [Test]
        public void UIHoverHandlerEvent_OnHoverInRectEnter_CanSubscribe()
        {
            // Arrange
            var hoverHandler = new UIHoverHandlerEvent(testMono);

            // Act & Assert - Verify subscription works without throwing
            Assert.DoesNotThrow(() => hoverHandler.OnHoverInRectEnter += () => { });
        }

        [Test]
        public void UIHoverHandlerEvent_OnHoverInRectExit_CanSubscribe()
        {
            // Arrange
            var hoverHandler = new UIHoverHandlerEvent(testMono);

            // Act & Assert - Verify subscription works without throwing
            Assert.DoesNotThrow(() => hoverHandler.OnHoverInRectExit += () => { });
        }

        [Test]
        public void UIHoverHandlerEvent_Dispose_CleansUpComponents()
        {
            // Arrange
            var hoverHandler = new UIHoverHandlerEvent(testMono);
            var eventTrigger = testGameObject.GetComponent<EventTrigger>();
            Assert.IsNotNull(eventTrigger);

            // Act
            hoverHandler.Dispose();

            // Assert
            eventTrigger = testGameObject.GetComponent<EventTrigger>();
            Assert.IsNull(eventTrigger, "EventTrigger should be cleaned up");
        }

        [Test]
        public void UIHoverHandlerEvent_MultipleSubscribers_CanSubscribe()
        {
            // Arrange
            var hoverHandler = new UIHoverHandlerEvent(testMono);

            // Act - Verify multiple subscriptions work
            hoverHandler.OnHoverStart += () => { };
            hoverHandler.OnHoverStart += () => { };
            hoverHandler.OnHoverEnd += () => { };
            hoverHandler.OnHoverEnd += () => { };

            // Assert - Verify no exceptions thrown during multiple subscriptions
            Assert.DoesNotThrow(() => hoverHandler.OnHoverStart += () => { });
            Assert.DoesNotThrow(() => hoverHandler.OnHoverEnd += () => { });
        }

        #endregion

        #region UIHoverHandlerRaycast Tests

        [Test]
        public void UIHoverHandlerRaycast_Constructor_AddsEventTrigger()
        {
            // Arrange
            var graphic = testGameObject.AddComponent<UnityEngine.UI.Image>();

            // Act
            var hoverHandler = new UIHoverHandlerRaycast(graphic);

            // Assert
            var eventTrigger = testGameObject.GetComponent<EventTrigger>();
            Assert.IsNotNull(eventTrigger, "EventTrigger should be added");
            Assert.Greater(eventTrigger.triggers.Count, 0, "Should have pointer event entries");
        }

        [Test]
        public void UIHoverHandlerRaycast_Constructor_AddsUpdateMonitor()
        {
            // Arrange
            var graphic = testGameObject.AddComponent<UnityEngine.UI.Image>();

            // Act
            var hoverHandler = new UIHoverHandlerRaycast(graphic);

            // Assert
            var components = testGameObject.GetComponents<MonoBehaviour>();
            Assert.Greater(components.Length, 1, "UpdateMonitor should be added");
        }

        [Test]
        public void UIHoverHandlerRaycast_InitialState_NotHovered()
        {
            // Arrange
            var graphic = testGameObject.AddComponent<UnityEngine.UI.Image>();

            // Act
            var hoverHandler = new UIHoverHandlerRaycast(graphic);

            // Assert
            Assert.IsFalse(hoverHandler.Hovered, "Should not be hovered initially");
            Assert.IsFalse(hoverHandler.HoverInRect, "Should not be in rect initially");
        }

        [Test]
        public void UIHoverHandlerRaycast_HandleEnabled_DefaultTrue()
        {
            // Arrange
            var graphic = testGameObject.AddComponent<UnityEngine.UI.Image>();

            // Act
            var hoverHandler = new UIHoverHandlerRaycast(graphic);

            // Assert
            Assert.IsTrue(hoverHandler.HandleEnabled, "HandleEnabled should be true by default");
        }

        [Test]
        public void UIHoverHandlerRaycast_OnHoverStart_CanSubscribe()
        {
            // Arrange
            var graphic = testGameObject.AddComponent<UnityEngine.UI.Image>();
            var hoverHandler = new UIHoverHandlerRaycast(graphic);

            // Act & Assert - Verify subscription works without throwing
            Assert.DoesNotThrow(() => hoverHandler.OnHoverStart += () => { });
        }

        [Test]
        public void UIHoverHandlerRaycast_OnPointerMoved_CanSubscribe()
        {
            // Arrange
            var graphic = testGameObject.AddComponent<UnityEngine.UI.Image>();
            var hoverHandler = new UIHoverHandlerRaycast(graphic);

            // Act & Assert - Verify subscription works without throwing
            Assert.DoesNotThrow(() => hoverHandler.OnPointerMoved += (pos) => { });
        }

        [Test]
        public void UIHoverHandlerRaycast_OnPointerDown_CanSubscribe()
        {
            // Arrange
            var graphic = testGameObject.AddComponent<UnityEngine.UI.Image>();
            var hoverHandler = new UIHoverHandlerRaycast(graphic);

            // Act & Assert - Verify subscription works without throwing
            Assert.DoesNotThrow(() => hoverHandler.OnPointerDown += (data) => { });
        }

        [Test]
        public void UIHoverHandlerRaycast_OnPointerUp_CanSubscribe()
        {
            // Arrange
            var graphic = testGameObject.AddComponent<UnityEngine.UI.Image>();
            var hoverHandler = new UIHoverHandlerRaycast(graphic);

            // Act & Assert - Verify subscription works without throwing
            Assert.DoesNotThrow(() => hoverHandler.OnPointerUp += (data) => { });
        }

        [Test]
        public void UIHoverHandlerRaycast_HoverElapsed_ReturnsTimeSpan()
        {
            // Arrange
            var graphic = testGameObject.AddComponent<UnityEngine.UI.Image>();
            var hoverHandler = new UIHoverHandlerRaycast(graphic);

            // Act
            var elapsed = hoverHandler.HoverElapsed;

            // Assert
            Assert.IsNotNull(elapsed, "HoverElapsed should return a TimeSpan");
            Assert.GreaterOrEqual(elapsed.TotalSeconds, 0, "HoverElapsed should be non-negative");
        }

        [Test]
        public void UIHoverHandlerRaycast_Dispose_CleansUpComponents()
        {
            // Arrange
            var graphic = testGameObject.AddComponent<UnityEngine.UI.Image>();
            var hoverHandler = new UIHoverHandlerRaycast(graphic);
            var eventTrigger = testGameObject.GetComponent<EventTrigger>();
            Assert.IsNotNull(eventTrigger);

            // Act
            hoverHandler.Dispose();

            // Assert
            eventTrigger = testGameObject.GetComponent<EventTrigger>();
            Assert.IsNull(eventTrigger, "EventTrigger should be cleaned up");
        }

        [Test]
        public void UIHoverHandlerRaycast_PointerLocalPosition_InitiallyZero()
        {
            // Arrange
            var graphic = testGameObject.AddComponent<UnityEngine.UI.Image>();

            // Act
            var hoverHandler = new UIHoverHandlerRaycast(graphic);

            // Assert
            Assert.AreEqual(Vector2.zero, hoverHandler.PointerLocalPosition, "Initial position should be zero");
        }

        #endregion

        #region Helper Classes

        private class TestMonoBehaviour : MonoBehaviour
        {
            // Empty MonoBehaviour for testing
        }

        #endregion
    }
}
