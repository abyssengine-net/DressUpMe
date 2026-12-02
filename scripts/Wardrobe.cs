using System.Runtime.InteropServices;
using Abyss.Core;
using DressUpMe;

[assembly: AbyssPlugin<DressUpPlugin>]

namespace DressUpMe;

/// <summary>What kind of thing she wears: one of each at most, and her hair always.</summary>
public enum Kind
{
    Hair,
    Tops,
    Bottoms,
    Shoes,
    Extras,
}

/// <summary>
/// Something she can wear: what kind it is, its key, which names it in what is kept, its name, its
/// price in coins (none for what she has from the start), its icon in the wardrobe, and the image
/// it is drawn with over her — and for hair, the one drawn under her too.
/// </summary>
internal sealed record Item(Kind Kind, string Key, string Name, int Price, ImageAddress Icon, ImageAddress Layer, ImageAddress? Under = null)
{
    /// <summary>What names it in what is kept: its kind and its key.</summary>
    public string Id => $"{Kind}/{Key}";
}

/// <summary>What is kept between visits, as <c>wardrobe.json</c>, in a browser in its storage: the coins, what was bought, and what she wears.</summary>
[Preferences("wardrobe")]
public sealed partial class Saved
{
    /// <summary>The player's coins.</summary>
    public int Coins = Wardrobe.StartingCoins;

    /// <summary>What was bought, by <see cref="Item.Id"/>.</summary>
    public List<string> Owned = [];

    /// <summary>What she wears, by <see cref="Item.Id"/>: one of each kind at most.</summary>
    public List<string> Worn = ["Hair/long", "Tops/tee", "Bottoms/jeans", "Shoes/sneakers"];
}

/// <summary>
/// The wardrobe: everything she can wear, one free of each kind but extras and the rest bought with
/// coins, which an ad gives — more watched to the end than skipped; and what the player has and she
/// wears, kept as it changes.
/// </summary>
internal static class Wardrobe
{
    /// <summary>The coins a first visit starts with: three things' worth.</summary>
    public const int StartingCoins = 300;

    /// <summary>What a thing costs.</summary>
    public const int Price = 100;

    /// <summary>What an ad gives: watched to the end, and skipped.</summary>
    public static readonly AdOffer Offer = new(Full: 500, Skipped: 100);

    /// <summary>Everything she can wear, each kind's in the order the wardrobe shows it.</summary>
    public static readonly Item[] Items =
    [
        new(Kind.Hair, "long", "Long hair", 0, Addresses.Wardrobe.Icons.HairLong, Addresses.Wardrobe.Hair.LongFront, Addresses.Wardrobe.Hair.LongBack),
        new(Kind.Hair, "twintails", "Twin tails", Price, Addresses.Wardrobe.Icons.HairTwintails, Addresses.Wardrobe.Hair.TwintailsFront, Addresses.Wardrobe.Hair.TwintailsBack),
        new(Kind.Hair, "bob", "Short bob", Price, Addresses.Wardrobe.Icons.HairBob, Addresses.Wardrobe.Hair.BobFront, Addresses.Wardrobe.Hair.BobBack),
        new(Kind.Hair, "ponytail", "Ponytail", Price, Addresses.Wardrobe.Icons.HairPonytail, Addresses.Wardrobe.Hair.PonytailFront, Addresses.Wardrobe.Hair.PonytailBack),
        new(Kind.Tops, "tee", "Heart tee", 0, Addresses.Wardrobe.Icons.TopsTee, Addresses.Wardrobe.Tops.Tee),
        new(Kind.Tops, "sailor", "Sailor top", Price, Addresses.Wardrobe.Icons.TopsSailor, Addresses.Wardrobe.Tops.Sailor),
        new(Kind.Tops, "hoodie", "Hoodie", Price, Addresses.Wardrobe.Icons.TopsHoodie, Addresses.Wardrobe.Tops.Hoodie),
        new(Kind.Tops, "sweater", "Knit sweater", Price, Addresses.Wardrobe.Icons.TopsSweater, Addresses.Wardrobe.Tops.Sweater),
        new(Kind.Bottoms, "jeans", "Jeans", 0, Addresses.Wardrobe.Icons.BottomsJeans, Addresses.Wardrobe.Bottoms.Jeans),
        new(Kind.Bottoms, "pleated", "Pleated skirt", Price, Addresses.Wardrobe.Icons.BottomsPleated, Addresses.Wardrobe.Bottoms.Pleated),
        new(Kind.Bottoms, "shorts", "Denim shorts", Price, Addresses.Wardrobe.Icons.BottomsShorts, Addresses.Wardrobe.Bottoms.Shorts),
        new(Kind.Bottoms, "long", "Long skirt", Price, Addresses.Wardrobe.Icons.BottomsLong, Addresses.Wardrobe.Bottoms.Long),
        new(Kind.Shoes, "sneakers", "Sneakers", 0, Addresses.Wardrobe.Icons.ShoesSneakers, Addresses.Wardrobe.Shoes.Sneakers),
        new(Kind.Shoes, "boots", "Knee boots", Price, Addresses.Wardrobe.Icons.ShoesBoots, Addresses.Wardrobe.Shoes.Boots),
        new(Kind.Shoes, "maryjanes", "Mary Janes", Price, Addresses.Wardrobe.Icons.ShoesMaryjanes, Addresses.Wardrobe.Shoes.Maryjanes),
        new(Kind.Extras, "bow", "Big bow", Price, Addresses.Wardrobe.Icons.ExtrasBow, Addresses.Wardrobe.Extras.Bow),
        new(Kind.Extras, "cat", "Cat ears", Price, Addresses.Wardrobe.Icons.ExtrasCat, Addresses.Wardrobe.Extras.Cat),
        new(Kind.Extras, "glasses", "Round glasses", Price, Addresses.Wardrobe.Icons.ExtrasGlasses, Addresses.Wardrobe.Extras.Glasses),
    ];

