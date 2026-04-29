using System;
using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using Warehouse.Domain.Entities;
using Warehouse.Domain.ValueObjects;

namespace Warehouse.Tests.Entities;

[TestFixture]
public class WarehouseItemTests
{
    [Test]
    public void Create_ValidName_SetsNameCorrectly()
    {
        // Arrange
        var expectedName = "Дрель";

        // Act
        var item = WarehouseItem.Create(expectedName, "DRL-01", UnitOfMeasure.Pieces, 100);

        // Assert
        item.Name.Should().Be(expectedName);
    }

    [Test]
    public void Create_ValidSku_SetsSkuUppercase()
    {
        // Arrange
        var sku = "drl-01";

        // Act
        var item = WarehouseItem.Create("Дрель", sku, UnitOfMeasure.Pieces, 100);

        // Assert
        item.Sku.Should().Be("DRL-01");
    }

    [Test]
    public void Create_ValidParameters_InitialStockIsZero()
    {
        // Arrange & Act
        var item = WarehouseItem.Create("Товар", "TST-01", UnitOfMeasure.Pieces, 50);

        // Assert
        item.CurrentStock.Should().Be(0);
    }

    [Test]
    public void Create_EmptyName_ThrowsArgumentException()
    {
        // Act & Assert
        var act = () => WarehouseItem.Create("", "SKU", UnitOfMeasure.Pieces, 10);
        act.Should().Throw<ArgumentException>();
    }

    [Test]
    public void AddReceipt_PositiveQuantity_IncreasesStock()
    {
        // Arrange
        var item = WarehouseItem.Create("Товар", "TST-01", UnitOfMeasure.Pieces, 50);

        // Act
        item.AddReceipt(DateTime.UtcNow, 5);

        // Assert
        item.CurrentStock.Should().Be(5);
    }

    [Test]
    public void AddShipment_ExceedsStock_ThrowsInvalidOperationException()
    {
        // Arrange
        var item = WarehouseItem.Create("Товар", "TST-01", UnitOfMeasure.Pieces, 50);
        item.AddReceipt(DateTime.UtcNow, 3);

        // Act & Assert
        var act = () => item.AddShipment(DateTime.UtcNow, 10);
        act.Should().Throw<InvalidOperationException>();
    }

    [Test]
    public void AddDisposal_FullQuantity_SetsDisposalDate()
    {
        // Arrange
        var item = WarehouseItem.Create("Товар", "TST-01", UnitOfMeasure.Pieces, 50);
        item.AddReceipt(DateTime.UtcNow, 5);
        var date = DateTime.UtcNow.AddDays(10);

        // Act
        item.AddDisposal(date, 5, "Брак");

        // Assert
        item.DisposalDate?.Date.Should().Be(date.Date);
    }
}
