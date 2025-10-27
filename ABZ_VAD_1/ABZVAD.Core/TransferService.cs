namespace ABZVAD.Core;

public static class TransferService
{
    public static void Transfer(Warehouse from, Warehouse to, string material, double amountKg)
    {
        if (!from.IsMaterialAvailable(material, amountKg))
            throw new InvalidOperationException("Недостаточно материала на исходной площадке");

        from.AddMaterial(material, -amountKg);
        to.AddMaterial(material, amountKg);
    }
}
