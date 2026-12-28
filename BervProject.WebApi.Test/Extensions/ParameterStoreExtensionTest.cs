namespace BervProject.WebApi.Test.Extensions;

using System;
using System.Collections.Generic;
using System.Linq;
using Amazon.Extensions.Configuration.SystemsManager;
using BervProject.WebApi.Boilerplate.ConfigModel;
using BervProject.WebApi.Boilerplate.Extensions;
using Microsoft.Extensions.Configuration;
using Xunit;

public class ParameterStoreExtensionTest
{
    [Fact]
    public void BindsParameterStoreSection()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                ["AWS:ParameterStore:Path"] = "/boilerplate/",
                ["AWS:ParameterStore:ReloadAfterMinutes"] = "5"
            })
            .Build();
        var settings = config.GetSection("AWS").Get<AwsConfiguration>();
        Assert.Equal("/boilerplate/", settings.ParameterStore.Path);
        Assert.True(settings.ParameterStore.Optional);
        Assert.Equal(5, settings.ParameterStore.ReloadAfterMinutes);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void DoesNothingWhenPathIsBlank(string path)
    {
        var builder = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string> { ["AWS:ParameterStore:Path"] = path });
        var before = builder.Sources.Count;

        builder.AddAwsParameterStore();

        Assert.Equal(before, builder.Sources.Count);
    }

    [Fact]
    public void AddsSystemsManagerSourceWhenPathIsSet()
    {
        var builder = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                ["AWS:ParameterStore:Path"] = "/boilerplate/",
                ["AWS:ParameterStore:Optional"] = "false",
                ["AWS:ParameterStore:ReloadAfterMinutes"] = "10"
            });
        var before = builder.Sources.Count;

        builder.AddAwsParameterStore();

        Assert.Equal(before + 1, builder.Sources.Count);
        var source = Assert.IsType<SystemsManagerConfigurationSource>(builder.Sources.Last());
        Assert.Equal("/boilerplate/", source.Path);
        Assert.False(source.Optional);
        Assert.Equal(TimeSpan.FromMinutes(10), source.ReloadAfter);
    }
}
