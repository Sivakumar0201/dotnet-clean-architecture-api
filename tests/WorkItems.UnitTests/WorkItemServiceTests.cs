using Xunit;
using Moq;
using WorkItems.Application.Abstractions;
using WorkItems.Application.Contracts;
using WorkItems.Application.Services;
using WorkItems.Domain.Entities;

namespace WorkItems.UnitTests;

public sealed class WorkItemServiceTests
{
    [Fact]
    public async Task CreateAsync_PersistsAndReturnsWorkItem()
    {
        var repository = new Mock<IWorkItemRepository>();
        repository.Setup(x => x.AddAsync(It.IsAny<WorkItem>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        repository.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var service = new WorkItemService(repository.Object);
        var result = await service.CreateAsync(
            new CreateWorkItemRequest("Architecture review", "Review service boundaries"),
            CancellationToken.None);

        Assert.Equal("Architecture review", result.Title);
        Assert.False(result.IsCompleted);
        repository.Verify(x => x.AddAsync(It.IsAny<WorkItem>(), It.IsAny<CancellationToken>()), Times.Once);
        repository.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNullWhenMissing()
    {
        var repository = new Mock<IWorkItemRepository>();
        repository.Setup(x => x.GetByIdAsync(404, It.IsAny<CancellationToken>()))
            .ReturnsAsync((WorkItem?)null);

        var service = new WorkItemService(repository.Object);
        var result = await service.GetByIdAsync(404, CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public void WorkItem_RejectsBlankTitle()
    {
        Assert.Throws<ArgumentException>(() => new WorkItem("  ", null));
    }
}
