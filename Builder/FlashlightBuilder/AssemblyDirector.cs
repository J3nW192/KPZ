namespace FlashlightBuilder;

public sealed class AssemblyDirector
{
    private readonly IFlashlightBuilder builder;
    private readonly Action[] operations;

    public AssemblyDirector(IFlashlightBuilder builder)
    {
        this.builder = builder;
        operations = [builder.AddBody, builder.AddLight, builder.AddPower, builder.AddSwitch];
    }

    public static IReadOnlyList<string> StepNames { get; } = Array.AsReadOnly(new[]
    {
        "Встановити корпус", "Додати джерело світла", "Підключити живлення", "Встановити перемикач", "Отримати готовий ліхтар"
    });

    public int CompletedSteps { get; private set; }
    public FlashlightParts Preview => builder.Preview;
    public Flashlight? Result { get; private set; }

    public bool Advance()
    {
        if (CompletedSteps == StepNames.Count)
            return false;

        if (CompletedSteps < operations.Length)
            operations[CompletedSteps]();
        else
            Result = builder.Build();

        CompletedSteps++;
        return true;
    }
}
