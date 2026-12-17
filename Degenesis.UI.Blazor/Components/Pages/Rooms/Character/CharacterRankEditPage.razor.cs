using Degenesis.Shared.DTOs;
using Degenesis.Shared.DTOs.Characters.CRUD;
using Degenesis.Shared.DTOs.Characters.Display;
using Degenesis.UI.Blazor.Components.Pages.Characters;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace Degenesis.UI.Blazor.Components.Pages.Rooms.Character;

public partial class CharacterRankEditPage
{
    [Parameter] public Guid CharacterId { get; set; }
    [SupplyParameterFromQuery(Name = "roomId")] public Guid RoomId { get; set; }

    private CharacterDisplayDto? Character;
    private List<RankDto> Ranks = [];
    private Guid SelectedRankId;
    private bool isLoading = true;
    private bool isSaving;
    private bool saved;
    private string? loadError;

    protected override async Task OnAuthenticatedInitializedAsync()
    {
        if (RoomId == Guid.Empty)
        {
            loadError = "A valid room is required to edit this character's rank.";
            isLoading = false;
            return;
        }

        var characterResult = await Client!.GetFromJsonAsync<Result<CharacterDisplayDto>>(
            $"/characters/gm/character/{CharacterId}?roomId={RoomId}");
        if (characterResult is null || characterResult.IsError || characterResult.Value is null)
        {
            loadError = characterResult?.Error ?? "Unable to load this character.";
            isLoading = false;
            return;
        }

        Character = characterResult.Value;
        SelectedRankId = Character.Rank?.Id ?? Guid.Empty;

        var ranksResult = await Client!.GetFromJsonAsync<Result<List<RankDto>>>($"/ranks?roomId={RoomId}");
        if (ranksResult is null || ranksResult.IsError)
        {
            loadError = ranksResult?.Error ?? "Unable to load ranks.";
            isLoading = false;
            return;
        }

        Ranks = [.. (ranksResult.Value ?? []).Where(rank => rank.CultId == Character.Cult.Id)];
        isLoading = false;
    }

    private Task OnRankSelected(Guid rankId)
    {
        SelectedRankId = rankId;
        return Task.CompletedTask;
    }

    private bool IsRankDisabled(RankDto rank)
    {
        foreach (var parentId in rank.ParentRankIds)
        {
            var parent = Ranks.FirstOrDefault(candidate => candidate.Id == parentId);
            if (parent is not null && IsRankDisabled(parent))
                return true;
        }

        return rank.PrerequisiteGroups
            .Where(group => group.Conditions.Count != 0)
            .Any(group => !group.Conditions.Any(IsPrerequisiteMet));
    }

    private bool IsPrerequisiteMet(RankPrerequisiteDto prerequisite)
    {
        if (Character is null)
            return false;

        if (prerequisite.IsBackgroundPrerequisite)
        {
            var background = Character.Backgrounds.FirstOrDefault(item => item.BackgroundId == prerequisite.BackgroundRequiredId);
            return background is not null
                && prerequisite.BackgroundLevelRequired.HasValue
                && background.Level >= prerequisite.BackgroundLevelRequired.Value;
        }

        var attributeLevel = Character.Attributes.FirstOrDefault(item => item.AttributeId == prerequisite.AttributeRequiredId)?.Level ?? 0;
        var skillLevel = Character.Skills.FirstOrDefault(item => item.SkillId == prerequisite.SkillRequiredId)?.Level ?? 0;
        var sum = attributeLevel + skillLevel;

        if (prerequisite.SumRequired.HasValue)
            return sum >= prerequisite.SumRequired.Value;

        return prerequisite.SkillRequiredId.HasValue ? sum >= 1 : attributeLevel >= 1;
    }

    private async Task SaveRank()
    {
        if (Character is null || SelectedRankId == Guid.Empty || isSaving)
            return;

        isSaving = true;
        var response = await Client!.PutAsJsonAsync($"/characters/rank/?roomId={RoomId}",
            new IdGuidEditDto { Id = Character.Id, Value = SelectedRankId });

        if (!response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<Result<object>>();
            Snackbar.Add(result?.Error ?? "Unable to update rank.", Severity.Error);
            isSaving = false;
            return;
        }

        saved = true;
        Snackbar.Add("Rank updated.", Severity.Success);
        isSaving = false;
    }

    private void ClosePage() => NavigationManager.NavigateTo($"/popped-out/{CharacterId}/sheet?roomId={RoomId}");
}
