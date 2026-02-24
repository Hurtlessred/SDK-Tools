using System;
using System.Collections.Generic;
using NUnit.Framework;
using SDKTools;

namespace SDKTools.Tests
{
    [TestFixture]
    public class EventBusTests
    {
        #region EventBus<T> Tests

        [Test]
        public void EventBus_Write_InvokesSubscribers()
        {
            // Arrange
            var eventBus = new EventBus<int>();
            int receivedValue = 0;
            eventBus.Read(x => receivedValue = x);

            // Act
            eventBus.Write(42);

            // Assert
            Assert.AreEqual(42, receivedValue);
        }

        [Test]
        public void EventBus_MultipleSubscribers_AllReceiveValue()
        {
            // Arrange
            var eventBus = new EventBus<string>();
            var receivedValues = new List<string>();
            eventBus.Read(x => receivedValues.Add(x + "_1"));
            eventBus.Read(x => receivedValues.Add(x + "_2"));
            eventBus.Read(x => receivedValues.Add(x + "_3"));

            // Act
            eventBus.Write("test");

            // Assert
            Assert.AreEqual(3, receivedValues.Count);
            Assert.Contains("test_1", receivedValues);
            Assert.Contains("test_2", receivedValues);
            Assert.Contains("test_3", receivedValues);
        }

        [Test]
        public void EventBus_Dispose_UnsubscribesAction()
        {
            // Arrange
            var eventBus = new EventBus<int>();
            int receivedValue = 0;
            var disposable = eventBus.Read(x => receivedValue = x);

            // Act
            eventBus.Write(10);
            Assert.AreEqual(10, receivedValue);

            disposable.Dispose();
            eventBus.Write(20);

            // Assert
            Assert.AreEqual(10, receivedValue, "Value should not change after dispose");
        }

        [Test]
        public void EventBus_MultipleDispose_OnlyDisposedSubscribersUnsubscribe()
        {
            // Arrange
            var eventBus = new EventBus<int>();
            int value1 = 0;
            int value2 = 0;
            int value3 = 0;

            var disposable1 = eventBus.Read(x => value1 = x);
            var disposable2 = eventBus.Read(x => value2 = x);
            var disposable3 = eventBus.Read(x => value3 = x);

            // Act
            disposable2.Dispose();
            eventBus.Write(100);

            // Assert
            Assert.AreEqual(100, value1, "Subscriber 1 should receive value");
            Assert.AreEqual(0, value2, "Subscriber 2 should not receive value after dispose");
            Assert.AreEqual(100, value3, "Subscriber 3 should receive value");
        }

        [Test]
        public void EventBus_WriteWithNoSubscribers_DoesNotThrow()
        {
            // Arrange
            var eventBus = new EventBus<int>();

            // Act & Assert
            Assert.DoesNotThrow(() => eventBus.Write(42));
        }

        [Test]
        public void EventBus_TypeSafety_DifferentTypesAreIndependent()
        {
            // Arrange
            var intBus = new EventBus<int>();
            var stringBus = new EventBus<string>();

            int intValue = 0;
            string stringValue = null;

            intBus.Read(x => intValue = x);
            stringBus.Read(x => stringValue = x);

            // Act
            intBus.Write(123);
            stringBus.Write("test");

            // Assert
            Assert.AreEqual(123, intValue);
            Assert.AreEqual("test", stringValue);
        }

        #endregion

        #region EventBusBuffered<T> Tests

        [Test]
        public void EventBusBuffered_InitialValue_IsStored()
        {
            // Arrange & Act
            var eventBus = new EventBusBuffered<int>(42);

            // Assert
            Assert.AreEqual(42, eventBus.Value);
        }

        [Test]
        public void EventBusBuffered_Write_UpdatesValue()
        {
            // Arrange
            var eventBus = new EventBusBuffered<int>(0);

            // Act
            eventBus.Write(123);

            // Assert
            Assert.AreEqual(123, eventBus.Value);
        }

        [Test]
        public void EventBusBuffered_InvokeOnReadTrue_InvokesImmediately()
        {
            // Arrange
            var eventBus = new EventBusBuffered<int>(42, invokeOnRead: true);
            int receivedValue = 0;

            // Act
            eventBus.Read(x => receivedValue = x);

            // Assert
            Assert.AreEqual(42, receivedValue, "Should invoke immediately with current value");
        }

