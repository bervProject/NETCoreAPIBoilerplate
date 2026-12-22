namespace BervProject.WebApi.Test.Extensions;
using System.Collections.Generic;
using System.Linq;
using Amazon.DynamoDBv2;
using Amazon.S3;
using Amazon.SimpleEmail;
using BervProject.WebApi.Boilerplate.Entities;
using BervProject.WebApi.Boilerplate.Extensions;
using BervProject.WebApi.Boilerplate.Services;
using BervProject.WebApi.Boilerplate.Services.AWS;
using BervProject.WebApi.Boilerplate.Services.Azure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
public class SetupExtensionsTest
{
    [Fact]
    public void SetupAwsRegistersServices()
    {
        var services = new ServiceCollection();
        services.SetupAws();
        AssertRegistered<IAmazonS3>(services);
        AssertRegistered<IAmazonDynamoDB>(services);
        AssertRegistered<IAmazonSimpleEmailService>(services);
        AssertRegistered<IEmailService>(services);
        AssertRegistered<IDynamoDbServices>(services);
        AssertRegistered<IAwsS3Service>(services);
    }
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SetupAzureRegistersServices(bool withServiceBus)
    {
        var config = new ConfigurationManager();
        var values = new Dictionary<string, string>
        {
            ["ConnectionStrings:AzureStorageBlob"] = "UseDevelopmentStorage=true",
            ["ConnectionStrings:AzureStorageQueue"] = "UseDevelopmentStorage=true",
            ["ConnectionStrings:AzureStorageTable"] = "UseDevelopmentStorage=true"
        };
        if (withServiceBus)
        {
            values["ConnectionStrings:AzureServiceBus"] = "Endpoint=sb://test.servicebus.windows.net/;SharedAccessKeyName=a;SharedAccessKey=b";
        }
        config.AddInMemoryCollection(values);
        var services = new ServiceCollection();
        services.SetupAzure(config);
        AssertRegistered<IAzureQueueServices>(services);
        AssertRegistered<ITopicServices>(services);
        AssertRegistered<IAzureStorageQueueService>(services);
        AssertRegistered<IBlobService>(services);
        AssertRegistered<IAzureTableStorageService<Note>>(services);
        AssertRegistered<IServiceBusQueueConsumer>(services);
        AssertRegistered<IServiceBusTopicSubscription>(services);
        AssertRegistered<IProcessData>(services);
    }
    private static void AssertRegistered<T>(IServiceCollection services)
    {
        Assert.Contains(services, d => d.ServiceType == typeof(T));
    }
}
