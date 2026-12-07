namespace Degenesis.UI.Blazor.Extensions;

public sealed class PublicApiAddress(Uri baseAddress)
{
    public string Root { get; } = baseAddress.GetLeftPart(UriPartial.Authority);
}
