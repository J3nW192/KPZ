namespace FlashlightBuilder;

public abstract class ConfiguredFlashlightBuilder : IFlashlightBuilder
{
    private readonly (string Name, string Body, string Light, string Power, string Switch) configuration;

    protected ConfiguredFlashlightBuilder(string name, string body, string light, string power, string control)
    {
        configuration = (name, body, light, power, control);
    }

    public FlashlightParts Preview { get; private set; } = new(null, null, null, null);

    public void AddBody() => Preview = Preview with { Body = configuration.Body };
    public void AddLight() => Preview = Preview with { Light = configuration.Light };
    public void AddPower() => Preview = Preview with { Power = configuration.Power };
    public void AddSwitch() => Preview = Preview with { Switch = configuration.Switch };

    public Flashlight Build()
    {
        if (Preview is not { Body: string body, Light: string light, Power: string power, Switch: string control })
            throw new InvalidOperationException("Спочатку встановіть усі деталі.");

        return new Flashlight(configuration.Name, body, light, power, control);
    }
}