    /// <summary>What is kept: read as the wardrobe is shown.</summary>
    public static Saved Saved { get; private set; } = new();

    /// <summary>How many times what she wears has changed: what the doll is dressed again for.</summary>
    public static int Changes { get; private set; } = 1;

    /// <summary>Reads what is kept.</summary>
    public static void Load(World world)
    {
        Saved = world.Preferences.Load<Saved>();
        Changes++;
    }

    /// <summary>Whether the player has <paramref name="item"/>: free, or bought.</summary>
    public static bool Owns(Item item) => item.Price == 0 || Saved.Owned.Contains(item.Id);

    /// <summary>What she wears of <paramref name="kind"/>; null for nothing.</summary>
    public static Item? Worn(Kind kind) => Items.FirstOrDefault(item => item.Kind == kind && Saved.Worn.Contains(item.Id));

    /// <summary>Has her wear <paramref name="item"/> as her <paramref name="kind"/>, or nothing of it for null.</summary>
    public static void Wear(World world, Kind kind, Item? item)
    {
        Saved.Worn.RemoveAll(id => id.StartsWith($"{kind}/", StringComparison.Ordinal));
        if (item is not null)
        {
            Saved.Worn.Add(item.Id);
        }

        Changes++;
        world.Preferences.Save(Saved);
    }

    /// <summary>Buys <paramref name="item"/> where the coins are there: whether the player has it now.</summary>
    public static bool Buy(World world, Item item)
    {
        if (Owns(item))
        {
            return true;
        }

        if (Saved.Coins < item.Price)
        {
            return false;
        }

        Saved.Coins -= item.Price;
        Saved.Owned.Add(item.Id);
        world.Preferences.Save(Saved);
        return true;
    }

    /// <summary>Gives the player <paramref name="coins"/>.</summary>
    public static void Earn(World world, int coins)
    {
        Saved.Coins += coins;
        world.Preferences.Save(Saved);
    }
}

/// <summary>Which of her layers a sprite of the doll draws: the hair behind her, her body, or what she wears, in the order they are drawn.</summary>
public enum Slot
{
    HairBack,
    Body,
    Shoes,
    Bottoms,
    Tops,
    HairFront,
    Extras,
}

/// <summary>A sprite of the doll, all drawn at one place: which of her layers it draws, given its image as she changes.</summary>
[AbyssComponent]
[StructLayout(LayoutKind.Sequential)]
public partial struct DollPart
{
    /// <summary>Which of her layers it draws.</summary>
    [Tooltip("Which of her layers this sprite draws: the hair behind her, her body, or what she wears over it. The wardrobe gives it its image; Body keeps the one it has.")]
    public Slot Slot;
}

