using Degenesis.Shared.DTOs.Characters.CRUD;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace Degenesis.UI.Blazor.Components.Pages.Characters;

public partial class CharacterBasicInfoStep
{
    private MudForm _formStepBasic = default!;
    private bool _isCultureExpanded = true;
    private bool _isCultExpanded;
    private bool _isConceptExpanded;

    [Parameter] public CharacterCreateDto Character { get; set; } = new();
    [Parameter] public List<CultureDto> Cultures { get; set; } = [];
    [Parameter] public List<CultDto> AvailableCults { get; set; } = [];
    [Parameter] public List<ConceptDto> Concepts { get; set; } = [];

    [Parameter] public EventCallback<Guid> CultureChanged { get; set; }
    [Parameter] public EventCallback<Guid> CultChanged { get; set; }
    [Parameter] public EventCallback<Guid> ConceptChanged { get; set; }

    public bool IsValid { get; private set; } = false;

    public async Task<bool> ValidateFormAsync()
    {
        await _formStepBasic.ValidateAsync();

        bool selectsValid = Character.CultureId != Guid.Empty
                            && Character.CultId != Guid.Empty
                            && Character.ConceptId != Guid.Empty;

        IsValid = _formStepBasic.IsValid && selectsValid;
        if(!IsValid)
            Snackbar.Add("Please fill in all required fields and select Culture, Cult and Concept.", Severity.Error);
        return IsValid;
    }

    private async Task HandleCultureChange(Guid selectedCultureId)
    {
        Character.CultureId = selectedCultureId;
        _isCultExpanded = true;
        await CultureChanged.InvokeAsync(selectedCultureId);
    }

    private string GetCultureStyle(CultureDto culture)
    {
        const string layoutStyle = "border:1px solid !important; box-sizing:border-box; width:calc(33.333% - 1rem); margin-left:0 !important;";
        if (culture.LogoName is null || Client?.BaseAddress is null)
            return layoutStyle;

        var apiRoot = new Uri(Client.BaseAddress, "..").GetLeftPart(UriPartial.Authority);
        var imageUrl = $"{apiRoot}/culture-images/{Uri.EscapeDataString(culture.LogoName)}";
        return $"{layoutStyle} background-image:url('{imageUrl}'); background-repeat:no-repeat; background-position:center; background-size:150px 150px;";
    }

    private async Task HandleCultChange(Guid selectedCultId)
    {
        Character.CultId = selectedCultId;
        _isConceptExpanded = true;
        await CultChanged.InvokeAsync(selectedCultId);
    }

    private string GetCultStyle(CultDto cult)
    {
        const string layoutStyle = "border:1px solid !important; box-sizing:border-box; width:calc(33.333% - 1rem); margin-left:0 !important;";
        if (cult.LogoName is null || Client?.BaseAddress is null)
            return layoutStyle;

        var apiRoot = new Uri(Client.BaseAddress, "..").GetLeftPart(UriPartial.Authority);
        var logoUrl = $"{apiRoot}/cult-logos/{Uri.EscapeDataString(cult.LogoName)}";
        return $"{layoutStyle} background-image:url('{logoUrl}'); background-repeat:no-repeat; background-position:center; background-size:150px 150px;";
    }

    private async Task HandleConceptChange(Guid selectedConceptId)
    {
        Character.ConceptId = selectedConceptId;
        await ConceptChanged.InvokeAsync(selectedConceptId);
    }

    private string GetConceptStyle(ConceptDto concept)
    {
        const string layoutStyle = "border:1px solid !important; box-sizing:border-box; width:calc(33.333% - 1rem); margin-left:0 !important;";
        if (concept.LogoName is null || Client?.BaseAddress is null)
            return layoutStyle;

        var apiRoot = new Uri(Client.BaseAddress, "..").GetLeftPart(UriPartial.Authority);
        var imageUrl = $"{apiRoot}/concept-images/{Uri.EscapeDataString(concept.LogoName)}";
        return $"{layoutStyle} background-image:url('{imageUrl}'); background-repeat:no-repeat; background-position:center; background-size:150px 150px;";
    }
}
