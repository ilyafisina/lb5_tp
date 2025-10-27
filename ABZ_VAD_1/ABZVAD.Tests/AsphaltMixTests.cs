using NUnit.Framework;
using ABZVAD.Core;

namespace ABZVAD.Tests;

[TestFixture]
public class AsphaltMixTests
{
    private AsphaltMix mix;

    [SetUp]
    public void Setup()
    {
        mix = new AsphaltMix();
    }

    [Test]
    public void CalculateBatchCost_WithStandardComponents_ReturnsCorrectValue()
    {
        // Arrange
        mix.AddComponent("Щебень", 1000, 1200);    // 1200 руб/т * 1т = 1200 руб
        mix.AddComponent("Битум", 50, 45000);      // 45000 руб/т * 0.05т = 2250 руб
        mix.AddComponent("Песок", 500, 900);       // 900 руб/т * 0.5т = 450 руб

        // Act
        var cost = mix.CalculateBatchCost();

        // Assert
        Assert.That(cost, Is.EqualTo(3900).Within(0.01), 
            "Стоимость смеси должна быть равна сумме стоимостей всех компонентов");
    }

    [Test]
    public void CalculateBatchCost_WithNoComponents_ReturnsZero()
    {
        // Act
        var cost = mix.CalculateBatchCost();

        // Assert
        Assert.That(cost, Is.EqualTo(0), 
            "Стоимость пустой смеси должна быть равна 0");
    }

    [Test]
    public void CalculateBatchCost_WithSingleComponent_ReturnsCorrectValue()
    {
        // Arrange
        mix.AddComponent("Щебень", 2000, 1000);    // 1000 руб/т * 2т = 2000 руб

        // Act
        var cost = mix.CalculateBatchCost();

        // Assert
        Assert.That(cost, Is.EqualTo(2000).Within(0.01),
            "Стоимость смеси с одним компонентом должна быть равна стоимости этого компонента");
    }

    [Test]
    public void AddComponent_WithValidParameters_AddsToMix()
    {
        // Arrange & Act
        mix.AddComponent("Щебень", 1000, 1200);
        var cost = mix.CalculateBatchCost();

        // Assert
        Assert.That(cost, Is.EqualTo(1200).Within(0.01),
            "Компонент должен быть успешно добавлен в смесь");
    }
}
