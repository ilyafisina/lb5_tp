namespace ABZVAD.Core;

public class Plant
{
    private readonly Dictionary<string, double> production = new();

    public void RecordBatch(string product, double weightKg)
    {
        if (production.ContainsKey(product))
            production[product] += weightKg;
        else
            production[product] = weightKg;
    }

    public string GenerateReport()
    {
        double total = production.Values.Sum();
        return $"Отчёт по выпуску продукции\nИтого: {total} кг";
    }
}
