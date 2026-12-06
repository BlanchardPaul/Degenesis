using Degenesis.Shared.DTOs.Characters.CRUD;

namespace Degenesis.UI.Blazor.Components.Pages.Characters;

internal static class RankSelectionLayout
{
    public static List<List<RankDto>> GetLevels(IReadOnlyCollection<RankDto> ranks)
    {
        var rankIds = ranks.Select(rank => rank.Id).ToHashSet();
        var remaining = ranks.ToDictionary(rank => rank.Id);
        var assignedIds = new HashSet<Guid>();
        var levels = new List<List<RankDto>>();

        while (remaining.Count != 0)
        {
            var readyRanks = remaining.Values
                .Where(rank => rank.ParentRankIds
                    .Where(rankIds.Contains)
                    .All(assignedIds.Contains))
                .OrderBy(rank => rank.Name)
                .ToList();

            if (readyRanks.Count == 0)
                readyRanks = [.. remaining.Values.OrderBy(rank => rank.Name)];

            levels.Add(readyRanks);
            foreach (var rank in readyRanks)
            {
                remaining.Remove(rank.Id);
                assignedIds.Add(rank.Id);
            }
        }

        return levels;
    }
}
