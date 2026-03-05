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
            // 準備
            string messageName = "TestMessage_" + Guid.NewGuid();
            int receivedValue = 0;
            var reader = MessageCache.GetEventReader<int>(messageName);
            reader.Read(x => receivedValue = x);

            // 実行
            MessageCache.SendMessage(messageName, 42);

            // 検証
            Assert.AreEqual(42, receivedValue, "Message should be delivered to subscriber");
        }

        [Test]
        public void MessageCache_GetEventReader_ReturnsSameInstance()
        {
            // 準備
            string messageName = "TestMessage_" + Guid.NewGuid();

            // 実行
            var reader1 = MessageCache.GetEventReader<string>(messageName);
            var reader2 = MessageCache.GetEventReader<string>(messageName);

            // 検証
            Assert.AreSame(reader1, reader2, "Should return the same EventBus instance");
        }

        [Test]
        public void MessageCache_GetEventWriter_ReturnsSameInstance()
        {
            // 準備
            string messageName = "TestMessage_" + Guid.NewGuid();

            // 実行
            var writer1 = MessageCache.GetEventWriter<int>(messageName);
            var writer2 = MessageCache.GetEventWriter<int>(messageName);

            // 検証
            Assert.AreSame(writer1, writer2, "Should return the same EventBus instance");
        }

        [Test]
        public void MessageCache_ReaderAndWriter_ShareSameInstance()
        {
            // 準備
            string messageName = "TestMessage_" + Guid.NewGuid();

            // 実行
            var reader = MessageCache.GetEventReader<float>(messageName);
            var writer = MessageCache.GetEventWriter<float>(messageName);

            // 検証
            Assert.AreSame(reader, writer, "Reader and writer should be the same instance");
        }

        [Test]
        public void MessageCache_DifferentMessageNames_AreSeparate()
        {
            // 準備
            string messageName1 = "TestMessage1_" + Guid.NewGuid();
            string messageName2 = "TestMessage2_" + Guid.NewGuid();

            // 実行
            var bus1 = MessageCache.GetEventReader<int>(messageName1);
            var bus2 = MessageCache.GetEventReader<int>(messageName2);

            // 検証
            Assert.AreNotSame(bus1, bus2, "Different message names should have separate instances");
        }

        [Test]
        public void MessageCache_DifferentDataTypes_AreSeparate()
        {
            // 準備
            string messageName = "TestMessage_" + Guid.NewGuid();

            // 実行
            var intBus = MessageCache.GetEventReader<int>(messageName);
            var stringBus = MessageCache.GetEventReader<string>(messageName);

            // 検証
            Assert.AreNotSame(intBus, stringBus, "Different data types should have separate instances");
        }

        [Test]
        public void MessageCache_MultipleSubscribers_AllReceiveMessage()
        {
            // 準備
            string messageName = "TestMessage_" + Guid.NewGuid();
            var receivedValues = new List<int>();
            var reader = MessageCache.GetEventReader<int>(messageName);
            reader.Read(x => receivedValues.Add(x * 1));
            reader.Read(x => receivedValues.Add(x * 2));
            reader.Read(x => receivedValues.Add(x * 3));

            // 実行
            MessageCache.SendMessage(messageName, 10);

            // 検証
            Assert.AreEqual(3, receivedValues.Count, "All subscribers should receive message");
            Assert.Contains(10, receivedValues);
            Assert.Contains(20, receivedValues);
            Assert.Contains(30, receivedValues);
        }

        [Test]
        public void MessageCache_Dispose_UnsubscribesFromMessages()
        {
            // 準備
            string messageName = "TestMessage_" + Guid.NewGuid();
            int receivedValue = 0;
            var reader = MessageCache.GetEventReader<int>(messageName);
            var disposable = reader.Read(x => receivedValue = x);

            // 実行
            MessageCache.SendMessage(messageName, 10);
            Assert.AreEqual(10, receivedValue);

            disposable.Dispose();
            MessageCache.SendMessage(messageName, 20);

            // 検証
            Assert.AreEqual(10, receivedValue, "Should not receive messages after dispose");
        }

        #endregion

        #region MessageCache Type Safety Tests

        [Test]
        public void MessageCache_IntMessage_TypeSafe()
        {
            // 準備
            string messageName = "TestMessage_" + Guid.NewGuid();
            int receivedValue = 0;
            var reader = MessageCache.GetEventReader<int>(messageName);
            reader.Read(x => receivedValue = x);

            // 実行
            MessageCache.SendMessage(messageName, 123);

            // 検証
            Assert.AreEqual(123, receivedValue);
        }

        [Test]
        public void MessageCache_StringMessage_TypeSafe()
        {
            // 準備
            string messageName = "TestMessage_" + Guid.NewGuid();
            string receivedValue = null;
            var reader = MessageCache.GetEventReader<string>(messageName);
            reader.Read(x => receivedValue = x);

            // 実行
            MessageCache.SendMessage(messageName, "Hello");

            // 検証
            Assert.AreEqual("Hello", receivedValue);
        }

        [Test]
        public void MessageCache_FloatMessage_TypeSafe()
        {
            // 準備
            string messageName = "TestMessage_" + Guid.NewGuid();
            float receivedValue = 0f;
            var reader = MessageCache.GetEventReader<float>(messageName);
            reader.Read(x => receivedValue = x);

            // 実行
            MessageCache.SendMessage(messageName, 3.14f);

            // 検証
            Assert.AreEqual(3.14f, receivedValue, 0.001f);
        }

        [Test]
        public void MessageCache_BoolMessage_TypeSafe()
        {
            // 準備
            string messageName = "TestMessage_" + Guid.NewGuid();
            bool receivedValue = false;
            var reader = MessageCache.GetEventReader<bool>(messageName);
            reader.Read(x => receivedValue = x);

            // 実行
            MessageCache.SendMessage(messageName, true);

            // 検証
            Assert.IsTrue(receivedValue);
        }

        [Test]
        public void MessageCache_ComplexType_TypeSafe()
        {
            // 準備
            string messageName = "TestMessage_" + Guid.NewGuid();
            TestData receivedValue = null;
            var reader = MessageCache.GetEventReader<TestData>(messageName);
            reader.Read(x => receivedValue = x);

            var testData = new TestData { Id = 42, Name = "Test" };

            // 実行
            MessageCache.SendMessage(messageName, testData);

            // 検証
            Assert.IsNotNull(receivedValue);
            Assert.AreEqual(42, receivedValue.Id);
            Assert.AreEqual("Test", receivedValue.Name);
        }

        #endregion

        #region MessageCache Multiple Messages Tests

        [Test]
        public void MessageCache_MultipleMessages_DeliveredInOrder()
        {
            // 準備
            string messageName = "TestMessage_" + Guid.NewGuid();
            var receivedValues = new List<int>();
            var reader = MessageCache.GetEventReader<int>(messageName);
            reader.Read(x => receivedValues.Add(x));

            // 実行
            MessageCache.SendMessage(messageName, 1);
            MessageCache.SendMessage(messageName, 2);
            MessageCache.SendMessage(messageName, 3);
            MessageCache.SendMessage(messageName, 4);
            MessageCache.SendMessage(messageName, 5);

            // 検証
            Assert.AreEqual(5, receivedValues.Count);
            Assert.AreEqual(new[] { 1, 2, 3, 4, 5 }, receivedValues.ToArray());
        }

        [Test]
        public void MessageCache_RapidMessages_AllDelivered()
        {
            // 準備
            string messageName = "TestMessage_" + Guid.NewGuid();
            int count = 0;
            var reader = MessageCache.GetEventReader<int>(messageName);
            reader.Read(x => count++);

            // 実行
            for (int i = 0; i < 100; i++)
            {
                MessageCache.SendMessage(messageName, i);
            }

            // 検証
            Assert.AreEqual(100, count, "All rapid messages should be delivered");
        }

        #endregion

        #region MessageCache Writer Tests

        [Test]
        public void MessageCache_Writer_CanSendMessages()
        {
            // 準備
            string messageName = "TestMessage_" + Guid.NewGuid();
            int receivedValue = 0;
            var reader = MessageCache.GetEventReader<int>(messageName);
            var writer = MessageCache.GetEventWriter<int>(messageName);
            reader.Read(x => receivedValue = x);

            // 実行
            writer.Write(999);

            // 検証
            Assert.AreEqual(999, receivedValue, "Writer should be able to send messages");
        }

        [Test]
        public void MessageCache_WriterAndSendMessage_BothWork()
        {
            // 準備
            string messageName = "TestMessage_" + Guid.NewGuid();
            var receivedValues = new List<int>();
            var reader = MessageCache.GetEventReader<int>(messageName);
            var writer = MessageCache.GetEventWriter<int>(messageName);
            reader.Read(x => receivedValues.Add(x));

            // 実行
            writer.Write(10);
            MessageCache.SendMessage(messageName, 20);
            writer.Write(30);

            // 検証
            Assert.AreEqual(3, receivedValues.Count);
            Assert.AreEqual(new[] { 10, 20, 30 }, receivedValues.ToArray());
        }

        #endregion

        #region MessageCache Isolation Tests

        [Test]
        public void MessageCache_IsolatedChannels_NoInterference()
        {
            // 準備
            string channelA = "ChannelA_" + Guid.NewGuid();
            string channelB = "ChannelB_" + Guid.NewGuid();

            int valueA = 0;
            int valueB = 0;

            var readerA = MessageCache.GetEventReader<int>(channelA);
            var readerB = MessageCache.GetEventReader<int>(channelB);

            readerA.Read(x => valueA = x);
            readerB.Read(x => valueB = x);

            // 実行
            MessageCache.SendMessage(channelA, 100);
            MessageCache.SendMessage(channelB, 200);

            // 検証
            Assert.AreEqual(100, valueA, "Channel A should receive correct value");
            Assert.AreEqual(200, valueB, "Channel B should receive correct value");
        }

        [Test]
        public void MessageCache_SameNameDifferentTypes_Isolated()
        {
            // 準備
            string messageName = "SharedName_" + Guid.NewGuid();

            int intValue = 0;
            string stringValue = null;

            var intReader = MessageCache.GetEventReader<int>(messageName);
            var stringReader = MessageCache.GetEventReader<string>(messageName);

            intReader.Read(x => intValue = x);
            stringReader.Read(x => stringValue = x);

            // 実行
            MessageCache.SendMessage(messageName, 42);
            MessageCache.SendMessage(messageName, "test");

            // 検証
            Assert.AreEqual(42, intValue, "Int channel should receive int value");
            Assert.AreEqual("test", stringValue, "String channel should receive string value");
        }

        #endregion

        #region MessageCache Edge Cases

        [Test]
        public void MessageCache_EmptyMessageName_Works()
        {
            // 準備
            string messageName = "";
            int receivedValue = 0;
            var reader = MessageCache.GetEventReader<int>(messageName);
            reader.Read(x => receivedValue = x);

            // 実行
            MessageCache.SendMessage(messageName, 42);

            // 検証
            Assert.AreEqual(42, receivedValue, "Empty message name should work");
        }

        [Test]
        public void MessageCache_SubscribeAfterSend_DoesNotReceivePreviousMessages()
        {
            // 準備
            string messageName = "TestMessage_" + Guid.NewGuid();
            int receivedValue = 0;

            // 実行 - サブスクライブ前に送信
            MessageCache.SendMessage(messageName, 10);

            var reader = MessageCache.GetEventReader<int>(messageName);
            reader.Read(x => receivedValue = x);

            // 検証
            Assert.AreEqual(0, receivedValue, "Should not receive messages sent before subscription");

            // 実行 - サブスクライブ後に送信
            MessageCache.SendMessage(messageName, 20);

            // 検証
            Assert.AreEqual(20, receivedValue, "Should receive messages sent after subscription");
        }

        [Test]
        public void MessageCache_UnsubscribeAndResubscribe_Works()
        {
            // 準備
            string messageName = "TestMessage_" + Guid.NewGuid();
            int receivedValue = 0;
            var reader = MessageCache.GetEventReader<int>(messageName);

            // 実行 - 最初のサブスクリプション
            var disposable1 = reader.Read(x => receivedValue = x);
            MessageCache.SendMessage(messageName, 10);
            Assert.AreEqual(10, receivedValue);

            // 実行 - アンサブスクライブ
            disposable1.Dispose();
            MessageCache.SendMessage(messageName, 20);
            Assert.AreEqual(10, receivedValue, "Should not receive after unsubscribe");

            // 実行 - 再サブスクライブ
            var disposable2 = reader.Read(x => receivedValue = x);
            MessageCache.SendMessage(messageName, 30);

            // 検証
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
