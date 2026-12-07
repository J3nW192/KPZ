namespace FlashlightBuilder;

public sealed record FlashlightParts(string? Body, string? Light, string? Power, string? Switch);

public sealed record Flashlight(string Name, string Body, string Light, string Power, string Switch);
