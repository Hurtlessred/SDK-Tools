using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SDKTools;
using SDKTools.Message;

namespace SDKTools.Tests
{
    [TestFixture]
    public class MessageCommunicationTests
    {
        #region MessageCache Basic Tests

        [Test]
        public void MessageCache_SendMessage_DeliversToSubscriber()
        {
            // Arrange
            string messageName = "TestMessage_" + Guid.NewGuid();
            int receivedValue = 0;
            var reader = MessageCache.GetEventReader<int>(messageName);
            reader.Read(x => receivedValue = x);

            // Act
            MessageCache.SendMessage(messageName, 42);

            // Assert
            Assert.AreEqual(42, receivedValue, "Message should be delivered to subscriber");
        }

        [Test]
        public void MessageCache_GetEventReader_ReturnsSameInstance()
        {
            // Arrange
            string messageName = "TestMessage_" + Guid.NewGuid();

            // Act
            var reader1 = MessageCache.GetEventReader<string>(messageName);
            var reader2 = MessageCache.GetEventReader<string>(messageName);

            // Assert
            Assert.AreSame(reader1, reader2, "Should return the same EventBus instance");
        }

        [Test]
        public void MessageCache_GetEventWriter_ReturnsSameInstance()
        {
            // Arrange
            string messageName = "TestMessage_" + Guid.NewGuid();

            // Act
            var writer1 = MessageCache.GetEventWriter<int>(messageName);
            var writer2 = MessageCache.GetEventWriter<int>(messageName);

            // Assert
            Assert.AreSame(writer1, writer2, "Should return the same EventBus instance");
        }

        [Test]
        public void MessageCache_ReaderAndWriter_ShareSameInstance()
        {
            // Arrange
            string messageName = "TestMessage_" + Guid.NewGuid();

            // Act
            var reader = MessageCache.GetEventReader<float>(messageName);
            var writer = MessageCache.GetEventWriter<float>(messageName);

            // Assert
            Assert.AreSame(reader, writer, "Reader and writer should be the same instance");
        }

        [Test]
        public void MessageCache_DifferentMessageNames_AreSeparate()
        {
            // Arrange
            string messageName1 = "TestMessage1_" + Guid.NewGuid();
            string messageName2 = "TestMessage2_" + Guid.NewGuid();

            // Act
            var bus1 = MessageCache.GetEventReader<int>(messageName1);
            var bus2 = MessageCache.GetEventReader<int>(messageName2);

            // Assert
            Assert.AreNotSame(bus1, bus2, "Different message names should have separate instances");
        }

        [Test]
        public void MessageCache_DifferentDataTypes_AreSeparate()
        {
            // Arrange
            string messageName = "TestMessage_" + Guid.NewGuid();

            // Act
            var intBus = MessageCache.GetEventReader<int>(messageName);
            var stringBus = MessageCache.GetEventReader<string>(messageName);

            // Assert
            Assert.AreNotSame(intBus, stringBus, "Different data types should have separate instances");
        }

        [Test]
        public void MessageCache_MultipleSubscribers_AllReceiveMessage()
        {
            // Arrange
            string messageName = "TestMessage_" + Guid.NewGuid();
            var receivedValues = new List<int>();
            var reader = MessageCache.GetEventReader<int>(messageName);
            reader.Read(x => receivedValues.Add(x * 1));
            reader.Read(x => receivedValues.Add(x * 2));
            reader.Read(x => receivedValues.Add(x * 3));

            // Act
            MessageCache.SendMessage(messageName, 10);

            // Assert
            Assert.AreEqual(3, receivedValues.Count, "All subscribers should receive message");
            Assert.Contains(10, receivedValues);
            Assert.Contains(20, receivedValues);
            Assert.Contains(30, receivedValues);
        }

        [Test]
        public void MessageCache_Dispose_UnsubscribesFromMessages()
        {
            // Arrange
            string messageName = "TestMessage_" + Guid.NewGuid();
            int receivedValue = 0;
            var reader = MessageCache.GetEventReader<int>(messageName);
            var disposable = reader.Read(x => receivedValue = x);

            // Act
            MessageCache.SendMessage(messageName, 10);
            Assert.AreEqual(10, receivedValue);

            disposable.Dispose();
            MessageCache.SendMessage(messageName, 20);

            // Assert
            Assert.AreEqual(10, receivedValue, "Should not receive messages after dispose");
        }

        #endregion

