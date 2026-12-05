using Degenesis.Shared.DTOs.Characters.CRUD;

namespace Degenesis.UI.Blazor.Components.Pages.Characters;

internal static class RankSelectionLayout
{
    public static List<List<RankDto>> GetLevels(IReadOnlyCollection<RankDto> ranks)
    {
        var rankIds = ranks.Select(rank => rank.Id).ToHashSet();
        var rankById = ranks.ToDictionary(rank => rank.Id);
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

        for (var pass = 0; pass < 4; pass++)
        {
            for (var levelIndex = levels.Count - 2; levelIndex >= 0; levelIndex--)
            {
                var childPositions = GetPositions(levels[levelIndex + 1]);
                levels[levelIndex] = [.. levels[levelIndex]
                    .OrderBy(rank => GetAdjacentRankBarycenter(rank, rankById, childPositions, useParents: false))
                    .ThenBy(rank => rank.Name)];
            }

            for (var levelIndex = 1; levelIndex < levels.Count; levelIndex++)
            {
                var parentPositions = GetPositions(levels[levelIndex - 1]);
                levels[levelIndex] = [.. levels[levelIndex]
                    .OrderBy(rank => GetAdjacentRankBarycenter(rank, rankById, parentPositions, useParents: true))
                    .ThenBy(rank => rank.Name)];
            }
        }

        return levels;
    }

    private static Dictionary<Guid, double> GetPositions(IReadOnlyList<RankDto> level) =>
        level.Select((rank, index) => new { rank.Id, Position = (double)index / Math.Max(1, level.Count - 1) })
            .ToDictionary(item => item.Id, item => item.Position);

    private static double GetAdjacentRankBarycenter(
        RankDto rank,
        IReadOnlyDictionary<Guid, RankDto> rankById,
        IReadOnlyDictionary<Guid, double> adjacentPositions,
        bool useParents)
    {
        var relatedRankIds = useParents
            ? rank.ParentRankIds
            : rankById.Values
                .Where(candidate => candidate.ParentRankIds.Contains(rank.Id))
                .Select(candidate => candidate.Id);
        var positions = relatedRankIds
            .Where(adjacentPositions.ContainsKey)
            .Select(rankId => adjacentPositions[rankId])
            .ToList();

        return positions.Count == 0 ? 0.5 : positions.Average();
    }
}
