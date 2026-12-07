namespace GarlandModel;

public sealed class BulbFactory
{
    private readonly IReadOnlyDictionary<BulbKind, BulbStyle> styles = new Dictionary<BulbKind, BulbStyle>
    {
        [BulbKind.Amber] = new(BulbKind.Amber, "Бурштинова", 0xFFD16E),
        [BulbKind.Coral] = new(BulbKind.Coral, "Коралова", 0xFF8C8C),
        [BulbKind.Mint] = new(BulbKind.Mint, "М’ятна", 0x69E2AD),
        [BulbKind.Blue] = new(BulbKind.Blue, "Блакитна", 0x75BDFF)
    };

    public IReadOnlyList<BulbStyle> Styles { get; }

    public BulbFactory() => Styles = Array.AsReadOnly(styles.Values.ToArray());

    public BulbStyle Get(BulbKind kind) => styles[kind];
}
