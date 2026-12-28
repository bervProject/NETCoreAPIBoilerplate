namespace BervProject.WebApi.Boilerplate.ConfigModel;

/// <summary>
/// AWS Config
/// </summary>
public class AwsConfiguration
{
    /// <summary>
    /// Email
    /// </summary>
    public AwsEmailConfiguration Email { get; set; }
    /// <summary>
    /// Dynamo
    /// </summary>
    public AwsDynamoConfiguration Dynamo { get; set; }
    /// <summary>
    /// Parameter Store
    /// </summary>
    public AwsParameterStoreConfiguration ParameterStore { get; set; }
}

/// <summary>
/// AWS Parameter Store (Systems Manager) Config
/// </summary>
public class AwsParameterStoreConfiguration
{
    /// <summary>
    /// Parameter path prefix, e.g. /boilerplate/. Parameter Store is disabled when empty.
    /// </summary>
    public string Path { get; set; }
    /// <summary>
    /// Do not fail startup when the parameters cannot be loaded
    /// </summary>
    public bool Optional { get; set; } = true;
    /// <summary>
    /// Reload parameters every N minutes. Disabled when not set.
    /// </summary>
    public int? ReloadAfterMinutes { get; set; }
}

/// <summary>
/// AWS Dynamo Config
/// </summary>
public class AwsDynamoConfiguration
{
    /// <summary>
    /// Location
    /// </summary>
    public string Location { get; set; }
}

/// <summary>
/// AWS Email Config
/// </summary>
public class AwsEmailConfiguration
{
    /// <summary>
    /// Location
    /// </summary>
    public string Location { get; set; }
}