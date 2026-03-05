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
            // 準備
            var eventBus = new EventBus<int>();
            int receivedValue = 0;
            eventBus.Read(x => receivedValue = x);

            // 実行
            eventBus.Write(42);

            // 検証
            Assert.AreEqual(42, receivedValue);
        }

        [Test]
        public void EventBus_MultipleSubscribers_AllReceiveValue()
        {
            // 準備
            var eventBus = new EventBus<string>();
            var receivedValues = new List<string>();
            eventBus.Read(x => receivedValues.Add(x + "_1"));
            eventBus.Read(x => receivedValues.Add(x + "_2"));
            eventBus.Read(x => receivedValues.Add(x + "_3"));

            // 実行
            eventBus.Write("test");

            // 検証
            Assert.AreEqual(3, receivedValues.Count);
            Assert.Contains("test_1", receivedValues);
            Assert.Contains("test_2", receivedValues);
            Assert.Contains("test_3", receivedValues);
        }

        [Test]
        public void EventBus_Dispose_UnsubscribesAction()
        {
            // 準備
            var eventBus = new EventBus<int>();
            int receivedValue = 0;
            var disposable = eventBus.Read(x => receivedValue = x);

            // 実行
            eventBus.Write(10);
            Assert.AreEqual(10, receivedValue);

            disposable.Dispose();
            eventBus.Write(20);

            // 検証
            Assert.AreEqual(10, receivedValue, "Value should not change after dispose");
        }

        [Test]
        public void EventBus_MultipleDispose_OnlyDisposedSubscribersUnsubscribe()
        {
            // 準備
            var eventBus = new EventBus<int>();
            int value1 = 0;
            int value2 = 0;
            int value3 = 0;

            var disposable1 = eventBus.Read(x => value1 = x);
            var disposable2 = eventBus.Read(x => value2 = x);
            var disposable3 = eventBus.Read(x => value3 = x);

            // 実行
            disposable2.Dispose();
            eventBus.Write(100);

            // 検証
            Assert.AreEqual(100, value1, "Subscriber 1 should receive value");
            Assert.AreEqual(0, value2, "Subscriber 2 should not receive value after dispose");
            Assert.AreEqual(100, value3, "Subscriber 3 should receive value");
        }

        [Test]
        public void EventBus_WriteWithNoSubscribers_DoesNotThrow()
        {
            // 準備
            var eventBus = new EventBus<int>();

            // 実行 & Assert
            Assert.DoesNotThrow(() => eventBus.Write(42));
        }

        [Test]
        public void EventBus_TypeSafety_DifferentTypesAreIndependent()
        {
            // 準備
            var intBus = new EventBus<int>();
            var stringBus = new EventBus<string>();

            int intValue = 0;
            string stringValue = null;

            intBus.Read(x => intValue = x);
            stringBus.Read(x => stringValue = x);

            // 実行
            intBus.Write(123);
            stringBus.Write("test");

            // 検証
            Assert.AreEqual(123, intValue);
            Assert.AreEqual("test", stringValue);
        }

        #endregion

        #region EventBusBuffered<T> Tests

        [Test]
        public void EventBusBuffered_InitialValue_IsStored()
        {
            // 準備と実行
            var eventBus = new EventBusBuffered<int>(42);

            // 検証
            Assert.AreEqual(42, eventBus.Value);
        }

        [Test]
        public void EventBusBuffered_Write_UpdatesValue()
        {
            // 準備
            var eventBus = new EventBusBuffered<int>(0);

            // 実行
            eventBus.Write(123);

            // 検証
            Assert.AreEqual(123, eventBus.Value);
        }

        [Test]
        public void EventBusBuffered_InvokeOnReadTrue_InvokesImmediately()
        {
            // 準備
            var eventBus = new EventBusBuffered<int>(42, invokeOnRead: true);
            int receivedValue = 0;

            // 実行
            eventBus.Read(x => receivedValue = x);

            // 検証
            Assert.AreEqual(42, receivedValue, "Should invoke immediately with current value");
        }

        [Test]
        public void EventBusBuffered_InvokeOnReadFalse_DoesNotInvokeImmediately()
        {
            // 準備
            var eventBus = new EventBusBuffered<int>(42, invokeOnRead: false);
            int receivedValue = 0;

            // 実行
            eventBus.Read(x => receivedValue = x);

            // 検証
            Assert.AreEqual(0, receivedValue, "Should not invoke immediately");
        }

        [Test]
        public void EventBusBuffered_InvokeOnReadTrue_ThenWrite_InvokesBoth()
        {
            // 準備
            var eventBus = new EventBusBuffered<int>(10, invokeOnRead: true);
            var receivedValues = new List<int>();

            // 実行
            eventBus.Read(x => receivedValues.Add(x));
            eventBus.Write(20);

            // 検証
            Assert.AreEqual(2, receivedValues.Count);
            Assert.AreEqual(10, receivedValues[0], "First invocation should have initial value");
            Assert.AreEqual(20, receivedValues[1], "Second invocation should have written value");
        }

        [Test]
        public void EventBusBuffered_MultipleSubscribers_AllReceiveInvokeOnRead()
        {
            // 準備
            var eventBus = new EventBusBuffered<string>("initial", invokeOnRead: true);
            var values1 = new List<string>();
            var values2 = new List<string>();
            var values3 = new List<string>();

            // 実行
            eventBus.Read(x => values1.Add(x));
            eventBus.Read(x => values2.Add(x));
            eventBus.Read(x => values3.Add(x));

            // 検証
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
            // 準備
            var eventBus = new EventBusBuffered<int>(0);
            int receivedValue = 0;
            var disposable = eventBus.Read(x => receivedValue = x);

            // 実行
            eventBus.Write(10);
            Assert.AreEqual(10, receivedValue);

            disposable.Dispose();
            eventBus.Write(20);

            // 検証
            Assert.AreEqual(10, receivedValue, "Value should not change after dispose");
            Assert.AreEqual(20, eventBus.Value, "EventBus value should still update");
        }

        [Test]
        public void EventBusBuffered_ImplicitConversion_ReturnsValue()
        {
            // 準備
            var eventBus = new EventBusBuffered<int>(42);

            // 実行
            int value = eventBus;

            // 検証
            Assert.AreEqual(42, value);
        }

        [Test]
        public void EventBusBuffered_ReadNullAction_ThrowsArgumentNullException()
        {
            // 準備
            var eventBus = new EventBusBuffered<int>(0);

            // 実行 & Assert
            Assert.Throws<ArgumentNullException>(() => eventBus.Read(null));
        }

        [Test]
        public void EventBusBuffered_ValueRetention_MultipleWrites()
        {
            // 準備
            var eventBus = new EventBusBuffered<string>("initial");

            // 実行 & Assert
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
            // 準備
            var initialData = new TestData { Id = 1, Name = "Initial" };
            var eventBus = new EventBusBuffered<TestData>(initialData, invokeOnRead: true);
            TestData receivedData = null;

            // 実行
            eventBus.Read(x => receivedData = x);

            // 検証
            Assert.AreEqual(1, receivedData.Id);
            Assert.AreEqual("Initial", receivedData.Name);

            // 実行
            var newData = new TestData { Id = 2, Name = "Updated" };
            eventBus.Write(newData);

            // 検証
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
