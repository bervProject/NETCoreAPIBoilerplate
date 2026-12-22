namespace BervProject.WebApi.Test.Entities;
using System;
using System.Collections.Generic;
using BervProject.WebApi.Boilerplate.ConfigModel;
using BervProject.WebApi.Boilerplate.Entities;
using BervProject.WebApi.Boilerplate.EntityFramework;
using BervProject.WebApi.Boilerplate.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;
public class ModelsTest
{
    [Fact]
    public void NoteProperties()
    {
        var now = DateTimeOffset.UtcNow;
        var note = new Note
        {
            PartitionKey = "p",
            RowKey = "r",
            Title = "t",
            Message = "m",
            Timestamp = now,
            ETag = new global::Azure.ETag("e")
        };
        Assert.Equal("p", note.PartitionKey);
        Assert.Equal("r", note.RowKey);
        Assert.Equal("t", note.Title);
        Assert.Equal("m", note.Message);
        Assert.Equal(now, note.Timestamp);
        Assert.Equal(new global::Azure.ETag("e"), note.ETag);
    }
    [Fact]
    public void BookAndPublisherProperties()
    {
        var id = Guid.NewGuid();
        var publisher = new Publisher { Id = id, Name = "pub", Books = new List<Book>() };
        var book = new Book { Id = id, Name = "book", Publisher = publisher };
        publisher.Books.Add(book);
        Assert.Equal(id, book.Id);
        Assert.Equal("book", book.Name);
        Assert.Same(publisher, book.Publisher);
        Assert.Equal("pub", publisher.Name);
        Assert.Single(publisher.Books);
        Assert.Equal(id, publisher.Id);
    }
    [Fact]
    public void AwsConfigurationProperties()
    {
        var config = new AwsConfiguration
        {
            Email = new AwsEmailConfiguration { Location = "e" },
            Dynamo = new AwsDynamoConfiguration { Location = "d" }
        };
        Assert.Equal("e", config.Email.Location);
        Assert.Equal("d", config.Dynamo.Location);
    }
    [Fact]
    public void WeatherForecastFahrenheit()
    {
        var date = DateTime.Today;
        var forecast = new WeatherForecast { Date = date, TemperatureC = 0, Summary = "Hot" };
        Assert.Equal(date, forecast.Date);
        Assert.Equal("Hot", forecast.Summary);
        Assert.Equal(32, forecast.TemperatureF);
    }
    [Fact]
    public void DbContextBuildsModelWithRelationship()
    {
        var options = new DbContextOptionsBuilder<BoilerplateDbContext>()
            .UseNpgsql("Host=localhost;Database=test;Username=u;Password=p")
            .Options;
        using var context = new BoilerplateDbContext(options);
        var bookEntity = context.Model.FindEntityType(typeof(Book));
        Assert.NotNull(bookEntity);
        Assert.NotNull(context.Model.FindEntityType(typeof(Publisher)));
        Assert.Single(bookEntity.GetForeignKeys());
        Assert.NotNull(context.Books);
        Assert.NotNull(context.Publishers);
    }
}

