using NUnit.Framework;
using ABZVAD.Core;

namespace ABZVAD.Tests;

[TestFixture]
public class LimitedWarehouseTests
{
    private LimitedWarehouse storage;
    private const double WAREHOUSE_LIMIT = 5000;

    [SetUp]
    public void Setup()
    {
        storage = new LimitedWarehouse(WAREHOUSE_LIMIT);
    }

    [Test]
    public void AddMaterial_WhenExceedsLimit_ThrowsException()
    {
        // Arrange
        storage.AddMaterial("Битум", 3000);

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() =>
            storage.AddMaterial("Битум", 2500),
            "Должно выбрасывать исключение при превышении лимита склада");
        
        StringAssert.Contains("превышает лимит", ex.Message,
            "Сообщение об ошибке должно указывать на превышение лимита");
    }

    [Test]
    public void AddMaterial_WhenWithinLimit_AddsSuccessfully()
    {
        // Arrange & Act
        storage.AddMaterial("Битум", 3000);
        storage.AddMaterial("Щебень", 1500);

        // Assert
        Assert.That(storage.GetMaterialAmount("Битум"), Is.EqualTo(3000),
            "Материал должен быть добавлен в указанном количестве");
        Assert.That(storage.GetMaterialAmount("Щебень"), Is.EqualTo(1500),
            "Должна быть возможность добавить несколько материалов в пределах лимита");
    }

    [Test]
    public void AddMaterial_WhenExactlyAtLimit_AddsSuccessfully()
    {
        // Arrange & Act
        storage.AddMaterial("Битум", WAREHOUSE_LIMIT);

        // Assert
        Assert.That(storage.GetMaterialAmount("Битум"), Is.EqualTo(WAREHOUSE_LIMIT),
            "Должна быть возможность добавить материал точно по лимиту");
    }

    [Test]
    public void GetMaterialAmount_WhenMaterialNotPresent_ReturnsZero()
    {
        // Act
        var amount = storage.GetMaterialAmount("Несуществующий");

        // Assert
        Assert.That(amount, Is.EqualTo(0),
            "Для отсутствующего материала должен возвращаться 0");
    }
}
