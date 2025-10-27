namespace ABZVAD.Core;

public class LimitedWarehouse : Warehouse
{
    private readonly double limitKg;

    public LimitedWarehouse(double limitKg)
    {
        this.limitKg = limitKg;
    }

    public new void AddMaterial(string name, double amountKg)
    {
        double current = materials.Values.Sum();
        if (current + amountKg > limitKg)
            throw new InvalidOperationException("Превышен лимит хранения");
        base.AddMaterial(name, amountKg);
    }
}
