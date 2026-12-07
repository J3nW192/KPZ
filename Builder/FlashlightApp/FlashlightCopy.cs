using FlashlightBuilder;

namespace FlashlightApp;

internal sealed record FlashlightCopy(int Number, int PrototypeNumber, Flashlight Item)
{
    public override string ToString() => $"Копія №{Number} · {Item.Name} · прототип №{PrototypeNumber}";
}
