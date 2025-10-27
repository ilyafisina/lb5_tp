using NUnit.Framework;
using ABZVAD.Core;

namespace ABZVAD.Tests;

[TestFixture]
public class WarehouseTests
{
    private Warehouse storage;
    private const string TEST_MATERIAL = "Битум";
    private const double INITIAL_AMOUNT = 2000;

    [SetUp]
    public void Setup()
    {
        storage = new Warehouse();
    }

    [Test]
    public void IsMaterialAvailable_WhenEnoughMaterial_ReturnsTrue()
    {
        // Arrange
        storage.AddMaterial(TEST_MATERIAL, INITIAL_AMOUNT);

        // Act
        bool result = storage.IsMaterialAvailable(TEST_MATERIAL, 1500);

        // Assert
        Assert.That(result, Is.True,
            "Должно возвращать true, если запрошенное количество меньше доступного");
    }

    [Test]
    public void IsMaterialAvailable_WhenNotEnoughMaterial_ReturnsFalse()
    {
        // Arrange
        storage.AddMaterial(TEST_MATERIAL, 1000);

        // Act
        bool result = storage.IsMaterialAvailable(TEST_MATERIAL, 1500);

        // Assert
        Assert.That(result, Is.False,
            "Должно возвращать false, если запрошенное количество больше доступного");
    }

    [Test]
    public void IsMaterialAvailable_WhenMaterialNotPresent_ReturnsFalse()
    {
        // Act
        bool result = storage.IsMaterialAvailable("Несуществующий", 1000);

        // Assert
        Assert.That(result, Is.False,
            "Должно возвращать false для отсутствующего материала");
    }

    [Test]
    public void AddMaterial_WhenNewMaterial_AddsCorrectAmount()
    {
        // Act
        storage.AddMaterial(TEST_MATERIAL, INITIAL_AMOUNT);

        // Assert
        Assert.That(storage.GetMaterialAmount(TEST_MATERIAL), Is.EqualTo(INITIAL_AMOUNT),
            "Новый материал должен быть добавлен с указанным количеством");
    }

    [Test]
    public void AddMaterial_WhenExistingMaterial_UpdatesTotal()
    {
        // Arrange
        storage.AddMaterial(TEST_MATERIAL, INITIAL_AMOUNT);

        // Act
        storage.AddMaterial(TEST_MATERIAL, 1000);

        // Assert
        Assert.That(storage.GetMaterialAmount(TEST_MATERIAL), Is.EqualTo(INITIAL_AMOUNT + 1000),
            "Должно правильно суммировать количество при добавлении существующего материала");
    }

    [Test]
    public void GetMaterialAmount_WhenMaterialExists_ReturnsCorrectAmount()
    {
        // Arrange
        storage.AddMaterial(TEST_MATERIAL, INITIAL_AMOUNT);

        // Act
        double amount = storage.GetMaterialAmount(TEST_MATERIAL);

        // Assert
        Assert.That(amount, Is.EqualTo(INITIAL_AMOUNT),
            "Должно возвращать точное количество материала на складе");
    }

    [Test]
    public void GetMaterialAmount_WhenMaterialNotExists_ReturnsZero()
    {
        // Act
        double amount = storage.GetMaterialAmount("Несуществующий");

        // Assert
        Assert.That(amount, Is.EqualTo(0),
            "Должно возвращать 0 для отсутствующего материала");
    }
}
