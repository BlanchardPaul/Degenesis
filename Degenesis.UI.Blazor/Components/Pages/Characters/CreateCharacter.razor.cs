using Degenesis.Shared.DTOs;
using Degenesis.Shared.DTOs.Burns;
using Degenesis.Shared.DTOs.Characters.CRUD;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace Degenesis.UI.Blazor.Components.Pages.Characters;

public partial class CreateCharacter
{
    [Parameter] public Guid IdRoom { get; set; }

    private int _step = 0;
    private bool _saving = false;

    private CharacterCreateDto Character = new();
    private CultureDto SelectedCulture = new();
    private CultDto SelectedCult = new();
    private ConceptDto selectedConcept = new();

    private List<CultDto> AvailableCults = [];
    private List<CultureDto> Cultures = [];
    private List<ConceptDto> Concepts = [];
    private List<AttributeDto> Attributes = [];
    private List<SkillDto> Skills = [];
    private List<CharacterAttributeDto> CharacterAttributes = [];
    private List<CharacterSkillDto> CharacterSkills = [];
    private List<CharacterBackgroundDto> CharacterBackgrounds = [];
    private List<BackgroundDto> Backgrounds = [];
    private List<RankDto> SortedRanks = [];
    private List<RankDto> Ranks = [];
    private List<PotentialDto> Potentials = [];
    private List<PotentialDto> SortedPotentials = [];

    private CharacterBasicInfoStep _basicInfoStep = default!;
    private CharacterStatsStep _characterStatsStep = default!;
    private CharacterRankStep _rankStep = default!;
    private CharacterPotentialStep _potentialStep = default!;
    private CharacterBackgroundStep _characterBackgroundStep = default!;

    protected override async Task OnAuthenticatedInitializedAsync()
    {
        Character.IdRoom = IdRoom;
        var resultCulture = await Client!.GetFromJsonAsync<Result<List<CultureDto>>>($"/cultures?roomId={IdRoom}") ?? new Result<List<CultureDto>> { IsError = true, Error = "Unknown error" };
        if (resultCulture.IsError)
        {
            Snackbar.Add("Error loading Cultures: " + resultCulture.Error);
            Cultures = [];
        }
        else
            Cultures = resultCulture.Value ?? [];

        var resultConcept = await Client!.GetFromJsonAsync<Result<List<ConceptDto>>>($"/concepts?roomId={IdRoom}") ?? new Result<List<ConceptDto>> { IsError = true, Error = "Unknown error" };
        if (resultConcept.IsError)
        {
            Snackbar.Add("Error loading Concepts: " + resultConcept.Error);
            Concepts = [];
        }
        else
            Concepts = resultConcept.Value ?? [];

        var resultAttribute = await Client!.GetFromJsonAsync<Result<List<AttributeDto>>>($"/attributes?roomId={IdRoom}") ?? new Result<List<AttributeDto>> { IsError = true, Error = "Unknown error" };
        if (resultAttribute.IsError)
        {
            Snackbar.Add("Error loading Attributes: " + resultAttribute.Error);
            Attributes = [];
        }
        else
            Attributes = resultAttribute.Value ?? [];

        var resultSkill = await Client!.GetFromJsonAsync<Result<List<SkillDto>>>($"/skills?roomId={IdRoom}") ?? new Result<List<SkillDto>> { IsError = true, Error = "Unknown error" };
        if (resultSkill.IsError)
        {
            Snackbar.Add("Error loading Skills: " + resultSkill.Error);
            Skills = [];
        }
        else
            Skills = resultSkill.Value ?? [];

        var resultBackground = await Client!.GetFromJsonAsync<Result<List<BackgroundDto>>>($"/backgrounds?roomId={IdRoom}") ?? new Result<List<BackgroundDto>> { IsError = true, Error = "Unknown error" };
        if (resultBackground.IsError)
        {
            Snackbar.Add("Error loading Backgrounds: " + resultBackground.Error);
            Backgrounds = [];
        }
        else
            Backgrounds = resultBackground.Value ?? [];

        var resultRank = await Client!.GetFromJsonAsync<Result<List<RankDto>>>($"/ranks?roomId={IdRoom}") ?? new Result<List<RankDto>> { IsError = true, Error = "Unknown error" };
        if (resultRank.IsError)
        {
            Snackbar.Add("Error loading Ranks: " + resultRank.Error);
            Ranks = [];
        }
        else
            Ranks = resultRank.Value ?? [];

        var resultPotential = await Client!.GetFromJsonAsync<Result<List<PotentialDto>>>($"/potentials?roomId={IdRoom}") ?? new Result<List<PotentialDto>> { IsError = true, Error = "Unknown error" };
        if (resultPotential.IsError)
        {
            Snackbar.Add("Error loading Potentials: " + resultPotential.Error);
            Potentials = [];
        }
        else
            Potentials = resultPotential.Value ?? [];
    }

