using System.Collections.Frozen;

namespace MlbSalaryTracker.Services;

internal static class EspnConstants
{
    /// <summary>
    /// Maps ESPN proTeamId to MLB team abbreviation.
    /// Verified against fixture data (espn-players.json).
    /// </summary>
    internal static readonly FrozenDictionary<int, string> ProTeamMap =
        new Dictionary<int, string>
        {
            [0]  = "FA",  [1]  = "BAL", [2]  = "BOS", [3]  = "LAA", [4]  = "CHW",
            [5]  = "CLE", [6]  = "DET", [7]  = "KC",  [8]  = "MIL", [9]  = "MIN",
            [10] = "NYY", [11] = "OAK", [12] = "SEA", [13] = "TEX", [14] = "TOR",
            [15] = "ATL", [16] = "CHC", [17] = "CIN", [18] = "HOU", [19] = "LAD",
            [20] = "WSH", [21] = "NYM", [22] = "PHI", [23] = "PIT", [24] = "STL",
            [25] = "SD",  [26] = "SF",  [27] = "COL", [28] = "MIA", [29] = "ARI",
            [30] = "TB",
        }.ToFrozenDictionary();

    /// <summary>
    /// Maps ESPN defaultPositionId to real MLB position abbreviation.
    /// </summary>
    internal static readonly FrozenDictionary<int, string> PositionMap =
        new Dictionary<int, string>
        {
            [1] = "SP", [2] = "C",  [3] = "1B", [4] = "2B", [5] = "3B",
            [6] = "SS", [7] = "LF", [8] = "CF", [9] = "RF", [10] = "DH", [11] = "RP",
        }.ToFrozenDictionary();

    /// <summary>
    /// Maps ESPN eligibleSlots values to real MLB positions.
    /// Fantasy-only slots (UTIL=13, BE=16/17, IL=19, P=21/22, etc.) are intentionally omitted.
    /// </summary>
    internal static readonly FrozenDictionary<int, string> SlotToPosition =
        new Dictionary<int, string>
        {
            [0]  = "C",   [1]  = "1B", [2]  = "2B", [3]  = "SS", [4]  = "3B",
            [5]  = "OF",  [8]  = "LF", [9]  = "CF", [10] = "RF",
            [12] = "DH",  [14] = "SP", [15] = "RP",
        }.ToFrozenDictionary();
}
