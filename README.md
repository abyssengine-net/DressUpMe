<img width="1189" height="667" alt="dress-me-up" src="https://github.com/user-attachments/assets/92b6cb81-2bb4-47b7-b4f7-b0e9602042a4" />

# DressUpMe

A demo for [Abyss Engine](https://abyssengine.net) that shows the bridge between a web game's C# and
the JavaScript of the page it plays on.

Dress a pixel-art girl from a wardrobe of hair, tops, bottoms, shoes and extras. You start with 300
coins, and each locked item costs 100. Watch an ad for more coins: skip it for 100, or watch it to
the end for 500. The ad is a pretend one, drawn by the page's own script, as an ad network's would
be.

## The bridge

The game's C# calls the page's JavaScript, and the page calls the game back, by methods. No function
is named in a string where a call is made.

**C# calls JavaScript** ([scripts/Ads.cs](scripts/Ads.cs)): a `[JSImport]` method calls the function
of the same name, camel-cased, in the script named after its class.

```csharp
public static partial class Ads
{
    [JSImport]
    public static partial Task<AdResult> ShowRewarded(AdOffer offer);  // showRewarded in web/Ads.js
}
```

```js
// web/Ads.js
export async function showRewarded(offer) {
    // ...draws the ad, then:
    return "completed";  // or "cancelled"
}
```

**JavaScript calls C#**: a `[JSExport]` method is the page's to call through the `game.js` a web
build writes beside the page, with `game.d.ts` for its types.

```csharp
public static class Game
{
    [JSExport]
    public static int Coins() => Wardrobe.Saved.Coins;
}
```

```js
import { Game } from "../game.js";
const coins = await Game.coins();
```

**What crosses**:
- bool, numbers and strings;
- enums, as their names;
- records and classes, as plain objects;
- arrays and lists.

**Promises and errors**: a JavaScript promise is a C# `Task`, and what the page throws arrives as a
`JSException`.

**In the editor and desktop builds** there is no page. A class marked `[JSStandIn(typeof(Ads))]`
answers instead: here, an ad "plays" as a line in the log and counts as watched.

## Playing it

**In the editor**: open the project in the Abyss Engine editor and press Play.

**In a browser**: build it for the web with Build Settings ▸ Web, then Build And Run.

## Credits

**Code and art**: made for this demo.

**Font**: [Pixelify Sans](assets/fonts/PixelifySans-OFL.txt) by Stefie Justprince, under the SIL
Open Font License 1.1.
