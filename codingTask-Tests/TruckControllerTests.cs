using codingTask.Controllers;
using codingTask.DTO;
using codingTask.Models;
using codingTask.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Logging;
using Moq;

namespace codingTask_Tests;

public class TruckControllerTests
{
    private Mock<IService<TruckDTO, Truck>> _service;

    private Mock<ILogger<TruckController>> _logger;

    private TruckController _controller;

    private TruckDTO _truck = new TruckDTO
    {
        Id = "truck1",
        Name = "Mack #1",
        Description = "This is a Mack truck",
        Status = codingTask.Enums.TruckStatus.OutOfService
    };

    private TruckDTO _truck2 = new TruckDTO
    {
        Id = "truck2",
        Name = "Kenworth #1",
        Description = "This is a Kenworth truck",
        Status = codingTask.Enums.TruckStatus.OutOfService
    };


    [SetUp]
    public void Setup()
    {
        _service = new();

        _logger = new();

        _controller = new(_service.Object, _logger.Object);
    }

    [Test]
    public async Task ShouldReturnAllITems()
    {
        _service
        .Setup(x => x.GetListAsync(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .Returns(ValueTask.FromResult(new List<TruckDTO> { _truck, _truck2 }.AsEnumerable()));

        var lst = await _controller.GetListAsync();

        Assert.That(lst, Is.Not.Null);
        Assert.That(lst.Count(), Is.EqualTo(2));
    }

    [Test]
    public async Task ShouldReturnItemById()
    {
        _service
            .Setup(x => x.GetByIdAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns(ValueTask.FromResult<TruckDTO?>(_truck));

        var item = await _controller.GetByIdAsync("truck1");

        Assert.That(item, Is.Not.Null);
        Assert.That(item.Result, Is.TypeOf<Ok<TruckDTO?>>());
        Assert.That((item.Result as Ok<TruckDTO>).StatusCode, Is.EqualTo(StatusCodes.Status200OK));
        Assert.That((item.Result as Ok<TruckDTO>).Value, Is.EqualTo(_truck));
    }

    [Test]
    public async Task ShouldAddNewItem()
    {
        _service
            .Setup(x => x.CreateAsync(It.IsAny<TruckDTO>(), It.IsAny<CancellationToken>()))
            .Returns(ValueTask.FromResult(true));

        var created = await _controller.PostAsync(_truck);

        Assert.That(created, Is.Not.Null);
        Assert.That(created.Result, Is.TypeOf<Created>());
        Assert.That((created.Result as Created).StatusCode, Is.EqualTo(StatusCodes.Status201Created));
    }

    [Test]
    public async Task ShouldUpdateExistingItem()
    {
        _service
            .Setup(x => x.UpdateAsync(It.IsAny<TruckDTO>(), It.IsAny<CancellationToken>()))
            .Returns(ValueTask.FromResult(true));
        _service
            .Setup(x => x.GetByIdAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns(ValueTask.FromResult<TruckDTO?>(_truck));

        var updated = await _controller.PutAsync(_truck.Id, _truck);

        Assert.That(updated, Is.Not.Null);
        Assert.That(updated.Result, Is.TypeOf<NoContent>());
        Assert.That((updated.Result as NoContent).StatusCode, Is.EqualTo(StatusCodes.Status204NoContent));
    }

    [Test]
    public async Task ShouldDeleteExistingItem()
    {
        _service
            .Setup(x => x.DeleteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns(ValueTask.FromResult(true));

        var deleted = await _controller.DeleteAsync("truck1");

        Assert.That(deleted, Is.Not.Null);
        Assert.That(deleted.Result, Is.TypeOf<NoContent>());
        Assert.That((deleted.Result as NoContent).StatusCode, Is.EqualTo(StatusCodes.Status204NoContent));
    }
}
