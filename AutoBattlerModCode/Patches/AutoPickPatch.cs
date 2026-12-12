using AutoBattlerMod.AutoBattlerModCode.TurnPlayer;
using HarmonyLib;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.TestSupport;

namespace AutoBattlerMod.AutoBattlerModCode.Patches;

// Every card choice asks the CardSelectorStack for a selector first. Answering there covers choices made
// outside the relic's own auto-play too: turn start and end effects, enemy moves, an ally's cards.
public static class AutoPickPatch
{
    public static void PatchCardSelectorStack(Harmony harmony)
    {
        harmony.Patch(AccessTools.Method(typeof(CardSelectorStack), nameof(CardSelectorStack.GetSelector)),
            postfix: new HarmonyMethod(typeof(AutoPickPatch), nameof(GetSelectorPostfix)));
    }

    private static void GetSelectorPostfix(Player player, ref ICardSelector? __result)
    {
        if (__result == null && ShouldAutoPick(player))
            __result = new CustomCardSelector();
    }

    private static bool ShouldAutoPick(Player player)
    {
        if (!ModConfig.CardsAutoPlay || !CombatManager.Instance.IsInProgress) return false;
        if (!player.Relics.OfType<AutoBattlerItem>().Any()) return false;

        // With auto end turn off, the play phase belongs to the player: leave their own choices to them.
        bool playerIsInControl = !ModConfig.AutoEndTurnWhenNoPlayableCardsLeft
            && player.PlayerCombatState?.Phase == PlayerTurnPhase.Play
            && !CombatManager.Instance.IsPlayerReadyToEndTurn(player);

        return !playerIsInControl;
    }
}
