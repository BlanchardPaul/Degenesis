using Degenesis.Shared.DTOs;
using Degenesis.Shared.DTOs.Characters.CRUD;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace Degenesis.UI.Blazor.Components.Pages.Characters.Dashboard;

public partial class RankModal
{
    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = default!;

    [Parameter] public RankDto Rank { get; set; } = new();
    [Parameter] public List<CultDto> Cults { get; set; } = [];
    [Parameter] public List<RankPrerequisiteDto> RankPrerequisites { get; set; } = [];
    public List<RankDto>? Ranks { get; set; } = null;
    public List<RankDto> SortedRanks { get; set; } = [];
    private HashSet<Guid> SelectedPrerequisiteIds { get; set; } = [];
    private IReadOnlyCollection<Guid> SelectedParentRankIds { get; set; } = [];
    private int SelectedPrerequisiteGroupIndex { get; set; }

    protected override async Task OnAuthenticatedInitializedAsync()
    {
        var rankResult = await Client!.GetFromJsonAsync<Result<List<RankDto>>>(GetDashboardTableUrl("/ranks")) ?? new Result<List<RankDto>> { IsError = true, Error = "Unknown error" };
        if (rankResult.IsError)
        {
            Snackbar.Add($"Error loading ranks: {rankResult.Error}", Severity.Error);
            Ranks = [];
        }
        else
            Ranks = rankResult.Value ?? [];

        Rank.PrerequisiteGroups ??= [];
        Rank.ParentRankIds ??= [];
        SelectedPrerequisiteIds = [.. Rank.PrerequisiteGroups.SelectMany(group => group.Conditions).Select(condition => condition.Id)];
        SelectedParentRankIds = [.. Rank.ParentRankIds];
        SelectedPrerequisiteGroupIndex = Math.Max(0, Rank.PrerequisiteGroups.Count - 1);

        if (Rank.CultId == Guid.Empty && Cults.Count != 0)
        {
            Rank.CultId = Cults.First().Id;
        }

        SortedRanks = [.. Ranks.Where(r => r.CultId == Rank.CultId)];
    }

    private Task<IEnumerable<RankPrerequisiteDto>> SearchRankPrerequisites(string? searchText, CancellationToken cancellationToken)
    {
        IEnumerable<RankPrerequisiteDto> results = RankPrerequisites
            .Where(prerequisite => !SelectedPrerequisiteIds.Contains(prerequisite.Id));

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            results = results.Where(prerequisite =>
                GetPrerequisiteOptionLabel(prerequisite).Contains(searchText, StringComparison.OrdinalIgnoreCase));
        }

        return Task.FromResult(results);
    }

    private async Task OnPrerequisiteSelected(RankPrerequisiteDto? prerequisite)
    {
        if (prerequisite is null)
            return;

        if (Rank.PrerequisiteGroups.Count == 0)
        {
            AddPrerequisiteGroup();
        }

        var groupIndex = Math.Clamp(SelectedPrerequisiteGroupIndex, 0, Rank.PrerequisiteGroups.Count - 1);
        Rank.PrerequisiteGroups[groupIndex].Conditions.Add(prerequisite);
        SelectedPrerequisiteIds.Add(prerequisite.Id);
        await _prerequisiteAutocomplete.ClearAsync();
    }

    private void AddPrerequisiteGroup()
    {
        Rank.PrerequisiteGroups.Add(new RankPrerequisiteGroupDto { Order = Rank.PrerequisiteGroups.Count });
        SelectedPrerequisiteGroupIndex = Rank.PrerequisiteGroups.Count - 1;
    }

    private void SelectPrerequisiteGroup(int groupIndex) => SelectedPrerequisiteGroupIndex = groupIndex;

    private void RemovePrerequisiteGroup(int groupIndex)
    {
        var removedGroup = Rank.PrerequisiteGroups[groupIndex];
        foreach (var condition in removedGroup.Conditions)
        {
            SelectedPrerequisiteIds.Remove(condition.Id);
        }

        Rank.PrerequisiteGroups.RemoveAt(groupIndex);
        for (var index = 0; index < Rank.PrerequisiteGroups.Count; index++)
        {
            Rank.PrerequisiteGroups[index].Order = index;
        }

        SelectedPrerequisiteGroupIndex = Rank.PrerequisiteGroups.Count == 0
            ? 0
            : Math.Min(groupIndex, Rank.PrerequisiteGroups.Count - 1);
    }

    private void RemovePrerequisite(int groupIndex, Guid prerequisiteId)
    {
        Rank.PrerequisiteGroups[groupIndex].Conditions.RemoveAll(condition => condition.Id == prerequisiteId);
        SelectedPrerequisiteIds.Remove(prerequisiteId);
    }

    private void HandleCultChange(Guid selectedCultureId)
    {
        Rank.CultId = selectedCultureId;
        SortedRanks = [.. Ranks!.Where(r => r.CultId == selectedCultureId)];
        SelectedParentRankIds = [];
        Rank.ParentRankIds = [];
        Rank.ParentRanks = [];
    }

    private Task OnParentRanksChanged(IEnumerable<Guid> selectedIds)
    {
        var selectedParentIds = (selectedIds ?? []).ToHashSet();
        SelectedParentRankIds = selectedParentIds;
        Rank.ParentRankIds = [.. selectedParentIds];
        Rank.ParentRanks = [.. Ranks!.Where(rank => Rank.ParentRankIds.Contains(rank.Id))];
        return Task.CompletedTask;
    }

    private string GetParentRankName(Guid rankId) =>
        SortedRanks.FirstOrDefault(rank => rank.Id == rankId)?.Name ?? string.Empty;

    private async Task SaveRank()
    {
        Rank.PrerequisiteGroups = [.. Rank.PrerequisiteGroups.Where(group => group.Conditions.Count != 0)];
        for (var index = 0; index < Rank.PrerequisiteGroups.Count; index++)
        {
            Rank.PrerequisiteGroups[index].Order = index;
        }

        HttpResponseMessage response;
        if (Rank.Id == Guid.Empty)
            response = await Client!.PostAsJsonAsync("/ranks", Rank);
        else
            response = await Client!.PutAsJsonAsync($"/ranks", Rank);

        if (!response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<Result<object>>();
            Snackbar.Add(result?.Error ?? "Unknown error", Severity.Error);
            return;
        }

        Snackbar.Add(Rank.Id == Guid.Empty ? "Created" : "Edited", Severity.Success);

        MudDialog.Close(DialogResult.Ok(true));
    }

    private void Cancel() => MudDialog.Cancel();

    private MudAutocomplete<RankPrerequisiteDto> _prerequisiteAutocomplete = default!;

    private string GetPrerequisiteOptionLabel(RankPrerequisiteDto? prerequisite)
    {
        if (prerequisite is null)
            return string.Empty;

        if (prerequisite.IsBackgroundPrerequisite && prerequisite.BackgroundRequired != null)
        {
            return $"{prerequisite.BackgroundRequired.Name} >= {prerequisite.BackgroundLevelRequired}";
        }

        string attributePart = prerequisite.AttributeRequired?.Name ?? "";
        string skillPart = prerequisite.SkillRequired != null ? $" + {prerequisite.SkillRequired.Name}" : "";
        string sumPart = prerequisite.SumRequired.HasValue ? $" >= {prerequisite.SumRequired}" : "";

        return $"{attributePart}{skillPart}{sumPart}";
    }
}
