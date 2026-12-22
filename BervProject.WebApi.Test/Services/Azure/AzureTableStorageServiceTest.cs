namespace BervProject.WebApi.Test.Services.Azure;
using System.Threading;
using System.Threading.Tasks;
using global::Azure;
using global::Azure.Data.Tables;
using BervProject.WebApi.Boilerplate.Entities;
using BervProject.WebApi.Boilerplate.Services.Azure;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
public class AzureTableStorageServiceTest
{
    private readonly Mock<TableServiceClient> _serviceClient = new();
    private readonly Mock<TableClient> _tableClient = new();
    private AzureTableStorageService<Note> Create()
    {
        _serviceClient.Setup(x => x.GetTableClient("Note")).Returns(_tableClient.Object);
        return new AzureTableStorageService<Note>(Mock.Of<ILogger<AzureTableStorageService<Note>>>(), _serviceClient.Object);
    }
    [Fact]
    public async Task CreateTableCallsClient()
    {
        var service = Create();
        await service.CreateTableAsync();
        _serviceClient.Verify(x => x.CreateTableIfNotExistsAsync("Note", It.IsAny<CancellationToken>()), Times.Once);
    }
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task UpsertCallsClient(bool isError)
    {
        var note = new Note { PartitionKey = "p", RowKey = "r" };
        var response = new Mock<Response>();
        response.SetupGet(x => x.IsError).Returns(isError);
        response.SetupGet(x => x.ReasonPhrase).Returns("reason");
        _tableClient.Setup(x => x.UpsertEntityAsync(note, TableUpdateMode.Merge, It.IsAny<CancellationToken>()))
            .ReturnsAsync(response.Object);
        var service = Create();
        await service.UpsertAsync(note);
        _tableClient.Verify(x => x.UpsertEntityAsync(note, TableUpdateMode.Merge, It.IsAny<CancellationToken>()), Times.Once);
    }
    [Fact]
    public async Task GetReturnsEntity()
    {
        var note = new Note { PartitionKey = "p", RowKey = "r" };
        _tableClient.Setup(x => x.GetEntityAsync<Note>("p", "r", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Response.FromValue(note, Mock.Of<Response>()));
        var service = Create();
        var result = await service.GetAsync("p", "r");
        Assert.Same(note, result);
    }
}
