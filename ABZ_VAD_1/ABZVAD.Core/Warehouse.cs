namespace ABZVAD.Core;

public class Warehouse
{
    protected readonly Dictionary<string, double> materials = new();

    public void AddMaterial(string name, double amountKg)
    {
        if (materials.ContainsKey(name))
            materials[name] += amountKg;
        else
            materials[name] = amountKg;
    }

    public bool IsMaterialAvailable(string name, double requiredKg)
        => materials.ContainsKey(name) && materials[name] >= requiredKg;

    public double GetMaterialAmount(string name)
        => materials.TryGetValue(name, out var val) ? val : 0;
}