        #region MessageCache Type Safety Tests

        [Test]
        public void MessageCache_IntMessage_TypeSafe()
        {
            // Arrange
            string messageName = "TestMessage_" + Guid.NewGuid();
            int receivedValue = 0;
            var reader = MessageCache.GetEventReader<int>(messageName);
            reader.Read(x => receivedValue = x);

            // Act
            MessageCache.SendMessage(messageName, 123);

            // Assert
            Assert.AreEqual(123, receivedValue);
        }

        [Test]
        public void MessageCache_StringMessage_TypeSafe()
        {
            // Arrange
            string messageName = "TestMessage_" + Guid.NewGuid();
            string receivedValue = null;
            var reader = MessageCache.GetEventReader<string>(messageName);
            reader.Read(x => receivedValue = x);

            // Act
            MessageCache.SendMessage(messageName, "Hello");

            // Assert
            Assert.AreEqual("Hello", receivedValue);
        }

        [Test]
        public void MessageCache_FloatMessage_TypeSafe()
        {
            // Arrange
            string messageName = "TestMessage_" + Guid.NewGuid();
            float receivedValue = 0f;
            var reader = MessageCache.GetEventReader<float>(messageName);
            reader.Read(x => receivedValue = x);

            // Act
            MessageCache.SendMessage(messageName, 3.14f);

            // Assert
            Assert.AreEqual(3.14f, receivedValue, 0.001f);
        }

        [Test]
        public void MessageCache_BoolMessage_TypeSafe()
        {
            // Arrange
            string messageName = "TestMessage_" + Guid.NewGuid();
            bool receivedValue = false;
            var reader = MessageCache.GetEventReader<bool>(messageName);
            reader.Read(x => receivedValue = x);

            // Act
            MessageCache.SendMessage(messageName, true);

            // Assert
            Assert.IsTrue(receivedValue);
        }

        [Test]
        public void MessageCache_ComplexType_TypeSafe()
        {
            // Arrange
            string messageName = "TestMessage_" + Guid.NewGuid();
            TestData receivedValue = null;
            var reader = MessageCache.GetEventReader<TestData>(messageName);
            reader.Read(x => receivedValue = x);

            var testData = new TestData { Id = 42, Name = "Test" };

            // Act
            MessageCache.SendMessage(messageName, testData);

            // Assert
            Assert.IsNotNull(receivedValue);
            Assert.AreEqual(42, receivedValue.Id);
            Assert.AreEqual("Test", receivedValue.Name);
        }

        #endregion

        #region MessageCache Multiple Messages Tests

        [Test]
        public void MessageCache_MultipleMessages_DeliveredInOrder()
        {
            // Arrange
            string messageName = "TestMessage_" + Guid.NewGuid();
            var receivedValues = new List<int>();
            var reader = MessageCache.GetEventReader<int>(messageName);
            reader.Read(x => receivedValues.Add(x));

            // Act
            MessageCache.SendMessage(messageName, 1);
            MessageCache.SendMessage(messageName, 2);
            MessageCache.SendMessage(messageName, 3);
            MessageCache.SendMessage(messageName, 4);
            MessageCache.SendMessage(messageName, 5);

            // Assert
            Assert.AreEqual(5, receivedValues.Count);
            Assert.AreEqual(new[] { 1, 2, 3, 4, 5 }, receivedValues.ToArray());
        }

        [Test]
        public void MessageCache_RapidMessages_AllDelivered()
        {
            // Arrange
            string messageName = "TestMessage_" + Guid.NewGuid();
            int count = 0;
            var reader = MessageCache.GetEventReader<int>(messageName);
            reader.Read(x => count++);

            // Act
            for (int i = 0; i < 100; i++)
            {
                MessageCache.SendMessage(messageName, i);
            }

            // Assert
            Assert.AreEqual(100, count, "All rapid messages should be delivered");
        }

        #endregion

        #region MessageCache Writer Tests

        [Test]
        public void MessageCache_Writer_CanSendMessages()
        {
            // Arrange
            string messageName = "TestMessage_" + Guid.NewGuid();
            int receivedValue = 0;
            var reader = MessageCache.GetEventReader<int>(messageName);
            var writer = MessageCache.GetEventWriter<int>(messageName);
            reader.Read(x => receivedValue = x);

            // Act
            writer.Write(999);

            // Assert
            Assert.AreEqual(999, receivedValue, "Writer should be able to send messages");
        }

