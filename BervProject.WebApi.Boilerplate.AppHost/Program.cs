var builder = DistributedApplication.CreateBuilder(args);

var cache = builder.AddRedis("cache");
var postgres = builder.AddPostgres("postgres")
    .WithEnvironment("POSTGRES_DB", "postgresdb");
var postgresdb = postgres.AddDatabase("postgresdb");
var serviceBus = builder.AddAzureServiceBus("messaging").RunAsEmulator();
var storage = builder.AddAzureStorage("storage").RunAsEmulator();
var blobs = storage.AddBlobs("blobs");
var queues = storage.AddQueues("queues");
var tables = storage.AddTables("tables");

var migration = builder.AddProject<Projects.BervProject_WebApi_Boilerplate_MigrationService>("migrations")
    .WithReference(postgresdb, connectionName: "BoilerplateConnectionString")
    .WaitFor(postgresdb)
    .WithExplicitStart();

var apiService = builder.AddProject<Projects.BervProject_WebApi_Boilerplate>("apiservice")
    .WithHttpEndpoint()
    .WithReference(cache, connectionName: "Redis")
    .WithReference(postgresdb, connectionName: "BoilerplateConnectionString")
    .WithReference(blobs, connectionName: "AzureStorageBlob")
    .WithReference(queues, connectionName: "AzureStorageQueue")
    .WithReference(tables, connectionName: "AzureStorageTable")
    .WithReference(serviceBus, connectionName: "AzureServiceBus")
    .WithEnvironment(
        "APPLICATIONINSIGHTS_CONNECTION_STRING",
        "InstrumentationKey=00000000-0000-0000-0000-000000000000")
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
    .WaitFor(cache)
    .WaitFor(postgresdb)
    .WaitFor(blobs)
    .WaitFor(queues)
    .WaitFor(tables);

// Optional: load configuration from AWS Parameter Store (disabled when the path is empty)
var parameterStorePath = builder.Configuration["AWS:ParameterStore:Path"];
if (!string.IsNullOrWhiteSpace(parameterStorePath))
{
    apiService.WithEnvironment("AWS__ParameterStore__Path", parameterStorePath);
    foreach (var name in new[] { "AWS_REGION", "AWS_PROFILE", "AWS_ACCESS_KEY_ID", "AWS_SECRET_ACCESS_KEY", "AWS_SESSION_TOKEN" })
    {
        var value = builder.Configuration[name];
        if (!string.IsNullOrWhiteSpace(value))
        {
            apiService.WithEnvironment(name, value);
        }
    }
}

builder.Build().Run();
