namespace GarlandModel;

public enum GarlandOrder
{
    Repeating,
    Random
}

public sealed class GarlandGenerator(BulbFactory factory)
{
    public IReadOnlyList<BulbPlacement> Generate(int count, GarlandOrder order)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);
        if (order is not (GarlandOrder.Repeating or GarlandOrder.Random))
            throw new ArgumentOutOfRangeException(nameof(order));

        var placements = new BulbPlacement[count];
        for (int index = 0; index < placements.Length; index++)
        {
            int styleIndex = order == GarlandOrder.Random
                ? Random.Shared.Next(factory.Styles.Count)
                : index % factory.Styles.Count;
            BulbKind kind = factory.Styles[styleIndex].Kind;
            placements[index] = new BulbPlacement(index + 1, factory.Get(kind));
        }

        return Array.AsReadOnly(placements);
    }
}
