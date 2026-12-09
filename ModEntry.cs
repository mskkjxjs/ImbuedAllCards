using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;

namespace ImbuedAllCards;

[ModInitializer(nameof(Initialize))]
public static class ModEntry
{
    public const string ModId = "ImbuedAllCards";
    private const string HarmonyId = "sts2.mod.ImbuedAllCards";

    public static void Initialize()
    {
        try
        {
            var harmony = new Harmony(HarmonyId);
            harmony.PatchAll(typeof(ModEntry).Assembly);
            Log.Info($"[{ModId}] 初始化完成：“注能”附魔已支持攻击牌、技能牌与能力牌。");
        }
        catch (Exception ex)
        {
            Log.Error($"[{ModId}] 初始化失败: {ex}");
        }
    }
}
