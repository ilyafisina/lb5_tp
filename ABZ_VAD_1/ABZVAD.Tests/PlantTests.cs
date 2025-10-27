using NUnit.Framework;
using ABZVAD.Core;

namespace ABZVAD.Tests;

[TestFixture]
public class PlantTests
{
    [Test]
    public void GenerateReport_ShouldContainTotalProduced()
    {
        var plant = new Plant();
        plant.RecordBatch("Асфальтобетон", 2000);
        plant.RecordBatch("Асфальтобетон", 3000);

        string report = plant.GenerateReport();

        StringAssert.Contains("Итого: 5000 кг", report);
    }
}
