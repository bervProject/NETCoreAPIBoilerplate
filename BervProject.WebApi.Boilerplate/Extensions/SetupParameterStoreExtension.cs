namespace BervProject.WebApi.Boilerplate.Extensions;

using System;
using BervProject.WebApi.Boilerplate.ConfigModel;
using Microsoft.Extensions.Configuration;

/// <summary>
/// AWS Parameter Store (Systems Manager) configuration extension
/// </summary>
public static class SetupParameterStoreExtension
{
    /// <summary>
    /// Load configuration from AWS Parameter Store when <c>AWS:ParameterStore:Path</c> is set.
    /// Parameters override values from earlier configuration sources.
    /// </summary>
    /// <param name="builder">Configuration builder</param>
    /// <returns>The same configuration builder</returns>
    public static IConfigurationBuilder AddAwsParameterStore(this IConfigurationBuilder builder)
    {
        var current = builder as IConfiguration ?? builder.Build();
        var settings = current.GetSection("AWS:ParameterStore").Get<AwsParameterStoreConfiguration>();
        if (string.IsNullOrWhiteSpace(settings?.Path))
        {
            return builder;
        }

        builder.AddSystemsManager(source =>
        {
            source.Path = settings.Path;
            source.Optional = settings.Optional;
            if (settings.ReloadAfterMinutes is > 0)
            {
                source.ReloadAfter = TimeSpan.FromMinutes(settings.ReloadAfterMinutes.Value);
            }
        });
        return builder;
    }
}
