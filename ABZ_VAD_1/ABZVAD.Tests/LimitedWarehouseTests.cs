using NUnit.Framework;
using ABZVAD.Core;

namespace ABZVAD.Tests;

[TestFixture]
public class LimitedWarehouseTests
{
    [Test]
    public void AddMaterial_ShouldThrowIfExceedsLimit()
    {
        var storage = new LimitedWarehouse(5000);

        storage.AddMaterial("Битум", 3000);

        Assert.Throws<InvalidOperationException>(() =>
            storage.AddMaterial("Битум", 2500));
    }
}
