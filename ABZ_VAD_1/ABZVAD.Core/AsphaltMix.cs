namespace ABZVAD.Core;

public class AsphaltMix
{
    private readonly List<(string Name, double WeightKg, double PricePerTon)> components = new();

    public void AddComponent(string name, double weightKg, double pricePerTon)
        => components.Add((name, weightKg, pricePerTon));

    public double CalculateBatchCost()
        => components.Sum(c => c.WeightKg / 1000 * c.PricePerTon);
}
