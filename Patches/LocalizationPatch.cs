using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;

namespace ImbuedAllCards.Patches;

[HarmonyPatch(typeof(LocManager), "SetLanguageInternal")]
internal static class ElectricShrympLocalizationPatch
{
    private static readonly Dictionary<string, Dictionary<string, string>> RelicTextOverrides = new()
    {
        ["zhs"] = new Dictionary<string, string>
        {
            ["ELECTRIC_SHRYMP.description"] = "拾起时，选择一张牌为它[gold]附魔[/gold]：[purple]注能[/purple]。",
            ["ELECTRIC_SHRYMP.eventDescription"] = "选择一张牌为它[gold]附魔[/gold]：[purple]注能[/purple]。"
        },
        ["zht"] = new Dictionary<string, string>
        {
            ["ELECTRIC_SHRYMP.description"] = "拾取時，為一張牌[gold]附魔[/gold]上[purple]灌注[/purple]。",
            ["ELECTRIC_SHRYMP.eventDescription"] = "為一張牌[gold]附魔[/gold]上[purple]灌注[/purple]。"
        },
        ["eng"] = new Dictionary<string, string>
        {
            ["ELECTRIC_SHRYMP.description"] = "Upon pickup, [gold]Enchant[/gold] a Card with [purple]Imbued[/purple].",
            ["ELECTRIC_SHRYMP.eventDescription"] = "[gold]Enchant[/gold] a Card with [purple]Imbued[/purple]."
        }
    };

    [HarmonyPrefix]
    private static void Prefix(string language, Dictionary<string, LocTable>? tables)
    {
        if (tables == null || !RelicTextOverrides.TryGetValue(language, out var overrides))
        {
            return;
        }

        if (tables.TryGetValue("relics", out var relicsTable))
        {
            relicsTable.MergeWith(overrides);
        }
    }
}