/// <summary>Dresses the doll: each of her sprites given the image of what she wears, as it changes.</summary>
public sealed class DressUpPlugin : IPlugin
{
    public void Build(Schedule schedule)
    {
        World world = schedule.World;
        ComponentType<DollPart> part = world.Component<DollPart>();
        var images = new Dictionary<ImageAddress, ImageId>();
        var parts = new List<(ulong Entity, Slot Slot)>();
        int dressed = 0;

        schedule.Add("Doll", [part.Read()], context =>
        {
            if (dressed == Wardrobe.Changes)
            {
                return;
            }

            parts.Clear();
            foreach (Chunk chunk in context.Chunks)
            {
                ReadOnlySpan<ulong> entities = chunk.Entities;
                ReadOnlySpan<DollPart> slots = chunk.GetReadOnlySpan<DollPart>(0);
                for (int row = 0; row < entities.Length; row++)
                {
                    parts.Add((entities[row], slots[row].Slot));
                }
            }

            // Given once the rows are read: a sprite's image is set outside them.
            dressed = Wardrobe.Changes;
            foreach ((ulong entity, Slot slot) in parts)
            {
                if (ImageOf(slot) is { } address)
                {
                    if (!images.TryGetValue(address, out ImageId image))
                    {
                        images[address] = image = context.Assets.LoadImage(address);
                    }

                    world.SetSpriteImage(entity, image);
                }
            }
        });
    }

    /// <summary>The image a slot draws now: what she wears of its kind, or nothing; null for her body, which keeps its own.</summary>
    private static ImageAddress? ImageOf(Slot slot) => slot switch
    {
        Slot.HairBack => Wardrobe.Worn(Kind.Hair)?.Under ?? Addresses.Wardrobe.None,
        Slot.HairFront => Wardrobe.Worn(Kind.Hair)?.Layer ?? Addresses.Wardrobe.None,
        Slot.Tops => Wardrobe.Worn(Kind.Tops)?.Layer ?? Addresses.Wardrobe.None,
        Slot.Bottoms => Wardrobe.Worn(Kind.Bottoms)?.Layer ?? Addresses.Wardrobe.None,
        Slot.Shoes => Wardrobe.Worn(Kind.Shoes)?.Layer ?? Addresses.Wardrobe.None,
        Slot.Extras => Wardrobe.Worn(Kind.Extras)?.Layer ?? Addresses.Wardrobe.None,
        _ => null,
    };
}

/// <summary>A card of the wardrobe's: what it shows, an item or nothing of its kind. A class, so a card is made again for each showing.</summary>
internal sealed class Shown(Item? item, Kind kind)
{
    public Item? Item { get; } = item;

    public Kind Kind { get; } = kind;
}

/// <summary>
/// The wardrobe, <c>ui/wardrobe.ui</c>, down the right of the screen: the player's coins and Watch an
/// ad, a tab for each kind, and a card for each thing of the kind shown — tapped, worn, bought where
/// it is not had and the coins are there, or an ad offered where they are not.
/// </summary>
partial class WardrobeView
{
    private readonly List<Shown> _shown = [];
    private Kind _tab = Kind.Tops;
    private bool _watching;

    partial void OnShown()
    {
        Game.World = World;
        Wardrobe.Load(World);
        Cards.Bind(_shown, (ItemCardView card, Shown shown) => card.Show(shown, this));
        Refresh();
    }

    partial void OnHairTabClicked() => ShowTab(Kind.Hair);

    partial void OnTopsTabClicked() => ShowTab(Kind.Tops);

    partial void OnBottomsTabClicked() => ShowTab(Kind.Bottoms);

    partial void OnShoesTabClicked() => ShowTab(Kind.Shoes);

    partial void OnExtrasTabClicked() => ShowTab(Kind.Extras);

    partial void OnWatchAdClicked() => _ = PlayAd();

    private void ShowTab(Kind kind)
    {
        _tab = kind;
        Refresh();
    }

    /// <summary>Shows the coins and the tab picked, its cards made again for what is had and worn now.</summary>
    internal void Refresh()
    {
        CoinText.SetText($"{Wardrobe.Saved.Coins}");
        HairTab.ToggleClass("on", _tab == Kind.Hair);
        TopsTab.ToggleClass("on", _tab == Kind.Tops);
        BottomsTab.ToggleClass("on", _tab == Kind.Bottoms);
        ShoesTab.ToggleClass("on", _tab == Kind.Shoes);
        ExtrasTab.ToggleClass("on", _tab == Kind.Extras);

        _shown.Clear();
        if (_tab != Kind.Hair)
        {
            _shown.Add(new Shown(null, _tab));
        }

        foreach (Item item in Wardrobe.Items.Where(item => item.Kind == _tab))
        {
            _shown.Add(new Shown(item, _tab));
        }
    }

