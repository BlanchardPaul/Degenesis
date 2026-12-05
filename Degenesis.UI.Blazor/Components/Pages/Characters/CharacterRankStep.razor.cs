using Degenesis.Shared.DTOs.Characters.CRUD;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace Degenesis.UI.Blazor.Components.Pages.Characters;

public partial class CharacterRankStep
{
    [Parameter] public List<RankDto> Ranks { get; set; } = [];
    [Parameter] public CharacterCreateDto Character { get; set; } = new();
    private Guid SelectedRankId;

    private MudForm _formStepRank = default!;

    private Task OnRankSelected(Guid rankId)
    {
        SelectedRankId = rankId;
        Character.RankId = rankId;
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

    public bool ValidateForm()
    {
        if (Character.RankId == Guid.Empty)
        {
            Snackbar.Add("Please select a rank before continuing.", Severity.Error);
            return false;
        }
        return true;
    }

    public async Task<bool> ValidateFormAsync()
    {
        await _formStepRank.ValidateAsync();
        return ValidateForm();
    }
}
