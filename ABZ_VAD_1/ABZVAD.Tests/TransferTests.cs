using NUnit.Framework;
using ABZVAD.Core;

namespace ABZVAD.Tests;

[TestFixture]
public class TransferTests
{
    private Warehouse sourceWarehouse;
    private Warehouse targetWarehouse;
    private const string TEST_MATERIAL = "Щебень";

    [SetUp]
    public void Setup()
    {
        sourceWarehouse = new Warehouse();
        targetWarehouse = new Warehouse();
    }

    [Test]
    public void Transfer_ValidAmount_UpdatesBothWarehouses()
    {
        // Arrange
        sourceWarehouse.AddMaterial(TEST_MATERIAL, 10000);
        targetWarehouse.AddMaterial(TEST_MATERIAL, 2000);

        // Act
        TransferService.Transfer(sourceWarehouse, targetWarehouse, TEST_MATERIAL, 3000);

        // Assert
        Assert.That(sourceWarehouse.GetMaterialAmount(TEST_MATERIAL), Is.EqualTo(7000),
            "Количество материала в исходном складе должно уменьшиться");
        Assert.That(targetWarehouse.GetMaterialAmount(TEST_MATERIAL), Is.EqualTo(5000),
            "Количество материала в целевом складе должно увеличиться");
    }

    [Test]
    public void Transfer_InsufficientAmount_ThrowsException()
    {
        // Arrange
        sourceWarehouse.AddMaterial(TEST_MATERIAL, 1000);

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() =>
            TransferService.Transfer(sourceWarehouse, targetWarehouse, TEST_MATERIAL, 2000),
            "Должно выбрасывать исключение при недостаточном количестве материала");

        StringAssert.Contains("недостаточно материала", ex.Message.ToLower(),
            "Сообщение об ошибке должно указывать на недостаток материала");
    }

    [Test]
    public void Transfer_ToLimitedWarehouse_RespectsLimit()
    {
        // Arrange
        var limitedWarehouse = new LimitedWarehouse(5000);
        sourceWarehouse.AddMaterial(TEST_MATERIAL, 10000);
        limitedWarehouse.AddMaterial(TEST_MATERIAL, 3000);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            TransferService.Transfer(sourceWarehouse, limitedWarehouse, TEST_MATERIAL, 3000),
            "Должно выбрасывать исключение при превышении лимита целевого склада");
    }

    [Test]
    public void Transfer_NonexistentMaterial_ThrowsException()
    {
        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            TransferService.Transfer(sourceWarehouse, targetWarehouse, "Несуществующий", 1000),
            "Должно выбрасывать исключение при попытке передать несуществующий материал");
    }
}