    /// <summary>A card tapped: what it shows worn, bought first where it is not had; an ad offered where the coins are not there.</summary>
    internal void Pick(Shown shown)
    {
        if (_watching)
        {
            return;
        }

        if (shown.Item is { } item && !Wardrobe.Buy(World, item))
        {
            MessageBoxView.Offer(World, item.Price - Wardrobe.Saved.Coins, this);
            return;
        }

        Wardrobe.Wear(World, shown.Kind, shown.Item);
        Refresh();
    }

    /// <summary>Shows the page's ad, and gives what it gives: all of it watched to the end, a little skipped.</summary>
    internal async Task PlayAd()
    {
        if (_watching)
        {
            return;
        }

        _watching = true;
        try
        {
            AdResult result = await Ads.ShowRewarded(Wardrobe.Offer);
            int coins = result == AdResult.Completed ? Wardrobe.Offer.Full : Wardrobe.Offer.Skipped;
            Wardrobe.Earn(World, coins);
            Refresh();
            MessageBoxView.Gained(World, coins, result);
        }
        catch (JSException failed)
        {
            Log.Warning($"The ad could not be shown: {failed.Message}");
        }
        finally
        {
            _watching = false;
        }
    }
}

/// <summary>A card of the wardrobe, <c>ui/item-card.ui</c>: a thing's icon and its price, or that it is had or worn; or None, for nothing of its kind.</summary>
partial class ItemCardView
{
    private WardrobeView? _wardrobe;
    private Shown? _shown;

    /// <summary>Shows <paramref name="shown"/>, telling <paramref name="wardrobe"/> as it is tapped.</summary>
    internal void Show(Shown shown, WardrobeView wardrobe)
    {
        _shown = shown;
        _wardrobe = wardrobe;
        Item? item = shown.Item;
        bool worn = item is null ? Wardrobe.Worn(shown.Kind) is null : Wardrobe.Saved.Worn.Contains(item.Id);
        bool locked = item is not null && !Wardrobe.Owns(item);

        Card.ToggleClass("wearing", worn);
        Card.ToggleClass("locked", locked);
        Card.ToggleClass("poor", locked && Wardrobe.Saved.Coins < item!.Price);
        Icon.ToggleClass("hidden", item is null);
        TagCoin.ToggleClass("hidden", !locked);
        if (item is not null)
        {
            Icon.SetImage(World.LoadImage(item.Icon));
        }

        TagText.Text = item is null ? "None" : locked ? $"{item.Price}" : worn ? "Wearing" : "Owned";
    }

    partial void OnCardClicked()
    {
        if (_shown is { } shown)
        {
            _wardrobe?.Pick(shown);
        }
    }
}

/// <summary>
/// A message over the game, <c>ui/message.ui</c>: the coins an ad gave, or that a thing costs more
/// than the player has, with an ad offered for it.
/// </summary>
partial class MessageBoxView
{
    private static string s_said = string.Empty;
    private static string s_detail = string.Empty;
    private static string s_okay = string.Empty;
    private static WardrobeView? s_offeredBy;

    /// <summary>Says the ad gave <paramref name="coins"/>, and how it ended.</summary>
    public static void Gained(World world, int coins, AdResult result)
    {
        s_said = $"You gained {coins} coins!";
        s_detail = result == AdResult.Completed
            ? "Thanks for watching to the end."
            : $"Skipped. Watched to the end, an ad gives {Wardrobe.Offer.Full}.";
        s_okay = "Nice!";
        s_offeredBy = null;
        world.Ui.Open<MessageBoxView>(modal: true, sortOrder: 10);
    }

    /// <summary>Says <paramref name="short"/> more coins are needed, offering an ad for them.</summary>
    public static void Offer(World world, int @short, WardrobeView wardrobe)
    {
        s_said = "Not enough coins";
        s_detail = $"You need {@short} more. An ad gives {Wardrobe.Offer.Full} watched to the end, {Wardrobe.Offer.Skipped} skipped.";
        s_okay = "Not now";
        s_offeredBy = wardrobe;
        world.Ui.Open<MessageBoxView>(modal: true, sortOrder: 10);
    }

    partial void OnShown()
    {
        Said.Text = s_said;
        Detail.Text = s_detail;
        OkayLabel.Text = s_okay;
        Watch.ToggleClass("hidden", s_offeredBy is null);
    }

    partial void OnOkayClicked() => World.Ui.Close(Owner);

    partial void OnCancel() => World.Ui.Close(Owner);

    partial void OnWatchClicked()
    {
        WardrobeView? wardrobe = s_offeredBy;
        World.Ui.Close(Owner);
        if (wardrobe is not null)
        {
            _ = wardrobe.PlayAd();
        }
    }
}
