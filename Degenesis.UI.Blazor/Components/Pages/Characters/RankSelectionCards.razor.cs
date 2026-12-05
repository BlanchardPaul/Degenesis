using Degenesis.Shared.DTOs.Characters.CRUD;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Degenesis.UI.Blazor.Components.Pages.Characters;

public partial class RankSelectionCards : IAsyncDisposable
{
    [Inject] private IJSRuntime JSRuntime { get; set; } = default!;

    [Parameter, EditorRequired] public List<RankDto> Ranks { get; set; } = [];
    [Parameter] public Guid SelectedRankId { get; set; }
    [Parameter] public EventCallback<Guid> SelectedRankIdChanged { get; set; }
    [Parameter] public Func<RankDto, bool> IsRankDisabled { get; set; } = _ => false;
    [Parameter] public bool FullHeight { get; set; }

    private ElementReference _treeElement;
    private IJSObjectReference? _treeModule;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        try
        {
            _treeModule ??= await JSRuntime.InvokeAsync<IJSObjectReference>("import", "./js/rank-selection-tree.js");
            var links = Ranks.Select(rank => new
            {
                id = rank.Id.ToString(),
                parents = rank.ParentRankIds.Select(parentId => parentId.ToString()).ToArray()
            });

            await _treeModule.InvokeVoidAsync("updateRankSelectionTree", _treeElement, links);
        }
        catch (JSDisconnectedException)
        {
            _treeModule = null;
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_treeModule is null)
            return;

        try
        {
            await _treeModule.InvokeVoidAsync("disposeRankSelectionTree", _treeElement);
            await _treeModule.DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
        }
    }

    private Task OnRankSelected(Guid rankId) => SelectedRankIdChanged.InvokeAsync(rankId);

    private static string GetPrerequisiteSummary(RankDto rank) =>
        string.Join(" AND ", rank.PrerequisiteGroups
            .Where(group => group.Conditions.Count != 0)
            .OrderBy(group => group.Order)
            .Select(group => group.Conditions.Count == 1
                ? GetPrerequisiteLabel(group.Conditions[0])
                : $"({string.Join(" OR ", group.Conditions.Select(GetPrerequisiteLabel))})"));

    private static string GetPrerequisiteLabel(RankPrerequisiteDto prerequisite)
    {
        if (prerequisite is null)
            return "Unknown";

        if (prerequisite.IsBackgroundPrerequisite && prerequisite.BackgroundRequired is not null)
            return $"{prerequisite.BackgroundRequired.Name} >= {prerequisite.BackgroundLevelRequired}";

        var attributePart = prerequisite.AttributeRequired?.Name ?? string.Empty;
        var skillPart = prerequisite.SkillRequired is not null ? $" + {prerequisite.SkillRequired.Name}" : string.Empty;
        var sumPart = prerequisite.SumRequired.HasValue ? $" >= {prerequisite.SumRequired}" : string.Empty;
        return $"{attributePart}{skillPart}{sumPart}";
    }
}
