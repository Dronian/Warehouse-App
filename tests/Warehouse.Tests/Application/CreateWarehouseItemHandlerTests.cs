using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using NUnit.Framework;
using Warehouse.Application.Features.Items.Commands.CreateWarehouseItem;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Repositories;

namespace Warehouse.Tests.Application;

[TestFixture]
public class CreateWarehouseItemHandlerTests
{
    private Mock<IWarehouseItemRepository> _mockRepository;
    private CreateWarehouseItemHandler _handler;

    [SetUp]
    public void SetUp()
    {
        _mockRepository = new Mock<IWarehouseItemRepository>();
        _handler = new CreateWarehouseItemHandler(_mockRepository.Object);
    }

    [Test]
    public async Task Handle_ValidCommand_CallsRepositoryAddAndReturnsId()
    {
        // Arrange
        var command = new CreateWarehouseItemCommand("Тестовый товар", "TEST-001", "шт", 150.00m);

        // Act
        var resultId = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultId.Should().NotBeEmpty();

        _mockRepository.Verify(r => r.AddAsync(
            It.Is<WarehouseItem>(item =>
                item.Name == command.Name &&
                item.Sku == command.Sku.ToUpperInvariant() &&
                item.Price == command.Price),
            It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public void Handle_NullRepository_ThrowsArgumentNullException()
    {
        // Arrange & Act & Assert
        var act = () => new CreateWarehouseItemHandler(null!);
        
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("repository");
    }
}