    // Those are step 1 logic but it's here because we need some of the step 1 DTOs in step 2
    private Task OnCultureChanged(Guid selectedCultureId)
    {
        Character.CultureId = selectedCultureId;
        SelectedCulture = Cultures.FirstOrDefault(c => c.Id == selectedCultureId) ?? new();

        AvailableCults = SelectedCulture.AvailableCults ?? [];
        Character.CultId = Guid.Empty;
        return Task.CompletedTask;
    }

    private Task OnCultChanged(Guid selectedCultId)
    {
        Character.CultId = selectedCultId;
        SelectedCult = AvailableCults.FirstOrDefault(c => c.Id == selectedCultId) ?? new();
        SortedRanks = [.. Ranks.Where(r => r.CultId == Character.CultId)];
        SortedPotentials = [.. Potentials.Where(p => p.CultId == Character.CultId || p.CultId is null)];
        Character.RankId = Guid.Empty;
        return Task.CompletedTask;
    }

    private Task OnConceptChanged(Guid selectedConceptId)
    {
        Character.ConceptId = selectedConceptId;
        selectedConcept = Concepts.FirstOrDefault(c => c.Id == selectedConceptId) ?? new();
        return Task.CompletedTask;
    }

    // OnPreviewInteraction intercepts preview actions (Complete, Activate, ...)
    private async Task OnPreviewInteraction(StepperInteractionEventArgs arg)
    {
        // When user clicks the "Complete" button, arg.Action == StepAction.Complete
        if (arg.Action == StepAction.Complete)
        {
            // If the user completes the final step, save the character
            if (arg.StepIndex == 5)
            {
                // Prevent double submission
                if (_saving)
                {
                    arg.Cancel = true;
                    return;
                }

                _saving = true;
                try
                {
                    var success = await SaveCharacterAsync();
                    if (!success)
                    {
                        // cancel stepper action so user remains on finish step
                        arg.Cancel = true;
                    }
                }
                finally
                {
                    _saving = false;
                }
            }
        }
    }

    private async Task<bool> SaveCharacterAsync()
    {
        try
        {
            var response = await Client!.PostAsJsonAsync($"/characters?roomId={Character.IdRoom}", Character);
            if (!response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<Result<object>>();
                Snackbar.Add(result?.Error ?? "Unknown error", Severity.Error);
                return false;
            }
            else
            {
                Snackbar.Add("Character successfully created!", Severity.Success);
                Navigation.NavigateTo("/rooms");
                return true;
            }
        }
        catch (Exception ex)
        {
            Snackbar.Add($"Error while saving character: {ex.Message}", Severity.Error);
            return false;
        }
    }

    // Forms validation logic is in their respective .razor.cs, here we call them to allow
    // the next step access
    #region steps validation
    private async Task ValidateStepBasic()
    {
        if (await _basicInfoStep.ValidateFormAsync())
            _step = 1;
    }

    private async Task ValidateStepStats()
    {
        if (await _characterStatsStep.ValidateFormAsync())
        {
            // Retrieve attributes and skills from step 2 if valid
            Character.Attributes = _characterStatsStep.CharacterAttributes;
            Character.Skills = _characterStatsStep.CharacterSkills;
            Character.MaxEgo = _characterStatsStep.MaxEgo;
            Character.MaxSporeInfestation = _characterStatsStep.MaxSporeInfestation;
            Character.MaxFleshWounds = _characterStatsStep.MaxFleshWounds;
            Character.MaxTrauma = _characterStatsStep.MaxTrauma;
            _step = 2;
        }
    }

    private async Task ValidateStepBackgrounds()
    {
        if (await _characterBackgroundStep.ValidateFormAsync())
        {
            Character.Backgrounds = _characterBackgroundStep.CharacterBackgrounds;
            _step = 3;
        }
    }

    private async Task ValidateStepRank()
    {
        if (await _rankStep.ValidateFormAsync())
        {
            _step = 4;
        }
    }

    private async Task ValidateStepPotential()
    {
        if (await _potentialStep.ValidateFormAsync())
        {
            _step = 5;
        }
    }
    #endregion
}