        [Test]
        public void MessageCache_WriterAndSendMessage_BothWork()
        {
            // Arrange
            string messageName = "TestMessage_" + Guid.NewGuid();
            var receivedValues = new List<int>();
            var reader = MessageCache.GetEventReader<int>(messageName);
            var writer = MessageCache.GetEventWriter<int>(messageName);
            reader.Read(x => receivedValues.Add(x));

            // Act
            writer.Write(10);
            MessageCache.SendMessage(messageName, 20);
            writer.Write(30);

            // Assert
            Assert.AreEqual(3, receivedValues.Count);
            Assert.AreEqual(new[] { 10, 20, 30 }, receivedValues.ToArray());
        }

        #endregion

        #region MessageCache Isolation Tests

        [Test]
        public void MessageCache_IsolatedChannels_NoInterference()
        {
            // Arrange
            string channelA = "ChannelA_" + Guid.NewGuid();
            string channelB = "ChannelB_" + Guid.NewGuid();

            int valueA = 0;
            int valueB = 0;

            var readerA = MessageCache.GetEventReader<int>(channelA);
            var readerB = MessageCache.GetEventReader<int>(channelB);

            readerA.Read(x => valueA = x);
            readerB.Read(x => valueB = x);

            // Act
            MessageCache.SendMessage(channelA, 100);
            MessageCache.SendMessage(channelB, 200);

            // Assert
            Assert.AreEqual(100, valueA, "Channel A should receive correct value");
            Assert.AreEqual(200, valueB, "Channel B should receive correct value");
        }

        [Test]
        public void MessageCache_SameNameDifferentTypes_Isolated()
        {
            // Arrange
            string messageName = "SharedName_" + Guid.NewGuid();

            int intValue = 0;
            string stringValue = null;

            var intReader = MessageCache.GetEventReader<int>(messageName);
            var stringReader = MessageCache.GetEventReader<string>(messageName);

            intReader.Read(x => intValue = x);
            stringReader.Read(x => stringValue = x);

            // Act
            MessageCache.SendMessage(messageName, 42);
            MessageCache.SendMessage(messageName, "test");

            // Assert
            Assert.AreEqual(42, intValue, "Int channel should receive int value");
            Assert.AreEqual("test", stringValue, "String channel should receive string value");
        }

        #endregion

        #region MessageCache Edge Cases

        [Test]
        public void MessageCache_EmptyMessageName_Works()
        {
            // Arrange
            string messageName = "";
            int receivedValue = 0;
            var reader = MessageCache.GetEventReader<int>(messageName);
            reader.Read(x => receivedValue = x);

            // Act
            MessageCache.SendMessage(messageName, 42);

            // Assert
            Assert.AreEqual(42, receivedValue, "Empty message name should work");
        }

        [Test]
        public void MessageCache_SubscribeAfterSend_DoesNotReceivePreviousMessages()
        {
            // Arrange
            string messageName = "TestMessage_" + Guid.NewGuid();
            int receivedValue = 0;

            // Act - Send before subscribing
            MessageCache.SendMessage(messageName, 10);

            var reader = MessageCache.GetEventReader<int>(messageName);
            reader.Read(x => receivedValue = x);

            // Assert
            Assert.AreEqual(0, receivedValue, "Should not receive messages sent before subscription");

            // Act - Send after subscribing
            MessageCache.SendMessage(messageName, 20);

            // Assert
            Assert.AreEqual(20, receivedValue, "Should receive messages sent after subscription");
        }

        [Test]
        public void MessageCache_UnsubscribeAndResubscribe_Works()
        {
            // Arrange
            string messageName = "TestMessage_" + Guid.NewGuid();
            int receivedValue = 0;
            var reader = MessageCache.GetEventReader<int>(messageName);

            // Act - First subscription
            var disposable1 = reader.Read(x => receivedValue = x);
            MessageCache.SendMessage(messageName, 10);
            Assert.AreEqual(10, receivedValue);

            // Act - Unsubscribe
            disposable1.Dispose();
            MessageCache.SendMessage(messageName, 20);
            Assert.AreEqual(10, receivedValue, "Should not receive after unsubscribe");

            // Act - Resubscribe
            var disposable2 = reader.Read(x => receivedValue = x);
            MessageCache.SendMessage(messageName, 30);

            // Assert
            Assert.AreEqual(30, receivedValue, "Should receive after resubscribe");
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
