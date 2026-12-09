using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.Enchantments;

namespace ImbuedAllCards.Patches;

[HarmonyPatch(typeof(Imbued), nameof(Imbued.CanEnchantCardType))]
internal static class ImbuedCanEnchantCardTypePatch
{
    [HarmonyPostfix]
    private static void Postfix(CardType cardType, ref bool __result)
    {
        if (cardType is CardType.Attack or CardType.Skill or CardType.Power)
        {
            __result = true;
        }
    }
}
