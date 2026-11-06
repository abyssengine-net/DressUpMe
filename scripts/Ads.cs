using Abyss.Core;

namespace DressUpMe;

/// <summary>How a rewarded ad ended: watched to the end, or skipped.</summary>
public enum AdResult
{
    /// <summary>Watched to the end: the full reward.</summary>
    Completed,

    /// <summary>Skipped before the end: the smaller one.</summary>
    Cancelled,
}

/// <summary>What a rewarded ad offers, which the page's ad shows: coins for watching it to the end, and for skipping it.</summary>
/// <param name="Full">The coins it gives watched to the end.</param>
/// <param name="Skipped">The coins it gives skipped.</param>
public sealed record AdOffer(int Full, int Skipped);

/// <summary>
/// The page's ads, <c>web/Ads.js</c>: a pretend rewarded ad the page draws over the game and ends, as
/// an ad network's script would. In the editor its stand-in answers instead.
/// </summary>
public static partial class Ads
{
    /// <summary>Shows a rewarded ad offering <paramref name="offer"/>, and says how it ended: watched to the end, or skipped.</summary>
    [JSImport]
    public static partial Task<AdResult> ShowRewarded(AdOffer offer);
}

/// <summary>The ads in the editor and on the desktop, where there is no page: the ad plays as a line in the log, watched to the end.</summary>
[JSStandIn(typeof(Ads))]
internal static class AdsInEditor
{
    public static Task<AdResult> ShowRewarded(AdOffer offer)
    {
        Log.Info($"An ad would show here in a browser: {offer.Full} coins watched to the end, {offer.Skipped} skipped. Taken as watched.");
        return Task.FromResult(AdResult.Completed);
    }
}

/// <summary>
/// What the page may ask of the game, as <c>Game</c> in the <c>game.js</c> a web build writes: to hold
/// it while an ad shows and to go on after, and how many coins the player has.
/// </summary>
public static class Game
{
    /// <summary>The game's world, given as the wardrobe is shown.</summary>
    internal static World? World { get; set; }

    /// <summary>Holds the game: its clock stands still.</summary>
    [JSExport]
    public static void Pause()
    {
        if (World is { } world)
        {
            world.Time.Scale = 0f;
        }
    }

    /// <summary>Lets the game go on.</summary>
    [JSExport]
    public static void Resume()
    {
        if (World is { } world)
        {
            world.Time.Scale = 1f;
        }
    }

    /// <summary>How many coins the player has.</summary>
    [JSExport]
    public static int Coins() => Wardrobe.Saved.Coins;
}
