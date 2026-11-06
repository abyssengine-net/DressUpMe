// The game's ads: a pretend rewarded ad the page draws over the game, as an ad network's script would.
// Ads.ShowRewarded (scripts/Ads.cs) calls showRewarded here, and the game waits for what it gives back:
// "completed" where the player watched to the end, "cancelled" where they skipped it.
import { Game } from "../game.js";

const SECONDS = 5;

export async function showRewarded(offer) {
  await Game.pause();
  const coins = await Game.coins();
  try {
    return await play(offer, coins);
  } finally {
    await Game.resume();
    document.getElementById("abyss")?.focus();
  }
}

// The ad itself: a card over the dimmed game, counting down, with Skip at any time and Collect once
// the count ends.
function play(offer, coins) {
  styled();
  return new Promise((resolve) => {
    const shade = document.createElement("div");
    shade.className = "pretend-ad";
    shade.innerHTML = `
      <div class="card" role="dialog" aria-label="Pretend ad">
        <span class="tag">PRETEND AD</span>
        <span class="count" aria-live="polite">${SECONDS}</span>
        <div class="pitch">
          <div class="brand">Moonberry Milk Tea</div>
          <div class="line">Pearls that bounce. Not a real drink.</div>
        </div>
        <div class="cup"><div class="straw"></div><div class="lid"></div><div class="body"></div><div class="pearls"></div></div>
        <div class="offer">Watch to the end: <b>+${offer.full}</b> coins · Skip: <b>+${offer.skipped}</b> · You have ${coins}</div>
        <div class="bar"><div class="done"></div></div>
        <div class="buttons">
          <button type="button" class="skip">Skip (+${offer.skipped})</button>
          <button type="button" class="collect" hidden>Collect ${offer.full} coins</button>
        </div>
      </div>`;
    document.body.append(shade);

    const count = shade.querySelector(".count");
    const done = shade.querySelector(".done");
    const skip = shade.querySelector(".skip");
    const collect = shade.querySelector(".collect");
    const started = performance.now();
    let ended = false;

    const end = (how) => {
      if (ended) return;
      ended = true;
      removeEventListener("keydown", keys, true);
      shade.remove();
      resolve(how);
    };
    const keys = (event) => {
      if (event.key === "Escape") {
        event.preventDefault();
        end(collect.hidden ? "cancelled" : "completed");
      }
    };
    addEventListener("keydown", keys, true);
    skip.addEventListener("click", () => end("cancelled"));
    collect.addEventListener("click", () => end("completed"));
    skip.focus();

    const tick = (now) => {
      if (ended) return;
      const seconds = (now - started) / 1000;
      done.style.width = `${Math.min(100, (100 * seconds) / SECONDS)}%`;
      count.textContent = String(Math.max(0, Math.ceil(SECONDS - seconds)));
      if (seconds < SECONDS) {
        requestAnimationFrame(tick);
        return;
      }
      skip.hidden = true;
      collect.hidden = false;
      count.textContent = "✓";
      collect.focus();
    };
    requestAnimationFrame(tick);
  });
}

// The ad's look, added to the page once.
function styled() {
  if (document.getElementById("pretend-ad-style")) return;
  const style = document.createElement("style");
  style.id = "pretend-ad-style";
  style.textContent = `
    .pretend-ad { position: fixed; inset: 0; z-index: 10; display: grid; place-items: center; background: rgba(20, 12, 26, 0.82); font: 16px/1.4 system-ui, sans-serif; }
    .pretend-ad .card { position: relative; width: min(640px, 92vw); display: grid; grid-template-columns: 1fr auto; gap: 18px 24px; align-items: center; padding: 44px 32px 28px; border-radius: 20px; background: linear-gradient(135deg, #ffd9e8, #d9c6ff); color: #2a1b2e; box-shadow: 0 20px 60px rgba(0, 0, 0, 0.4); }
    .pretend-ad .tag { position: absolute; left: 16px; top: 14px; font: 700 12px/1 ui-monospace, monospace; letter-spacing: 0.08em; background: #2a1b2e; color: #fff; border-radius: 4px; padding: 4px 8px; }
    .pretend-ad .count { position: absolute; right: 16px; top: 12px; min-width: 18px; text-align: center; font-weight: 700; background: rgba(42, 27, 46, 0.78); color: #fff; border-radius: 999px; padding: 3px 10px; }
    .pretend-ad .brand { font: 800 clamp(26px, 5vw, 40px)/1.05 system-ui, sans-serif; letter-spacing: -0.01em; }
    .pretend-ad .line { margin-top: 8px; font-weight: 600; }
    .pretend-ad .offer, .pretend-ad .bar, .pretend-ad .buttons { grid-column: 1 / -1; }
    .pretend-ad .offer { font-size: 15px; }
    .pretend-ad .bar { height: 6px; border-radius: 999px; background: rgba(42, 27, 46, 0.18); overflow: hidden; }
    .pretend-ad .done { width: 0; height: 100%; background: #e0457b; }
    .pretend-ad .buttons { display: flex; justify-content: flex-end; gap: 10px; }
    .pretend-ad button { font: 700 16px system-ui, sans-serif; border: 0; border-radius: 999px; padding: 10px 20px; cursor: pointer; }
    .pretend-ad .skip { background: rgba(42, 27, 46, 0.12); color: #2a1b2e; }
    .pretend-ad .collect { background: #e0457b; color: #fff; }
    .pretend-ad button:focus-visible { outline: 3px solid #2a1b2e; outline-offset: 2px; }
    .pretend-ad .cup { position: relative; width: 104px; height: 140px; }
    .pretend-ad .cup .body { position: absolute; inset: 24px 11px 0; background: #b78ad6; border: 4px solid #2a1b2e; border-radius: 0 0 20px 20px; }
    .pretend-ad .cup .lid { position: absolute; left: 5px; right: 5px; top: 12px; height: 16px; background: #fff; border: 4px solid #2a1b2e; border-radius: 8px; }
    .pretend-ad .cup .straw { position: absolute; left: 56px; top: -8px; width: 10px; height: 32px; background: #e0457b; border: 3px solid #2a1b2e; transform: rotate(14deg); }
    .pretend-ad .cup .pearls { position: absolute; left: 24px; right: 24px; bottom: 10px; height: 24px; background: radial-gradient(circle, #2a1b2e 38%, transparent 40%) 0 0 / 18px 18px; }
  `;
  document.head.append(style);
}
