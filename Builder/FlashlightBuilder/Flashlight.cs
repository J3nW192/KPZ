namespace FlashlightBuilder;

public sealed record FlashlightParts(string? Body, string? Light, string? Power, string? Switch);

public sealed record Flashlight(string Name, string Body, string Light, string Power, string Switch)
    : IPrototype<Flashlight>
{
    // A record copy has its own identity. Its string properties are immutable.
    Flashlight IPrototype<Flashlight>.Clone() => this with { };
}
