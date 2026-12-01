using HarmonyLib;
using PCBS;
using PCBS2Coop.Network;
using UnityEngine;

namespace PCBS2Coop;

/// <summary>
/// Tutorial cards, the full-width messages with a Continue button (<c>GameController.ShowTutorial</c>). A card comes up
/// on the game whose code ran the step, which isn't always the player who did it: the host runs a guest's delivery
/// collect, so "Pick Up Your PC" came up for the host only (game run, November 30, 2026). Owner decision: both players
/// see it. A game sends the cards that come up on it; the other queues the same card the game's own way
/// (<c>ShowTutorial</c> only queues: the game shows it when its player can read it, and only once per career). A card
/// both games bring up by themselves is shown once.
/// </summary>
internal sealed partial class NativeOnboarding
{
    /// <summary>The same card within this time is the same event on both games.</summary>
    private const float SameCard = 120f;

    private readonly Dictionary<int, float> _cardsShown = new();
    private readonly List<int> _cardsOut = new();
    private static bool s_showingOthersCard;

    private void ClearCards() { _cardsShown.Clear(); _cardsOut.Clear(); }

    private bool RecentCard(int card) => _cardsShown.TryGetValue(card, out var at) && Time.realtimeSinceStartup - at < SameCard;

    /// <summary>A card is about to come up here by itself. Returns whether it should.</summary>
    private bool CardComing(int card)
    {
        if (s_showingOthersCard || !Handler.Bound) return true;
        if (RecentCard(card)) return false;
        _cardsShown[card] = Time.realtimeSinceStartup;
        // Sent from Update: cards also come up inside an accepted change, where nothing may be submitted. While this
        // game follows the other player's step, that game sends its own.
        if (!s_stepEnd && Handler.Facts.Any(f => f.State == 1) && card is >= 0 and <= OnboardingWorld.MaxCard) _cardsOut.Add(card);
        return true;
    }

    private void SendCards()
    {
        foreach (var card in _cardsOut.ToList())
        {
            if (!_world.Submit(CommandTypes.Onboarding, OnboardingWorld.Card(Epoch, card), out _)) return;
            _cardsOut.Remove(card);
            Plugin.Logger.LogInfo($"[tutorial] card {(GameTutorial)card} came up here; shared.");
        }
    }

    public void Card(in MutationContext ctx, int card)
    {
        if (ctx.FromLocalPlayer || RecentCard(card)) return;
        _cardsShown[card] = Time.realtimeSinceStartup;
        var game = GameController.Get();
        if (game == null) return;
        s_showingOthersCard = true;
        try
        {
            NativeProjection.Run(() => game.ShowTutorial((GameTutorial)card));
            Plugin.Logger.LogInfo($"[tutorial] card {(GameTutorial)card} queued here: it came up for the other player.");
        }
        catch (Exception e) { Plugin.Logger.LogWarning($"[tutorial] card {card} could not be shown: {e.Message}"); }
        finally { s_showingOthersCard = false; }
    }

    private static bool Allow(GameTutorial card)
    {
        try { return CoopController.Instance?.Onboarding?.CardComing((int)card) ?? true; }
        catch (Exception e)
        {
            if (GuideWarned.Add("!card")) Plugin.Logger.LogWarning("[tutorial] a card could not be shared: " + e.Message);
            return true;
        }
    }

    [HarmonyPatch(typeof(GameController), nameof(GameController.ShowTutorial))]
    internal static class CardHook
    {
        private static bool Prefix(GameTutorial __0) => Allow(__0);
    }

    /// <summary>Cards shown with a pause. One that also renames the shop stays with the player it came up for.</summary>
    [HarmonyPatch(typeof(GameController), nameof(GameController.ShowImmediateTutorialWithPause))]
    internal static class PauseCardHook
    {
        private static bool Prefix(GameTutorial __0, bool __1) => __1 || Allow(__0);
    }
}
