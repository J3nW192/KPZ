namespace FlashlightBuilder;

public interface IFlashlightBuilder
{
    FlashlightParts Preview { get; }
    void AddBody();
    void AddLight();
    void AddPower();
    void AddSwitch();
    Flashlight Build();
}
