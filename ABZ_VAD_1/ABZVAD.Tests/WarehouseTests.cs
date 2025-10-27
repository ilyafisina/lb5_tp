using NUnit.Framework;
using ABZVAD.Core;

namespace ABZVAD.Tests;

[TestFixture]
public class WarehouseTests
{
    [Test]
    public void IsMaterialAvailable_ShouldReturnTrueIfEnough()
    {
        var storage = new Warehouse();
        storage.AddMaterial("Битум", 2000);

        bool result = storage.IsMaterialAvailable("Битум", 1500);

        Assert.IsTrue(result);
    }
}
