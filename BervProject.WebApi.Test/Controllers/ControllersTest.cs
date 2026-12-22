namespace BervProject.WebApi.Test.Controllers;

using System.Collections.Generic;
using System.Threading.Tasks;
using BervProject.WebApi.Boilerplate.Controllers;
using BervProject.WebApi.Boilerplate.Entities;
using BervProject.WebApi.Boilerplate.Models;
using BervProject.WebApi.Boilerplate.Models.Request;
using BervProject.WebApi.Boilerplate.Services;
using BervProject.WebApi.Boilerplate.Services.AWS;
using BervProject.WebApi.Boilerplate.Services.Azure;
using Hangfire;
using Hangfire.Common;
using Hangfire.States;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

public class ControllersTest
{
    [Fact]
    public async Task S3UploadReturnsPath()
    {
        var service = new Mock<IAwsS3Service>();
        var file = new Mock<IFormFile>().Object;
        service.Setup(x => x.UploadFile(file)).ReturnsAsync("path/file");
        var controller = new SThreeController(service.Object);
        var result = await controller.Upload(file);
        Assert.IsType<OkObjectResult>(result);
        service.Verify(x => x.UploadFile(file), Times.Once);
    }

    [Fact]
    public void BlobCreateListUpload()
    {
        var service = new Mock<IBlobService>();
        var info = new List<Dictionary<string, string>>();
        service.Setup(x => x.GetBlobsInfo()).Returns(info);
        var controller = new BlobController(service.Object, new Mock<ILogger<BlobController>>().Object);

        Assert.Equal(true, Assert.IsType<OkObjectResult>(controller.CreateBlobContainer()).Value);
        Assert.Same(info, Assert.IsType<OkObjectResult>(controller.ListBlob()).Value);
        var file = new Mock<IFormFile>().Object;
        Assert.Equal(true, Assert.IsType<OkObjectResult>(controller.Upload(new UploadFile { File = file })).Value);

        service.Verify(x => x.CreateStorageContainer(), Times.Once);
        service.Verify(x => x.UploadFile(file), Times.Once);
    }

    [Fact]
    public void CronCreateOnceEnqueuesJob()
    {
        var client = new Mock<IBackgroundJobClient>();
        client.Setup(x => x.Create(It.IsAny<Job>(), It.IsAny<IState>())).Returns("job-1");
        var result = new CronController().CreateCronOnce(client.Object);
        Assert.Equal("job-1", Assert.IsType<OkObjectResult>(result).Value);
    }

    [Fact]
    public void CronCreateRecurrenceAddsJob()
    {
        var manager = new Mock<IRecurringJobManager>();
        var result = new CronController().CreateRecurance(manager.Object);
        Assert.Equal("HelloWorld", Assert.IsType<OkObjectResult>(result).Value);
        manager.Verify(x => x.AddOrUpdate("HelloWorld", It.IsAny<Job>(), It.IsAny<string>(), It.IsAny<RecurringJobOptions>()), Times.Once);
    }

    [Fact]
    public async Task DynamoCreateCallsService()
    {
        var service = new Mock<IDynamoDbServices>();
        var result = await new DynamoController(service.Object).Create();
        Assert.IsType<OkResult>(result);
        service.Verify(x => x.CreateObject(), Times.Once);
    }

    [Fact]
    public async Task EmailSendCallsService()
    {
        var service = new Mock<IEmailService>();
        var request = new EmailSendRequest();
        request.To.Add("a@example.com");
        var result = await new EmailController(service.Object).SendEmail(request);
        Assert.IsType<OkObjectResult>(result);
        service.Verify(x => x.SendEmail(request.To), Times.Once);
    }

    [Fact]
    public void ErrorReturnsProblem()
    {
        var controller = new ErrorController
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };
        var result = Assert.IsType<ObjectResult>(controller.Error());
        Assert.Equal(500, result.StatusCode);
    }

    [Fact]
    public async Task NoteEndpointsCallService()
    {
        var service = new Mock<IAzureTableStorageService<Note>>();
        var note = new Note { PartitionKey = "p", RowKey = "r" };
        service.Setup(x => x.GetAsync("p", "r")).ReturnsAsync(note);
        var controller = new NoteController(service.Object);

        Assert.Equal(true, Assert.IsType<OkObjectResult>(await controller.CreateTable()).Value);
        Assert.Equal(true, Assert.IsType<OkObjectResult>(await controller.UpsertNote(note)).Value);
        Assert.Same(note, Assert.IsType<OkObjectResult>(await controller.Get("p", "r")).Value);

        service.Verify(x => x.CreateTableAsync(), Times.Once);
        service.Verify(x => x.UpsertAsync(note), Times.Once);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ServiceBusSendMessage(bool success)
    {
        var service = new Mock<IAzureQueueServices>();
        service.Setup(x => x.SendMessage("hi")).ReturnsAsync(success);
        var result = await new ServiceBusSenderController().SendMessage(service.Object, new MessageData { Message = "hi" });
        Assert.Equal(success, result.Value.IsSuccess);
        Assert.Equal("hi", result.Value.YourMessage);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ServiceBusSendTopic(bool success)
    {
        var service = new Mock<ITopicServices>();
        service.Setup(x => x.SendTopic("hi")).ReturnsAsync(success);
        var result = await new ServiceBusSenderController().SendTopic(service.Object, new MessageData { Message = "hi" });
        Assert.Equal(success, result.Value.IsSuccess);
        Assert.Equal("hi", result.Value.YourMessage);
    }

    [Fact]
    public void StorageQueueSendMessage()
    {
        var service = new Mock<IAzureStorageQueueService>();
        service.Setup(x => x.SendMessage("hi")).Returns(true);
        var result = new StorageQueueController(service.Object).SendMessage(new MessageData { Message = "hi" });
        Assert.True(result.Value.IsSuccess);
        Assert.Equal("hi", result.Value.YourMessage);
    }

    [Theory]
    [InlineData("msg", true)]
    [InlineData(null, false)]
    public void StorageQueueReceiveMessage(string message, bool success)
    {
        var service = new Mock<IAzureStorageQueueService>();
        service.Setup(x => x.ReceiveMessage()).Returns(message);
        var result = new StorageQueueController(service.Object).GetLatestMessage();
        Assert.Equal(success, result.Value.IsSuccess);
        Assert.Equal(message, result.Value.YourMessage);
    }
}