        [Test]
        public void EventBusBuffered_InvokeOnReadFalse_DoesNotInvokeImmediately()
        {
            // Arrange
            var eventBus = new EventBusBuffered<int>(42, invokeOnRead: false);
            int receivedValue = 0;

            // Act
            eventBus.Read(x => receivedValue = x);

            // Assert
            Assert.AreEqual(0, receivedValue, "Should not invoke immediately");
        }

        [Test]
        public void EventBusBuffered_InvokeOnReadTrue_ThenWrite_InvokesBoth()
        {
            // Arrange
            var eventBus = new EventBusBuffered<int>(10, invokeOnRead: true);
            var receivedValues = new List<int>();

            // Act
            eventBus.Read(x => receivedValues.Add(x));
            eventBus.Write(20);

            // Assert
            Assert.AreEqual(2, receivedValues.Count);
            Assert.AreEqual(10, receivedValues[0], "First invocation should have initial value");
            Assert.AreEqual(20, receivedValues[1], "Second invocation should have written value");
        }

        [Test]
        public void EventBusBuffered_MultipleSubscribers_AllReceiveInvokeOnRead()
        {
            // Arrange
            var eventBus = new EventBusBuffered<string>("initial", invokeOnRead: true);
            var values1 = new List<string>();
            var values2 = new List<string>();
            var values3 = new List<string>();

            // Act
            eventBus.Read(x => values1.Add(x));
            eventBus.Read(x => values2.Add(x));
            eventBus.Read(x => values3.Add(x));

            // Assert
            Assert.AreEqual(1, values1.Count);
            Assert.AreEqual(1, values2.Count);
            Assert.AreEqual(1, values3.Count);
            Assert.AreEqual("initial", values1[0]);
            Assert.AreEqual("initial", values2[0]);
            Assert.AreEqual("initial", values3[0]);
        }

        [Test]
        public void EventBusBuffered_Dispose_UnsubscribesAction()
        {
            // Arrange
            var eventBus = new EventBusBuffered<int>(0);
            int receivedValue = 0;
            var disposable = eventBus.Read(x => receivedValue = x);

            // Act
            eventBus.Write(10);
            Assert.AreEqual(10, receivedValue);

            disposable.Dispose();
            eventBus.Write(20);

            // Assert
            Assert.AreEqual(10, receivedValue, "Value should not change after dispose");
            Assert.AreEqual(20, eventBus.Value, "EventBus value should still update");
        }

        [Test]
        public void EventBusBuffered_ImplicitConversion_ReturnsValue()
        {
            // Arrange
            var eventBus = new EventBusBuffered<int>(42);

            // Act
            int value = eventBus;

            // Assert
            Assert.AreEqual(42, value);
        }

        [Test]
        public void EventBusBuffered_ReadNullAction_ThrowsArgumentNullException()
        {
            // Arrange
            var eventBus = new EventBusBuffered<int>(0);

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => eventBus.Read(null));
        }

        [Test]
        public void EventBusBuffered_ValueRetention_MultipleWrites()
        {
            // Arrange
            var eventBus = new EventBusBuffered<string>("initial");

            // Act & Assert
            Assert.AreEqual("initial", eventBus.Value);

            eventBus.Write("first");
            Assert.AreEqual("first", eventBus.Value);

            eventBus.Write("second");
            Assert.AreEqual("second", eventBus.Value);

            eventBus.Write("third");
            Assert.AreEqual("third", eventBus.Value);
        }

        [Test]
        public void EventBusBuffered_ComplexType_WorksCorrectly()
        {
            // Arrange
            var initialData = new TestData { Id = 1, Name = "Initial" };
            var eventBus = new EventBusBuffered<TestData>(initialData, invokeOnRead: true);
            TestData receivedData = null;

            // Act
            eventBus.Read(x => receivedData = x);

            // Assert
            Assert.AreEqual(1, receivedData.Id);
            Assert.AreEqual("Initial", receivedData.Name);

            // Act
            var newData = new TestData { Id = 2, Name = "Updated" };
            eventBus.Write(newData);

            // Assert
            Assert.AreEqual(2, receivedData.Id);
            Assert.AreEqual("Updated", receivedData.Name);
            Assert.AreEqual(2, eventBus.Value.Id);
        }

        #endregion

        #region Helper Classes

        private class TestData
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

        #endregion
    }
}
