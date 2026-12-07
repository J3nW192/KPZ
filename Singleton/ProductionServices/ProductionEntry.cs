namespace ProductionServices;

public sealed record ProductionEntry(long Id, DateOnly Date, string Product, int Quantity);
