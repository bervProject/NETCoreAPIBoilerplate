namespace BervProject.WebApi.Test.Controllers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using BervProject.WebApi.Boilerplate.Controllers;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using Moq;
using Xunit;
public class WeatherForecastControllerTest
{
    private static WeatherForecastController Create()
    {
        var telemetry = new TelemetryClient(new TelemetryConfiguration { ConnectionString = "InstrumentationKey=00000000-0000-0000-0000-000000000000" });
        return new WeatherForecastController(telemetry);
    }
    [Fact]
    public void GetReturnsFiveForecasts()
    {
        var result = new List<Boilerplate.Models.WeatherForecast>(Create().Get());
        Assert.Equal(5, result.Count);
        Assert.All(result, x => Assert.False(string.IsNullOrEmpty(x.Summary)));
    }
    [Fact]
    public void GetCacheSetsValueWhenEmpty()
    {
        var cache = new Mock<IDistributedCache>();
        byte[] stored = null;
        cache.Setup(x => x.Get("MyCache")).Returns(() => stored);
        cache.Setup(x => x.Set("MyCache", It.IsAny<byte[]>(), It.IsAny<DistributedCacheEntryOptions>()))
            .Callback<string, byte[], DistributedCacheEntryOptions>((_, v, _) => stored = v);
        var result = Create().GetCache(cache.Object);
        Assert.Equal("CustomCache", result.Value);
        cache.Verify(x => x.Set("MyCache", It.IsAny<byte[]>(), It.IsAny<DistributedCacheEntryOptions>()), Times.Once);
    }
    [Fact]
    public void GetCacheReturnsExistingValue()
    {
        var cache = new Mock<IDistributedCache>();
        cache.Setup(x => x.Get("MyCache")).Returns(Encoding.UTF8.GetBytes("cached"));
        var result = Create().GetCache(cache.Object);
        Assert.Equal("cached", result.Value);
        cache.Verify(x => x.Set(It.IsAny<string>(), It.IsAny<byte[]>(), It.IsAny<DistributedCacheEntryOptions>()), Times.Never);
    }
    [Fact]
    public void TriggerExceptionThrows()
    {
        var ex = Assert.Throws<Exception>(() => Create().TriggerException());
        Assert.Equal("Unhandled Exception", ex.Message);
    }
}
