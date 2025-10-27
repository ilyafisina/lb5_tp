using NUnit.Framework;
using ABZVAD.Core;

namespace ABZVAD.Tests;

[TestFixture]
public class PlantTests
{
    private Plant plant;

    [SetUp]
    public void Setup()
    {
        plant = new Plant();
    }

    [Test]
    public void GenerateReport_WithMultipleBatches_ContainsCorrectTotal()
    {
        // Arrange
        plant.RecordBatch("Асфальтобетон", 2000);
        plant.RecordBatch("Асфальтобетон", 3000);

        // Act
        string report = plant.GenerateReport();

        // Assert
        StringAssert.Contains("Итого: 5000 кг", report,
            "Отчет должен содержать правильную сумму произведенных материалов");
    }

    [Test]
    public void GenerateReport_WithNoBatches_ShowsZeroTotal()
    {
        // Act
        string report = plant.GenerateReport();

        // Assert
        StringAssert.Contains("Итого: 0 кг", report,
            "Отчет должен показывать нулевой итог при отсутствии партий");
    }

    [Test]
    public void GenerateReport_WithDifferentMaterials_ShowsSeparateEntries()
    {
        // Arrange
        plant.RecordBatch("Асфальтобетон", 2000);
        plant.RecordBatch("Щебеночно-мастичный", 3000);

        // Act
        string report = plant.GenerateReport();

        // Assert
        StringAssert.Contains("Асфальтобетон: 2000 кг", report,
            "Отчет должен содержать отдельную строку для первого материала");
        StringAssert.Contains("Щебеночно-мастичный: 3000 кг", report,
            "Отчет должен содержать отдельную строку для второго материала");
        StringAssert.Contains("Итого: 5000 кг", report,
            "Отчет должен содержать общий итог всех материалов");
    }

    [Test]
    public void RecordBatch_WithValidAmount_UpdatesTotal()
    {
        // Arrange & Act
        plant.RecordBatch("Асфальтобетон", 2000);
        string report = plant.GenerateReport();

        // Assert
        StringAssert.Contains("Асфальтобетон: 2000 кг", report,
            "Записанная партия должна корректно отображаться в отчете");
    }
}
