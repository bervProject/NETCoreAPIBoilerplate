namespace BervProject.WebApi.Test.Services.Azure;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using global::Azure.Messaging.ServiceBus;
using BervProject.WebApi.Boilerplate.ConfigModel;
using BervProject.WebApi.Boilerplate.Services;
using BervProject.WebApi.Boilerplate.Services.Azure;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
public class ServiceBusHandlersTest
{
    private static AzureConfiguration Config => new()
    {
        ServiceBus = new AzureServiceBus { QueueName = "queue", TopicName = "topic" }
    };
    private static ProcessMessageEventArgs MessageArgs(Mock<ServiceBusReceiver> receiver, string body)
    {
        var message = ServiceBusModelFactory.ServiceBusReceivedMessage(body: BinaryData.FromString(body));
        return new ProcessMessageEventArgs(message, receiver.Object, CancellationToken.None);
    }
    private static ProcessErrorEventArgs ErrorArgs()
    {
        return new ProcessErrorEventArgs(new InvalidOperationException("boom"), ServiceBusErrorSource.Receive,
            "ns.servicebus.windows.net", "entity", "id", CancellationToken.None);
    }
    private static async Task InvokePrivate(object target, string name, object arg)
    {
        var method = target.GetType().GetMethod(name, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        Assert.NotNull(method);
        await (Task)method.Invoke(target, new[] { arg });
    }
    [Fact]
    public async Task QueueConsumerHandlesMessagesAndErrors()
    {
        var client = new Mock<ServiceBusClient>();
        var processor = new Mock<ServiceBusProcessor>();
        client.Setup(x => x.CreateProcessor("queue", It.IsAny<ServiceBusProcessorOptions>())).Returns(processor.Object);
        var processData = new Mock<IProcessData>();
        var consumer = new ServiceBusQueueConsumer(Mock.Of<ILogger<ServiceBusQueueConsumer>>(), processData.Object, Config, client.Object);
        consumer.RegisterOnMessageHandlerAndReceiveMessages();
        var receiver = new Mock<ServiceBusReceiver>();
        await InvokePrivate(consumer, "MessageHandler", MessageArgs(receiver, "hello"));
        await InvokePrivate(consumer, "ErrorHandler", ErrorArgs());
        await consumer.CloseQueueAsync();
        processData.Verify(x => x.Process("hello"), Times.Once);
        receiver.Verify(x => x.CompleteMessageAsync(It.IsAny<ServiceBusReceivedMessage>(), It.IsAny<CancellationToken>()), Times.Once);
        processor.Verify(x => x.CloseAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
    [Fact]
    public async Task TopicSubscriptionHandlesMessagesAndErrors()
    {
        var client = new Mock<ServiceBusClient>();
        var processor = new Mock<ServiceBusProcessor>();
        client.Setup(x => x.CreateProcessor("topic", It.IsAny<ServiceBusProcessorOptions>())).Returns(processor.Object);
        var processData = new Mock<IProcessData>();
        var subscription = new ServiceBusTopicSubscription(Mock.Of<ILogger<ServiceBusTopicSubscription>>(), processData.Object, Config, client.Object);
        subscription.RegisterOnMessageHandlerAndReceiveMessages();
        var receiver = new Mock<ServiceBusReceiver>();
        await InvokePrivate(subscription, "MessageHandler", MessageArgs(receiver, "hi"));
        await InvokePrivate(subscription, "ErrorHandler", ErrorArgs());
        await subscription.CloseSubscriptionClientAsync();
        processData.Verify(x => x.Process("hi"), Times.Once);
        receiver.Verify(x => x.CompleteMessageAsync(It.IsAny<ServiceBusReceivedMessage>(), It.IsAny<CancellationToken>()), Times.Once);
        processor.Verify(x => x.CloseAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}

