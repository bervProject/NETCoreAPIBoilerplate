namespace BervProject.WebApi.Test.Services.Azure;
using System;
using System.Threading;
using global::Azure;
using global::Azure.Storage.Queues;
using global::Azure.Storage.Queues.Models;
using BervProject.WebApi.Boilerplate.ConfigModel;
using BervProject.WebApi.Boilerplate.Services.Azure;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
public class StorageQueueBranchesTest
{
    private readonly Mock<QueueClient> _queue = new();
    private AzureStorageQueueService Create()
    {
        var config = new AzureConfiguration { Storage = new AzureStorage { Queue = new StorageQueue { QueueName = "q" } } };
        var serviceClient = new Mock<QueueServiceClient>();
        serviceClient.Setup(x => x.GetQueueClient("q")).Returns(_queue.Object);
        return new AzureStorageQueueService(Mock.Of<ILogger<AzureStorageQueueService>>(), config, serviceClient.Object);
    }
    private void SetExists(bool exists)
    {
        _queue.Setup(x => x.Exists(It.IsAny<CancellationToken>())).Returns(Response.FromValue(exists, Mock.Of<Response>()));
    }
    [Fact]
    public void ReceiveMessageReturnsBodyAndDeletes()
    {
        SetExists(true);
        var message = QueuesModelFactory.QueueMessage("id", "receipt", BinaryData.FromString("text"), 1, DateTimeOffset.UtcNow, DateTimeOffset.UtcNow, DateTimeOffset.UtcNow);
        _queue.Setup(x => x.ReceiveMessage(It.IsAny<TimeSpan?>(), It.IsAny<CancellationToken>()))
            .Returns(Response.FromValue(message, Mock.Of<Response>()));
        _queue.Setup(x => x.DeleteMessage("id", "receipt", It.IsAny<CancellationToken>())).Returns(Mock.Of<Response>());
        Assert.Equal("text", Create().ReceiveMessage());
        _queue.Verify(x => x.DeleteMessage("id", "receipt", It.IsAny<CancellationToken>()), Times.Once);
    }
    [Fact]
    public void ReceiveMessageReturnsNullWhenEmpty()
    {
        SetExists(true);
        _queue.Setup(x => x.ReceiveMessage(It.IsAny<TimeSpan?>(), It.IsAny<CancellationToken>()))
            .Returns(Response.FromValue<QueueMessage>(null, Mock.Of<Response>()));
        Assert.Null(Create().ReceiveMessage());
    }
    [Fact]
    public void ReceiveMessageReturnsNullWhenQueueMissing()
    {
        SetExists(false);
        Assert.Null(Create().ReceiveMessage());
    }
    [Fact]
    public void ReceiveMessageReturnsNullOnException()
    {
        _queue.Setup(x => x.Exists(It.IsAny<CancellationToken>())).Throws(new InvalidOperationException());
        Assert.Null(Create().ReceiveMessage());
    }
    [Fact]
    public void SendMessageReturnsTrueWhenQueueExists()
    {
        SetExists(true);
        var receipt = QueuesModelFactory.SendReceipt("id", DateTimeOffset.UtcNow, DateTimeOffset.UtcNow, "r", DateTimeOffset.UtcNow);
        _queue.Setup(x => x.SendMessage("hello")).Returns(Response.FromValue(receipt, Mock.Of<Response>()));
        Assert.True(Create().SendMessage("hello"));
    }
    [Fact]
    public void SendMessageReturnsFalseWhenQueueMissing()
    {
        SetExists(false);
        Assert.False(Create().SendMessage("hello"));
    }
    [Fact]
    public void SendMessageReturnsFalseOnException()
    {
        _queue.Setup(x => x.Exists(It.IsAny<CancellationToken>())).Throws(new InvalidOperationException());
        Assert.False(Create().SendMessage("hello"));
    }
}

