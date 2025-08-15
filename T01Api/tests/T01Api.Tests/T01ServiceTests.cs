// tests/T01Api.Tests/T01ServiceTests.cs
using Moq;
using T01Api.Application.Repositories;
using T01Api.Application.Services;
using T01Api.Domain.Entities;
using Xunit;

public class T01ServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldCreateEntity()
    {
        var mockRepo = new Mock<IT01Repository>();
        var service = new T01Service(mockRepo.Object);

        var entity = await service.CreateAsync("Test Name");

        Assert.Equal("Test Name", entity.Name);
        mockRepo.Verify(r => r.AddAsync(It.IsAny<T01>()), Times.Once);
    }
}
