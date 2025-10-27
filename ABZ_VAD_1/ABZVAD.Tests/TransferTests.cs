using NUnit.Framework;
using ABZVAD.Core;

namespace ABZVAD.Tests;

[TestFixture]
public class TransferTests
{
    [Test]
    public void TransferMaterial_ShouldDecreaseSourceAndIncreaseTarget()
    {
        var siteA = new Warehouse();
        var siteB = new Warehouse();

        siteA.AddMaterial("Щебень", 10000);
        siteB.AddMaterial("Щебень", 2000);

        TransferService.Transfer(siteA, siteB, "Щебень", 3000);

        Assert.AreEqual(7000, siteA.GetMaterialAmount("Щебень"));
        Assert.AreEqual(5000, siteB.GetMaterialAmount("Щебень"));
    }
}
