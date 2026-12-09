# STAGE 1 — BEFORE-ANALYSIS: Game 03 — Smash Lab / آزمایشگاه خرابکاری

**Role:** Senior Technical / Pillowfort Lead — Stage 1 BEFORE-analysis only. **No GDD was written.**
**Build target (standing rule, user 2026-12-06): Pillowfort ONLY. No Unity, no APK, no C#, no SceneBuilder, no PlayerPrefs, no batch tests.** Account: amir.ghadimi11228i@gmail.com (verified access).
**Seed (roadmap, week 3):** "Smash Lab — آزمایشگاه خرابکاری", Royal Smash mechanic (physics + destruction), Iranian twist: weird tools, slow-mo, shareable levels.

**⚠️ Input gap (recorded honestly):** the task brief says "with the design senior's numbers as input", but no Game 03 design-senior analysis was attached to this task — only the one-line roadmap seed. The level table (§4) and economy are therefore **my proposal as Pillowfort Lead**, computed from the Fix My Room model, NOT the design senior's numbers. Stage 2 must reconcile this table with the design senior before the GDD locks. Nothing in §4 is a locked decision.

**Reference mechanic (verified by web search, 2026-12-06):** Royal Smash! — Physics Puzzle (Cypher Games, Google Play). 3D cannon-aiming physics puzzle: drag to set angle, power meter 0–100%, dotted trajectory preview, gravity-affected parabolic shots, destructible structures (wood = easy, stone = hard, glass = shatters, metal = highly resistant), chain reactions from destroying load-bearing supports, explosive barrels, limited cannonballs per level, stars by efficiency, levels 1–3 min, no time pressure.

---

# 1. PILLOWFORT FEASIBILITY — what it CAN and CANNOT be trusted with

## 1.1 What Pillowfort CAN build (evidence: builds 01–02 both shipped as playable 2D web games)

| Capability | Evidence / basis | Confidence |
|---|---|---|
| 2D side-view canvas game with simple gravity + collision | Both previous builds are 2D web games; Gemini-generated JS physics (custom engine or matter.js-style) handles falling blocks, bouncing balls, simple stacking | Medium–High |
| Drag-to-aim + power meter + dotted trajectory preview | Standard 2D input pattern; trajectory preview is pure math (parabola), not physics | High |
| Scripted break animations (sprite swap + debris particles + screen shake) | Fix My Room already does scripted before/after transitions; debris particles are cosmetic | High |
| Slow-mo as a scripted effect (timeScale 0.3× on the collapse animation + sound) | Cosmetic time-scaling of an animation sequence; does not need real physics | High |
| Persian RTL UI text, Vazirmatn-style fonts, Persian digits | Worked in both previous builds | High |
| 9-page structure (MainMenu, LevelSelect, Gameplay, Collection, Shop, Settings, Win, DailyReward, Chest) | Both builds shipped all pages | High |
| Progress save between sessions (localStorage) | Fix My Room progress saved between sessions — must be re-verified for this build | Medium (verify) |
| Share card image (before/after screenshot + level + stars) via Web Share API / download | Standard web API; Pillowfort can generate a canvas snapshot | Medium (verify) |

## 1.2 What Pillowfort CANNOT be trusted with

| Limitation | Why | Consequence for the design |
|---|---|---|
| **Real 3D physics** | Royal Smash is a **3D** game. Both Pillowfort builds are 2D. There is zero evidence Pillowfort builds 3D physics. | **Smash Lab must be 2D side-view.** A 3D Royal Smash clone in Pillowfort is a NO-GO. |
| **Deterministic structural simulation** (load-bearing supports, exact collapse chains) | Gemini-generated physics is approximate: blocks clip, towers wobble, chain reactions trigger inconsistently. Royal Smash's own reviews note physics quirks. | **Win condition must NEVER depend on an exact collapse.** Win = "destroy all ★-marked target blocks" (a block counts destroyed when hit hard enough OR when it falls below the ground line). The player can always aim directly at the target. Collapse is spectacle, not the win rule. |
| **Exact coin math** | Proven twice: Bus Rush invented a combo system (+10/+20/+30…) and its win screen showed +380 while fewer coins were actually added; Fix My Room invented coin packs 500/1,500/4,000 vs GDD 800/3,500/8,000. | Every amount must be stated as an exact number in the spec AND re-checked in the audit. No formula-only specs ("coins scale with level" will be invented). |
| **Feature-level gating** | Proven: VIPs appeared in Level 1 (spec: L11+). | Every feature gets an "ONLY from level N" line (§2.3). Audit checks the level each feature FIRST appears. |
| **Branding / title** | Proven twice: Bus Rush was titled "Tehran Transit Jam" with no ZingPlay logo; Fix My Room's splash was recreated instead of using the uploaded image. | Branding lines on EVERY screen (§2.4). Audit compares splash pixel-by-pixel against the uploaded image. |
| **Image reliability** | Proven twice: blank Collection thumbnails, empty driver portraits, blank Shop/DailyReward icons, blank Win Before/After preview. | Image rule (§2.5): every thumbnail is a generated image; a blank frame is a P0 defect, not a cosmetic issue. |
| **Invented systems** | Proven: unrequested combo system in Bus Rush. | "DO NOT ADD" list (§2.2) is a hard spec clause, and any invented system is flagged in the audit — never treated as a fix. |
| **Per-level deep links / user-generated level sharing** | Pillowfort has no backend, no accounts, no server storage. One project = one URL. | "Shareable levels" CANNOT mean a link to a level or a level uploaded to a server. It means (a) a share card image, and (b) a level CODE (§1.4). |
| **Real IAP / Bazaar payments** | A Pillowfort web game has no Bazaar IAP, no Tapsell. Shop prices are display-only. | All IAP in this build is **visual/STUB only**. Real monetisation needs a different build target. See §1.5. |

## 1.3 Recommended build shape — 2D side-view physics puzzle

- **Camera:** fixed 2D side view, portrait 1080×1920 layout. Cannon bottom-left, structure centre-right, ground line at bottom 20%.
- **Controls:** drag anywhere on the cannon to set angle (15°–85°) + power (0–100%) with a live dotted trajectory preview; release to fire. One ball per drag. Tap the Slow-Mo button (1×/level, from L11) before firing.
- **Physics model the spec must demand:** "2D rigid blocks with gravity, mass by material, break-on-impact-HP (not structural simulation). A block is DESTROYED when its HP reaches 0 OR when it falls below the ground line. Falling blocks deal damage on impact. No block may pass through another block or the ground. If the physics engine cannot guarantee this, use scripted break animations instead of real physics for that block."
- **Fallback rule (write this into the GDD):** if in the audit a block behaves non-physically (passes through, floats, never falls), the fix is NOT "tune the physics" — the fix is to convert that block to scripted HP-break (hit → crack → break animation). Scripted break is the reliable path; real physics is the nice-to-have.
- **Slow-mo:** automatic 0.3× for 1.5 seconds when the LAST target block is destroyed (the money shot) + manual Slow-Mo button 1×/level from L11 (0.3× for 3 seconds, tapped before firing). Slow-mo is FREE and unlimited in the sense above — never an energy, never a purchase, never a rewarded-ad gate in v1. I disagree with any design that makes slow-mo a consumable: it is the game's signature moment and gating it kills the Wednesday video hook.
- **Level length:** 20–60 seconds (1–3 min is Royal Smash's range; ours must be shorter — ZingPlay sessions are 2–5 min total, 4–8 levels per session).

## 1.4 What "shareable levels" means — locked definition

| Meaning | Verdict | Spec wording |
|---|---|---|
| A link that opens exactly that level | **IMPOSSIBLE in Pillowfort** — one project URL, no per-level deep links guaranteed | DO NOT specify it. If Pillowfort happens to support URL params, the audit may note it as a bonus, never a requirement. |
| A level uploaded to a server for friends to play | **IMPOSSIBLE** — no backend, no accounts | DO NOT specify it. |
| **Share card image** (before/after: structure intact → rubble, level number, stars, balls used, "من مرحله ۲۳ رو با ۲ توپ خراب کردم!") + ZingPlay logo small in corner, shared via Web Share API / download to Instagram, WhatsApp, Telegram | **POSSIBLE — this is the share feature** | Specify exactly: card layout, text lines, logo size/position. Audit: generate a card from a real win and check every element. |
| **Level code** (e.g. `SL-023`): a short code shown on the Win screen and on Level Select; a friend types the code on their Level Select to jump to that level (only if already unlocked by progress OR code unlocks just that level for one play) | **POSSIBLE in principle, MUST BE VERIFIED** — it is just a text input + level jump, no server needed | Specify as: "Level Select has a 'Enter code' field. Typing SL-023 opens Level 23." Audit must verify it works; if Pillowfort cannot build it, cut it and keep the share card only. Never let a failed code field block launch. |

## 1.5 Distribution contradiction — the coordinator must resolve this BEFORE Stage 2

The weekly sprint template ends Friday with "soft-launch Iran: publish on Cafe Bazaar / Myket, check D1 and rating". **A Pillowfort build cannot do this.** It produces a web link, not an APK. There is no Bazaar IAP, no Tapsell, no store listing, no D1 to measure in Bazaar analytics. The same contradiction already applies to Fix My Room (web link only) — Bus Rush is the only game with a real APK.

For Smash Lab, "launch" in the Pillowfort world means: **share the game link on Telegram / Instagram / Rubika, measure link opens and plays, and run the Wednesday 15-second video test as the kill/scale gate.** If the user requires a Bazaar/Myket launch for Game 03, the verdict flips to NO-GO for Pillowfort and the game needs the Unity/Antigravity pipeline (which the standing rule forbids) or a different build target. This is not a detail — it decides what "done" means (§3.4). **Do not let Stage 2 write a GDD that promises a Bazaar launch from a Pillowfort build.**

## 1.6 Recommended build shape — short spec + follow-up edit list (per the skill's alternatives)

Never paste the full GDD in one go. One paste drops details (proven risk in both builds).

| Step | Content | Size |
|---|---|---|
| **Part A — first build** | Core loop + L1–L10 + physics rules (§1.3) + branding lock (§2.4) + DO NOT ADD list (§2.2) + tool/object caps (§4.4) | ~1 page of pasted text |
| **Part B — edit 1** | Levels 11–50 table (§4.1) + tool unlocks | One conversational edit |
| **Part C — edit 2** | Meta: Collection, Shop, DailyReward, Chest, stars, coins (§4.2–4.3) | One conversational edit |
| **Part D — edit 3** | Share card + level code + slow-mo button | One conversational edit |
| **After each edit** | Re-play L1 end-to-end and re-check HUD coins. One edit at a time, never two edits in one message. Record the exact edit text sent. | — |

---

# 2. SPEC ARCHITECTURE — how the GDD must be written for Pillowfort

## 2.1 General rules (apply to every section of the GDD)

1. **Every number is exact, never a formula alone.** Write both: the formula AND the worked table (e.g. "Win = 30 + 5×level. L1 = 35, L10 = 80, L25 = 155, L50 = 280."). Pillowfort invents numbers when it only gets a formula.
2. **Every feature has a level gate in the same sentence that introduces it.** Never "VIPs appear later" — always "VIPs appear ONLY from Level 11".
3. **Every screen carries its branding line.** Title + logo placement is specified per screen, not once in a branding section Pillowfort will ignore.
4. **Every list is closed.** "The game has EXACTLY these 5 tools" — not "tools include…". Open lists invite invention.
5. **Every "DO NOT" is a numbered clause**, not a paragraph. Pillowfort obeys short prohibitions better than prose.

## 2.2 "DO NOT ADD" list — verbatim guard clauses for the GDD

> **DO NOT ADD — these systems do NOT exist in Smash Lab. Do not invent them, do not add them as "improvements", do not add them because other games have them:**
> 1. DO NOT ADD a combo / streak multiplier system. There is no combo counter, no +10/+20/+30 chain bonus, no multiplier of any kind. Coins come ONLY from §4.2.
> 2. DO NOT ADD lives, hearts, energy, or a timer. There is no fail state for running out of time. A level ends ONLY when the player runs out of balls OR destroys all target blocks.
> 3. DO NOT ADD a second currency. There is ONE currency: coins. No gems, no stars-as-currency, no tickets.
> 4. DO NOT ADD a new tool, ball, material, or smashable object beyond the exact lists in §4.4. No "ice ball", no "fire ball", no "laser", no new material.
> 5. DO NOT ADD a leaderboard, PvP, multiplayer, or friend system. Sharing is ONLY the share card and the level code (§1.4).
> 6. DO NOT ADD a shop item, coin pack, or price beyond the exact tables in §4.3. Coin packs are EXACTLY Small 800 / Medium 3,500 / Large 8,000. No other pack exists.
> 7. DO NOT ADD an interstitial ad before Level 3, in the middle of a level, or on the Win screen. Interstitials appear ONLY after every 3rd level (3, 6, 9, …).
> 8. DO NOT ADD a "Continue after fail" purchase or rewarded retry. There is no fail screen to continue from.
> 9. DO NOT RENAME the game. The title on every screen is EXACTLY "Smash Lab — آزمایشگاه خرابکاری" with the ZingPlay logo. Never "Tehran Smash", never "Smash Time", never any other title.
> 10. DO NOT CHANGE any amount in this document. If an amount looks wrong, keep the document's amount and flag it — do not "fix" it by inventing a new one.

## 2.3 Feature-level gating — exact wording the GDD must use

| Feature | Gate (verbatim) |
|---|---|
| Cannonball (standard ball) | "Available from Level 1. It is the ONLY ball in Levels 1–5." |
| Heavy Ball | "Available ONLY from Level 6. It does NOT appear in Levels 1–5, not in the tool bar, not greyed out, not locked — it does not exist on screen before Level 6." |
| Bouncy Ball | "Available ONLY from Level 11." |
| Bomb Ball | "Available ONLY from Level 16." |
| Multi-ball (3 balls, one shot) | "Available ONLY from Level 26." |
| Slow-Mo button | "Available ONLY from Level 11. One use per level. Before Level 11 there is NO Slow-Mo button on screen." |
| Stone material | "Stone blocks appear ONLY from Level 16." |
| Metal material | "Metal beams appear ONLY from Level 23." |
| Explosive barrel | "Explosive barrels appear ONLY from Level 16." |
| Decoy supports (fake weak points) | "Decoy supports appear ONLY from Level 39." |
| Two-tower levels | "Two-tower levels appear ONLY from Level 46." |
| Daily Reward | "Daily Reward popup appears on first open each day. It does NOT appear inside a level." |
| Chest | "Chest appears ONLY after Levels 5, 10, 15, …, 50. Exactly 10 chests. No chest at any other level." |
| Interstitial ad | "Interstitial appears ONLY after Levels 3, 6, 9, …. Never before Level 3, never mid-level." |
| Share card | "Share card is offered ONLY on the Win screen. Never on MainMenu, never mid-level." |
| Level code field | "Level code field exists ONLY on Level Select. Nowhere else." |

## 2.4 Branding — exact lines for every screen (Pillowfort overrode the title twice; per-screen lines are the guard)

> **Title lock (repeat on every screen spec):** "The game title on EVERY screen is 'Smash Lab' in English and 'آزمایشگاه خرابکاری' in Persian, with the ZingPlay logo (yellow Z-lightning in a circle) at the top. The slogan 'One Tap. Instant Joy. / یه لمس، یه دنیا لذت' appears on MainMenu ONLY."
> - **MainMenu:** ZingPlay logo top-centre; title "Smash Lab — آزمایشگاه خرابکاری" below it; hero image: cannon aiming at a tower of clay pots and a watermelon, mid-collapse, slow-mo dust in the air; big yellow PLAY button "بزن بریم!"; coins counter top-right; Collection / Shop / Settings buttons.
> - **Splash / loading:** "Use the uploaded splash image EXACTLY as provided. Do NOT recreate it, redraw it, or generate a new splash. If the uploaded image cannot be used, show a plain Zing Yellow #FFD60A screen with the ZingPlay logo centred — never a generated scene."
> - **LevelSelect:** title "Smash Lab" + ZingPlay logo at top; 50 round level buttons on a 5-zone path; each zone in its own hero colour; locked levels grey + 🔒; current level violet; completed levels show stars.
> - **Gameplay HUD:** "Smash Lab" small + ZingPlay logo top-left; coins top-right; level "سطح ۱۲" top-centre; balls remaining as ball icons (never a number alone); Slow-Mo button ONLY from L11.
> - **Win screen:** title "آفرین! 🎉" + "Smash Lab" + ZingPlay logo; Before/After card (structure intact → rubble); coins earned (exact number); stars with reason if a star was lost ("۱ توپ اضافه"); buttons: Next Level, Home, Share Card.
> - **Shop / Collection / Settings / DailyReward / Chest:** each screen header shows "Smash Lab" + ZingPlay logo. No screen may show a different game name.
> - **App icon (for the link preview / home-screen icon):** Zing Yellow #FFD60A background + one giant smashing cannonball cracking a clay pot (68% of square), one white sparkle, no text.

## 2.5 Image rules — verbatim guard clauses (blank thumbnails are P0, proven twice)

> 1. "Every Collection thumbnail, Shop icon, DailyReward icon, and Win Before/After preview is a GENERATED IMAGE. Never an empty frame, never a grey circle, never a placeholder silhouette, never a blank box."
> 2. "If an image fails to generate, the item is shown with its coloured flat-vector illustration drawn in code (solid shape + hero colour) — never an empty frame."
> 3. "Collection has EXACTLY 12 smashable objects (§4.4). Each one has ONE thumbnail image. Count the thumbnails in the audit: 12, not 11, not 13."
> 4. "The Win Before/After preview shows TWO images: the structure intact (before) and the rubble (after). Both must be visible images. A blank preview is a P0 defect."
> 5. "The splash screen uses the uploaded splash image exactly (§2.4). A recreated splash is a P0 defect."
> 6. "No Persian text is baked into any image. All Persian text is real UI text."

## 2.6 Other guard clauses Stage 2 must include

- **Coins:** "The coin counter updates IMMEDIATELY when coins are earned. The Win screen number and the MainMenu counter must show the SAME total. A Win screen that shows +380 while the counter adds a different amount is a P0 defect." (Bus Rush lesson, verbatim.)
- **Balls:** "Balls remaining is shown as ball icons. Firing a ball removes EXACTLY ONE icon. The level ends in victory the moment the last ★ target block is destroyed, even if balls remain."
- **Stars:** "Stars are awarded by balls used ONLY (§4.2). Never by time, never by taps, never by score."
- **Save:** "Progress (coins, stars, unlocked level, owned collection items, daily-reward date) is saved after EVERY level and survives closing and reopening the game. If progress is lost on reload, that is a P0 defect."
- **Persian:** "All UI text is Persian first, all numbers are Persian digits, RTL layout. No Latin digits anywhere in the UI."

---

# 3. ACCEPTANCE CRITERIA — Pillowfort audit for Smash Lab

Mirror of the skill's audit checklist, adapted to Smash Lab. Every item is checked by hand-playing, not by reading code (there is no code to read — Pillowfort is a black box).

## 3.1 Page checklist (every GDD page checked)

| # | Page | Check |
|---|---|---|
| P-1 | Splash | Matches uploaded image exactly (§2.4). Recreated splash = P0. |
| P-2 | MainMenu | Title "Smash Lab — آزمایشگاه خرابکاری" + ZingPlay logo + slogan + hero image + PLAY + coins counter. |
| P-3 | LevelSelect | 50 buttons, 5 zones, correct colours, locked/current/completed states, level-code field present. |
| P-4 | Gameplay | HUD (coins, level, balls as icons, Slow-Mo ONLY from L11), cannon, trajectory preview, target blocks marked ★. |
| P-5 | Win | "آفرین! 🎉" + Before/After images (both visible) + exact coins + stars + reason if star lost + Share Card button + Next Level. |
| P-6 | Collection | 12 object thumbnails, ALL images loaded (blank = P0), owned/locked states. |
| P-7 | Shop | EXACT packs/prices (§4.3), Small pack first visible, Remove Ads 29,000, hero pack largest card. |
| P-8 | Settings | Sound, music, language FA/EN, reset progress (with confirm), version. |
| P-9 | DailyReward | 7-day ladder, exact amounts (§4.3), pause-on-miss rule visible, Day 7 + chest. |
| P-10 | Chest | Appears ONLY after L5/10/15/…/50; +75 coins + 25% item chance; opens immediately after the level. |
| P-11 | ZoneComplete | "خراب شد!" + 200 coins + wallpaper + share card button (per zone, 5 total). |

## 3.2 Amount audit (every coin pack / price / reward compared with the GDD)

Check each of these and list EVERY invented or changed amount in a table — never silently accept a different number:

| Item | GDD amount | Build amount | Match? |
|---|---|---|---|
| Win L1 (1★ / 2★ / 3★) | 47 / 57 / 67 | | |
| Win L10 (1★ / 2★ / 3★) | 100 / 110 / 120 | | |
| Win L25 (1★ / 2★ / 3★) | 191 / 201 / 211 | | |
| Win L50 (1★ / 2★ / 3★) | 344 / 354 / 364 | | |
| Destruction bonus | +2 coins per block destroyed | | |
| Zone completion | 200 coins × 5 zones | | |
| Daily ladder Day 1–7 | 75 / 100 / 125 / 150 / 200 / 250 / 300 + Day-7 chest | | |
| Chest | +75 coins + 25% item (cheapest unowned ≤600) | | |
| Coin pack Small / Medium / Large | 800 / 3,500 / 8,000 coins | | |
| Coin pack prices (Toman) | 19,000 / 49,000 / 89,000 | | |
| Remove Ads | 29,000 Toman / $1.99 | | |
| Collection total | 15,750 coins (15 paid items) | | |

## 3.3 Feature-timing audit (level where each feature FIRST appears)

| Feature | GDD first level | Build first level | Match? |
|---|---|---|---|
| Heavy Ball | L6 | | |
| Bouncy Ball | L11 | | |
| Slow-Mo button | L11 | | |
| Bomb Ball | L16 | | |
| Stone material | L16 | | |
| Metal material | L23 | | |
| Multi-ball | L26 | | |
| Decoy supports | L39 | | |
| Two-tower levels | L46 | | |
| Chest | L5 (then every 5) | | |
| Interstitial | After L3 (then every 3rd) | | |

## 3.4 What "DONE" means for a Pillowfort build (replaces the APK checks)

There is no APK, so Bus Rush §14 / Fix My Room §14 APK criteria do not apply. "Done" for Smash Lab means ALL of the following, verified by hand:

1. **Link opens:** the project URL loads in a browser in <5 seconds on WiFi, no login required to play, no error screen.
2. **Plays on mobile width:** at 390px wide (real phone width, per the skill's alternatives) there is no horizontal scroll, the cannon is reachable with one thumb, the trajectory preview is fully visible, and no button is cut off. Desktop-canvas-only verification does NOT count.
3. **L1 play-verified:** L1 played by hand from MainMenu through the Win screen; every tap/drag result recorded; HUD coins after L1 match §4.2 exactly (47/57/67 by stars); stars match the balls-used rule; Next Level unlocks L2.
4. **Progress saves:** close the game, reopen the link, coins/stars/unlocked level are unchanged.
5. **All 11 pages present** (§3.1), all images loaded (§2.5), all amounts match (§3.2), all feature timings match (§3.3).
6. **No invented systems:** any system not in the GDD is listed in the audit as INVENTED and is never treated as a fix. If an invented system changes coin math, it is P0.
7. **Unplayed territory is NAMED as unverified:** levels not hand-played, the Lose/Out-of-balls screen, the chest at L10–L50, the Day-7 reward, the share card from a real win, interstitial timing — each is listed by name with status UNVERIFIED. "Not played" is never written as "passed".
8. **Share link delivered:** the project URL + a 15-second gameplay video (Wednesday test) are the deliverables. There is no store listing.

## 3.5 Audit test list (replaces the Unity T1–T5 batch tests — Pillowfort has no batch tests)

| Group | Tests |
|---|---|
| A. Core loop (8) | A1 L1 zero-text playable (drag → aim → release → hit → win, no reading needed). A2 Trajectory preview matches where the ball lands (3 test shots: low/mid/high power). A3 Ball count decreases by exactly 1 per shot. A4 Target block destroyed by direct hit. A5 Target block destroyed by falling (collapse). A6 Out of balls with targets left → out-of-balls screen, no crash, retry works, no coins lost. A7 Win fires exactly once (replay/double-tap does not double coins). A8 Slow-Mo triggers (auto on final target + manual button from L11) and returns to normal speed. |
| B. Levels + meta (8) | B1 All 50 levels load without a blank screen. B2 Unlock chain: L(n+1) opens only after ≥1★ on L(n). B3 Star rule on L1, L25, L50 (balls-used thresholds). B4 Coin sums match §3.2 for L1/L10/L25/L50. B5 Save → close → reopen → coins/stars/level survive. B6 Zone completion marks zone complete + 200 coins + wallpaper. B7 Daily reward once per day; miss = pause, not reset. B8 Chest every 5th level, +75 coins, 25% item. |
| C. Money + Persian (5) | C1 All UI Persian, RTL, Persian digits, no Latin digits. C2 Shop amounts match §3.2 exactly. C3 Remove Ads 29,000; packs 800/3,500/8,000. C4 Interstitial only after every 3rd level, never before L3, never mid-level. C5 Shop/collection buttons do not crash and take no real payment (STUB/visual only — Pillowfort has no real IAP). |
| D. Physics honesty (4) | D1 No ball passes through a block or the ground (10 test shots). D2 No block floats in mid-air after its support is destroyed (falls or is scripted to break). D3 Chain reaction: destroying a support drops the blocks above it (at least visibly). D4 If D1–D3 fail on any block type, that block is converted to scripted HP-break (§1.3 fallback) — recorded as a defect with the fallback applied, not as "physics tuned". |
| E. Web + share (4) | E1 Loads <5s, plays at 390px width, no horizontal scroll. E2 Share card generates from a real win with correct level/stars/text/logo. E3 Level code SL-023 jumps to L23 (or is cut and recorded as CUT). E4 Project URL recorded; link opens on a second device/browser without login. |

**Total: 29 audit checks (A8 + B8 + C5 + D4 + E4).** No batch tests exist in Pillowfort — every check is a hand-played verification, and the audit report lists each check as PASS / FAIL / UNVERIFIED with the exact observed value.

---

# 4. LEVEL DESIGN AS DATA — 50-level table (PROPOSAL, not design-senior input)

## 4.1 Level bands

Rules never change, only numbers — same principle as Fix My Room §6. One rule set for L1–L50: drag-aim, fire, destroy all ★ target blocks, stars by balls used. Difficulty comes ONLY from: more blocks, harder materials, fewer spare balls, decoys from L39, two towers from L46. **No new mechanic after L26** (Multi-ball is the last one).

| Band | Levels | Zone | Structures | Blocks / level | Materials | Balls allowed | Targets ★ | Win coins (base, 1★)* | Duration est. |
|---|---|---|---|---|---|---|---|---|---|
| 1 | 1–5 | Courtyard / حیاط | 1 | 6 | Wood, clay | 3 | 1 | 47–67 | ~15–25s |
| 2 | 6–15 | Courtyard (6–10) + Kitchen (11–15) | 1 | 10 | + Glass | 3 | 1 | 60–100 | ~20–35s |
| 3 | 16–22 | Kitchen (16–20) + Bazaar (21–22) | 1 | 14 | + Stone, barrel | 4 | 2 | 103–133 | ~30–45s |
| 4 | 23–30 | Bazaar | 1 | 18 | + Metal | 4 | 2 | 116–156 | ~35–50s |
| 5 | 31–38 | Workshop / کارگاه | 2 | 22 | All | 5 | 2 | 139–179 | ~40–55s |
| 6 | 39–45 | Workshop (39–40) + Lab (41–45) | 2 | 26 | All + decoys | 5 | 3 | 162–202 | ~45–60s |
| 7 (finale) | 46–50 | The Lab / آزمایشگاه | 2 towers | 32 | All + decoys | 6 | 3 | 194–224 (L50: 344–364)† | ~60–75s |

\* Win coins (base, 1★) = win bonus (30 + 5×L) + destruction (blocks × 2) + star 0. With 3★ add +20. Worked examples in §4.2.
† L50: win 280 + destruction 64 + star 0/10/20 = 344 / 354 / 364. Band-7 range 194–224 applies to L46–49; L50 is the finale outlier — stated separately so the audit does not flag it as an error.

**Zone boundaries (locked proposal):** Courtyard L1–10 | Kitchen L11–20 | Bazaar L21–30 | Workshop L31–40 | The Lab L41–50. Zone completion = 200 coins + wallpaper + share card. Finale L50 = the Grand Tower (برج بزرگ): 2 towers, 32 blocks, all materials, 3 targets, 6 balls.

**Disagreement I state plainly:** I do NOT agree with a 1–3 minute level length (Royal Smash's range). ZingPlay sessions are 2–5 minutes for 4–8 levels; a 3-minute level kills the session. My band durations above (15–75s) are the design constraint, and if playtesting shows levels running over 90 seconds, the fix is fewer blocks — not more balls.

## 4.2 Coins and stars — exact model (mirrors Fix My Room §8, recomputed)

- **Win bonus:** 30 + 5×level. L1 = 35, L10 = 80, L25 = 155, L50 = 280. Σ L1–50 = **7,875**.
- **Destruction:** +2 coins per block destroyed. Band totals: 60 + 200 + 196 + 288 + 352 + 364 + 320 = **1,780**. (Blocks per level × 2 × levels per band; assumes the player destroys all blocks — partial destruction pays proportionally, which is honest and self-balancing.)
- **Stars (by balls used ONLY):** balls allowed B, balls used U. 3★ if U ≤ B−2; 2★ if U = B−1; 1★ if U = B. Star bonus: 3★ +20 / 2★ +10 / 1★ +0. Average 2★ over 50 levels = **500**.
- **Level earnings total (50 levels, avg 2★): 7,875 + 1,780 + 500 = 10,155 coins.**
- **Worked examples (audit anchors):**

| Level | Win | Destruction | Base (1★) | With 2★ | With 3★ |
|---|---|---|---|---|---|
| L1 | 35 | 12 | **47** | 57 | 67 |
| L10 | 80 | 20 | **100** | 110 | 120 |
| L25 | 155 | 36 | **191** | 201 | 211 |
| L50 | 280 | 64 | **344** | 354 | 364 |

⚠️ **Correction vs my own first draft:** L25 base is 191, not 190 — 155 + 36 = 191. (Fix My Room's L25 was 200 because its step count differs; do not copy 200 here.) The §3.2 audit table uses 191/201/211 for L25. Stage 2 must recompute this table from the final block counts — if block counts change, these anchors change with them.

## 4.3 Economy — sources, sinks, gap (mirrors Fix My Room §8.4, recomputed)

| Source | Coins |
|---|---|
| 50 levels (avg 2★) | 10,155 |
| Zone completion (5 × 200) | 1,000 |
| Daily ladder, 14 days (2 × 1,200) | 2,400 |
| Chests (10 × 75) | 750 |
| Day-7 chest (2 × 75) | 150 |
| **Free grand total** | **14,455** |
| Paid collection (15 items, same ladder as Fix My Room: 150–1,800) | 15,750 |
| **Gap** | **1,295** |

- **Gap 1,295** is closed by ~6 rewarded Double-Coins ads (avg level ≈ 203 coins) or 1 Medium pack (3,500). **Small pack 800 is deliberately BELOW the gap** (same ladder logic as Fix My Room) — a player with the full gap still needs 495 more after Small, pushing to Medium or ads. This is intentional, not a pricing error.
- **Week 1 check (L1–20 + full streak):** levels 2,250 (win 1,650 + stars 200 + destruction 400) + daily 1,200 + chests 300 + Day-7 75 + zones 400 = **4,225**; first 7 paid items cost 4,150 → 75 coins left. Same shape as Fix My Room — deliberately consistent across games.
- **First paid item (150 coins) affordable after 3 levels at 1★:** L1 47 + L2 52 + L3 57 = 156 ≥ 150. (At 3★: 67 + 72 = 139 after 2 levels — still 3 levels. State "after 3 levels" in the GDD, not 2.)
- **IAP (same as Fix My Room — consistency across the brand):** Remove Ads **29,000** Toman / $1.99 (NOT Bus Rush's 49,000 — same argument as Fix My Room: destruction game, ads less painful; price decision still open for the user, flagged in §6). Coin packs Small 800 / 19,000, Medium 3,500 / 49,000, Large 8,000 / 89,000. Hero pack: **"Smash Lab Pro Kit" — 69,000 Toman / $3.99** (golden cannon skin + golden wrecking ball + 1,000 coins, NOT buyable with coins). **All IAP is STUB/visual-only in the Pillowfort build** — no real payment exists (§1.2).
- **Ads:** interstitial ONLY after every 3rd level (3, 6, 9, …), never mid-level, never before L3. Rewarded, capped: Double Coins (Win screen, 1×/level), Extra Ball (in level, 1×/level — gives +1 ball when out of balls; this is the "Continue" equivalent, but it grants a ball, not a level skip), Open Chest Early (1×/day), Daily Job Bonus 2× (1×/day). Rewarded NEVER gives a tool, a star, a level skip, or a full zone. **Note:** "Extra Ball" is the one rewarded placement that did not exist in Fix My Room — it exists here because Smash Lab HAS a fail state (out of balls) and Fix My Room did not. Do not copy Fix My Room's "Continue After Fail" wording; the mechanic is different.
- **Daily ladder (same as Fix My Room, deliberately below Bus Rush):** 75 / 100 / 125 / 150 / 200 / 250 / 300 + Day-7 chest = 1,200/week. **Miss = PAUSE, not reset** (Fix My Room locked rule — keep it consistent across games; the Design-vs-Monetization disagreement from Game 02 was resolved to pause in the locked GDD).
- **Revenue split expectation:** 85–90% ads / 10–15% IAP in Week 2 (same as Fix My Room — destruction game, ad-led). **Honest caveat:** in a Pillowfort web build there is NO ad SDK and NO real IAP, so Week-2 revenue from this build is effectively zero until a distribution/payment path exists. The economy above is the design for the real launch, not a promise about the Pillowfort link. Do not report Pillowfort revenue projections as if ads were serving.

## 4.4 Caps — the hard limits (Fix My Room capped at 5 rooms / 12 items; Smash Lab caps are)

| Cap | Number | Justification |
|---|---|---|
| Zones | **5** | Same as Fix My Room's 5 rooms. 5 zones × 10 levels = 50 levels. A 6th zone is a post-launch drop, not v1. |
| Smashable objects | **12** | Same as Fix My Room's 12 items. 12 objects fill 50 levels by recombination (different materials, counts, arrangements) — never by adding a 13th object. List in §4.5. |
| Balls / tools | **5** | Fewer than Fix My Room's 4 tools would be too few for a destruction game; more than 5 breaks the tool bar and the level-gating table. 5 balls + Slow-Mo feature (not a ball). |
| Materials | **4** (wood, glass, stone, metal) | Materials ARE the difficulty curve. A 5th material is a post-launch drop. |
| Targets per level | **1–3** | More than 3 targets makes the win condition unreadable on a phone screen. |
| Blocks per level | **max 32** (L46–50) | Above 32, the structure does not fit portrait width at readable size. |
| Visible objects per level | **max 8 distinct object types on screen** | Readability cap — same spirit as Fix My Room's "max 5 visible items per level", loosened because blocks are smaller than furniture. |

## 4.5 The 12 smashable objects (closed list — silhouette-first, Iranian read)

| # | Object | Material | Hits to break | Zone(s) | Iranian read / visual lock |
|---|---|---|---|---|---|
| 1 | Wood crate / جعبه چوبی | Wood | 1 | All | Plain pine crate, rope handles |
| 2 | Glass pane / شیشه | Glass | 1 | Kitchen+ | Shatters into shards; window glass |
| 3 | Clay pot / کوزه سفالی | Clay | 1 | Courtyard | Terracotta, the L1 hero object |
| 4 | Watermelon / هندوانه | Soft | 1 | Courtyard, Bazaar | Green rind, red splash — the viral visual |
| 5 | Stone block / بلوک سنگی | Stone | 2 | L16+ | Grey, cracked on first hit |
| 6 | Metal beam / تیر آهن | Metal | 2 | L23+ | Rusty I-beam; falls, does not shatter |
| 7 | Copper pot / دیگ مسی | Metal | 2 | Kitchen, Bazaar | Hammered copper — the Bazaar hero |
| 8 | Old CRT TV / تلویزیون قدیمی | Mixed | 2 | Workshop | Rounded CRT, static burst on break |
| 9 | Samovar / سماور | Metal | 2 | Kitchen, Bazaar | Copper/brass, steam burst on break — brand continuity with Fix My Room |
| 10 | Tire / لاستیک | Rubber | 2 | Workshop | Bouncy — deflects weak shots |
| 11 | Explosive barrel / بشکه انفجاری | Explosive | 1 | L16+ | Red barrel; area damage to neighbours |
| 12 | Cardboard box / جعبه مقوایی | Soft | 1 | All | Light, flies far when hit — comic relief |

**Object reuse rule:** the same 12 objects appear across zones with different damage states and arrangements — never a new object per zone. The last new object (explosive barrel) arrives at L16; L17–50 have no new objects. **Honest risk (same as Fix My Room's L32–50 risk):** if playtesting shows boredom around L20, the fix is a new arrangement/material mix, not a 13th object — and that fix is not in this spec.

## 4.6 Tools (balls) — closed list

| # | Ball | Unlock | Effect | Visual |
|---|---|---|---|---|
| 1 | Cannonball / توپ معمولی | L1 | Standard damage 1 | Iron ball |
| 2 | Heavy Ball / توپ سنگین | L6 | Damage 2, slow arc, smashes stone in 1 hit | Big dark ball, 1.5× size |
| 3 | Bouncy Ball / توپ جهنده | L11 | Damage 1, ricochets off hard surfaces, 2 bounces | Red rubber ball |
| 4 | Bomb Ball / توپ انفجاری | L16 | Damage 2 + area damage to neighbours | Black ball, sparking fuse |
| 5 | Multi-ball / سه‌توپ | L26 | Fires 3 balls at once, damage 1 each | Three small gold balls |

**Tool rule:** the player picks ONE ball per shot from the bottom bar (only unlocked balls shown — locked balls do not appear at all, not greyed out, per Fix My Room §12.3). No durability, no upgrades, no crafting in v1.

---

# 5. RISKS

| # | Risk | Severity | Mitigation (locked into the design) |
|---|---|---|---|
| R1 | **Physics breaks first.** Balls pass through blocks, towers float, chain reactions never trigger, or the game is unwinnable on some level because the target is shielded by a physics quirk. | **HIGHEST — this is the #1 slip risk.** The entire game IS the physics. | Win condition = target-block destruction, never exact collapse (§1.2). Scripted HP-break fallback (§1.3). Audit group D (§3.5) tests physics honesty on 10 shots before any other group is called done. If physics fails on >2 block types, ship with scripted break for those types — do not spend the week "tuning" Gemini physics. |
| R2 | **Spec-length risk: one paste drops details.** The full GDD is far longer than one Pillowfort paste; dropped details become invented details. | High | Short-spec + edit-list build shape (§1.6). Part A first, then one edit at a time. After each paste, confirm the accepted text back from the build (spot-check: title, L1 balls, coin amounts). |
| R3 | **Edit drift: each conversational edit breaks something that worked.** Proven pattern in both builds (a fix in one area regresses another). | High | One defect list, one edit at a time, never two edits in one message. After EVERY edit: re-play L1 end-to-end + re-check HUD coins. Record the exact edit text sent. If an edit regresses L1, revert that edit first, do not patch around it. |
| R4 | **Usage-limit / queue risk.** Pillowfort session/weekly limits are unpublished; a build takes ~24–46 min and may queue. | Medium | If the build queues: wait, do NOT resend the prompt (a resend risks replacing the game or double-queueing). Check the project URL first — the build may have landed while the UI still showed "queued". Keep the Tue build window as the whole day, not a 1-hour slot. If the limit is hit mid-week, Thu fixes slip to Fri and the share link ships with known defects listed — never send a second "new game" prompt to work around a limit. |
| R5 | **Image breakage (proven twice).** Collection thumbnails, Win preview, or Shop icons blank. | Medium–High | Image rules §2.5 + audit §3.1 P-1/P-5/P-6. Budget Thu for image regeneration; if an image cannot be generated after 2 attempts, use the flat-vector fallback (§2.5 rule 2) — never ship a blank frame. |
| R6 | **Invention (proven twice).** Combo system, wrong amounts, wrong-level features, renamed title. | High | DO NOT ADD list (§2.2) + per-screen branding (§2.4) + amount audit (§3.2). The audit lists invented systems as defects; an invented system that changes coin math is P0. |
| R7 | **Distribution gap (§1.5).** No APK, no Bazaar/Myket launch, no real ads/IAP from a Pillowfort build. | **Structural** | Coordinator decision BEFORE Stage 2: is the web link + video test an acceptable "launch" for Game 03, or does Game 03 need a different build target? Do not write the GDD until this is answered. |
| R8 | **Level-length creep.** Levels drift to 2–3 min (Royal Smash range) and kill the 2–5 min session. | Medium | Band durations in §4.1 are acceptance criteria (AC: no level over 90s in playtest). Fix = fewer blocks, not more balls. |
| R9 | **Repetition after L16.** Last new object at L16; L17–50 reuse the same 12. | Medium | Same risk Fix My Room accepted for L32–50. Mitigation: arrangement/material variety + decoys (L39) + two towers (L46). If testers report boredom ~L20, the fix is outside this spec (new zone drop post-launch). |

---

# 6. EFFORT / FIT — does this fit the Mon→Fri week as a Pillowfort build?

**Yes — IF the 2D downgrade (§1.3) and the web-link distribution (§1.5) are accepted. It does NOT fit as a 3D game or as a Bazaar launch.**

## 6.1 Day-by-day plan (Pillowfort week — note this differs from the Unity Mon→Fri template)

| Day | Work | Output / gate |
|---|---|---|
| **Mon — Spec** | Stage 2 GDD written from this analysis (short-spec Part A + edit list B/C/D). Splash image prepared + uploaded. Design senior reconciles §4 numbers. Coordinator resolves §1.5 distribution question. | GDD locked; Part A text ready; splash uploaded. |
| **Tue — Build** | Paste Part A into a FRESH Pillowfort project (never reuse the Fix My Room project). Guided questions answered. Build runs (~24–46 min, may queue — see R4). Spot-check: title, L1 balls, coins. | Project URL recorded; L1 loads and plays. |
| **Wed — Video test** | 15s video test (two cuts: A = watermelon smash hook, B = tower collapse in slow-mo). Post to Instagram/Telegram. CTR decides kill/scale (provisional 2% line, same as Game 02 — no Bus Rush benchmark on file). Play-verify L1–L5 by hand; run audit groups A + D. | Video CTR recorded; L1–L5 audit done; physics verdict (real vs scripted break) decided. |
| **Thu — Fixes** | Edit 1 (levels 11–50), Edit 2 (meta/shop), Edit 3 (share card + code) — one at a time, L1 re-verified after each. Image regeneration for any blank thumbnails. Run audit groups B + C. | All 11 pages present; amounts match; images loaded. |
| **Fri — Play-verify + share** | Full audit (§3.5, all 29 checks). Play at 390px mobile width. Progress-save test (close/reopen). Share link published on Telegram/Instagram with the video. Unplayed levels/screens NAMED as unverified in the report. | Project URL + video delivered; audit report with PASS/FAIL/UNVERIFIED per check. |

## 6.2 Slip order (what slips first, what gets cut, what NEVER gets cut)

**Slips first (in order):**
1. **Physics polish** — if real physics is unreliable, convert to scripted HP-break (fallback, §1.3). This is a planned downgrade, not a failure.
2. **Levels 31–50 content** — if Thu runs short, ship L1–30 fully verified and mark L31–50 UNVERIFIED (named in the report); do not fake-verify them.
3. **Level code field** — if Pillowfort cannot build it, cut it and keep the share card only (§1.4).
4. **Shop/IAP visuals** — STUB-only anyway; if time is short, Shop shows the exact prices as display text and nothing else.

**Gets cut (acceptable):** level code field; two-tower levels beyond L46 (fold to single-tower with more blocks); Daily Job Bonus rewarded placement; zone wallpapers beyond the 5 zone ones.

**NEVER cut:**
1. L1 zero-text playability (drag → aim → release → win, no reading).
2. Exact coin math on L1–L5 (the audit anchors).
3. Branding lock (title + ZingPlay logo on every screen).
4. The DO NOT ADD list (especially: no combo system, no second currency, no invented amounts).
5. Mobile-width (390px) playability.
6. Progress save between sessions.
7. The Wednesday video test and its CTR kill line — if CTR fails, the game is killed, not re-thumbnailed (same rule as Game 02).

---

# 7. VERDICT — CONDITIONAL GO

**CONDITIONAL GO — build Smash Lab as a 2D side-view physics puzzle in Pillowfort, NOT as a 3D Royal Smash clone.**

**Conditions (all must hold; if any fails, the verdict flips to NO-GO for this build target):**
1. **2D downgrade accepted:** the game is 2D side-view. 3D physics is out of scope for Pillowfort and is not attempted.
2. **Win rule is target-block destruction, never exact collapse** (§1.2). The design must survive approximate physics.
3. **Share = share card + level code** (§1.4). No per-level links, no server uploads.
4. **Distribution is web-link only** (§1.5). No Bazaar/Myket launch, no real ads/IAP from this build. The coordinator must confirm this is acceptable before Stage 2.
5. **Short-spec + edit-list build shape** (§1.6). No single giant paste.
6. **§4 numbers reconciled with the design senior** before the GDD locks (my table is a proposal — see the input-gap note at the top).

**Changes to the concept I require:**
- (a) Royal Smash's 3D cannon → 2D side-view cannon with drag-aim + trajectory preview.
- (b) Royal Smash's structural-collapse win → ★-target-block win (collapse is spectacle only).
- (c) "Shareable levels" redefined as share card + level code (§1.4) — the roadmap's phrase cannot mean what it sounds like in Pillowfort.
- (d) Slow-mo is free (auto on final target + 1×/level manual from L11) — never a consumable or purchase.
- (e) Level length capped at 15–75s per band (§4.1), not Royal Smash's 1–3 min.
- (f) Fail state EXISTS here (out of balls) — unlike Fix My Room — and its rewarded placement is "Extra Ball", not "Continue After Fail".

**Flips to NO-GO if:** the user requires 3D physics; the user requires a Bazaar/Myket APK launch this week; the design senior rejects the 2D downgrade or the target-block win rule; or the Wednesday video CTR fails (kill rule, same as Game 02).

---

# 8. DECISIONS NEEDED BEFORE STAGE 2 (for the user / coordinator)

1. **Distribution (§1.5):** is a web link + video test an acceptable "launch" for Game 03, or does Game 03 need a non-Pillowfort build target?
2. **2D downgrade:** accept 2D side-view, or reject (→ NO-GO for Pillowfort)?
3. **§4 numbers:** design senior to confirm/replace my proposed level table and economy (input gap — no design numbers were supplied for this analysis).
4. **Remove Ads price:** 29,000 (Fix My Room precedent) vs 49,000 (Bus Rush precedent)? Same open question as Game 02.
5. **Hero pack:** "Smash Lab Pro Kit" 69,000 Toman (golden cannon + golden ball + 1,000 coins) — approve, or propose another hero?
6. **Share card vs level code:** if Pillowfort cannot build the code field, is the share card alone enough for the "shareable levels" promise?
7. **Daily streak:** pause on miss (Fix My Room locked rule — recommended, keep consistent) vs reset?
8. **Wednesday video:** two cuts (A = watermelon smash hook, B = slow-mo tower collapse) — approve the hooks?

---

# 9. SOURCES AND HONEST LIMITS

- Royal Smash mechanic: web search 2026-12-06 (royasmashreelsonline.com, royasmashreels.com, royasmashreelshouse.com — independent guide sites, not the developer). No install figures were verified for Royal Smash in this analysis; market sizing is the market senior's job, not mine.
- Pillowfort behaviour: builds 01–02 as recorded in MEMORY.md + the pillowfort_game_build skill. No Pillowfort documentation was consulted for physics capability — the 2D-only judgement rests on the two observed builds (both 2D) and the absence of any 3D evidence.
- All coin sums in §4.2–4.3 were computed by hand in this analysis: win Σ 7,875 ✓ (1,500 + 6,375); destruction 1,780 ✓ (60+200+196+288+352+364+320); stars 500 ✓; level total 10,155 ✓; free grand total 14,455 ✓; gap 1,295 ✓; Week-1 4,225 ✓ (2,250+1,200+300+75+400); first item after 3 levels 156 ≥ 150 ✓. The L25 correction (191, not 190) is flagged in §4.2.
- **What this analysis does NOT do:** market sizing for Royal Smash / destruction games in Iran, art direction, sound design, or the GDD itself (Stage 2).


---

# STAGE 1 — BEFORE-ANALYSIS (Senior Game Designer): Game 03 — Smash Lab / آزمایشگاه خرابکاری

**Role:** Senior Game Designer — Stage 1 BEFORE-analysis only. **No GDD was written.**
**Note on this file:** the Pillowfort Lead's analysis above was already in this file when I wrote mine. I have appended my analysis below without changing theirs. Where we disagree, I state it plainly in §0 — the coordinator must resolve it before Stage 2, because the two analyses propose different core verbs.

## §0. DISAGREEMENT WITH THE PILLOWFORT LEAD — stated first, so nothing is hidden

The Pillowfort Lead (§1.3 above) proposes **drag-to-aim cannon + real 2D physics**, with the win rule "destroy all ★-marked target blocks" and collapse as spectacle. I propose **tap-only + scripted collapse**, with no cannon and no aiming at all. This is a real disagreement about the core verb, not a detail:

- **My case for tap-only:** (a) the ZingPlay brand rule is "One Tap. Instant Joy." and the 3-second rule — Bus Rush and Fix My Room are both tap-only, one hand, portrait; drag-to-aim breaks the brand's one-tap contract and is harder one-handed on a bus. (b) The Pillowfort Lead's own §1.2 admits Gemini physics is approximate (blocks clip, towers wobble, chains trigger inconsistently) — so a design whose fun depends on aiming at a physics simulation is building its core loop on the least reliable part of the platform. My scripted collapse makes the chain reaction deterministic and authored. (c) Royal Smash's aiming is the part Pillowfort is *least* likely to reproduce faithfully (trajectory preview + parabolic shots + material break-on-impact), while its *feeling* (pick a weak spot, watch everything fall) survives the tap translation intact.
- **Their case, stated fairly:** drag-aim is closer to Royal Smash (the trend being chased), trajectory preview is pure math (High confidence), and tap-only loses the aiming skill that makes Royal Smash a puzzle rather than a toy. They also note 2D physics with falling blocks is evidenced in builds 01–02.
- **What the coordinator must decide:** tap-only scripted (my §1–§6 below) OR drag-aim physics (their §1–§4 above). They cannot both be the GDD. My recommendation: tap-only — because when Pillowfort physics misbehaves, the drag-aim game has no fallback except "tune the physics" (which their own §1.3 fallback admits means converting blocks to scripted break anyway — i.e. converging to my design after losing a day).
- **Economy also differs and must be reconciled:** my model pays +5 per target smashed (level earnings 9,120; gap 680 on a 13,950 collection); theirs pays +2 per block destroyed (level earnings 10,155; gap 1,295 on a 15,750 collection). Both are internally computed; Stage 2 must pick one formula, not blend them.

**Sources & honesty note (mine).** Royal Smash figures below are sourced from an AppBrain search on 2026-12-06. All coin/retention arithmetic is recomputed from the Fix My Room GDD v1.0 formulas (verified in its audit appendix), not measured — it is a model for the Monetization senior to lock, not a fact. No live Cafe Bazaar / Myket check for Persian smash games was possible in this session (no browser) — that is an open blocker (§7, item 1). D1 projections are estimates.

---

## §1. UNIFIED CONCEPT (Game Designer's proposal)

**One-liner (EN):** Tap the weak spot, watch the whole tower come down — smash Iranian household junk with the slipper, the frying pan and the rolling pin, but never break grandma's teacup.
**یک خط:** نقطه‌ی ضعف رو بزن، ببین کل برج می‌ریزه — با دمپایی و ماهیتابه و وردنه وسایل خونه‌ی ایرانی رو بشکن، ولی هیچ‌وقت استکان مامان‌بزرگ رو نشکن.

**Core loop (tap-only, ~30 s per level):** a wobbly tower of junk fills the screen → one crack pulses → player picks a tool (bottom bar) and taps an object → it smashes (cracks, pieces fly) → everything above a smashed support falls in a canned collapse animation and smashes on landing, costing 0 taps → all marked targets smashed within the tap budget → **slow-mo final hit** → coins fly → next level. 6–8 levels = a 3–4 min session. **Level 1 is one big vase on a table, one pulsing crack, slipper already in hand — zero text.**

**The ONE twist (not a Royal Smash clone):** Royal Smash is *aim a cannon and fire; physics does the rest*. Smash Lab has no cannon, no aiming and no physics engine. The puzzle is **choosing WHAT to smash**: smash the support and the whole tower collapses for free; smash the top first and you waste taps. And every level from L11 has something you must **NOT** break — مامان‌بزرگ's gold-rimmed teacup, or میشی the cat asleep on the tower. *Royal Smash asks "can you aim?" — Smash Lab asks "do you know what holds it up, and what is precious?"* The shareable moment is the slow-mo final collapse ("share your smash").

**Structure:** 50 levels at launch, 5 lab zones × 10 levels — آشپزخانه Kitchen (L1–10) → انباری Storage (L11–20) → حیاط Yard (L21–30) → پشت‌بام Rooftop (L31–40) → آزمایشگاه بزرگ Grand Lab finale (L41–50). Each zone ends with a full-tower collapse showcase + share card. **Mishi returns** from Fix My Room (continuity mascot) — she sleeps on the tower; disturb her and she jumps off annoyed (comedy, never harmed).

**Meta (Bus Rush shape, fitted):** smashed-object gallery (progress collection, cannot buy) + tool-skin shop collection (coins only); daily ladder (Fix My Room amounts, pause on miss); chest every 5 levels; 1–3 stars; shareable "My Smash" card at each zone completion + a tap-count challenge ("I cleared it in 3 taps — can you?").

**Economy (designer's assumption, for Monetization to lock — arithmetic in §3):** per target smashed +5 coins; win bonus 30 + 5×level; star +20/+10/0. Level earnings 1–50 = **9,120 coins** (targets 745 + win 7,875 + stars 500 at avg 2★). Free grand total over 50 levels + 14 days = **13,270**. Proposed paid collection: 14 tool/lab items totalling **13,950** → **gap 680 coins** (range 180–1,180 by skill). First paid item (150 coins) affordable after 3 levels at 2★, 4 at 1★.

---

## §2. CORE LOOP — exact tap → smash → reward sequence

1. **Enter:** the tower fills the screen; targets carry a small pulsing crack marker; protected objects carry a gold ribbon (teacup) or are visibly asleep (Mishi). No text, no numbers on screen except the tap budget (dots, top).
2. **Choose tool:** bottom bar shows only unlocked tools (locked tools are hidden entirely — Fix My Room rule). L1 has no bar: slipper already in hand.
3. **Tap:** tap an object → it smashes in ≤0.25 s (crack → pieces fly → dust puff). Every tap on any smashable object costs exactly 1 tap from the budget.
4. **Collapse (SCRIPTED, not simulated):** if the smashed object was a support, every object above it with no other support falls in a pre-authored animation (~0.5 s) and smashes on landing — costing 0 taps. The chain is authored in the level table, never computed by a physics engine. This is the Pillowfort translation of Royal Smash's chain reaction.
5. **Feedback:** smashed target = +5 coins flying to the counter immediately; protected hit = dull thud + shake + Mishi opens one eye (or teacup wobbles) + star cap drops.
6. **Win:** all targets smashed → **slow-mo final hit** (~1 s, pieces hang in the air, "SMASH!" pops) → coins fly → stars → next level.
7. **Fail (soft):** taps run out with targets left → «ای بابا! یه بار دیگه» → free instant retry, no coins lost, no punishment. This is the Royal Smash "out of balls" fail, and it is the ONLY fail state. No timer, no lives, no energy — ever.

**Why limited taps instead of a timer (argued):** (a) limited taps IS the Royal Smash mechanic ("every ball counts" — AppBrain listing); copying its timer would be copying nothing, because Royal Smash's tension is ammo, not time. (b) Fix My Room proved the cozy audience accepts a soft, star-only punishment but the market senior's evidence says no timer/no shame; taps-out with a free retry is the same kindness in a different currency — you never lose progress, you just try a smarter order. (c) A timer is Pillowfort-fragile (it invents/overrides timing systems; Bus Rush's timer behaviour was never verified in Pillowfort) and a tap budget is a single integer — the most Pillowfort-proof tension there is.

**Level 1 — zero text (three levels teach the whole game):**
- **L1:** one big گلدان (vase) on a table, full-screen, one pulsing crack. Slipper in hand, no tool bar, no buttons. Tap → vase shatters + coins. Teaches: *tap = smash*.
- **L2:** a teacup stacked on a box. Tap the box → box smashes, cup falls and smashes too (2 for 1). Teaches: *the support is the answer; chains are free*.
- **L3:** two stacks; one has مامان's teacup (gold ribbon) on top. Smash the wrong stack first and the teacup falls and breaks. Teaches: *look before you tap; some things are precious*.
- If L1 needs one word of explanation, the design has failed (Bus Rush golden rule, unchanged).

**Tools — 4 only, each a different smash shape (all deterministic, no physics):**

| Tool | Unlock | Effect | The joke / Iranian read |
|---|---|---|---|
| دمپایی Slipper | L1 | 1 object, 1 damage | The universal Iranian household weapon. The icon of the game. |
| ماهیتابه Frying pan | L6 | 1 object, 2 damage (cracks stone/metal in one tap) | Heavy, loud, satisfying *clang*. |
| وردنه Rolling pin | L16 | Whole horizontal row, 1 damage each | Flattens a whole shelf at once. |
| پتک Sledgehammer | L26 | 1 object, 3 damage + everything above it falls | The boss tool; the collapse trigger. |

Locked tools never appear in the bar (not greyed, not locked — hidden). There is no "wrong tool": every tool works on everything; the skill is efficiency (slipper needs 3 taps on stone, sledgehammer needs 1). Tool choice therefore never blocks a player — it only decides the star.

**Materials (the decision engine):** glass 1 HP (استکان، بشقاب، گلدان), wood 2 HP (قوری، کتری، رادیو، هندوانه), stone/metal 3 HP (تلویزیون CRT، سماور کهنه، آجر). HP is shown as 1–3 crack lines on the object — visible, never numeric.

**12 smashable objects (mirrors Fix My Room's 12-item cap):** استکان چای، بشقاب، گلدان، قوری، کتری، رادیو قدیمی، تلویزیون CRT، هندوانه، آجر/سنگ، قوطی کنسرو، ساعت دیواری، سماور کهنه (L26+ "boss" target, 3 HP). **Protected (never targets, 2 only):** استکان مامان‌بزرگ (gold rim + ribbon) and میشی the cat (asleep on the tower).

**Stars (tap-budget grammar, mirrors Fix My Room — wrong action caps stars, never blocks finishing):**
- **3★** = 0 protected hits AND taps used ≤ par (par = authored minimum taps for the level).
- **2★** = everything else that finishes (≤1 protected hit, or over par).
- **1★** = finish with ≥2 protected hits.
- Fail (taps out) gives no star and a free retry. The result screen states the reason for a lost star («۱ ضربه به استکان مامان‌بزرگ» / «۲ ضربه بیشتر از حد لازم»).

---

## §3. LEVELS — 50 at launch, difficulty by numbers only

**Rule (unchanged from Bus Rush / Fix My Room): rules never change, only numbers.** Same tap, same 4 tools, same star grammar, same collapse rule from L1 to L50. Difficulty comes only from: more targets, more objects, more HP, more protected objects, tighter par. No new mechanic after L26.

| Band | Levels | Zone | Targets / level | Objects / level | Protected | Par (taps) | Tap budget (par+2) | Tools in hand | Duration |
|---|---|---|---|---|---|---|---|---|---|
| A | 1–5 | Kitchen | 1 | 2–3 | 0 | 1 | 3 | Slipper | ~10–15 s |
| B | 6–15 | Kitchen (6–10) + Storage (11–15) | 2 | 3–4 | 0 | 2 | 4 | + Pan (L6) | ~15–25 s |
| C | 16–25 | Storage (16–20) + Yard (21–25) | 2–3 | 5–7 | 1 | 3 | 5 | + Rolling pin (L16) | ~20–35 s |
| D | 26–38 | Yard (26–30) + Rooftop (31–38) | 3–4 | 6–8 | 1–2 | 4 | 6 | + Sledgehammer (L26) | ~30–45 s |
| E | 39–50 | Rooftop (39–40) + Grand Lab (41–50) | 4–5 | 7–10 | 2 | 5 | 7 | All 4 | ~40–60 s |

**Arithmetic (recomputed, show-your-work):**
- Targets total = L1–5: 5×1=5; L6–15: 10×2=20; L16–20: 5×2=10; L21–25: 5×3=15; L26–32: 7×3=21; L33–38: 6×4=24; L39–44: 6×4=24; L45–50: 6×5=30. **Total = 149 targets.**
- Par taps total = 5×1 + 10×2 + 10×3 + 13×4 + 12×5 = 5+20+30+52+60 = **167 perfect taps to beat the game**; budget total = 167 + 50×2 = **267**.
- Level duration: weighted average ≈ (5×12 + 10×20 + 10×27 + 13×37 + 12×50)/50 = 1,611/50 ≈ **32 s/level** → 6–8 levels ≈ **3–4 min session** (inside the 2–5 min brand rule).
- Coins per level = 5 × targets + (30 + 5×level) win + star (20/10/0):

| Level | Targets | Smash coins | Win bonus | Base (no star) | With 3★ | With 2★ |
|---|---|---|---|---|---|---|
| L1 | 1 | 5 | 35 | **40** | 60 | 50 |
| L10 | 2 | 10 | 80 | **90** | 110 | 100 |
| L25 | 3 | 15 | 155 | **170** | 190 | 180 |
| L50 | 5 | 25 | 280 | **305** | 325 | 315 |

- **Level earnings 1–50 (avg 2★):** smash 149×5 = **745** + win Σ(30+5L) = 1,500 + 6,375 = **7,875** + stars 50×10 = **500** → **9,120 coins**.
- **Week 1 (L1–20, avg 2★):** targets L1–20 = 50 → 250 + win Σ L1–20 = 600 + 1,050 = 1,650 + stars 200 = **2,100**; + daily ladder 1,200 + chests 4×75 = 300 + zone completion 2×200 = 400 → **4,000 coins**. First 7 paid items cost 4,150 → week-1 player owns **6 of 14** paid items (3,150), 850 left — one item short of FMR's 7/15; acceptable, and honest.
- **Grand total (50 levels + 14 days):** 9,120 + daily 2,400 + chests 750 + zones 1,000 = **13,270**. Proposed collection 13,950 → **gap 680**. Skill range: all-3★ player → gap **180**; all-1★ player → gap **1,180**. The gap is closable by ~4 Double-Coins rewarded ads (avg level ≈ 182 coins) or one small coin pack — for Monetization to lock.
- **First paid item (150 coins):** 2★ path L1 50 + L2 55 + L3 60 = 165 → after **3 levels**; 1★ path 40+45+50+55 = 190 → after **4 levels**. (FMR's was 3 at 1★; ours is one level later because levels pay fewer coins — fewer taps per level is the price of the faster loop. Flagged, not hidden.)

**Zone boundaries (mirror FMR's room boundaries):** Kitchen L1–10 | Storage L11–20 | Yard L21–30 | Rooftop L31–40 | Grand Lab L41–50. Zone completion = 200 coins + new lab backdrop + shareable "My Smash" card. **Object reuse:** 12 objects fill 50 levels by recombination (new stacks, new materials, new supports) — never a new object per level. Last new object (سماور کهنه) arrives L26; L27–50 have no new object, only new stacks — same honest repetition risk FMR flagged at L32–50, same remedy (new stack shapes, not new objects).

---

## §4. META — Bus Rush shape, fitted to a smashing game

**Two collections, never mixed (FMR §7 rule, adopted):**
- **(A) Progress collection — "گالری خرابکاری / Smash Gallery":** the 12 smashable objects. Smash an object for the first time → its card enters the gallery (intact → smashed before/after). Earned only by smashing; cannot be bought. The gallery screen IS the progress bar (7/12 smashed, 5 silhouettes left).
- **(B) Shop collection — tools & lab skins:** 14 paid items (tool skins + lab backdrops), price ladder 150 / 300 / 450 / 600 / 750 / 900 / 1,000 / 1,100 / 1,200 / 1,300 / 1,400 / 1,500 / 1,600 / 1,700 = **13,950 coins** (assumption for Monetization; sum verified step by step: 150+300+450+600+750+900 = 3,150; +1,000 = 4,150; +1,100 = 5,250; +1,200 = 6,450; +1,300 = 7,750; +1,400 = 9,150; +1,500 = 10,650; +1,600 = 12,250; +1,700 = 13,950 ✓). Coins buy appearance only — no tool ever buys power, taps, or stars. Top 2 items (1,600 / 1,700) level-gated at L30, mirroring FMR's prestige rule.
- **Stars:** max 150 (50×3); shown per level and per zone.

**Daily ladder (FMR amounts, adopted unchanged):** 75 / 100 / 125 / 150 / 200 / 250 / 300 + zone chest Day 7 = **1,200/week**. **Miss = PAUSE, not reset** (FMR locked rule — the audience must not be punished for one missed day).

**Chest every 5 levels (L5, L10, …, L50 — 10 chests):** +75 coins + 25% chance of one free shop item (cheapest unowned ≤600 only, never prestige) — FMR's chest, unchanged. Expected 2.5 free items over the game.

**Return drivers for tomorrow (ranked):**
1. **"Share your smash" card** — after every zone, and after any 3★ finale: a before/after tower card with taps used + stars, shareable to Instagram/WhatsApp/Telegram. The viral loop Bus Rush lacks and FMR only has per-room. Plus a tap-count challenge line: «من با ۳ ضربه تمومش کردم — تو می‌تونی؟» (no server, no leaderboard — the card carries the challenge).
2. Unfinished gallery (silhouettes) + next zone teaser visible on the home screen.
3. Daily ladder + daily smash job (1 bonus level/day, 2× coins, gone if missed — FMR's Daily Repair Job, renamed).
4. Chest every 5 levels + shop rotation (1 item 50% off / 24 h).
5. Collection pressure: last 2 items (1,600+1,700 = 3,300) are the week-3–4 tail.

**Audience fit (honest):** this game leans toward **Amir (23, viral hunter)** more than Sara (28, cozy) — destruction is his energy, not hers. Sara is kept by: the comedy (slipper, Mishi), the protect-the-precious rule (care, not cruelty), zero fail-shame, and the satisfying slow-mo. If playtesters split — Amir loves it, Sara says "why am I breaking things?" — the game still works, but its D1 ceiling is Amir's segment, not Sara's. Do not market it as cozy.

---

## §5. RISKS, KILL SIGNALS, SCOPE CUTS — including Pillowfort

### §5.1 What makes this boring
- **Mindless tapping (risk #1, same as FMR's #1).** If the support is always obvious, every level is "tap the bottom thing". Mitigations, in order: L2 teaches the chain, L3 teaches looking first, protected objects from L11 force a real choice, multi-support towers from L26 (two supports — smash the wrong one and only half falls). If QA shows players 3★ everything without thinking, the fix is **harder par (fewer spare taps), not a new mechanic**.
- **Repetition after L26.** No new objects L27–50 (see §3). Mitigation: new stack shapes (pyramid, bridge, hanging), new materials on old objects, Mishi moving to a different perch each zone. If testers report boredom ~L20, the fix is a new object or stack shape — it is NOT in this analysis and must be designed in Stage 2.
- **The joke wears thin.** A slipper is funny 10 times; 50 times it needs the gallery, the zones and the share cards to carry the charm. The tools must get visually weirder as they unlock (pan → rolling pin → sledgehammer is an escalation of absurdity — keep it).

### §5.2 What makes this confusing
- **Which objects are targets?** Must be readable in under 1 second: pulsing crack = target; gold ribbon = do-not-touch; everything else = structure. If a tester taps the wrong thing twice in L1–L3, the markers have failed, not the tester.
- **Why did that fall?** The collapse must be visibly caused: the smashed support flashes, a 0.2 s pause, then the fall. If objects fall "by themselves" with no readable cause, players learn nothing and the game feels random.
- **Tool confusion.** Four tools with overlapping jobs (pan vs sledgehammer both hit one object) will confuse. Rule for Stage 2: each tool's effect must be visible in its icon (slipper = 1 dot, pan = 2 cracks, rolling pin = a row arrow, sledgehammer = 3 cracks + falling arrow). One icon per job, never reuse (FMR art rule, adopted).

### §5.3 What makes this unbuildable in Pillowfort — the decisive section
Pillowfort builds web games from a pasted text spec; a new prompt REPLACES the game; changes only via conversational edits. It invents systems unasked (Bus Rush got an unrequested combo system; VIPs in Level 1 against the spec) and overrides branding (titled Bus Rush "Tehran Transit Jam", ignored uploaded splash art). Therefore:
- **Real physics is OUT.** No rigid-body simulation, no collision chains, no trajectories, no "objects tumble realistically". The entire design above is built on the substitute: **scripted collapse** — a state machine (intact → cracked → smashed) plus authored fall animations triggered by smashing a marked support. If Pillowfort cannot do even that, the game is unbuildable and the verdict flips to NO-GO (see §6).
- **Aiming is OUT.** Royal Smash's core verb is aim-and-fire (drag to set angle/power). Drag-to-aim is the first thing cut: tap-to-smash replaces it. If Pillowfort reintroduces a cannon or an aim arrow, that is a defect, not a feature.
- **Keep it to one screen, fixed camera, ≤10 objects per level, ≤4 tools, one integer (tap budget) as the only fail condition.** Every number in §3 is chosen so a text spec can state it in one table.
- **Do not depend on uploaded art.** Pillowfort ignored the Bus Rush splash; the design must work with Pillowfort-generated flat-vector art in brand colours, specified in text.
- **Share is the riskiest feature.** Pillowfort web builds may not expose native system share. Stage 2 must specify the fallback first: a screenshot-able share card (the card itself is the feature; the share sheet is a bonus). If even the card fails, cut sharing to a static before/after image — do not let sharing block the core loop.

### §5.4 DO NOT ADD — guards the coordinator must put verbatim in the GDD
1. NO cannon, NO aiming, NO drag, NO trajectory preview.
2. NO real physics engine, NO simulated collisions, NO procedurally generated levels (50 hand-authored level tables only).
3. NO combo system, NO score multiplier, NO VIP objects.
4. NO timer, NO lives, NO energy, NO second currency.
5. NO leaderboards, NO PvP, NO chat.
6. NO new mechanic after L26 (tools, protected objects and chains are all introduced by L26).
7. NO renaming: title is locked — **Smash Lab — آزمایشگاه خرابکاری**; brand colours #FFD60A / #6C2BFF / #FF4D6D / #14101F / #FFF8E6; fonts Vazirmatn / Nunito. Pillowfort must not retitle it.
8. NO extra pages beyond the Bus Rush / Fix My Room 9-page shape (MainMenu, LevelSelect, Collection, Shop, Settings, Gameplay, Win, DailyReward, Chest).
9. NO smashing Mishi — she jumps away annoyed, she is never hit, never harmed, never a target.
10. NO pay-to-win: coins buy appearance only; taps, stars and levels are never for sale.

### §5.5 Kill / scale signals
- **Kill if any:** D1 <30% | session <3 min | Bazaar rating <4.0 | Wednesday video CTR <2% (provisional, same as FMR — no Bus Rush CTR benchmark on file).
- **Scale if all three:** D1 >40%, D7 >10%, rating >4.5.
- **Game-specific early warnings (Day 1 analytics, before D1 is known):** (1) **L2 completion rate** — if players finish L1 but not L2, the chain idea did not land and the game is a one-tap toy; (2) **median taps-used vs par** — if ≥80% of players 3★ every level in L1–10, difficulty is flat and the game will bore by L15; if ≥30% fail L6–10 by taps-out, the budget is too tight; (3) "too easy / boring" or "too hard" in >10% of Week-1 Bazaar reviews → rebalance par/budget immediately, do not wait for Week 2.
- **What flips this to NO-GO:** Pillowfort cannot do scripted collapse (play-verification shows objects falling randomly or not at all); a live Bazaar/Myket check finds a Persian smash game at 50K+ installs; Falcon/Cypher launches a localised version first; the Wednesday video fails and the team wants "another thumbnail" instead of killing; the taps-out fail state is cut (without it there is no game — see §6).

### §5.6 Scope cuts if time runs short (in this order — never cut the chain rule, the protected object, or L1 zero-text)
1. Share card → static before/after image (no share sheet).
2. Slow-mo final hit → 0.5 s freeze-frame + "SMASH!".
3. Sledgehammer (4th tool) → 3 tools; L26+ uses pan + rolling pin only.
4. Zones 5 → 3 (Kitchen / Storage / Grand Lab); levels stay 50, zones get longer.
5. Levels 50 → 30 (keep all 5 zones, 6 levels each) — do not cut tests, do not cut the state machine, do not cut the gallery.

---

## §6. VERDICT — CONDITIONAL GO

**CONDITIONAL GO — build Smash Lab in Week 3 only as the tap-only game of scripted collapses and protected precious objects (no real physics, no cannon, no aiming), or do not build it as Game 03.**

The trend is real (Royal Smash: 16M installs, 2.5M in the last 30 days — §7), the Iranian skin is genuinely funny rather than pasted on (the slipper is a joke every Iranian household already knows), and the design solves the one problem that kills destruction clones in Pillowfort — it replaces unbuildable physics with an authored, testable state machine. The two things that would kill it are also clear: if Pillowfort cannot do scripted collapse, there is no game; and if the taps-out fail is softened away, there is no decision. Sara is not the judge here — Amir is: if viral playtesters say "I want to show my friend the 3-tap collapse," it scales; if they say "it's just tapping," ship 30 levels with the share card rather than 50 without it.

---

## §7. MARKET EVIDENCE (sourced 2026-12-06) & OPEN QUESTIONS

**Royal Smash! — Physics Puzzle (Cypher Games, Google Play, launched June 2026):** 16 million installs; 4.64★ from ~530K ratings; 2.5M downloads in the last 30 days; #3 Top Free Casual US (best rank #1); 394 MB APK; IAP $0.99–$399.99. (Source: AppBrain, searched 2026-12-06.) The original's own description is the mechanic in one line: "Load the royal cannon, line up your angle and power, and smash the whole royal arena… One clean smash can trigger an unstoppable chain reaction." Our design keeps the chain reaction and deletes the cannon — that deletion is the whole adaptation.
**Clones are already crowding the name:** Royal Smash Fest (2.3K installs), Royal Smash: Ball Blast (51 installs), Royal Smash: Tower Crash (610 installs) — all 2026 launches. The name "Royal Smash" is taken several times over; our title must stay **Smash Lab**, never "Royal Smash" anything. Zero copying of name/art/text — mechanics only (brand rule §10).
**Honest limits:** (a) no Persian-market check was done in this session — the "no Persian smash game" claim is **unverified, not guessed**; (b) the original is a 394 MB 3D game — players who compare our flat-vector web build to it may call it cheap; the defence is the Iranian joke + the share card, not the graphics; (c) all D1/economy figures are models from FMR's formulas, not measurements.

**Open questions for Stage 2 / the coordinator (decisions needed before the GDD is written):**
1. **⚠️ BLOCKER — live Bazaar/Myket check (needs browser):** search «خراب کردن»، «شکستن»، «تخریب»، «smash» on Cafe Bazaar and Myket. If a Persian smash/destruction game already has 50K+ installs, this verdict must be revisited BEFORE Stage 2.
2. **Fail state:** confirm taps-out = fail + free retry (my recommendation), against FMR's no-fail philosophy. If the user wants no fail at all, the design needs a different tension — and I would change my verdict, because unlimited taps with no timer is just tapping.
3. **Monetization to lock the economy:** my model (9,120 level coins / 13,950 collection / 680 gap) is an assumption. Confirm or replace the collection total and the Remove Ads price (FMR: 29,000 Toman; Bus Rush: 49,000).
4. **Smashing the samovar:** the سماور کهنه is a late-game target. The samovar is Fix My Room's hero — confirm the tone is fine (it is explicitly old/broken, and Mishi + grandma's teacup are always protected).
5. **Share in Pillowfort:** verify what a Pillowfort web build can actually share (system share sheet vs screenshot card) before Stage 2 promises it.
6. **Wednesday video test:** one cut — 0–2 s close-up of the tower, slipper taps the bottom box, whole tower collapses in slow-mo, text «یه ضربه، همه‌چی می‌ریزه!»; then pan/rolling-pin cuts, Mishi jumping away, title card. CTR decides kill (provisional 2%).
7. **Coordinator must resolve the §0 disagreement first:** tap-only scripted (this analysis) vs drag-aim physics (Pillowfort Lead's analysis above). The GDD cannot be written until the core verb is picked.

---

## نسخه فارسی (ترجمه کامل تحلیل طراح بازی)

### §۱. کانسپت یکپارچه

**یک خط:** نقطه‌ی ضعف رو بزن، ببین کل برج می‌ریزه — با دمپایی و ماهیتابه و وردنه وسایل خونه‌ی ایرانی رو بشکن، ولی هیچ‌وقت استکان مامان‌بزرگ رو نشکن.

**حلقه اصلی (فقط ضربه، حدود ۳۰ ثانیه در هر مرحله):** یک برج لق از وسایل خرت‌وپرت کل صفحه را می‌گیرد ← یک ترک چشمک می‌زند ← بازیکن ابزار را از نوار پایین انتخاب می‌کند و روی شیء ضربه می‌زند ← شیء می‌شکند (ترک می‌خورد، تکه‌ها می‌پرند) ← همه‌چیز بالای یک تکیه‌گاهِ شکسته با انیمیشن از پیش‌ساخته‌شده می‌ریزد و روی زمین می‌شکند، بدون مصرف ضربه ← همه هدف‌ها در سقف ضربه شکسته می‌شوند ← **ضربه آخر با اسلوموشن** ← سکه‌ها می‌ریزند ← مرحله بعد. ۶ تا ۸ مرحله = یک سشن ۳ تا ۴ دقیقه‌ای. **مرحله ۱ فقط یک گلدان بزرگ روی میز است، یک ترک چشمک‌زن، دمپایی از پیش در دست — بدون هیچ متن.**

**پیچِ واحد (چرا این کپی Royal Smash نیست):** در Royal Smash توپ را نشانه می‌گیری و شلیک می‌کنی و فیزیک بقیه کار را می‌کند. در Smash Lab نه توپ هست، نه نشانه‌گیری، نه موتور فیزیک. معما این است که **چی را بشکنی**: تکیه‌گاه را بشکنی کل برج مجانی می‌ریزد؛ اول سراغ بالا بروی ضربه‌ها را هدر داده‌ای. و از مرحله ۱۱ به بعد در هر مرحله چیزی هست که **نباید** بشکنی — استکان طلایی مامان‌بزرگ یا میشی، گربه‌ای که روی برج خوابیده. Royal Smash می‌پرسد «می‌توانی نشانه بگیری؟» — Smash Lab می‌پرسد «می‌دانی چه چیزی برج را نگه داشته و چه چیزی ارزشمند است؟» لحظه‌ی قابل‌اشتراک، فروپاشی نهایی با اسلوموشن است («اسمشِ خودت را به اشتراک بگذار»).

**ساختار:** ۵۰ مرحله در لانچ، ۵ منطقه آزمایشگاه × ۱۰ مرحله — آشپزخانه (۱–۱۰) ← انباری (۱۱–۲۰) ← حیاط (۲۱–۳۰) ← پشت‌بام (۳۱–۴۰) ← آزمایشگاه بزرگ، فینال (۴۱–۵۰). هر منطقه با یک فروپاشی کامل برج + کارت اشتراک تمام می‌شود. **میشی از Fix My Room برمی‌گردد** — روی برج خوابیده؛ اذیتش کنی با ناراحتی می‌پرد پایین (کمدی، هرگز آسیب نمی‌بیند).

**متا (به شکل Bus Rush):** گالری اشیای شکسته (کلکسیون پیشرفت، خریدنی نیست) + کلکسیون اسکین ابزار در فروشگاه (فقط با سکه)؛ نردبان روزانه (مبالغ Fix My Room، جاافتادن = توقف نه ریست)؛ صندوق هر ۵ مرحله؛ ۱ تا ۳ ستاره؛ کارت «اسمش من» قابل‌اشتراک در پایان هر منطقه + چالش تعداد ضربه («من با ۳ ضربه تمومش کردم — تو می‌تونی؟»).

**اقتصاد (فرض طراح، برای قفل‌شدن توسط سینیور درآمد):** هر هدف شکسته +۵ سکه؛ جایزه برد ۳۰ + ۵×مرحله؛ ستاره +۲۰/+۱۰/۰. درآمد مرحله‌های ۱–۵۰ = **۹٬۱۲۰ سکه** (هدف‌ها ۷۴۵ + برد ۷٬۸۷۵ + ستاره ۵۰۰ با میانگین ۲★). جمع رایگان ۵۰ مرحله + ۱۴ روز = **۱۳٬۲۷۰**. کلکسیون پولی پیشنهادی: ۱۴ قلم، جمع **۱۳٬۹۵۰** ← **شکاف ۶۸۰ سکه** (بازه ۱۸۰ تا ۱٬۱۸۰ بسته به مهارت). اولین قلم پولی (۱۵۰ سکه) بعد از ۳ مرحله با ۲★ و بعد از ۴ مرحله با ۱★ قابل خرید است.

### §۲. حلقه اصلی — توالی دقیق ضربه ← شکستن ← جایزه

۱. **ورود:** برج کل صفحه را می‌گیرد؛ هدف‌ها ترک چشمک‌زن دارند؛ اشیای محافظت‌شده روبان طلایی دارند (استکان) یا خوابیده‌اند (میشی). بدون متن؛ فقط سقف ضربه به‌صورت نقطه در بالا.
۲. **انتخاب ابزار:** نوار پایین فقط ابزارهای بازشده را نشان می‌دهد (ابزار قفل‌شده اصلاً دیده نمی‌شود — قانون Fix My Room). در مرحله ۱ نوار نیست: دمپایی از پیش در دست است.
۳. **ضربه:** ضربه روی شیء ← در ≤۰٫۲۵ ثانیه می‌شکند (ترک ← پرتاب تکه‌ها ← پف غبار). هر ضربه روی هر شیء شکستنی دقیقاً ۱ ضربه از بودجه مصرف می‌کند.
۴. **فروپاشی (اسکریپتی، نه شبیه‌سازی‌شده):** اگر شیء شکسته تکیه‌گاه بود، همه‌چیز بالای آن که تکیه‌گاه دیگری ندارد با انیمیشن از پیش‌ساخته‌شده (~۰٫۵ ثانیه) می‌ریزد و روی زمین می‌شکند — بدون مصرف ضربه. زنجیره در جدول مرحله نوشته شده و هرگز توسط موتور فیزیک محاسبه نمی‌شود. این ترجمه‌ی Pillowfortای واکنش زنجیره‌ای Royal Smash است.
۵. **بازخورد:** هدف شکسته = +۵ سکه که فوراً به سمت شمارنده پرواز می‌کند؛ ضربه به شیء محافظت‌شده = صدای خفه + لرزش + میشی یک چشم باز می‌کند (یا استکان تکان می‌خورد) + سقف ستاره پایین می‌آید.
۶. **برد:** همه هدف‌ها شکستند ← **ضربه آخر با اسلوموشن** (~۱ ثانیه، تکه‌ها در هوا می‌ایستند، «SMASH!» ظاهر می‌شود) ← سکه‌ها می‌ریزند ← ستاره‌ها ← مرحله بعد.
۷. **باخت (نرم):** ضربه‌ها تمام شد و هدف باقی مانده ← «ای بابا! یه بار دیگه» ← تلاش دوباره رایگان و فوری، بدون از دست‌رفتن سکه. این همان باخت «تمام‌شدن توپ» در Royal Smash است و **تنها** حالت باخت است. بدون تایمر، بدون جان، بدون انرژی — هرگز.

**چرا ضربه محدود به‌جای تایمر:** (الف) ضربه محدود همان مکانیک Royal Smash است («every ball counts»)؛ تنش آن مهمات است نه زمان. (ب) Fix My Room ثابت کرد مخاطب cozy مجازات نرمِ فقط-ستاره‌ای را می‌پذیرد؛ تمام‌شدن ضربه با تلاش رایگان، همان مهربانی است با واحدی دیگر — هیچ پیشرفتی از دست نمی‌رود، فقط باید ترتیب هوشمندانه‌تری امتحان کنی. (ج) تایمر در Pillowfort شکننده است (سیستم‌های زمان را خودش اختراع/جایگزین می‌کند؛ رفتار تایمر Bus Rush در Pillowfort هرگز تایید نشد) و بودجه ضربه یک عدد صحیح است — Pillowfort-پسندترین تنش ممکن.

**مرحله ۱ — بدون هیچ متن (سه مرحله کل بازی را یاد می‌دهند):**
- **مرحله ۱:** یک گلدان بزرگ روی میز، تمام‌صفحه، یک ترک چشمک‌زن. دمپایی در دست، بدون نوار ابزار، بدون دکمه. ضربه ← گلدان می‌شکند + سکه. یاد می‌دهد: *ضربه = شکستن*.
- **مرحله ۲:** یک استکان روی یک جعبه. جعبه را بزن ← جعبه می‌شکند، استکان می‌افتد و می‌شکند (۲ تا با ۱ ضربه). یاد می‌دهد: *تکیه‌گاه جواب است؛ زنجیره مجانی است*.
- **مرحله ۳:** دو ستون؛ روی یکی استکان مامان (روبان طلایی) است. اول ستون اشتباه را بزنی استکان می‌افتد و می‌شکند. یاد می‌دهد: *قبل از ضربه نگاه کن؛ بعضی چیزها ارزشمندند*.
- اگر مرحله ۱ به یک کلمه توضیح نیاز داشت، طراحی خراب است (قانون طلایی Bus Rush، بدون تغییر).

**ابزارها — فقط ۴ عدد، هر کدام یک شکل شکستن متفاوت (همه قطعی، بدون فیزیک):**

| ابزار | بازشدن | اثر | شوخی / خوانش ایرانی |
|---|---|---|---|
| دمپایی | مرحله ۱ | ۱ شیء، ۱ آسیب | سلاح جهانی خانه ایرانی. آیکون بازی. |
| ماهیتابه | مرحله ۶ | ۱ شیء، ۲ آسیب (سنگ/فلز را با یک ضربه می‌شکند) | سنگین، بلند، *کلنگ* رضایت‌بخش. |
| وردنه | مرحله ۱۶ | یک ردیف افقی کامل، هر کدام ۱ آسیب | یک طبقه را یک‌جا صاف می‌کند. |
| پتک | مرحله ۲۶ | ۱ شیء، ۳ آسیب + همه‌چیز بالای آن می‌ریزد | ابزار باس؛ ماشه فروپاشی. |

ابزار قفل‌شده در نوار دیده نمی‌شود (نه خاکستری، نه قفل‌دار — پنهان). «ابزار اشتباه» وجود ندارد: هر ابزار روی همه‌چیز کار می‌کند؛ مهارت در کارایی است (دمپایی برای سنگ ۳ ضربه می‌خواهد، پتک ۱ ضربه). پس انتخاب ابزار هرگز بازیکن را قفل نمی‌کند — فقط ستاره را تعیین می‌کند.

**جنس‌ها (موتور تصمیم):** شیشه ۱ جان (استکان، بشقاب، گلدان)، چوب ۲ جان (قوری، کتری، رادیو، هندوانه)، سنگ/فلز ۳ جان (تلویزیون CRT، سماور کهنه، آجر). جان با ۱ تا ۳ خط ترک روی شیء نشان داده می‌شود — دیدنی، هرگز عددی.

**۱۲ شیء شکستنی (همان سقف ۱۲ قلمی Fix My Room):** استکان چای، بشقاب، گلدان، قوری، کتری، رادیو قدیمی، تلویزیون CRT، هندوانه، آجر/سنگ، قوطی کنسرو، ساعت دیواری، سماور کهنه (از مرحله ۲۶، هدف «باس»، ۳ جان). **محافظت‌شده (هرگز هدف نیستند، فقط ۲ عدد):** استکان مامان‌بزرگ (لبه طلایی + روبان) و میشی گربه (روی برج خوابیده).

**ستاره‌ها (گرامر بودجه ضربه، همان Fix My Room — کار اشتباه ستاره را سقف می‌زند، هرگز پایان را قفل نمی‌کند):**
- **۳★** = صفر ضربه به محافظت‌شده **و** ضربه‌های مصرف‌شده ≤ پار (پار = حداقل ضربه لازم برای مرحله، طبق طراحی).
- **۲★** = بقیه حالت‌های تمام‌کردن (حداکثر ۱ ضربه محافظت‌شده، یا بیشتر از پار).
- **۱★** = تمام‌کردن با ۲+ ضربه به محافظت‌شده.
- باخت (تمام‌شدن ضربه) ستاره نمی‌دهد و تلاش دوباره رایگان است. صفحه نتیجه دلیل از دست‌رفتن ستاره را می‌نویسد («۱ ضربه به استکان مامان‌بزرگ» / «۲ ضربه بیشتر از حد لازم»).

### §۳. مرحله‌ها — ۵۰ مرحله در لانچ، سختی فقط با عدد

**قانون (بدون تغییر از Bus Rush / Fix My Room): قانون‌ها هرگز عوض نمی‌شوند، فقط اعداد.** همان ضربه، همان ۴ ابزار، همان گرامر ستاره، همان قانون فروپاشی از مرحله ۱ تا ۵۰. سختی فقط از این‌ها می‌آید: هدف بیشتر، شیء بیشتر، جان بیشتر، محافظت‌شده بیشتر، پار سخت‌تر. هیچ مکانیک تازه‌ای پس از مرحله ۲۶ نیست.

| باند | مرحله‌ها | منطقه | هدف / مرحله | شیء / مرحله | محافظت‌شده | پار (ضربه) | بودجه ضربه (پار+۲) | ابزار در دست | مدت |
|---|---|---|---|---|---|---|---|---|---|
| A | ۱–۵ | آشپزخانه | ۱ | ۲–۳ | ۰ | ۱ | ۳ | دمپایی | ~۱۰–۱۵ ثانیه |
| B | ۶–۱۵ | آشپزخانه (۶–۱۰) + انباری (۱۱–۱۵) | ۲ | ۳–۴ | ۰ | ۲ | ۴ | + ماهیتابه (۶) | ~۱۵–۲۵ ثانیه |
| C | ۱۶–۲۵ | انباری (۱۶–۲۰) + حیاط (۲۱–۲۵) | ۲–۳ | ۵–۷ | ۱ | ۳ | ۵ | + وردنه (۱۶) | ~۲۰–۳۵ ثانیه |
| D | ۲۶–۳۸ | حیاط (۲۶–۳۰) + پشت‌بام (۳۱–۳۸) | ۳–۴ | ۶–۸ | ۱–۲ | ۴ | ۶ | + پتک (۲۶) | ~۳۰–۴۵ ثانیه |
| E | ۳۹–۵۰ | پشت‌بام (۳۹–۴۰) + آزمایشگاه بزرگ (۴۱–۵۰) | ۴–۵ | ۷–۱۰ | ۲ | ۵ | ۷ | هر ۴ | ~۴۰–۶۰ ثانیه |

**حساب (بازحساب‌شده، قدم‌به‌قدم):**
- جمع هدف‌ها = ۱–۵: ۵×۱=۵؛ ۶–۱۵: ۱۰×۲=۲۰؛ ۱۶–۲۰: ۵×۲=۱۰؛ ۲۱–۲۵: ۵×۳=۱۵؛ ۲۶–۳۲: ۷×۳=۲۱؛ ۳۳–۳۸: ۶×۴=۲۴؛ ۳۹–۴۴: ۶×۴=۲۴؛ ۴۵–۵۰: ۶×۵=۳۰. **جمع = ۱۴۹ هدف.**
- جمع پار = ۵×۱ + ۱۰×۲ + ۱۰×۳ + ۱۳×۴ + ۱۲×۵ = ۵+۲۰+۳۰+۵۲+۶۰ = **۱۶۷ ضربه بی‌نقص برای تمام‌کردن بازی**؛ جمع بودجه = ۱۶۷ + ۵۰×۲ = **۲۶۷**.
- مدت مرحله: میانگین وزنی ≈ (۵×۱۲ + ۱۰×۲۰ + ۱۰×۲۷ + ۱۳×۳۷ + ۱۲×۵۰)/۵۰ = ۱۶۱۱/۵۰ ≈ **۳۲ ثانیه در مرحله** ← ۶ تا ۸ مرحله ≈ **۳ تا ۴ دقیقه در سشن** (داخل قانون ۲ تا ۵ دقیقه‌ای برند).
- سکه هر مرحله = ۵ × هدف‌ها + (۳۰ + ۵×مرحله) جایزه برد + ستاره (۲۰/۱۰/۰):

| مرحله | هدف‌ها | سکه شکستن | جایزه برد | پایه (بدون ستاره) | با ۳★ | با ۲★ |
|---|---|---|---|---|---|---|
| L1 | ۱ | ۵ | ۳۵ | **۴۰** | ۶۰ | ۵۰ |
| L10 | ۲ | ۱۰ | ۸۰ | **۹۰** | ۱۱۰ | ۱۰۰ |
| L25 | ۳ | ۱۵ | ۱۵۵ | **۱۷۰** | ۱۹۰ | ۱۸۰ |
| L50 | ۵ | ۲۵ | ۲۸۰ | **۳۰۵** | ۳۲۵ | ۳۱۵ |

- **درآمد مرحله‌های ۱–۵۰ (میانگین ۲★):** شکستن ۱۴۹×۵ = **۷۴۵** + برد Σ(۳۰+۵L) = ۱٬۵۰۰ + ۶٬۳۷۵ = **۷٬۸۷۵** + ستاره ۵۰×۱۰ = **۵۰۰** ← **۹٬۱۲۰ سکه**.
- **هفته اول (مرحله‌های ۱–۲۰، میانگین ۲★):** هدف‌های ۱–۲۰ = ۵۰ ← ۲۵۰ + برد Σ = ۶۰۰ + ۱٬۰۵۰ = ۱٬۶۵۰ + ستاره ۲۰۰ = **۲٬۱۰۰**؛ + نردبان روزانه ۱٬۲۰۰ + صندوق ۴×۷۵ = ۳۰۰ + کامل‌شدن منطقه ۲×۲۰۰ = ۴۰۰ ← **۴٬۰۰۰ سکه**. ۷ قلم اول پولی ۴٬۱۵۰ سکه‌اند ← بازیکن هفته اول **۶ قلم از ۱۴ قلم** پولی را دارد (۳٬۱۵۰) و ۸۵۰ سکه باقی می‌ماند — یک قلم کمتر از ۷/۱۵ در Fix My Room؛ قابل‌قبول و صادقانه گفته شده.
- **جمع کل (۵۰ مرحله + ۱۴ روز):** ۹٬۱۲۰ + روزانه ۲٬۴۰۰ + صندوق ۷۵۰ + منطقه‌ها ۱٬۰۰۰ = **۱۳٬۲۷۰**. کلکسیون پیشنهادی ۱۳٬۹۵۰ ← **شکاف ۶۸۰**. بازه مهارت: بازیکن همه-۳★ ← شکاف **۱۸۰**؛ بازیکن همه-۱★ ← شکاف **۱٬۱۸۰**. شکاف با ~۴ تبلیغ Double Coins (میانگین مرحله ≈ ۱۸۲ سکه) یا یک بسته سکه کوچک بسته می‌شود — برای قفل‌شدن توسط سینیور درآمد.
- **اولین قلم پولی (۱۵۰ سکه):** مسیر ۲★: ۵۰+۵۵+۶۰ = ۱۶۵ ← بعد از **۳ مرحله**؛ مسیر ۱★: ۴۰+۴۵+۵۰+۵۵ = ۱۹۰ ← بعد از **۴ مرحله**. (در Fix My Room با ۱★ بعد از ۳ مرحله بود؛ این‌جا یک مرحله دیرتر است چون مرحله‌ها سکه کمتری می‌دهند — بهای حلقه سریع‌تر با ضربه کمتر. پنهان نشده، گفته شده.)

**مرز منطقه‌ها (همان مرز اتاق‌های Fix My Room):** آشپزخانه ۱–۱۰ | انباری ۱۱–۲۰ | حیاط ۲۱–۳۰ | پشت‌بام ۳۱–۴۰ | آزمایشگاه بزرگ ۴۱–۵۰. کامل‌شدن منطقه = ۲۰۰ سکه + پس‌زمینه آزمایشگاه جدید + کارت «اسمش من» قابل‌اشتراک. **بازاستفاده شیء:** ۱۲ شیء با ترکیب دوباره (ستون تازه، جنس تازه، تکیه‌گاه تازه) ۵۰ مرحله را پر می‌کنند — هرگز شیء تازه برای هر مرحله نیست. آخرین شیء تازه (سماور کهنه) در مرحله ۲۶ می‌آید؛ ۲۷–۵۰ هیچ شیء تازه‌ای ندارند، فقط ستون تازه — همان ریسک تکرار صادقانه‌ای که Fix My Room برای ۳۲–۵۰ گفته بود، با همان درمان (شکل ستون تازه، نه شیء تازه).

### §۴. متا — به شکل Bus Rush، برای بازی شکستن

**دو کلکسیون جدا، هرگز قاطی نمی‌شوند (قانون §۷ در Fix My Room، پذیرفته شد):**
- **(الف) کلکسیون پیشرفت — «گالری خرابکاری»:** ۱۲ شیء شکستنی. اولین باری که شیئی را بشکنی، کارتش وارد گالری می‌شود (سالم ← شکسته، قبل/بعد). فقط با شکستن به دست می‌آید؛ خریدنی نیست. صفحه گالری همان نوار پیشرفت است (۷ از ۱۲ شکسته، ۵ سیلوئت باقی مانده).
- **(ب) کلکسیون فروشگاه — ابزار و اسکین آزمایشگاه:** ۱۴ قلم پولی (اسکین ابزار + پس‌زمینه آزمایشگاه)، نردبان قیمت ۱۵۰ / ۳۰۰ / ۴۵۰ / ۶۰۰ / ۷۵۰ / ۹۰۰ / ۱٬۰۰۰ / ۱٬۱۰۰ / ۱٬۲۰۰ / ۱٬۳۰۰ / ۱٬۴۰۰ / ۱٬۵۰۰ / ۱٬۶۰۰ / ۱٬۷۰۰ = **۱۳٬۹۵۰ سکه** (فرض برای سینیور درآمد؛ جمع تایید شد: ۱۵۰+۳۰۰+۴۵۰+۶۰۰+۷۵۰+۹۰۰=۳٬۱۵۰؛ +۱٬۰۰۰=۴٬۱۵۰؛ +۱٬۱۰۰=۵٬۲۵۰؛ +۱٬۲۰۰=۶٬۴۵۰؛ +۱٬۳۰۰=۷٬۷۵۰؛ +۱٬۴۰۰=۹٬۱۵۰؛ +۱٬۵۰۰=۱۰٬۶۵۰؛ +۱٬۶۰۰=۱۲٬۲۵۰؛ +۱٬۷۰۰=۱۳٬۹۵۰ ✓). سکه فقط ظاهر می‌خرد — هیچ ابزاری هرگز قدرت، ضربه یا ستاره نمی‌خرد. ۲ قلم آخر (۱٬۶۰۰ / ۱٬۷۰۰) قفل سطحی در مرحله ۳۰ دارند، مثل قانون پرستیژ Fix My Room.
- **ستاره‌ها:** حداکثر ۱۵۰ (۵۰×۳)؛ برای هر مرحله و هر منطقه دیده می‌شود.

**نردبان روزانه (مبالغ Fix My Room، بدون تغییر):** ۷۵ / ۱۰۰ / ۱۲۵ / ۱۵۰ / ۲۰۰ / ۲۵۰ / ۳۰۰ + صندوق منطقه در روز ۷ = **۱٬۲۰۰ در هفته**. **جاافتادن = توقف، نه ریست** (قانون قفل‌شده Fix My Room — بازیکن به‌خاطر یک روز غیبت تنبیه نمی‌شود).

**صندوق هر ۵ مرحله (۵، ۱۰، …، ۵۰ — ۱۰ صندوق):** +۷۵ سکه + ۲۵٪ شانس یک قلم فروشگاه رایگان (ارزان‌ترین نخریده ≤۶۰۰، هرگز پرستیژ) — همان صندوق Fix My Room. انتظار ۲٫۵ قلم رایگان در کل بازی.

**دلایل برگشتن فردا (به ترتیب):**
۱. **کارت «اسمش من»** — بعد از هر منطقه و بعد از هر فینال ۳★: کارت قبل/بعد برج با تعداد ضربه + ستاره، قابل اشتراک در اینستاگرام/واتساپ/تلگرام. حلقه وایرال که Bus Rush ندارد و Fix My Room فقط برای هر اتاق دارد. به‌علاوه خط چالش تعداد ضربه: «من با ۳ ضربه تمومش کردم — تو می‌تونی؟» (بدون سرور، بدون لیدربورد — خود کارت چالش را حمل می‌کند).
۲. گالری ناتمام (سیلوئت‌ها) + تیزر منطقه بعدی روی صفحه اصلی.
۳. نردبان روزانه + کار روزانه (۱ مرحله اضافه در روز، سکه ۲ برابر، اگر آن روز انجام نشد از بین می‌رود — همان Daily Repair Job در Fix My Room با نام تازه).
۴. صندوق هر ۵ مرحله + چرخش فروشگاه (۱ قلم ۵۰٪ تخفیف / ۲۴ ساعت).
۵. فشار کلکسیون: ۲ قلم آخر (۱٬۶۰۰+۱٬۷۰۰ = ۳٬۳۰۰) دُمِ هفته سوم و چهارم‌اند.

**تناسب با مخاطب (صادقانه):** این بازی بیشتر به **امیر (۲۳ ساله، شکارچی وایرال)** می‌خورد تا سارا (۲۸ ساله، cozy) — خرابکاری انرژی اوست نه سارا. سارا با این‌ها نگه داشته می‌شود: کمدی (دمپایی، میشی)، قانون محافظت از ارزشمندها (مراقبت، نه بی‌رحمی)، صفر شرمِ باخت، و اسلوموشن رضایت‌بخش. اگر تست نشان داد امیر عاشقش است و سارا می‌گوید «چرا دارم چیزها را می‌شکنم؟» بازی هنوز کار می‌کند، ولی سقف D1 آن بخش امیر است نه سارا. آن را cozy بازاریابی نکنید.

### §۵. ریسک‌ها، سیگنال‌های کشتن، برش‌های اسکوپ — شامل Pillowfort

#### §۵٫۱ چه چیزی بازی را خسته‌کننده می‌کند
- **ضربه بی‌فکر (ریسک شماره ۱، همان شماره ۱ در Fix My Room).** اگر تکیه‌گاه همیشه واضح باشد، هر مرحله می‌شود «چیز پایینی را بزن». مهارها به ترتیب: مرحله ۲ زنجیره را یاد می‌دهد، مرحله ۳ نگاه‌کردن اول را یاد می‌دهد، اشیای محافظت‌شده از مرحله ۱۱ انتخاب واقعی می‌سازند، برج‌های دو-تکیه‌گاهی از مرحله ۲۶ (تکیه‌گاه اشتباه را بزنی فقط نصف برج می‌ریزد). اگر QA نشان داد بازیکنان بدون فکر همه‌جا ۳★ می‌گیرند، درمان **پار سخت‌تر (ضربه اضافه کمتر) است، نه مکانیک تازه**.
- **تکرار بعد از مرحله ۲۶.** شیء تازه‌ای در ۲۷–۵۰ نیست (بخش ۳). مهار: شکل‌های ستون تازه (هرم، پل، آویخته)، جنس تازه روی شیءهای قدیمی، جای خواب میشی که هر منطقه عوض می‌شود. اگر تست حوالی مرحله ۲۰ خستگی گزارش داد، راه‌حل شیء تازه یا شکل ستون تازه است — در این تحلیل نیست و باید در مرحله ۲ طراحی شود.
- **شوخی کهنه می‌شود.** دمپایی ۱۰ بار خنده‌دار است؛ ۵۰ بار به گالری، منطقه‌ها و کارت‌های اشتراک نیاز دارد تا جذابیت را حمل کنند. ابزارها با بازشدن باید عجیب‌تر شوند (ماهیتابه ← وردنه ← پتک، تشدید پوچی است — حفظ شود).

#### §۵٫۲ چه چیزی بازی را گیج‌کننده می‌کند
- **کدام شیء هدف است؟** باید در کمتر از ۱ ثانیه خوانا باشد: ترک چشمک‌زن = هدف؛ روبان طلایی = دست نزن؛ بقیه = سازه. اگر تستر در مرحله‌های ۱–۳ دوبار شیء اشتباه را زد، نشانگرها خراب‌اند نه تستر.
- **چرا آن افتاد؟** فروپاشی باید علت دیدنی داشته باشد: تکیه‌گاه شکسته چشمک می‌زند، مکث ۰٫۲ ثانیه، بعد سقوط. اگر اشیا «خودبه‌خود» بیفتند و علتش خوانا نباشد، بازیکن چیزی یاد نمی‌گیرد و بازی تصادفی حس می‌شود.
- **گیجی ابزار.** چهار ابزار با کارهای هم‌پوشان (ماهیتابه و پتک هر دو یک شیء را می‌زنند) گیج می‌کنند. قانون برای مرحله ۲: اثر هر ابزار باید در آیکونش دیده شود (دمپایی = ۱ نقطه، ماهیتابه = ۲ ترک، وردنه = پیکان ردیف، پتک = ۳ ترک + پیکان سقوط). یک آیکون برای هر کار، هرگز بازاستفاده نشود (قانون آرت Fix My Room، پذیرفته شد).

#### §۵٫۳ چه چیزی بازی را در Pillowfort نساختنی می‌کند — بخش سرنوشت‌ساز
Pillowfort از روی یک متن چسبانده‌شده بازی وب می‌سازد؛ پرامپت تازه بازی را **جایگزین** می‌کند؛ تغییر فقط با ویرایش مکالمه‌ای. سیستم‌های نخواسته اختراع می‌کند (Bus Rush سیستم کمبوی نخواسته گرفت؛ VIP در مرحله ۱ برخلاف مشخصات) و برند را نادیده می‌گیرد (Bus Rush را «Tehran Transit Jam» نامید، آرت اسپلش آپلودشده را نادیده گرفت). پس:
- **فیزیک واقعی حذف است.** بدون شبیه‌سازی جسم صلب، بدون زنجیره برخورد، بدون مسیر پرتاب، بدون «اشیا به‌طور واقع‌گرایانه می‌غلتند». کل طراحی بالا روی جایگزین بنا شده: **فروپاشی اسکریپتی** — ماشین وضعیت (سالم ← ترک‌خورده ← شکسته) به‌علاوه انیمیشن‌های سقوط از پیش‌نوشته‌شده که با شکستن یک تکیه‌گاه مشخص فعال می‌شوند. اگر Pillowfort حتی این را هم نتواند، بازی نساختنی است و رای به NO-GO برمی‌گردد (بخش ۶).
- **نشانه‌گیری حذف است.** فعل اصلی Royal Smash نشانه‌گیری و شلیک است (کشیدن برای زاویه/قدرت). کشیدن-برای-نشانه‌گیری اولین چیزی است که حذف می‌شود: ضربه-برای-شکستن جای آن را می‌گیرد. اگر Pillowfort توپ یا پیکان نشانه‌گیری برگرداند، آن نقص است نه ویژگی.
- **یک صفحه، دوربین ثابت، حداکثر ۱۰ شیء در مرحله، حداکثر ۴ ابزار، یک عدد صحیح (بودجه ضربه) به‌عنوان تنها شرط باخت.** همه اعداد بخش ۳ طوری انتخاب شده‌اند که در یک جدول در متن مشخصات جا شوند.
- **به آرت آپلودشده تکیه نکنید.** Pillowfort اسپلش Bus Rush را نادیده گرفت؛ طراحی باید با آرت فلت‌وکتورِ ساخته‌ی Pillowfort در رنگ‌های برند، که در متن مشخص شده، کار کند.
- **اشتراک پرریسک‌ترین ویژگی است.** بیلد وب Pillowfort شاید اشتراک سیستمی نداشته باشد. مرحله ۲ باید اول جایگزین را مشخص کند: کارت اشتراکِ قابل‌اسکرین‌شات (خود کارت ویژگی است؛ شیت اشتراک امتیاز اضافه است). اگر حتی کارت هم نشد، اشتراک را به یک تصویر ثابت قبل/بعد کم کنید — نگذارید اشتراک حلقه اصلی را قفل کند.

#### §۵٫۴ «اضافه نکنید» — محافظ‌هایی که هماهنگ‌کننده باید عیناً در GDD بگذارد
۱. بدون توپ، بدون نشانه‌گیری، بدون کشیدن، بدون پیش‌نمایش مسیر.
۲. بدون موتور فیزیک واقعی، بدون برخورد شبیه‌سازی‌شده، بدون مرحله‌های ساخته‌شده به‌صورت رویه‌ای (فقط ۵۰ جدول مرحله دست‌نویس).
۳. بدون سیستم کمبو، بدون ضریب امتیاز، بدون شیء VIP.
۴. بدون تایمر، بدون جان، بدون انرژی، بدون ارز دوم.
۵. بدون لیدربورد، بدون PvP، بدون چت.
۶. بدون مکانیک تازه بعد از مرحله ۲۶ (ابزارها، محافظت‌شده‌ها و زنجیره‌ها همه تا مرحله ۲۶ معرفی شده‌اند).
۷. بدون تغییر نام: عنوان قفل است — **Smash Lab — آزمایشگاه خرابکاری**؛ رنگ‌های برند #FFD60A / #6C2BFF / #FF4D6D / #14101F / #FFF8E6؛ فونت‌های Vazirmatn / Nunito. Pillowfort نباید آن را دوباره نام‌گذاری کند.
۸. بدون صفحه اضافه فراتر از شکل ۹ صفحه‌ای Bus Rush / Fix My Room (MainMenu، LevelSelect، Collection، Shop، Settings، Gameplay، Win، DailyReward، Chest).
۹. بدون شکستن میشی — او با ناراحتی می‌پرد پایین؛ هرگز ضربه نمی‌خورد، هرگز آسیب نمی‌بیند، هرگز هدف نیست.
۱۰. بدون Pay-to-Win: سکه فقط ظاهر می‌خرد؛ ضربه، ستاره و مرحله هرگز فروشی نیستند.

#### §۵٫۵ سیگنال‌های کشتن / رشد
- **کشتن اگر هر یک اتفاق بیفتد:** D1 کمتر از ۳۰٪ | سشن کمتر از ۳ دقیقه | امتیاز بازار کمتر از ۴٫۰ | CTR ویدیوی چهارشنبه کمتر از ۲٪ (موقت، همان Fix My Room — هیچ بنچمارک CTR ویدیوی Bus Rush در پرونده نیست).
- **رشد اگر هر سه با هم:** D1 بالای ۴۰٪، D7 بالای ۱۰٪، امتیاز بالای ۴٫۵.
- **هشدارهای زودهنگام ویژه این بازی (آنالیتیکس روز اول، پیش از معلوم‌شدن D1):** (۱) **نرخ تکمیل مرحله ۲** — اگر بازیکنان مرحله ۱ را تمام می‌کنند ولی مرحله ۲ را نه، ایده زنجیره نرسیده و بازی یک اسباب‌بازی تک‌ضربه‌ای است؛ (۲) **میانه ضربه مصرف‌شده در برابر پار** — اگر ≥۸۰٪ بازیکنان در مرحله‌های ۱–۱۰ همه‌جا ۳★ می‌گیرند، سختی تخت است و بازی تا مرحله ۱۵ خسته می‌کند؛ اگر ≥۳۰٪ در مرحله‌های ۶–۱۰ با تمام‌شدن ضربه می‌بازند، بودجه خیلی تنگ است؛ (۳) «خیلی آسون / خسته‌کننده» یا «خیلی سخت» در بیش از ۱۰٪ نظرات هفته اول بازار ← فوراً پار/بودجه را دوباره تنظیم کنید، منتظر هفته دوم نمانید.
- **چه چیزی رای را به NO-GO برمی‌گرداند:** Pillowfort نتواند فروپاشی اسکریپتی بسازد (تست بازی نشان دهد اشیا تصادفی یا اصلاً نمی‌افتند)؛ بررسی زنده بازار/مایکت بازی فارسی خرابکاری در مقیاس ۵۰ هزار+ نصب پیدا کند؛ فالکون/سایفر اول نسخه بومی منتشر کند؛ ویدیوی چهارشنبه شکست بخورد و تیم به‌جای کشتن «تامبنیل دیگر» بخواهد؛ حالت باختِ تمام‌شدن ضربه حذف شود (بدون آن بازی‌ای نیست — بخش ۶).

#### §۵٫۶ برش‌های اسکوپ اگر زمان کم آمد (به همین ترتیب — هرگز قانون زنجیره، شیء محافظت‌شده، یا مرحله ۱ بدون متن را نبرید)
۱. کارت اشتراک ← تصویر ثابت قبل/بعد (بدون شیت اشتراک).
۲. اسلوموشن ضربه آخر ← فریز ۰٫۵ ثانیه‌ای + «SMASH!».
۳. پتک (ابزار چهارم) ← ۳ ابزار؛ مرحله‌های ۲۶+ فقط با ماهیتابه + وردنه.
۴. منطقه‌ها ۵ ← ۳ (آشپزخانه / انباری / آزمایشگاه بزرگ)؛ مرحله‌ها ۵۰ می‌مانند، منطقه‌ها طولانی‌تر می‌شوند.
۵. مرحله‌ها ۵۰ ← ۳۰ (هر ۵ منطقه ۶ مرحله) — تست‌ها را نبرید، ماشین وضعیت را نبرید، گالری را نبرید.

### §۶. رای — تایید مشروط

**تایید مشروط — Smash Lab را در هفته سوم فقط به‌عنوان بازی تک‌ضربه‌ایِ فروپاشی‌های اسکریپتی و اشیای ارزشمندِ محافظت‌شده بسازید (بدون فیزیک واقعی، بدون توپ، بدون نشانه‌گیری)، یا آن را به‌عنوان بازی ۰۳ نسازید.**

ترند واقعی است (Royal Smash: ۱۶ میلیون نصب، ۲٫۵ میلیون در ۳۰ روز گذشته — بخش ۷)، پوسته ایرانی واقعاً خنده‌دار است نه چسبانده‌شده (دمپایی شوخی‌ای است که هر خانه ایرانی از قبل می‌شناسد)، و طراحی همان یک مشکلی را حل می‌کند که کلون‌های تخریب را در Pillowfort می‌کشد — فیزیک نساختنی را با ماشین وضعیتِ نوشته‌شده و قابل‌تست جایگزین می‌کند. دو چیزی که آن را می‌کشد هم روشن است: اگر Pillowfort نتواند فروپاشی اسکریپتی بسازد، بازی‌ای نیست؛ و اگر باختِ تمام‌شدن ضربه نرم شود، تصمیمی نیست. داور این‌جا سارا نیست — امیر است: اگر تسترهای وایرال گفتند «می‌خواهم فروپاشی ۳ ضربه‌ای را به دوستم نشان دهم»، رشد می‌کند؛ اگر گفتند «فقط ضربه‌زدن است»، ۳۰ مرحله با کارت اشتراک بدهید نه ۵۰ مرحله بدون آن.

### §۷. شواهد بازار (جستجو شده در ۲۰۲۶-۱۲-۰۶) و سوال‌های باز

**Royal Smash! — Physics Puzzle (سایفر گیمز، گوگل‌پلی، عرضه ژوئن ۲۰۲۶):** ۱۶ میلیون نصب؛ ۴٫۶۴★ از ~۵۳۰ هزار رای؛ ۲٫۵ میلیون دانلود در ۳۰ روز گذشته؛ رتبه ۳ کژوال رایگان آمریکا (بهترین رتبه ۱)؛ APK ‏۳۹۴ مگابایت؛ IAP ‏۰٫۹۹ تا ۳۹۹٫۹۹ دلار. (منبع: AppBrain، جستجو شده در ۲۰۲۶-۱۲-۰۶.) توصیف خود بازی مکانیک را در یک خط می‌گوید: «توپ سلطنتی را پر کن، زاویه و قدرت را تنظیم کن و کل میدان سلطنتی را تکه‌تکه کن… یک ضربه تمیز می‌تواند واکنش زنجیره‌ای غیرقابل‌توقفی راه بیندازد که کل صحنه را یک‌جا می‌شکند.» طراحی ما واکنش زنجیره‌ای را نگه می‌دارد و توپ را حذف می‌کند — همین حذف کل اقتباس است.
**کلون‌ها از قبل نام را شلوغ کرده‌اند:** Royal Smash Fest (۲٫۳ هزار نصب)، Royal Smash: Ball Blast (۵۱ نصب)، Royal Smash: Tower Crash (۶۱۰ نصب) — همه عرضه ۲۰۲۶. نام «Royal Smash» چند بار گرفته شده؛ عنوان ما باید **Smash Lab** بماند، هرگز چیزی با «Royal Smash». صفر کپی نام/آرت/متن — فقط مکانیک (قانون برند §۱۰).
**محدودیت‌های صادقانه:** (الف) هیچ بررسی بازار فارسی در این نشست انجام نشد — ادعای «بازی فارسی خرابکاری نیست» **تاییدنشده است، نه حدس‌زده‌شده**؛ (ب) نسخه اصلی بازی سه‌بعدی ۳۹۴ مگابایتی است — بازیکنانی که بیلد وب فلت‌وکتور ما را با آن مقایسه کنند ممکن است آن را ارزان بخوانند؛ دفاع شوخی ایرانی + کارت اشتراک است نه گرافیک؛ (ج) همه اعداد D1/اقتصاد مدل‌هایی از فرمول‌های Fix My Room‌اند، نه اندازه‌گیری.

**سوال‌های باز برای مرحله ۲ / هماهنگ‌کننده (تصمیم‌های لازم پیش از نوشتن GDD):**
۱. **⚠️ مسدودکننده — بررسی زنده بازار/مایکت (نیاز به مرورگر دارد):** جستجوی «خراب کردن»، «شکستن»، «تخریب»، «smash» در کافه‌بازار و مایکت. اگر بازی فارسی خرابکاری/تخریب با ۵۰ هزار+ نصب پیدا شد، این رای باید **پیش از مرحله ۲** بازبینی شود.
۲. **حالت باخت:** تایید کنید تمام‌شدن ضربه = باخت + تلاش رایگان (توصیه من)، در برابر فلسفه بدون-باخت Fix My Room. اگر کاربر اصلاً باخت نمی‌خواهد، طراحی به تنش دیگری نیاز دارد — و رای من عوض می‌شود، چون ضربه نامحدود بدون تایمر فقط ضربه‌زدن است.
۳. **سینیور درآمد اقتصاد را قفل کند:** مدل من (۹٬۱۲۰ سکه مرحله / کلکسیون ۱۳٬۹۵۰ / شکاف ۶۸۰) یک فرض است. جمع کلکسیون و قیمت حذف تبلیغات را تایید یا جایگزین کنید (Fix My Room: ۲۹٬۰۰۰ تومان؛ Bus Rush: ۴۹٬۰۰۰).
۴. **شکستن سماور:** سماور کهنه هدفِ اواخر بازی است. سماور قهرمان Fix My Room است — تایید کنید لحنش درست است (صریحاً کهنه/خراب است، و میشی + استکان مامان همیشه محافظت‌شده‌اند).
۵. **اشتراک در Pillowfort:** پیش از آن‌که مرحله ۲ آن را قول بدهد، تایید کنید بیلد وب Pillowfort واقعاً چه چیزی را می‌تواند به اشتراک بگذارد (شیت اشتراک سیستمی یا کارت اسکرین‌شاتی).
۶. **تست ویدیوی چهارشنبه:** یک برش — ۰–۲ ثانیه نمای نزدیک برج، دمپایی جعبه پایینی را می‌زند، کل برج با اسلوموشن می‌ریزد، متن «یه ضربه، همه‌چی می‌ریزه!»؛ بعد برش‌های ماهیتابه/وردنه، میشی که می‌پرد پایین، کارت عنوان. CTR تصمیم می‌گیرد (موقت ۲٪).
۷. **هماهنگ‌کننده اول اختلاف §۰ را حل کند:** ضربه-تک اسکریپتی (این تحلیل) در برابر نشانه‌گیری-کشیدن فیزیکی (تحلیل Pillowfort Lead در بالای همین فایل). GDD تا وقتی فعل اصلی انتخاب نشده، نوشته نمی‌شود.


---

# STAGE 1 — BEFORE-ANALYSIS: Game 03 — Smash Lab / آزمایشگاه خرابکاری
## Senior Art Director — CONDITIONAL GO

**Verdict: CONDITIONAL GO.** The art can carry this game — but only as a loud, flat-vector, silhouette-first Iranian destruction lab with a 2-state smash (intact → shattered), a frozen-shard hero moment, and hard Pillowfort guards. As a 3D physics game, as a sterile white science lab, or as a game that trusts Pillowfort with real destruction animation, it is a **NO-GO**. The condition is the same shape as Game 02's: build the game in the art spec below, inside the caps in §8, or do not build it as Game 03.

**One-line art thesis:** *One big Iranian thing, one weird tool, one frozen second of shatter — then dust.* Everything else is decoration.

---

# ENGLISH

## 1. Style family — same ZingPlay family, turned LOUD

Same flat-vector family as Bus Rush and Fix My Room. What changes for a destruction lab — and what does not:

| Rule | Bus Rush / Fix My Room | **Smash Lab (locked)** |
|---|---|---|
| Outline | 5–6px, rounded | **6–7px, ink #14101F, rounded joins** — thicker, so cracks and shards still read at small size |
| Corners | 12–16px radius | **10–14px radius on benches/objects; 4px radius on shards** — shards are angular triangles, but their corners are slightly rounded so they stay on-brand. Fully sharp shards are forbidden: they would break the family |
| Saturation | Bus Rush 100% / Fix My Room −15% | **+10% vs Bus Rush** — this is the loud game. Colours are hotter, contrast is higher, nothing is dusty or muted except dust itself |
| Fills | Flat fill + max 1 pattern per item | **Flat fill, NO gradients, NO 3D, NO photorealism, NO realistic shadows.** Max 1 pattern per object (pot glaze pattern, plate flower pattern — never both pattern + crack texture) |
| View | Slight ¾ top-down | **Straight-on front view, bench band = bottom 30% of screen.** Front view makes the silhouette and the crack read instantly; ¾ view would hide the break |
| Shadow | Soft ellipse, 20% black, offset 8px down-right | **Hard flat ellipse, 25% black, offset 6px down-right, under the object only.** Debris casts NO shadow (it is in the air). The ghost outline (§3) casts no shadow |
| Light | One warm window, top-left | **One hard warm light, top-left, flat white highlight shape (not a gradient) on the top-left edge of each object.** Same light in every zone |

**Style words for the Pillowfort prompt (copy verbatim):** "flat vector cartoon, thick dark outline, bold saturated colours, rounded corners, simple shapes, big readable silhouette, cream background, no gradients, no 3D, no photorealism, no realistic shadows, children's book illustration style, cheerful and loud."

## 2. Palette per zone — 5 labs, one hero colour each (locked)

The lab is 5 zones × 10 levels (L1–10, 11–20, 21–30, 31–40, 41–50), mirroring the Game 02 room structure. Each zone is a workbench, not a room. **One hero colour owns 40% of the zone.**

| Zone | Levels | Wall / backdrop | Bench / floor | **Hero colour (40%)** | Complements | Light / time |
|---|---|---|---|---|---|---|
| **1. Kitchen Lab — آشپزخانه** | 1–10 | Cream #FFF8E6 + mint tile band #D8EFE6 | Wood #D9A679 | **Chili Red #E63946** | Copper #C67B3A, Brass #E8A94A, Teal #2A9D8F | Morning, bright |
| **2. Living Lab — نشیمن** | 11–20 | Cream #FFF8E6 + beige #F5E6C8 | Terracotta #D9A679 | **Teal #2A9D8F** | Carpet Red #C0392B (20% max), Gold #FFC300 | Golden hour |
| **3. Workshop — کارگاه** | 21–30 | Brick #C96F4A | Steel bench #8D99AE + wood #D9A679 | **Safety Orange #F77F00** | Navy #1F2A5A, Yellow #FFD60A | Midday, hard light |
| **4. Basement Lab — زیرزمین** | 31–40 | Deep Navy #1F2A5A | Concrete #B8B8B8 + wood #D9A679 | **Electric Violet #6C2BFF** | Yellow #FFD60A, Coral #FF4D6D | Night, single bulb — bench itself stays cream-lit so objects stay readable |
| **5. Rooftop Lab — پشت‌بام** | 41–50 | Sunset Peach flat bands #FFC98B / #FF9F6B (flat bands, NEVER gradient) | Terracotta #D9A679 | **Sunset Coral #E4572E** | Sky Teal #2EC4B6, Plant Green #5A8F5A | Sunset, long flat shadow |

**Brand constants in every zone:** Zing Yellow #FFD60A (buttons, accents), Electric Violet #6C2BFF (headings, logo), Coral #FF4D6D (accents), Ink #14101F (outlines/text), Cream #FFF8E6 (backgrounds). **Deliberate distinction:** Kitchen hero Chili Red #E63946 is warmer and brighter than Fix My Room's Carpet Red #C0392B — the two games must not be confused in a store screenshot. A side-by-side test of all 5 zone backdrops is required before build, as it was for the Balcony palette in Game 02.

## 3. The smash moment — destruction in ≤1.0 second

**The timeline (locked, every smash, every level):**

| Time | What happens |
|---|---|
| 0.00 | **Impact:** white star-flash (4-point star, 120ms) at the tap point + tool squash 0.97 for 80ms + object squash 0.95 + a single "THOK" visual — 2 short white lines radiating from the tap point |
| 0.10 | **Crack:** 2–3 thick dark crack lines (#14101F, 4px) radiate from the tap point across the object. Cracks are drawn, not simulated — always 2–3 lines, never a spiderweb |
| 0.20 | **Break:** the object splits into **5–7 large flat shards** (never more — see §10). Shards are big, coloured, readable shapes, each 15–25% of the original object |
| 0.30–0.50 | **Debris:** shards fly outward + rotate slowly (max 45° rotation) + fall with a flat arc. Dust puff: 3 flat circles, Dust #E8DCC8, 30% opacity, rising |
| 0.50–0.85 | **Slow-mo final hit (the substitute — see §10):** the LAST shard freezes mid-air for 0.35s, a thin white ring pulses outward once around it, the whole screen does a 1.06× scale pulse, white flash 25% opacity. This frozen shard IS the slow-mo — no true time-scaling is attempted |
| 0.85–1.00 | **Reward:** gold star burst (5 small stars) + "+coins" flies to the counter + the ghost outline appears (below) + the next object slides in from the right |

**"Broken" vs "Smashed" — two different states, never confused:**

- **BROKEN = still one object, still tappable.** 1–2 crack lines + 4–6° tilt + colour at 100% (never desaturated — desaturation is Fix My Room's language, not ours). The object is hurt, not dead. It still needs more hits. Visual code: crack + tilt only.
- **SMASHED = the object is gone.** 5–7 shards + dust + **a pale ghost outline of the original silhouette left on the bench** (ink #14101F at 15% opacity, no fill). The ghost is the before/after proof: the player can still see *what* was smashed, which is what makes the level shareable. No ghost = no share moment. The ghost fades after 1.5s.

**The hero visual beat (the dopamine hit):** the **shatter bloom** — the 0.20s moment when the whole object becomes 5–7 big coloured shards at once, against the cream bench, with the white star-flash still visible. If a player remembers one image from this game, it is the shatter bloom, not the dust and not the slow-mo. Dust and slow-mo are garnish; the bloom is the product. **Rule: the bloom must be visible for at least 0.20s before any shard leaves the frame — if shards fly instantly, the player never sees what they broke.**

## 4. Iranian read, silhouette-first

**The rule (same as Game 02, non-negotiable): if you remove the pattern, the silhouette alone must still say Iran.**

### 4.1 The 12 hero smashable objects (locked pool)

| # | Object | Silhouette test (what makes it Iranian without pattern) | Zone(s) | Colour |
|---|---|---|---|---|
| 1 | **کوزه — Clay pot** | Wide belly + narrow neck + two ear handles + flat base | Kitchen (L1 hero) | Terracotta #C96F4A + glaze band #2A9D8F |
| 2 | **سماور — Samovar** | Bulbous body + tall chimney + spigot + ear handles | Kitchen / Rooftop | Copper #C67B3A / Brass #E8A94A |
| 3 | **تلویزیون قدیمی CRT** | Rounded-corner cube + convex screen + V-antenna + 2 round dials | Living | Dark brown #5C3D2E + dead screen #8A9A8B |
| 4 | **قوری + استکان — Teapot + tea glass** | Teapot spout + **wasp-waist tea glass — the waist IS Iranian tea** | Kitchen / Rooftop | Amber tea #D97B29, glass #F5E6C8 |
| 5 | **رادیو قدیمی — Old radio** | Rounded wooden box + round tuning dial + telescopic antenna + 2 big knobs | Living / Basement | Warm wood #C89B7A + cream dial |
| 6 | **چرخ خیاطی — Sewing machine** | Round flywheel + black body + gold hand-wheel + red thread spool | Workshop | Black #14101F + gold #FFC300 |
| 7 | **ساعت دیواری — Wall clock** | Round white face + thick black hands + round wooden frame | Living / Basement | White #FFFFFF face (only white allowed) + wood |
| 8 | **کتری — Kettle** | Round belly + long spout + black handle | Kitchen | Steel #8D99AE + black handle |
| 9 | **گلدان سفالی — Clay flowerpot** | Tapered pot + wide rim + green plant (plant flies off first — a joke beat) | Rooftop | Terracotta #C96F4A + green #5A8F5A |
| 10 | **بشقاب چینی گل‌دار — Flowered china plate** | Wide flat circle + scalloped rim + single centre flower (max 1 pattern) | Kitchen | White-blue #EAF6F6 + blue flower #1F2A5A |
| 11 | **هندوانه — Watermelon** | Big green oval + dark stripes — splits into red wedges with black seeds (the juiciest shatter in the game) | Rooftop | Green #2A9D8F stripes + red flesh #E63946 |
| 12 | **قاب عکس طاق‌دار — Arched photo frame** | Pointed-arch top (طاق) + gold frame — the arch IS the Iranian read | Living | Gold #FFC300 + navy #1F2A5A |

**Reuse rule (from Game 02's 16-slots-from-12-items lesson):** 12 objects fill all 50 levels by returning dirtier / bigger / in a new zone — never by inventing a 13th object in v1. The last new object (watermelon) arrives by L31; L32–50 reuse with new tools and new shard colours. **Never smash:** a carpet (it is Game 02's hero — smashing it insults the previous game), a Quran, a flag, anything religious or national-symbolic. This is a red line, not a suggestion.

### 4.2 The weird tools — 6 only (locked)

| # | Tool | Silhouette | Unlock | Juice |
|---|---|---|---|---|
| 1 | **دمپایی — Slipper** | Flat slipper, open toe, single strap — the most Iranian tool in the game | L1 (in hand) | Slap: flat white impact lines + bigger dust puff |
| 2 | **ماهیتابه — Frying pan** | Round pan + long handle | L6 | Clang: yellow star burst + ring |
| 3 | **وردنه — Rolling pin** | Long cylinder + 2 handles | L11 | Roll-crush: object squashes flat first, then shatters |
| 4 | **پتک — Sledgehammer** | Big square head + long handle | L16 | The heavy one: screen shake (small, 4px) + biggest shard spread |
| 5 | **آجر — Brick** | Plain red rectangle, slightly chipped | L21 | Throw: brick arcs in from top-right, then shatters WITH the object |
| 6 | **توپ بولینگ — Bowling ball** | Big dark sphere + 3 finger holes | L26 | Roll-in: ball rolls across the bench, object explodes on contact |

Tools are held by the player's hand from the bottom-right, 70% opacity, and lift away for the reward beat (same hand rule as Game 02). A locked tool is **never shown** — not greyed, not locked — it simply does not exist in the toolbar until its level.

### 4.3 The lab itself — what an Iranian "آزمایشگاه خرابکاری" looks like

**NOT a sterile white science lab.** No white coats, no beakers, no test tubes as the main read, no white tiles, no fluorescent cold light — that is a generic stock-photo lab and it could be anywhere. The Iranian smash lab is a **workshop + kitchen + rooftop bench**:

- A wooden workbench (میز کار) with a mint-tile splashback in the Kitchen zone, a pegboard (تخته ابزار) behind it with the 6 tools hanging in silhouette, a brick wall in the Workshop zone, string lights (چراغ ریسه‌ای) in the Rooftop zone.
- On the bench, always: a small chalkboard (تخته گچی) reading "آزمایش ۱۲: سماور" (real UI text, never baked into the image — see §9), a pair of yellow safety goggles hanging on a hook, a dustpan and brush in the corner.
- The floor band (bottom 30%) is the bench; the wall is the backdrop. One window, top-left, warm light — same as Game 02, so the three games feel like one family.
- **Level 1 is one clay pot (کوزه), full-screen centre on the Kitchen bench, slipper already in hand, zero text.** The lab opens up from Level 2 — the single object is the tutorial, as it was in Game 02.

## 5. App icon — locked pick + fallback

**Locked pick:** Zing Yellow **#FFD60A** background + **one giant clay pot (کوزه) mid-shatter, centre-frame, 68% of the square** — the pot is cracked with 2 crack lines, 3 big terracotta shards flying off it (one up-left, one right, one down), one white 4-point sparkle star top-right. Soft flat shadow under the pot. **No text, no Z letter on the icon itself, no lab bench, no tool.** The pot's belly + neck + ear handles must be readable at 48px — if the handles disappear at small size, the pot is drawn too small.

**Fallback:** Coral **#FF4D6D** background + one giant old CRT TV, screen cracked in a star pattern, V-antenna bent 15°. No text. (Use only if the pot reads as a vase or a jug in the 48px test.)

**Icon test (non-negotiable):** the icon must read as "Iranian thing breaking" at 2 metres on a phone home screen, next to Bus Rush (yellow bus) and Fix My Room (yellow + samovar). If all three icons look yellow-and-round at a glance, the pot's terracotta #C96F4A must be pushed darker and the shards made bigger — the shards are what distinguish this icon.

## 6. MainMenu hero + splash screen

**MainMenu composition (locked proportions):**
- **Top 30% — logo:** ZingPlay logo (Z lightning in a yellow bubble, supplied image — see §9) centre-top + the Persian title **آزمایشگاه خرابکاری** underneath it in real UI text (Vazirmatn ExtraBold) + the English title **SMASH LAB** directly under that, also real UI text. The title on every screen is exactly **SMASH LAB** — never a Pillowfort-invented rename (Bus Rush was retitled "Tehran Transit Jam" by Pillowfort; that must not happen here).
- **Middle 45% — hero scene:** the Kitchen workbench, golden morning light top-left. Centre: one big clay pot **frozen mid-shatter** — 3 shards hanging in the air around it, dust puff frozen, white ring around the last shard (the slow-mo freeze from §3). Behind: pegboard with the slipper, frying pan and sledgehammer in silhouette. Bottom corner: the mascot (§7) peeking over the bench with goggles on. **MainMenu sells the *shatter*, not the *before*:** the pot is already breaking in the hero image. A whole intact pot on MainMenu would sell a pottery game.
- **Bottom 25% — PLAY:** one big yellow PLAY button ("بزن بریم!" — real UI text, min 56dp) + level dots underneath + coins top-right. Max 3 main buttons per screen (PLAY, Collection, Shop, Settings — same as Games 01–02).

**Splash screen (2–3s, animated):** the splash screen **USES THE UPLOADED SPLASH IMAGE — Pillowfort must NOT regenerate it** (it recreated the splash in both Builds 01–02). The supplied splash image is the MainMenu hero composition, full-screen, with the ZingPlay logo centre. Animation over the supplied image only: 0.0s logo pops in (scale 0.9→1.0), 0.5s the pot's crack lines draw themselves, 1.0s the 3 shards jump 10px outward and freeze, 1.5s the white ring pulses once, 2.5s fade to MainMenu. Tap skips to MainMenu immediately. **No new art is generated for the splash — only motion over the supplied image.**

## 7. Mascot — YES, but a different animal, with a hard leash

**Proposal: پروفسور موشک — Professor Moushak, a tiny lab rat.** The pun is the reason: a *smash lab* needs a *lab rat*, and a rat in oversized yellow safety goggles is instantly readable, funny, and owns the "lab" half of the name that the tools and objects do not.

- **Design:** small grey-white rat, round ears, long tail curled behind, **oversized yellow safety goggles #FFD60A** (the goggles are the silhouette — without them he is just a mouse), max **160px**, bottom corner only.
- **Poses (3 only):** (1) peeking over the bench, paws on the edge; (2) covering his eyes with both paws just before the smash; (3) cheering, both paws up, after the smash. **No other poses in v1.**
- **Rules (non-negotiable):** he never holds a tool, never blocks the target object, never moves during a smash (idle breathing only), never speaks, never gives hints, never has text on him. In MainMenu he is tappable: tap = he ducks under the bench and pops back up with a heart. In gameplay he only reacts — eyes-covered before, cheering after.
- **Why not Mishi the cat:** reusing Mishi would make Game 03 feel like a Fix My Room skin. A new mascot is also a store-listing asset: a rat in goggles next to a shattering pot is a screenshot by itself.
- **Cut condition:** if Pillowfort cannot draw the same rat consistently across screens (it failed consistent characters in Builds 01–02), **cut the rat first and keep only the yellow goggles as a static icon** on the bench and the Win screen. A inconsistent rat is worse than no rat. The goggles alone still carry the joke.

## 8. Asset discipline for Pillowfort — counts, caps, first screenshot

Pillowfort generates art from text, so the discipline is a **count of distinct generated images**, not sprite sheets. Every image below must be a generated image — never an empty frame, never a grey placeholder (see §9 guards).

| Group | Count (locked cap) | Notes |
|---|---|---|
| Zone backdrops | 5 | One per zone; bench + wall + pegboard/window; empty (no objects baked in) |
| Smashable objects, intact | 12 | One per hero object; front view, centre-frame |
| Smashable objects, shattered | 12 | Same object as 5–7 big shards + dust, on the same bench colour — Pillowfort generates the shattered state as a second image, NOT as animation frames |
| Shared shard shapes | 6 | 6 reusable flat shard triangles (3 terracotta, 1 copper, 1 red, 1 white-blue) — tinted/scaled, never redrawn per object |
| Tools | 6 | Slipper, pan, rolling pin, sledgehammer, brick, bowling ball |
| Mascot | 3 | Rat × 3 poses only (§7) |
| UI icons | 12 | Coin, star, settings, play, pause, home, shop, level, lock, help, sound, gift — same 4×3 grid as Game 02 |
| App icon | 1 | §5 |
| Menu background | 1 | MainMenu hero bench (reused for LevelSelect header) |
| Effects | 6 | Star flash, dust puff, white ring, gold star burst, coin fly, confetti (confetti ONLY for zone-complete, never for one object) |
| **Total** | **~64 generated images** | Hard cap 70. Any request above 70 means something must be cut, not added |

**Max visible objects per level (clutter cap — non-negotiable):** L1–10: **1 hero object only.** L11–25: max **2** (1 hero + 1 small). L26–50: max **3** (1 hero + 2 small), absolute max **4** including a bonus watermelon. More than 4 visible objects = a junkyard, not a lab, and Pillowfort's compositions collapse into clutter — this is the #1 visual failure mode to guard against. Secondary objects are 280–380px; the hero is 600–720px wide; nothing is shorter than 180px on its shortest side.

**The first-screenshot rule (the 3-second test):**
- **PASS:** ONE giant Iranian object mid-shatter, centre-frame, filling 60%+ of the frame — the clay pot with 3 shards and dust, or the watermelon splitting into red wedges — a tool visible at the frame edge, cream bench, yellow/violet brand colours, **no UI chrome at all** in shot 1. A stranger must understand "I smash Iranian things" in 3 seconds without reading a word.
- **FAIL:** a whole lab with 6–8 small objects; an empty bench; a sterile white science lab with beakers; a photorealistic or 3D-rendered object; a generic "SMASH!" text splash with no object; any screenshot with blank circles, empty frames, or grey placeholder tiles (the Builds 01–02 collection failure, now in the store listing); a screenshot where the object is intact and nothing is breaking.

## 9. Pillowfort prompt-ready spec + guards (copy into the build prompt)

**Style words (verbatim):** "flat vector cartoon, thick 6px dark outline, bold saturated colours, rounded corners, simple shapes, big readable silhouette, cream background #FFF8E6, no gradients, no 3D, no photorealism, no realistic shadows."

**NEVER list (verbatim into the prompt):** NEVER photorealistic; NEVER 3D render; NEVER gradients; NEVER a sterile white science laboratory, white coats, beakers or test tubes as the main scene; NEVER bake Persian or English text into any image (all text is real UI text in Vazirmatn / Nunito); NEVER an empty frame, blank circle, grey placeholder or text-only tile for any collection, shop or daily-reward item — every thumbnail MUST be a generated image of the object or tool itself on a solid cream circle; NEVER rename the game — the title on every screen is exactly SMASH LAB with the Persian subtitle آزمایشگاه خرابکاری; NEVER redraw the ZingPlay logo — use the supplied logo image (Z lightning in a yellow bubble) in the top-left of every screen; NEVER regenerate the splash screen — use the uploaded splash image.

**Guards against the three proven Pillowfort failures:**
1. **Blank collection/shop/daily-reward images (BOTH builds):** every collection thumbnail (12 objects + 6 tools) and every shop/daily-reward tile MUST be a generated image of that object/tool on a solid cream #FFF8E6 circle, 1:1, object filling 70% of the tile. **Acceptance test:** open Collection, Shop and Daily Reward and count blank/empty tiles — zero is the pass mark. If any tile is blank, the fallback is to reuse the gameplay intact image scaled down — never to ship a blank tile.
2. **Splash recreated instead of uploaded image (BOTH builds):** the prompt must contain, verbatim: "THE SPLASH SCREEN IS THE UPLOADED IMAGE. DO NOT GENERATE A NEW SPLASH SCREEN." The build is not accepted until the splash shown is pixel-identical to the supplied image.
3. **Title/logo ignored (Bus Rush → "Tehran Transit Jam", no ZingPlay logo):** the prompt must contain, verbatim: "THE GAME TITLE IS SMASH LAB ON EVERY SCREEN. THE LOGO IS THE SUPPLIED ZINGPLAY LOGO IMAGE. DO NOT INVENT A TITLE. DO NOT REDRAW THE LOGO." The build is not accepted until MainMenu, LevelSelect and Win all show SMASH LAB + the supplied logo.

## 10. What Pillowfort CANNOT be trusted with — and the substitute

| Ambition | Trust? | Simpler substitute that carries the same juice |
|---|---|---|
| Complex multi-state destruction animation (object crumpling frame by frame) | **NO — do not ask for it** | 2-state swap: intact image → shattered image, plus 6 reusable shard shapes flying with simple translate + rotate. The swap IS the animation |
| Real physics debris (shards bouncing, rolling, colliding) | **NO** | Flat arc: shards fly outward and fade in 0.5s. No bouncing, no collision, no rolling |
| True slow-motion (time-scale change) | **NO** | The 0.35s freeze-frame + white ring + 1.06× screen pulse from §3. It reads as slow-mo and costs nothing |
| Consistent mascot across 9 screens | **NO — proven failure** | 3 fixed poses only; if inconsistent, cut the rat, keep the goggles icon (§7) |
| Collection / shop / daily-reward thumbnails | **NO — failed twice** | §9 guard + reuse-gameplay-image fallback; zero blank tiles is a QA gate, not a hope |
| Persian text inside generated images | **NO — it garbles** | All Persian is real UI text; images contain zero text of any language |
| 3D, depth, realistic glass/ceramic break | **NO** | Flat shards + flat dust circles. The flatness is the brand, not a limitation |

## 11. Risks + cuts (in cut order — cut from the top)

1. **Clutter collapse (highest risk):** Pillowfort fills the bench with 6–8 objects and the smash becomes unreadable. Guard: §8 caps + a play-verify check on L1, L11, L26 and L50 screenshots. If a level ships with >4 visible objects, it is cut back, not shipped.
2. **Grey broken state mistaken for unloaded art (Game 02's risk, inverted here):** our danger is the opposite — the *shattered* state looking like a loading error (scattered shapes, no object). Guard: the ghost outline (§3) + the dust puff + the shards staying on-screen for 0.5s. If the ghost is missing, the smash reads as a glitch.
3. **Watermelon / samovar shard colours muddying at small size:** shards smaller than 15% of the object are unreadable. Guard: 5–7 shards only, each ≥15% of the object.
4. **Zone 4 (Basement) too dark:** navy wall + violet hero can crush readability on low-end phones in daylight. Guard: bench stays cream-lit; if the play-verify shows objects unreadable, Zone 4's wall lightens to Slate #3A3F5C and the hero stays violet.
5. **Rat inconsistency:** see §7 cut condition.

**Cut order if Pillowfort struggles (do not negotiate — cut in this order):** (1) the rat mascot → goggles icon only; (2) true slow-mo garnish → keep only the freeze-frame; (3) Zone 5 Rooftop as a separate zone → Rooftop levels reuse the Kitchen backdrop with a peach sky band (5 zones become 4, the game is still complete); (4) secondary objects in L26–50 → hero-only levels throughout; (5) confetti and the zone-complete celebration → keep only the star burst. **Never cut:** the 2-state smash, the ghost outline, the 5–7 shard rule, the Level-1 single pot, the SMASH LAB title guard, or the zero-blank-tiles rule. Cutting those cuts the game.

## 12. Verdict — CONDITIONAL GO

**CONDITIONAL GO.** The art direction above is buildable in Pillowfort in Week 3, inside the ~64-image cap, with Level 1 as a single clay pot and the shatter bloom as the hero moment — **if and only if** the §9 guards are pasted verbatim into the build prompt and the zero-blank-tiles + exact-title + uploaded-splash checks are QA gates, not hopes.

**Non-negotiable rules:**
1. Level 1 = one clay pot (کوزه), full-screen centre, slipper in hand, zero text.
2. Max 4 visible objects per level; hero 600–720px; nothing <180px shortest side.
3. Every smash is 2 states (intact → shattered) + 5–7 shards + ghost outline, in ≤1.0s. No multi-frame destruction animation is requested from Pillowfort.
4. One hero colour per zone (40%), palettes per §2, flat fills only — no gradients, no 3D, no photorealism.
5. No Persian or English text baked into any image. All text is real UI text.
6. Title is exactly SMASH LAB on every screen; logo is the supplied ZingPlay image, never redrawn; splash is the uploaded image, never regenerated.
7. Zero blank/empty tiles in Collection, Shop and Daily Reward — every thumbnail is a generated image.
8. No carpet is ever smashed; nothing religious or national-symbolic is ever smashed.
9. If the rat is inconsistent, cut the rat — keep the goggles. If slow-mo fails, keep the freeze-frame.

**What would flip this to NO-GO:** Pillowfort ships blank collection tiles again and the team ships anyway; the build renames the game or drops the logo and the team accepts it; or the build is re-scoped to 3D physics destruction, which Pillowfort cannot do and which breaks the ZingPlay flat-vector family. Any one of those is a stop, not a polish note.

---

# فارسی

# تحلیل پیش از اجرا — مرحله ۱: بازی ۰۳ — Smash Lab / آزمایشگاه خرابکاری
## مدیر هنری ارشد — رای: تایید مشروط (CONDITIONAL GO)

**رای: تایید مشروط.** آرت این بازی می‌تواند بازی را حمل کند — اما فقط به‌عنوان یک آزمایشگاه خرابکاری ایرانیِ بلند، فلت‌وکتور و سیلوئت‌محور، با خراب‌شدنِ دوحالته (سالم ← خردشده)، لحظه‌ی قهرمانِ «خرده‌های یخ‌زده» و نگهبان‌های سختگیرانه‌ی Pillowfort. به‌عنوان یک بازی فیزیک سه‌بعدی، یک آزمایشگاه سفید استریل، یا بازی‌ای که به Pillowfort برای انیمیشن واقعی تخریب اعتماد کند، **NO-GO** است. شرط، همان شکل شرط بازی ۰۲ است: بازی را طبق مشخصات زیر، داخل سقف‌های بخش ۸ بسازید، یا آن را به‌عنوان بازی ۰۳ نسازید.

**تز یک‌خطی آرت:** *یک چیز بزرگ ایرانی، یک ابزار عجیب، یک ثانیه‌ی یخ‌زده از خردشدن — بعد غبار.* بقیه تزئین است.

## ۱. خانواده‌ی سبک — همان خانواده‌ی ZingPlay، با صدای بلندتر

همان خانواده‌ی فلت‌وکتور Bus Rush و Fix My Room. چیزی که برای آزمایشگاه خرابکاری عوض می‌شود — و چیزی که عوض نمی‌شود:

| قانون | Bus Rush / Fix My Room | **Smash Lab (قفل‌شده)** |
|---|---|---|
| خط دور | ۵–۶ پیکسل، گرد | **۶–۷ پیکسل، جوهر #14101F، اتصال گرد** — ضخیم‌تر، تا ترک و خرده‌ها در اندازه‌ی کوچک هم خوانا بمانند |
| گوشه‌ها | شعاع ۱۲–۱۶ پیکسل | **۱۰–۱۴ پیکسل برای میز/اشیاء؛ ۴ پیکسل برای خرده‌ها** — خرده‌ها مثلث‌های زاویه‌دارند، اما گوشه‌هایشان کمی گرد است تا در خانواده بمانند. خرده‌های کاملاً تیز ممنوع‌اند: خانواده را می‌شکنند |
| اشباع رنگ | Bus Rush ۱۰۰٪ / Fix My Room ‎−۱۵٪ | **‎+۱۰٪ نسبت به Bus Rush** — این بازیِ پرسروصداست. رنگ‌ها داغ‌تر، کنتراست بالاتر، هیچ‌چیز جز خود غبار، خاکستری و بی‌روح نیست |
| پرکردگی | فلت + حداکثر ۱ پترن برای هر آیتم | **فلت، بدون گرادیان، بدون سه‌بعدی، بدون فotorئالیسم، بدون سایه‌ی واقعی.** حداکثر ۱ پترن برای هر شیء (پترن لعاب کوزه، گل بشقاب — هرگز پترن + بافت ترک با هم) |
| زاویه‌ی دید | کمی ¾ از بالا | **روبرو، مستقیم؛ نوار میز = ۳۰٪ پایین صفحه.** نمای روبرو سیلوئت و ترک را فوراً خوانا می‌کند؛ نمای ¾ شکست را پنهان می‌کند |
| سایه | بیضی نرم، مشکی ۲۰٪، جابه‌جایی ۸ پیکسل پایین-راست | **بیضی فلت سخت، مشکی ۲۵٪، جابه‌جایی ۶ پیکسل پایین-راست، فقط زیر شیء.** خرده‌ها سایه ندارند (در هوا هستند). سیلوئت شبح (§۳) سایه ندارد |
| نور | یک پنجره‌ی گرم، بالا-چپ | **یک نور گرم سخت، بالا-چپ، هایلایت سفید فلت (نه گرادیان) روی لبه‌ی بالا-چپ هر شیء.** در همه‌ی منطقه‌ها همان نور است |

**کلمات سبک برای پرامپت Pillowfort (عیناً کپی شود):** "flat vector cartoon, thick dark outline, bold saturated colours, rounded corners, simple shapes, big readable silhouette, cream background, no gradients, no 3D, no photorealism, no realistic shadows, children's book illustration style, cheerful and loud."

## ۲. پالت هر منطقه — ۵ آزمایشگاه، هر کدام یک رنگ قهرمان (قفل‌شده)

آزمایشگاه ۵ منطقه × ۱۰ مرحله است (۱–۱۰، ۱۱–۲۰، ۲۱–۳۰، ۳۱–۴۰، ۴۱–۵۰)، هم‌ساختار اتاق‌های بازی ۰۲. هر منطقه یک میز کار است، نه یک اتاق. **یک رنگ قهرمان مالک ۴۰٪ منطقه است.**

| منطقه | مرحله‌ها | دیوار / پس‌زمینه | میز / کف | **رنگ قهرمان (۴۰٪)** | مکمل‌ها | نور / زمان |
|---|---|---|---|---|---|---|
| **۱. آزمایشگاه آشپزخانه** | ۱–۱۰ | کرم #FFF8E6 + نوار کاشی نعنایی #D8EFE6 | چوب #D9A679 | **قرمز چیلی #E63946** | مسی #C67B3A، برنجی #E8A94A، فیروزه‌ای #2A9D8F | صبح، روشن |
| **۲. آزمایشگاه نشیمن** | ۱۱–۲۰ | کرم #FFF8E6 + بژ #F5E6C8 | سفالی #D9A679 | **فیروزه‌ای #2A9D8F** | قرمز فرش #C0392B (حداکثر ۲۰٪)، طلایی #FFC300 | غروب طلایی |
| **۳. کارگاه** | ۲۱–۳۰ | آجر #C96F4A | میز فلزی #8D99AE + چوب #D9A679 | **نارنجی ایمنی #F77F00** | سرمه‌ای #1F2A5A، زرد #FFD60A | ظهر، نور سخت |
| **۴. آزمایشگاه زیرزمین** | ۳۱–۴۰ | سرمه‌ای تیره #1F2A5A | بتن #B8B8B8 + چوب #D9A679 | **بنفش برقی #6C2BFF** | زرد #FFD60A، مرجانی #FF4D6D | شب، یک لامپ — خود میز روشنِ کرم می‌ماند تا اشیاء خوانا بمانند |
| **۵. آزمایشگاه پشت‌بام** | ۴۱–۵۰ | نوارهای فلت هلویی غروب #FFC98B / #FF9F6B (نوار فلت، هرگز گرادیان) | سفالی #D9A679 | **مرجانی غروب #E4572E** | فیروزه‌ای آسمان #2EC4B6، سبز گیاه #5A8F5A | غروب، سایه‌ی بلند فلت |

**ثابت‌های برند در هر منطقه:** زرد زینگ #FFD60A (دکمه‌ها، لهجه‌ها)، بنفش برقی #6C2BFF (تیترها، لوگو)، مرجانی #FF4D6D (لهجه‌ها)، جوهر #14101F (خط دور/متن)، کرم #FFF8E6 (پس‌زمینه‌ها). **تمایز عمدی:** قرمز چیلی آشپزخانه #E63946 گرم‌تر و روشن‌تر از قرمز فرش Fix My Room #C0392B است — دو بازی نباید در اسکرین‌شات فروشگاه اشتباه گرفته شوند. تست کنارهم هر ۵ پس‌زمینه پیش از ساخت الزامی است، همان‌طور که برای پالت بالکن بازی ۰۲ بود.

## ۳. لحظه‌ی خردشدن — تخریب در ۱٫۰ ثانیه یا کمتر

**زمان‌بندی (قفل‌شده، در هر خردشدن، در هر مرحله):**

| زمان | چه اتفاقی می‌افتد |
|---|---|
| ۰٫۰۰ | **ضربه:** جرقه‌ی ستاره‌ای سفید (ستاره‌ی ۴پر، ۱۲۰ میلی‌ثانیه) در نقطه‌ی ضربه + ابزار اسکواش ۰٫۹۷ برای ۸۰ میلی‌ثانیه + شیء اسکواش ۰٫۹۵ + «THOK» بصری — ۲ خط سفید کوتاه که از نقطه‌ی ضربه پخش می‌شوند |
| ۰٫۱۰ | **ترک:** ۲–۳ خط ترک ضخیم تیره (#14101F، ۴ پیکسل) از نقطه‌ی ضربه روی شیء پخش می‌شوند. ترک‌ها کشیده می‌شوند، شبیه‌سازی نمی‌شوند — همیشه ۲–۳ خط، هرگز تار عنکبوت |
| ۰٫۲۰ | **شکستن:** شیء به **۵–۷ خرده‌ی بزرگ فلت** تقسیم می‌شود (هرگز بیشتر — رجوع به §۱۰). خرده‌ها شکل‌های بزرگ، رنگی و خوانا هستند، هر کدام ۱۵–۲۵٪ شیء اصلی |
| ۰٫۳۰–۰٫۵۰ | **پراکنده‌شدن:** خرده‌ها به بیرون پرواز می‌کنند + آرام می‌چرخند (حداکثر ۴۵ درجه) + با کمان فلت می‌افتند. پف غبار: ۳ دایره‌ی فلت، غبار #E8DCC8، شفافیت ۳۰٪، رو به بالا |
| ۰٫۵۰–۰٫۸۵ | **ضربه‌ی نهایی اسلوموشن (جایگزین — رجوع به §۱۰):** آخرین خرده ۰٫۳۵ ثانیه وسط هوا یخ می‌زند، یک حلقه‌ی سفید نازک یک بار دور آن پالس می‌کند، کل صفحه یک پالس مقیاس ۱٫۰۶× می‌کند، فلش سفید ۲۵٪ شفافیت. همین خرده‌ی یخ‌زده، اسلوموشن است — هیچ تغییر واقعی مقیاس زمانی امتحان نمی‌شود |
| ۰٫۸۵–۱٫۰۰ | **پاداش:** انفجار ستاره‌ی طلایی (۵ ستاره‌ی کوچک) + «+سکه» به سمت شمارنده پرواز می‌کند + سیلوئت شبح ظاهر می‌شود (پایین) + شیء بعدی از راست سر می‌خورد |

**«خراب» در برابر «خردشده» — دو حالت متفاوت، هرگز اشتباه گرفته نمی‌شوند:**

- **خراب = هنوز یک شیء است، هنوز قابل ضربه‌زدن.** ۱–۲ خط ترک + کجی ۴–۶ درجه + رنگ ۱۰۰٪ (هرگز بی‌اشباع — بی‌اشباع‌سازی زبان Fix My Room است، نه ما). شیء زخمی است، نه مرده. هنوز ضربه‌های بیشتری لازم دارد. کد بصری: فقط ترک + کجی.
- **خردشده = شیء رفته است.** ۵–۷ خرده + غبار + **یک سیلوئت شبحِ کم‌رنگ از شکل اصلی که روی میز مانده** (جوهر #14101F با شفافیت ۱۵٪، بدون پرکردگی). شبح، مدرک قبل/بعد است: بازیکن هنوز می‌بیند *چه چیزی* را خرد کرده، و همین است که مرحله را قابل اشتراک می‌کند. بدون شبح = بدون لحظه‌ی اشتراک. شبح بعد از ۱٫۵ ثانیه محو می‌شود.

**ضربه‌ی قهرمان بصری (دوپامین):** **شکوفایی خردشدن (shatter bloom)** — لحظه‌ی ۰٫۲۰ ثانیه که کل شیء یک‌باره به ۵–۷ خرده‌ی بزرگ رنگی تبدیل می‌شود، روی میز کرم، با جرقه‌ی ستاره‌ای سفید که هنوز دیده می‌شود. اگر بازیکن یک تصویر از این بازی به خاطر بسپارد، شکوفایی است، نه غبار و نه اسلوموشن. غبار و اسلوموشن چاشنی‌اند؛ شکوفایی محصول است. **قانون: شکوفایی باید حداقل ۰٫۲۰ ثانیه دیده شود پیش از اینکه هر خرده‌ای از قاب خارج شود — اگر خرده‌ها فوراً پرواز کنند، بازیکن هرگز نمی‌بیند چه چیزی را شکسته است.**

## ۴. خوانش ایرانی، سیلوئت‌محور

**قانون (همان بازی ۰۲، غیرقابل مذاکره): اگر پترن را حذف کنیم، فقط با سیلوئت باید «ایرانی» خوانده شود.**

### ۴٫۱ دوازده شیء قهرمانِ خردشدنی (استخر قفل‌شده)

| # | شیء | تست سیلوئت (چه چیزی بدون پترن آن را ایرانی می‌کند) | منطقه(ها) | رنگ |
|---|---|---|---|---|
| ۱ | **کوزه** | شکم پهن + گردن باریک + دو دسته‌ی گوشی + پایه‌ی فلت | آشپزخانه (قهرمان مرحله‌ی ۱) | سفالی #C96F4A + نوار لعاب #2A9D8F |
| ۲ | **سماور** | بدنه‌ی پیازی + دودکش بلند + شیر + دسته‌های گوشی | آشپزخانه / پشت‌بام | مسی #C67B3A / برنجی #E8A94A |
| ۳ | **تلویزیون قدیمی CRT** | مکعب گردگوشه + صفحه‌ی محدب + آنتن V + ۲ دکمه‌ی گرد | نشیمن | قهوه‌ای تیره #5C3D2E + صفحه‌ی خاموش #8A9A8B |
| ۴ | **قوری + استکان** | لوله‌ی قوری + **استکان کمر باریک — کمر باریک همان «ایرانی» بودن چای است** | آشپزخانه / پشت‌بام | چای کهربایی #D97B29، لیوان #F5E6C8 |
| ۵ | **رادیو قدیمی** | جعبه‌ی چوبی گردگوشه + صفحه‌ی موج دایره‌ای + آنتن تلسکوپی + ۲ دکمه‌ی بزرگ | نشیمن / زیرزمین | چوب گرم #C89B7A + صفحه‌ی کرم |
| ۶ | **چرخ خیاطی** | چرخ دایره‌ای + بدنه‌ی مشکی + چرخ دستی طلایی + قرقره‌ی نخ قرمز | کارگاه | مشکی #14101F + طلایی #FFC300 |
| ۷ | **ساعت دیواری** | صفحه‌ی دایره‌ای سفید + عقربه‌های مشکی ضخیم + قاب چوبی گرد | نشیمن / زیرزمین | صفحه‌ی سفید #FFFFFF (تنها سفید مجاز) + چوب |
| ۸ | **کتری** | شکم گرد + لوله‌ی بلند + دسته‌ی مشکی | آشپزخانه | فلزی #8D99AE + دسته‌ی مشکی |
| ۹ | **گلدان سفالی** | گلدان مخروطی + لبه‌ی پهن + گیاه سبز (گیاه اول پرواز می‌کند — یک شوخی بصری) | پشت‌بام | سفالی #C96F4A + سبز #5A8F5A |
| ۱۰ | **بشقاب چینی گل‌دار** | دایره‌ی فلت پهن + لبه‌ی دالبر + یک گل مرکزی (حداکثر ۱ پترن) | آشپزخانه | سفید-آبی #EAF6F6 + گل آبی #1F2A5A |
| ۱۱ | **هندوانه** | بیضی سبز بزرگ + راه‌راه تیره — به قاچ‌های قرمز با تخمه‌های مشکی تقسیم می‌شود (آبدارترین خردشدن بازی) | پشت‌بام | راه‌راه سبز #2A9D8F + گوشت قرمز #E63946 |
| ۱۲ | **قاب عکس طاق‌دار** | بالای طاقِ نوک‌تیز + قاب طلایی — طاق همان خوانش ایرانی است | نشیمن | طلایی #FFC300 + سرمه‌ای #1F2A5A |

**قانون بازاستفاده (از درس ۱۶ اسلات از ۱۲ آیتم بازی ۰۲):** ۱۲ شیء با بازگشتِ کثیف‌تر / بزرگ‌تر / در منطقه‌ی تازه، هر ۵۰ مرحله را پر می‌کنند — هرگز با اختراع شیء سیزدهم در نسخه‌ی ۱. آخرین شیء تازه (هندوانه) تا مرحله‌ی ۳۱ می‌آید؛ ۳۲–۵۰ با ابزار تازه و رنگ خرده‌ی تازه بازاستفاده می‌شوند. **هرگز خرد نمی‌شود:** فرش (قهرمان بازی ۰۲ است — خردکردنش به بازی قبلی توهین است)، قرآن، پرچم، هر چیز مذهبی یا نماد ملی. این خط قرمز است، نه پیشنهاد.

### ۴٫۲ ابزارهای عجیب — فقط ۶ عدد (قفل‌شده)

| # | ابزار | سیلوئت | بازشدن | افکت |
|---|---|---|---|---|
| ۱ | **دمپایی** | دمپایی فلت، جلوباز، یک بند — ایرانی‌ترین ابزار بازی | مرحله‌ی ۱ (در دست) | سیلی: خط‌های سفید فلت + پف غبار بزرگ‌تر |
| ۲ | **ماهیتابه** | ماهیتابه‌ی گرد + دسته‌ی بلند | مرحله‌ی ۶ | کلنگ: انفجار ستاره‌ی زرد + حلقه |
| ۳ | **وردنه** | استوانه‌ی بلند + ۲ دسته | مرحله‌ی ۱۱ | له‌کردن غلتکی: شیء اول فلت می‌شود، بعد خرد می‌شود |
| ۴ | **پتک** | سر مربعی بزرگ + دسته‌ی بلند | مرحله‌ی ۱۶ | سنگین‌ترین: لرزش کوچک صفحه (۴ پیکسل) + بیشترین پخش خرده |
| ۵ | **آجر** | مستطیل قرمز ساده، کمی لب‌پر | مرحله‌ی ۲۱ | پرتاب: آجر از بالا-راست کمان می‌آید، بعد همراه شیء خرد می‌شود |
| ۶ | **توپ بولینگ** | کره‌ی تیره‌ی بزرگ + ۳ سوراخ انگشت | مرحله‌ی ۲۶ | غلتیدن: توپ روی میز می‌غلتد، شیء در تماس منفجر می‌شود |

ابزارها در دست بازیکن از پایین-راست نگه داشته می‌شوند، شفافیت ۷۰٪، و برای ضرب پاداش بالا می‌روند (همان قانون دست بازی ۰۲). ابزار قفل‌شده **هرگز نمایش داده نمی‌شود** — نه خاکستری، نه قفل‌دار — تا مرحله‌اش برسد، در نوار ابزار اصلاً وجود ندارد.

### ۴٫۳ خود آزمایشگاه — یک «آزمایشگاه خرابکاری» ایرانی چه شکلی است

**نه یک آزمایشگاه سفید استریل.** بدون روپوش سفید، بدون بشر و لوله‌ی آزمایش به‌عنوان خوانش اصلی، بدون کاشی سفید، بدون نور سرد فلورسنت — آن یک آزمایشگاه استاکِ عمومی است و می‌تواند هر جایی باشد. آزمایشگاه خرابکاری ایرانی یک **میز کار + آشپزخانه + میز پشت‌بام** است:

- یک میز کار چوبی با کاشی نعنایی پشت آن در منطقه‌ی آشپزخانه، یک تخته‌ی ابزار (pegboard) پشت آن با ۶ ابزار آویخته به‌صورت سیلوئت، یک دیوار آجری در منطقه‌ی کارگاه، چراغ‌های ریسه‌ای در منطقه‌ی پشت‌بام.
- روی میز، همیشه: یک تخته‌ی گچی کوچک با متن «آزمایش ۱۲: سماور» (متن واقعی UI، هرگز داخل تصویر حک نمی‌شود — رجوع به §۹)، یک جفت عینک ایمنی زرد آویخته به قلاب، یک خاک‌انداز و جارو در گوشه.
- نوار کف (۳۰٪ پایین) همان میز است؛ دیوار پس‌زمینه است. یک پنجره، بالا-چپ، نور گرم — همان بازی ۰۲، تا سه بازی مثل یک خانواده حس شوند.
- **مرحله‌ی ۱ فقط یک کوزه است، تمام‌صفحه در مرکز میز آشپزخانه، دمپایی از پیش در دست، صفر متن.** آزمایشگاه از مرحله‌ی ۲ باز می‌شود — شیء تکی آموزش است، همان‌طور که در بازی ۰۲ بود.

## ۵. آیکون اپ — انتخاب قفل‌شده + جایگزین

**انتخاب قفل‌شده:** پس‌زمینه‌ی زرد زینگ **#FFD60A** + **یک کوزه‌ی غول‌پیکر در حال خردشدن، در مرکز قاب، ۶۸٪ مربع** — کوزه با ۲ خط ترک، ۳ خرده‌ی سفالی بزرگ که از آن پرواز می‌کنند (یکی بالا-چپ، یکی راست، یکی پایین)، یک ستاره‌ی جرقه‌ی سفید ۴پر در بالا-راست. سایه‌ی فلت نرم زیر کوزه. **بدون متن، بدون حرف Z روی خود آیکون، بدون میز آزمایشگاه، بدون ابزار.** شکم + گردن + دسته‌های گوشی کوزه باید در ۴۸ پیکسل خوانا باشند — اگر دسته‌ها در اندازه‌ی کوچک گم شدند، کوزه خیلی کوچک کشیده شده است.

**جایگزین:** پس‌زمینه‌ی مرجانی **#FF4D6D** + یک تلویزیون CRT غول‌پیکر، صفحه ترک‌خورده به شکل ستاره، آنتن V خم‌شده ۱۵ درجه. بدون متن. (فقط اگر کوزه در تست ۴۸ پیکسل شبیه گلدان یا کوزه‌ی آب خوانده شد.)

**تست آیکون (غیرقابل مذاکره):** آیکون باید از فاصله‌ی ۲ متری روی صفحه‌ی اصلی گوشی، کنار Bus Rush (اتوبوس زرد) و Fix My Room (زرد + سماور)، «چیز ایرانی در حال شکستن» خوانده شود. اگر هر سه آیکون از دور زرد و گرد به نظر رسیدند، سفالی کوزه #C96F4A باید تیره‌تر شود و خرده‌ها بزرگ‌تر — خرده‌ها چیزی‌اند که این آیکون را متمایز می‌کنند.

## ۶. هیروی MainMenu + صفحه‌ی Splash

**ترکیب MainMenu (نسبت‌های قفل‌شده):**
- **بالا ۳۰٪ — لوگو:** لوگوی ZingPlay (صاعقه‌ی Z در حباب زرد، تصویرِ داده‌شده — رجوع به §۹) در مرکز-بالا + عنوان فارسی **آزمایشگاه خرابکاری** زیر آن با متن واقعی UI (وزیرمتن ExtraBold) + عنوان انگلیسی **SMASH LAB** مستقیم زیر آن، باز هم متن واقعی UI. عنوان در هر صفحه دقیقاً **SMASH LAB** است — هرگز یک نامِ اختراعیِ Pillowfort (Bus Rush را Pillowfort به «Tehran Transit Jam» تغییر نام داد؛ اینجا نباید تکرار شود).
- **وسط ۴۵٪ — صحنه‌ی هیرو:** میز کار آشپزخانه، نور صبح طلایی از بالا-چپ. در مرکز: یک کوزه‌ی بزرگ **یخ‌زده در وسط خردشدن** — ۳ خرده در هوا دور آن معلق، پف غبار یخ‌زده، حلقه‌ی سفید دور آخرین خرده (یخِ اسلوموشن از §۳). پشت سر: تخته‌ی ابزار با دمپایی، ماهیتابه و پتک به‌صورت سیلوئت. گوشه‌ی پایین: مسکات (§۷) که با عینک ایمنی از پشت میز سرک می‌کشد. **MainMenu «خردشدن» را می‌فروشد، نه «قبل» را:** کوزه در تصویر هیرو از قبل در حال شکستن است. یک کوزه‌ی کامل و سالم در MainMenu، یک بازی سفالگری می‌فروشد.
- **پایین ۲۵٪ — PLAY:** یک دکمه‌ی بزرگ زرد PLAY («بزن بریم!» — متن واقعی UI، حداقل ۵۶dp) + نقطه‌های مرحله زیر آن + سکه بالا-راست. حداکثر ۳ دکمه‌ی اصلی در هر صفحه (PLAY، کالکشن، فروشگاه، تنظیمات — همان بازی‌های ۰۱–۰۲).

**صفحه‌ی Splash (۲–۳ ثانیه، متحرک):** صفحه‌ی Splash **از تصویر Splash آپلودشده استفاده می‌کند — Pillowfort نباید آن را دوباره بسازد** (در هر دو بیلد ۰۱–۰۲ آن را از نو ساخت). تصویر Splash داده‌شده همان ترکیب هیروی MainMenu است، تمام‌صفحه، با لوگوی ZingPlay در مرکز. انیمیشن فقط روی تصویر داده‌شده است: ۰٫۰ ثانیه لوگو پاپ می‌کند (مقیاس ۰٫۹←۱٫۰)، ۰٫۵ ثانیه خط‌های ترک کوزه کشیده می‌شوند، ۱٫۰ ثانیه ۳ خرده ۱۰ پیکسل به بیرون می‌پرند و یخ می‌زنند، ۱٫۵ ثانیه حلقه‌ی سفید یک بار پالس می‌کند، ۲٫۵ ثانیه محو به MainMenu. لمس فوراً به MainMenu می‌پرد. **هیچ آرت تازه‌ای برای Splash ساخته نمی‌شود — فقط حرکت روی تصویر داده‌شده.**

## ۷. مسکات — بله، اما یک حیوان متفاوت، با افسار سخت

**پیشنهاد: پروفسور موشک — یک موش آزمایشگاهی کوچک.** جناس، دلیلش است: یک *آزمایشگاه خرابکاری* به یک *موش آزمایشگاهی* نیاز دارد، و موشی با عینک ایمنی زردِ بزرگ، فوراً خوانا، خنده‌دار و مالکِ نیمه‌ی «آزمایشگاه» نام است که ابزارها و اشیاء آن را ندارند.

- **طراحی:** موش کوچک خاکستری-سفید، گوش‌های گرد، دم بلندِ پیچ‌خورده پشت سر، **عینک ایمنی زرد بزرگ #FFD60A** (عینک سیلوئت اوست — بدون آن فقط یک موش است)، حداکثر **۱۶۰ پیکسل**، فقط گوشه‌ی پایین.
- **ژست‌ها (فقط ۳ عدد):** (۱) سرک کشیدن از پشت میز، پنجه‌ها روی لبه؛ (۲) پوشاندن چشم‌ها با هر دو پنجه درست پیش از خردشدن؛ (۳) تشویق، هر دو پنجه بالا، بعد از خردشدن. **در نسخه‌ی ۱ ژست دیگری نیست.**
- **قوانین (غیرقابل مذاکره):** هرگز ابزار دست نمی‌گیرد، هرگز شیء هدف را نمی‌پوشاند، هرگز وسط خردشدن حرکت نمی‌کند (فقط نفس‌کشیدنِ Idle)، هرگز حرف نمی‌زند، هرگز راهنمایی نمی‌کند، هرگز روی او متن نیست. در MainMenu قابل لمس است: لمس = زیر میز قایم می‌شود و با یک قلب برمی‌گردد. در گیم‌پلی فقط واکنش نشان می‌دهد — چشم‌پوشیده پیش از، تشویق بعد از.
- **چرا نه میشی گربه:** استفاده‌ی دوباره از میشی، بازی ۰۳ را شبیه یک پوسته‌ی Fix My Room می‌کند. یک مسکات تازه، یک داراییِ فروشگاهی هم هست: یک موش با عینک کنار یک کوزه‌ی در حال خردشدن، خودش یک اسکرین‌شات است.
- **شرط حذف:** اگر Pillowfort نتواند همان موش را در همه‌ی صفحه‌ها یکسان بکشد (در بیلدهای ۰۱–۰۲ در کاراکترهای یکسان شکست خورد)، **اول موش را حذف کنید و فقط عینک زرد را به‌عنوان یک آیکون ثابت** روی میز و صفحه‌ی برد نگه دارید. یک موش ناسازگار بدتر از نبودن موش است. فقط عینک هم هنوز شوخی را حمل می‌کند.

## ۸. انضباط دارایی برای Pillowfort — تعداد، سقف، اسکرین‌شات اول

Pillowfort آرت را از متن می‌سازد، پس انضباط یعنی **تعداد تصاویر متمایزِ ساخته‌شده**، نه شیت اسپرایت. هر تصویر زیر باید یک تصویر ساخته‌شده باشد — هرگز یک قاب خالی، هرگز یک جای‌نگهدار خاکستری (رجوع به نگهبان‌های §۹).

| گروه | تعداد (سقف قفل‌شده) | توضیح |
|---|---|---|
| پس‌زمینه‌ی منطقه | ۵ | یکی برای هر منطقه؛ میز + دیوار + تخته‌ی ابزار/پنجره؛ خالی (بدون شیء حک‌شده) |
| اشیاء خردشدنی، سالم | ۱۲ | یکی برای هر شیء قهرمان؛ نمای روبرو، مرکز قاب |
| اشیاء خردشدنی، خردشده | ۱۲ | همان شیء به‌صورت ۵–۷ خرده‌ی بزرگ + غبار، روی همان رنگ میز — Pillowfort حالت خردشده را به‌عنوان تصویر دوم می‌سازد، نه به‌عنوان فریم‌های انیمیشن |
| شکل‌های خرده‌ی مشترک | ۶ | ۶ مثلث خرده‌ی فلتِ قابل بازاستفاده (۳ سفالی، ۱ مسی، ۱ قرمز، ۱ سفید-آبی) — با Tint و Scale، هرگز بازطراحی برای هر شیء |
| ابزارها | ۶ | دمپایی، ماهیتابه، وردنه، پتک، آجر، توپ بولینگ |
| مسکات | ۳ | موش × ۳ ژست فقط (§۷) |
| آیکون‌های UI | ۱۲ | سکه، ستاره، تنظیمات، پخش، مکث، خانه، فروشگاه، مرحله، قفل، راهنما، صدا، هدیه — همان شبکه‌ی ۴×۳ بازی ۰۲ |
| آیکون اپ | ۱ | §۵ |
| پس‌زمینه‌ی منو | ۱ | میز هیروی MainMenu (برای سربرگ LevelSelect هم بازاستفاده می‌شود) |
| افکت‌ها | ۶ | جرقه‌ی ستاره، پف غبار، حلقه‌ی سفید، انفجار ستاره‌ی طلایی، پرواز سکه، کانفتی (کانفتی فقط برای تکمیل منطقه، هرگز برای یک شیء) |
| **جمع** | **~۶۴ تصویر ساخته‌شده** | سقف سخت ۷۰. هر درخواست بالای ۷۰ یعنی چیزی باید حذف شود، نه اضافه |

**حداکثر اشیاء قابل‌مشاهده در هر مرحله (سقف شلوغی — غیرقابل مذاکره):** ۱–۱۰: **فقط ۱ شیء قهرمان.** ۱۱–۲۵: حداکثر **۲** (۱ قهرمان + ۱ کوچک). ۲۶–۵۰: حداکثر **۳** (۱ قهرمان + ۲ کوچک)، حداکثر مطلق **۴** شامل یک هندوانه‌ی اضافه. بیش از ۴ شیء قابل‌مشاهده = یک خرابه، نه آزمایشگاه، و ترکیب‌های Pillowfort به شلوغی فرو می‌ریزند — این حالت شکست بصری شماره‌ی ۱ است که باید نگهبانی شود. اشیاء ثانویه ۲۸۰–۳۸۰ پیکسل؛ قهرمان ۶۰۰–۷۲۰ پیکسل عرض؛ هیچ‌چیز ضلع کوتاه‌تر از ۱۸۰ پیکسل ندارد.

**قانون اسکرین‌شات اول (تست ۳ ثانیه‌ای):**
- **قبول:** یک شیء بزرگ ایرانی در وسط خردشدن، مرکز قاب، پرکننده‌ی ۶۰٪+ قاب — کوزه با ۳ خرده و غبار، یا هندوانه که به قاچ‌های قرمز تقسیم می‌شود — یک ابزار در لبه‌ی قاب دیده می‌شود، میز کرم، رنگ‌های برند زرد/بنفش، **در شات اول هیچ کروم UI نیست.** یک غریبه باید در ۳ ثانیه بدون خواندن یک کلمه بفهمد «من چیزهای ایرانی را خرد می‌کنم».
- **مردود:** یک آزمایشگاه کامل با ۶–۸ شیء کوچک؛ یک میز خالی؛ یک آزمایشگاه سفید استریل با بشر؛ یک شیء فotorئالیستیک یا رندر سه‌بعدی؛ یک اسپلش متنی عمومیِ «SMASH!» بدون شیء؛ هر اسکرین‌شات با دایره‌های خالی، قاب‌های خالی یا کاشی‌های خاکستری جای‌نگهدار (شکست کالکشن بیلدهای ۰۱–۰۲، حالا در لیست فروشگاه)؛ اسکرین‌شاتی که شیء در آن سالم است و هیچ‌چیز در حال شکستن نیست.

## ۹. مشخصات آماده‌ی پرامپت Pillowfort + نگهبان‌ها (عیناً در پرامپت ساخت کپی شود)

**کلمات سبک (عیناً):** "flat vector cartoon, thick 6px dark outline, bold saturated colours, rounded corners, simple shapes, big readable silhouette, cream background #FFF8E6, no gradients, no 3D, no photorealism, no realistic shadows."

**فهرست NEVER (عیناً در پرامپت):** هرگز فotorئالیستیک؛ هرگز رندر سه‌بعدی؛ هرگز گرادیان؛ هرگز یک آزمایشگاه سفید استریل، روپوش سفید، بشر یا لوله‌ی آزمایش به‌عنوان صحنه‌ی اصلی؛ هرگز حک‌کردن متن فارسی یا انگلیسی داخل هیچ تصویری (همه‌ی متن، متن واقعی UI با وزیرمتن / Nunito است)؛ هرگز یک قاب خالی، دایره‌ی خالی، جای‌نگهدار خاکستری یا کاشیِ فقط-متنی برای هیچ آیتم کالکشن، فروشگاه یا جایزه‌ی روزانه — هر بندانگشتی باید یک تصویر ساخته‌شده از خود شیء یا ابزار روی یک دایره‌ی کرم یکدست باشد؛ هرگز تغییر نام بازی — عنوان در هر صفحه دقیقاً SMASH LAB است با زیرنویس فارسی آزمایشگاه خرابکاری؛ هرگز بازطراحی لوگوی ZingPlay — از تصویر لوگوی داده‌شده (صاعقه‌ی Z در حباب زرد) در بالا-چپ هر صفحه استفاده شود؛ هرگز بازسازی صفحه‌ی Splash — از تصویر Splash آپلودشده استفاده شود.

**نگهبان‌ها در برابر سه شکست اثبات‌شده‌ی Pillowfort:**
1. **تصاویر خالی کالکشن/فروشگاه/جایزه‌ی روزانه (هر دو بیلد):** هر بندانگشتی کالکشن (۱۲ شیء + ۶ ابزار) و هر کاشی فروشگاه/جایزه‌ی روزانه باید یک تصویر ساخته‌شده از آن شیء/ابزار روی یک دایره‌ی کرم یکدست #FFF8E6 باشد، ۱:۱، شیء ۷۰٪ کاشی را پر کند. **تست قبول:** کالکشن، فروشگاه و جایزه‌ی روزانه را باز کنید و کاشی‌های خالی/خالی را بشمارید — صفر، نمره‌ی قبولی است. اگر کاشی‌ای خالی بود، جایگزین، بازاستفاده‌ی تصویر سالمِ گیم‌پلی در اندازه‌ی کوچک است — هرگز ارسال یک کاشی خالی.
2. **بازسازی Splash به‌جای تصویر آپلودشده (هر دو بیلد):** پرامپت باید عیناً این را داشته باشد: "THE SPLASH SCREEN IS THE UPLOADED IMAGE. DO NOT GENERATE A NEW SPLASH SCREEN." بیلد پذیرفته نمی‌شود تا Splash نشان‌داده‌شده با تصویر داده‌شده پیکسل‌به‌پیکسل یکسان باشد.
3. **نادیده‌گرفتن عنوان/لوگو (Bus Rush ← «Tehran Transit Jam»، بدون لوگوی ZingPlay):** پرامپت باید عیناً این را داشته باشد: "THE GAME TITLE IS SMASH LAB ON EVERY SCREEN. THE LOGO IS THE SUPPLIED ZINGPLAY LOGO IMAGE. DO NOT INVENT A TITLE. DO NOT REDRAW THE LOGO." بیلد پذیرفته نمی‌شود تا MainMenu و LevelSelect و Win هر سه SMASH LAB + لوگوی داده‌شده را نشان دهند.

## ۱۰. Pillowfort به چه چیزی نمی‌توان اعتماد کرد — و جایگزین آن

| جاه‌طلبی | اعتماد؟ | جایگزین ساده‌تر که همان لذت را حمل می‌کند |
|---|---|---|
| انیمیشن تخریب چندحالته‌ی پیچیده (شیء فریم‌به‌فریم مچاله می‌شود) | **نه — نخواهید** | جابه‌جایی ۲حالته: تصویر سالم ← تصویر خردشده، به‌علاوه‌ی ۶ شکل خرده‌ی قابل بازاستفاده که با translate + rotate ساده پرواز می‌کنند. همین جابه‌جایی، انیمیشن است |
| فیزیک واقعی خرده‌ها (پرش، غلتیدن، برخورد) | **نه** | کمان فلت: خرده‌ها به بیرون پرواز می‌کنند و در ۰٫۵ ثانیه محو می‌شوند. بدون پرش، بدون برخورد، بدون غلتیدن |
| اسلوموشن واقعی (تغییر مقیاس زمانی) | **نه** | فریز ۰٫۳۵ ثانیه‌ای + حلقه‌ی سفید + پالس مقیاس ۱٫۰۶× از §۳. مثل اسلوموشن خوانده می‌شود و هیچ هزینه‌ای ندارد |
| مسکات یکسان در ۹ صفحه | **نه — شکست اثبات‌شده** | فقط ۳ ژست ثابت؛ اگر ناسازگار بود، موش را حذف کنید، آیکون عینک را نگه دارید (§۷) |
| بندانگشتی‌های کالکشن / فروشگاه / جایزه‌ی روزانه | **نه — دو بار شکست خورد** | نگهبان §۹ + جایگزینِ بازاستفاده‌ی تصویر گیم‌پلی؛ صفر کاشی خالی یک دروازه‌ی QA است، نه یک امید |
| متن فارسی داخل تصاویر ساخته‌شده | **نه — خراب می‌کند** | همه‌ی فارسی، متن واقعی UI است؛ تصاویر صفر متن به هر زبانی دارند |
| سه‌بعدی، عمق، شکست واقعی شیشه/سرامیک | **نه** | خرده‌های فلت + دایره‌های غبار فلت. فلت‌بودن برند است، نه محدودیت |

## ۱۱. ریسک‌ها + حذف‌ها (به ترتیب حذف — از بالا حذف کنید)

1. **فروپاشی شلوغی (بالاترین ریسک):** Pillowfort میز را با ۶–۸ شیء پر می‌کند و خردشدن ناخوانا می‌شود. نگهبان: سقف‌های §۸ + چک play-verify روی اسکرین‌شات‌های مرحله‌های ۱، ۱۱، ۲۶ و ۵۰. اگر مرحله‌ای با بیش از ۴ شیء قابل‌مشاهده ارسال شد، کم می‌شود، نه ارسال.
2. **حالت خردشده که شبیه آرتِ لودنشده به نظر می‌رسد (ریسک بازی ۰۲، اینجا برعکس):** خطر ما برعکس است — حالت *خردشده* شبیه خطای لودینگ به نظر می‌رسد (شکل‌های پراکنده، بدون شیء). نگهبان: سیلوئت شبح (§۳) + پف غبار + ماندن خرده‌ها ۰٫۵ ثانیه روی صفحه. اگر شبح نباشد، خردشدن شبیه گلیچ خوانده می‌شود.
3. **رنگ خرده‌های هندوانه / سماور در اندازه‌ی کوچک گِل می‌شود:** خرده‌های کوچک‌تر از ۱۵٪ شیء ناخوانا هستند. نگهبان: فقط ۵–۷ خرده، هر کدام حداقل ۱۵٪ شیء.
4. **منطقه‌ی ۴ (زیرزمین) خیلی تیره است:** دیوار سرمه‌ای + قهرمان بنفش می‌تواند خوانایی را روی گوشی‌های پایین‌رده در نور روز خرد کند. نگهبان: میز روشنِ کرم می‌ماند؛ اگر play-verify نشان داد اشیاء ناخوانا هستند، دیوار منطقه‌ی ۴ به خاکستری-سنگ #3A3F5C روشن می‌شود و قهرمان بنفش می‌ماند.
5. **ناسازگاری موش:** شرط حذف §۷ را ببینید.

**ترتیب حذف اگر Pillowfort به مشکل خورد (مذاکره ندارد — به همین ترتیب حذف کنید):** (۱) مسکات موش ← فقط آیکون عینک؛ (۲) چاشنی اسلوموشن واقعی ← فقط فریزفریم بماند؛ (۳) منطقه‌ی ۵ پشت‌بام به‌عنوان منطقه‌ی جدا ← مرحله‌های پشت‌بام پس‌زمینه‌ی آشپزخانه را با یک نوار آسمان هلویی بازاستفاده می‌کنند (۵ منطقه می‌شود ۴، بازی هنوز کامل است)؛ (۴) اشیاء ثانویه در ۲۶–۵۰ ← در همه‌ی مرحله‌ها فقط قهرمان؛ (۵) کانفتی و جشن تکمیل منطقه ← فقط انفجار ستاره بماند. **هرگز حذف نمی‌شود:** خردشدنِ ۲حالته، سیلوئت شبح، قانون ۵–۷ خرده، کوزه‌ی تکی مرحله‌ی ۱، نگهبان عنوان SMASH LAB، یا قانون صفر کاشی خالی. حذف آن‌ها، حذف خود بازی است.

## ۱۲. رای — تایید مشروط (CONDITIONAL GO)

**تایید مشروط.** آرت دایرکشن بالا در Pillowfort در هفته‌ی ۳ قابل ساخت است، داخل سقف ~۶۴ تصویر، با مرحله‌ی ۱ به‌صورت یک کوزه‌ی تکی و شکوفایی خردشدن به‌عنوان لحظه‌ی قهرمان — **اگر و فقط اگر** نگهبان‌های §۹ عیناً در پرامپت ساخت چسبانده شوند و چک‌های صفر-کاشی-خالی + عنوان دقیق + Splash آپلودشده دروازه‌های QA باشند، نه امیدها.

**قوانین غیرقابل مذاکره:**
1. مرحله‌ی ۱ = یک کوزه، تمام‌صفحه در مرکز، دمپایی در دست، صفر متن.
2. حداکثر ۴ شیء قابل‌مشاهده در هر مرحله؛ قهرمان ۶۰۰–۷۲۰ پیکسل؛ هیچ‌چیز ضلع کوتاه‌تر از ۱۸۰ پیکسل ندارد.
3. هر خردشدن ۲ حالت است (سالم ← خردشده) + ۵–۷ خرده + سیلوئت شبح، در ۱٫۰ ثانیه یا کمتر. هیچ انیمیشن تخریب چندفریمی از Pillowfort خواسته نمی‌شود.
4. یک رنگ قهرمان برای هر منطقه (۴۰٪)، پالت‌ها طبق §۲، فقط پرکردگی فلت — بدون گرادیان، بدون سه‌بعدی، بدون فotorئالیسم.
5. هیچ متن فارسی یا انگلیسی داخل هیچ تصویری حک نمی‌شود. همه‌ی متن، متن واقعی UI است.
6. عنوان در هر صفحه دقیقاً SMASH LAB است؛ لوگو تصویر داده‌شده‌ی ZingPlay است، هرگز بازطراحی نمی‌شود؛ Splash تصویر آپلودشده است، هرگز بازسازی نمی‌شود.
7. صفر کاشی خالی/خالی در کالکشن، فروشگاه و جایزه‌ی روزانه — هر بندانگشتی یک تصویر ساخته‌شده است.
8. هیچ فرشی هرگز خرد نمی‌شود؛ هیچ‌چیز مذهبی یا نماد ملی هرگز خرد نمی‌شود.
9. اگر موش ناسازگار بود، موش را حذف کنید — عینک را نگه دارید. اگر اسلوموشن شکست خورد، فریزفریم را نگه دارید.

**چه چیزی این را به NO-GO برمی‌گرداند:** Pillowfort دوباره کاشی‌های کالکشن خالی تحویل دهد و تیم همان‌طور ارسال کند؛ بیلد نام بازی را عوض کند یا لوگو را بیندازد و تیم قبول کند؛ یا بیلد به تخریب فیزیک سه‌بعدی تغییر محدوده دهد، که Pillowfort نمی‌تواند انجام دهد و خانواده‌ی فلت‌وکتور ZingPlay را می‌شکند. هر یک از این‌ها یک توقف است، نه یک یادداشت پولیش.

---

# STAGE 1 — BEFORE-ANALYSIS: Game 03 — Smash Lab / آزمایشگاه خرابکاری

**Role: Senior Market & Trends Analyst — CONDITIONAL GO.** This is Stage 1 only. No GDD was written.

**One-line verdict (EN):** The cannon-smash wave is real, still selling ~83K installs/day, and still Top 3 in US Casual — but it is 5½ months old, has five direct clones already at 1–5M installs each, and a bare cannon clone launched in Week 3 would be the sixth. Build it ONLY as an Iranian weird-tools lab game — smash recognisable Iranian objects with strange tools, in slow motion, in shareable levels — or do not build it as Game 03.

---

# 1. ROYAL SMASH — THE TREND ITSELF

## 1.1 Identity, launch, scale (all sourced, 6 Dec 2026)

| Fact | Value | Source + date |
|---|---|---|
| Publisher | **Cypher Games** (Cypher Games Yazılım Pazarlama A.Ş., Istanbul; founded 2022; $43.2M raised across 3 rounds, incl. $30M Series A Oct 2025) | AppBrain listing; akta.pro company profile, crawled 3 Dec 2026 |
| Google Play release | **24 June 2026** | AppstoreSpy, crawled 2 Dec 2026; GamingRoute, 26 Oct 2026 |
| iOS release | **30 June 2026** | GamingRoute, 26 Oct 2026 |
| Total installs (Android) | **16 million** (Google Play tier: 10M+) | AppBrain, last updated 26 Nov 2026 |
| Last 30 days | **2.5 million** installs, **~83,000/day** | AppBrain, 26 Nov 2026 |
| Rating | **4.64★ from 529,808 ratings** (Android); **4.7★ from ~187K ratings** (iOS) | AppBrain 26 Nov 2026; App Store reviews page, crawled 27 Nov 2026 |
| Latest version | v1.22.2.1101, **2 Dec 2026** (v1.22.1.1055 on 26 Nov) | GameDropDaily, store data refreshed 4 Dec 2026 |
| Size | **394.6 MB** (AppBrain APK) — other mirrors list 227 MB; either way, very large for a casual game | AppBrain 26 Nov 2026; ClawGames guide |
| IAP range | **$0.99 – $399.99** per item (Google Play); Remove Ads **~$7.99 on iOS / ~$8** | AppsBeat; GamingRoute 26 Oct 2026; Pup10 review, 22 Oct 2026 |
| Revenue estimate | **~$200K+/month, ~75% IAP / 25% ads, ~854K MAU** — MODEL ESTIMATE, not reported revenue | AppGoblin, crawled 5 Dec 2026 |
| Trademark | "ROYAL SMASH" US application filed **6 Nov 2026**; EU filing **14 Aug 2026**, owner Cypher Games | USPTO via TrademarkDashboard; EUIPO record |

## 1.2 Rankings NOW (Dec 2026) — still top, not fading

- **#3 Top Free Casual, United States** (AppBrain, 3 Dec 2026); #3 Canada; #6 Germany; #17 Russia; #28 South Korea.
- **#13 Top Free Games overall (US)** with 567K ratings (GameDropDaily, 4 Dec 2026); **#22 Top Free Puzzle, US App Store** (AppBrain, 3 Dec 2026).
- **#9 Top Grossing Casual, Iran** (AppBrain, 3 Dec 2026) — see §3: Iranians who have it, spend on it.
- AppGoblin trend label, 5 Dec 2026: weekly **+501K installs, "Steady"**; monthly **+2.7M, "Steady"**; 19K new ratings/week.

## 1.3 Growth timeline — breakout, then a long plateau at high volume

- **24 Jun 2026:** launch. **31 Aug 2026:** ad screenshots already show **5M+ downloads** (Facebook, 31 Aug 2026).
- **26 Oct 2026:** **10M+** installs, #19 free iPhone game US, #15 free puzzle (GamingRoute, 26 Oct 2026).
- **3 Dec 2026:** **16M** installs, 2.5M in the last 30 days (AppBrain).
- Reading: the explosive phase was **July–September 2026** (0 → ~10M in ~4 months). Since October the game has been adding a **steady ~2.5M/month (~83K/day)** — it is **not accelerating anymore, and not fading either**. It is a mature, defended Top-3 chart position with weekly updates (v1.22 in early December).

## 1.4 What exactly the mechanic is

From the Google Play description and independent gameplay reviews (RoyaSmashReels / Gameplay Review, crawled 30 Nov 2026; GamingRoute, 26 Oct 2026):

1. A colourful 3D structure (towers of cans, jars, stone blocks, glass panes, wooden crates, metal beams) stands on a table.
2. The player **drags to set a cannon's angle, slides a power meter, releases to fire** — a limited number of cannonballs per level.
3. Materials react differently: wood splinters, glass shatters, stone crumbles, metal resists. Removing a load-bearing support collapses the whole tower.
4. **Chain reactions are the product:** one well-placed shot topples a tower, debris hits the next structure, TNT/explosive barrels amplify it. Stars are earned for efficiency / leftover balls.
5. Offline play; hundreds of levels; "Welcome Back" gifts added in the 20 Oct 2026 update (v1.18).

## 1.5 Why it broke out

- **Angry Birds nostalgia, rebuilt for 2026:** slingshot → cannon, 2D → bright 3D, same "one perfect shot clears everything" dopamine. The fantasy is older than the game; the execution (physics + chain reactions + dotted trajectory preview) is what is new.
- **The collapse IS the ad:** the whole game is a 3-second satisfying video. Facebook/Instagram reels of a tower falling need no explanation — the same reason our Wednesday video test can work, and the same reason every clone's ad looks identical.
- **Zero learning, high mastery:** drag, release, watch. But angle + power + weak-point reading gives a skill ceiling (stars, leftover-ball bonus) that keeps players past Level 20.
- **Offline + short levels** (fits the same metro/queue/before-bed moment as our personas), and heavy paid UA — including aggressive, repeatedly-served ads (a Facebook user complaint, 14 Sep 2026, reports unskippable Royal Smash / Smash Fest ads freezing other games).
- **Cypher is not a one-hit indie:** $43.2M funded, ex-King/Discord/Tripledot backers, and it filed the ROYAL SMASH trademark in the EU (Aug 2026) and US (Nov 2026) — it intends to own and defend this brand.

## 1.6 Trend window: is Week 3 inside it or late?

**Late for a clone, just inside for a differentiated game.** Compare with Game 02's window: Cozy Repair was **19 days old** when we analysed it, with a 2–4-week window. Royal Smash is **~5½ months old**; the window for "another cannon game" closed around September, when Angry Smash, Stack Smash, Smash Land and Splash Buster all launched within weeks of each other. What is still open in Week 3 (mid-December 2026):

- The **genre** is still Top 3 and still adding 2.5M/month — demand has not cooled.
- **No clone has localised to Iran**, and no clone has a tools/slow-mo/shareable-levels identity — they are all cannon-vs-tower reskins.
- **Slip to January = late.** The wave will be 6–7 months old, post-holiday demand dips (see §6), and Tripledot/Flow will have shipped another reskin cycle. Week 3 is the last on-time week; Week 4 is a NO-GO on timing alone.

---

# 2. COMPETITION — EVERY FAST-GROWING SMASH TITLE, LAST 60 DAYS

All figures AppBrain unless stated, early Dec 2026. "Last 30 days" is the growth signal that matters.

| Game (publisher, launched) | Total / last 30d | Rating | What they smash | What they do differently |
|---|---|---|---|---|
| **Royal Smash!** (Cypher, 24 Jun 2026) | **16M / 2.5M** (~83K/day) | 4.64★, 530K | Cans, jars, stone towers, glass | The original. Royal/crown theme, 3D physics, chain reactions |
| **Splash Buster: Smash Fest 3D** (Nebula Studio, Jul 2026) | **5.3M / 2.5M** (~83K/day) | **4.94★**, 183K | Water/cannon puzzles, towers | **Tied with Royal Smash for the fastest growth in the last 30 days.** Highest-rated clone. The one to watch after Royal Smash itself |
| **Smash Land!** (Flow Games A.S., Istanbul, Aug 2026) | **3.1M / 850K** (~28K/day) | 4.55★, 120K | Towers, obstacles | **Fastest-growing pure clone in the last 30 days after Splash Buster.** Flow's relaunch of Smash Fest! (see below) |
| **Smash Fest!** (Flow Games, Jun 2026) | **3.1M total, then REMOVED from Google Play 30 Jul 2026** | 4.57★, 151K | Cannon vs towers | Same 3.1M total as Smash Land — AppBrain carries the same figure for both, i.e. almost certainly the same product lineage, delisted and relaunched under a new name. Treat Flow as a publisher that will reskin/relist without hesitation |
| **Stack Smash** (Tripledot, 13 Jul 2026) | **1.9M / 200K** (~6.5K/day) | **4.90★**, 56K | Farm stacks: barrels, jam jars, hay bales, fruit | "Cute & Cozy" farm theme — the only clone that softened the genre toward Sara. Proof the cozy-smash crossover works |
| **Angry Smash** (Tripledot, 21–29 Jul 2026) | **1.3M / 240K** (~8.1K/day) | **4.93★**, 60K | Tropical island / pirate towers | Tripledot's first clone; Halloween Smash Party event 20 Oct–1 Nov 2026. Highest-rated of the big clones |
| **Knock Out** (Combo Games, 30 Jun 2026) | **1.4M / 180K** (~6K/day) | 4.69★, 10K (Android); 4.77★, 39K (iOS) | Colour blocks, shoot-to-clear | Block-shooting, less physics, more colour-match. The "light" variant — weakest physics, still 1.4M |
| **Market Smash** (Weegoon, 2026; iOS-led) | New; no reliable install figure found | — | Supermarket shelves, cans, bottles | Theme reskin: supermarket. Shows how cheap a theme swap is — any publisher can do "X Smash" in a week |
| **Smash Cafe Crash: Cup Smash** (Skytek) | New; 60 levels at launch | — | Café cups, tea glasses on carts | 4 cafés (incl. an Istanbul tea garden), a café cat mascot, offline. The closest thematic cousin to a cosy Iranian version — and it chose tea culture, not Iran |

**Durable adjacent giants (not last-60-days, but they define the ceiling):** Kick the Buddy (Playgendary, 2018) — **530M installs, 4.08★ from 3.03M ratings, still 2.2M in the last 30 days (~73K/day)** (AppBrain, Nov 2026); Antistress — relaxation toys (JindoBlu) — **370M installs, 4.7★** (AppBrain Iran chart, 29 Nov 2026). Room Smash: Destroy Ragdoll (Paradyme) — **4.6★ from ~102K ratings**, sandbox destruction, updated 3 Nov 2026 — and its top review complaint is the lesson for us: *"content is limited… I don't see much playtime. A point system or challenges, maybe a level system could help"* (Google Play, May 2026). **A sandbox without levels dies; levels without a twist bore.**

**Total genre size, last 30 days:** Royal Smash 2.5M + Splash Buster 2.5M + Smash Land 0.85M + Angry Smash 0.24M + Stack Smash 0.20M + Knock Out 0.18M ≈ **6.5M installs/month across just these six** — the demand pool is large, but it is being split six ways already.

## 2.1 The most likely "eater"

1. **Tripledot Studios — the #1 eater.** Already owns TWO smash games (Angry Smash 1.3M + Stack Smash 1.9M, both 4.9★), plus Woodoku Blast; a London studio with a proven UA machine that clones a proven mechanic in weeks and themes it (pirate, farm). If a "weird tools" variant tests well anywhere, Tripledot can ship "Tool Smash" before we finish Week 3. It is also the only competitor whose games consistently hold 4.9★ — it does not ship sloppy clones.
2. **Flow Games (Istanbul) — the #2 eater.** Shipped Smash Fest, got it removed, relaunched it as Smash Land and is now growing 850K/month — the fastest reskin cycle in the genre, geographically and culturally closest to Iran, and entirely comfortable operating in grey areas (delist/relist).
3. **Cypher Games itself — the #3 eater.** $43.2M funded, trademark filed, weekly updates. It will not localise to Iran — but it could add a "tools mode" or a slow-mo mode to Royal Smash itself in one update, which would erase our differentiation overnight. This is the cheapest possible eater move and the hardest to defend against.
4. **An Iranian clone — the fastest eater in practice.** Game 02's analysis already noted this: once our Bazaar listing is visible, a local studio can copy the *idea* (Iranian objects + smash) in days, with no trademark risk inside Iran. Speed of launch + Bazaar featuring is our only defence, same as Game 02.

---

# 3. IRAN

## 3.1 Is there a Persian smash/destruction game at scale?

**None found in indexed web search (6 Dec 2026) — but this is NOT a verified "no competitor" finding.** The honest position, exactly as in Game 02:

- Indexed search (Persian queries for «خراب کردن»، «تخریب»، «شکستن» + Bazaar/Myket) returned **no Persian-language smash/destruction title at any scale**, and returned only the global English titles above (Market Smash, Smash Cafe Crash).
- **Cafe Bazaar and Myket catalogues are poorly indexed on the open web** — the same limitation Game 02 stated, and the same reason Game 02 required a live in-store check before its GDD. Game 02's live check (6 Dec 2026, ~01:10) found no Persian repair game at 50K+ and confirmed Cozy Repair is absent from both stores; **no equivalent live check has been done for smash yet.**
- **A live Bazaar/Myket search for «خراب کردن»، «تخریب»، «شکستن»، «ضد استرس»، «آرامش»، «آزمایشگاه» is REQUIRED before the GDD is written.** Until then, "no Persian competitor" is a working assumption, not a fact.

## 3.2 What the Iran chart proves about adjacent demand

From AppBrain Google Play Iran rankings (29 Nov–3 Dec 2026):

- **Skincare ASMR #3 Top Free Casual Iran** (4.8★, 2.2M installs, **1.2M recent**) — the ASMR/satisfying-touch demand Game 02 bet on is still the #3 casual game in the country.
- **Royal Smash #9 Top Grossing Casual Iran** (3 Dec 2026) — it is NOT in the Top Free Casual top 30, yet it is #9 by grossing. That combination means: modest free reach in Iran (Google Play is not the primary Iranian store), but the Iranians who do play it **pay**. Destruction converts to spend in Iran.
- **Bulldozer Master: Crush & Mine #2 Top Free Arcade Iran** (Supercent; 12M installs, **4.2M recent**) — outright crushing/demolition is the #2 arcade game in Iran right now.
- **Antistress — relaxation toys #65 Top Free Games Iran** (370M installs, 4.7★); **Mini Antistress #73**; **Tidy Room! #2 Top Free Games Iran (App Store)**; **Mini Challenges: Calm Games #34**; **Perfect Makeover Cleaning ASMR** in the Top Free Games list; **Project Makeover #10 Top Grossing Casual Iran**.
- Pattern: Iran's chart is dominated by **satisfying touch + ASMR + calm + crush**. Smash sits at the intersection of all four. The demand is proven; the Persian supply is (apparently) zero.

## 3.3 What the Iranian player wants from a smash game

This is inference from the chart evidence above + the Game 02 personas, stated as such — **not** from an Iranian user survey, which does not exist on file:

1. **Stress relief first, puzzle second.** The Antistress/Kick-the-Buddy proof (370M–530M installs) and the #2 arcade slot for Bulldozer Master say the Iranian player opens a destruction game to *let off steam*, not to solve a physics exam. Royal Smash's later levels get criticised for becoming stressful ("started to get harder… caused more stress than relieving stress" — App Store review, via iofreeonline, Sep 2026). Our game must stay on the relief side of that line: generous shots, no fail-shame, slow-mo as a reward, not a punishment.
2. **Humour, not violence.** Kick the Buddy's pitch is explicit — "a ragdoll dummy… without any real harm" — and it works at 530M installs. Iranian humour in the brand voice (branding.md §4: playful, short, warm, Tehran everyday jokes, no politics, no insult) fits: a teacup that screams, a samovar that sighs. Never a person as the target; never gore.
3. **Recognition — "this is my home / my objects."** The Game 02 advantage, repeated here and *stronger* for smash: nobody will localise a cannon game to a Tehran apartment. The objects to smash must be instantly Iranian — **tea glass (استکان), samovar (سماور), old CRT TV, gas heater (بخاری), clay pot, watermelon (هندوانه), taxi meter? no — keep it to home objects: استکان، سماور، قوری، بشقاب، گلدان، تلویزیون قدیمی، رادیو**. A player who recognises the object feels the smash ten times more. This is the only defensible moat, same as Game 02.
4. **Offline + small + low-end.** Royal Smash is **~395 MB** and needs Android 7.0+ with 3D physics. Our GDD target (≤70–80 MB, offline, low-end friendly — Game 02 GDD §2) is a *competitive weapon* in Iran, not a technical footnote. A 395 MB download on Iranian mobile data is a real barrier; a 60 MB one is not.
5. **Shareable, not competitive.** Amir (23, viral hunter, 30% of audience) will not share "I solved a physics puzzle." He will share a slow-mo clip of a samovar exploding, or a level he built. The roadmap's "shareable levels" seed is the right instinct — it is the only viral mechanic in this genre that the clones do not have. Sara (28, primary) wants the satisfying collapse + the calm after; Maryam (41, loyal) wants 5 quiet minutes with no timer and no lives running out (a top Royal Smash complaint — see §6).

## 3.4 What I could NOT verify

- No live Bazaar/Myket search for smash terms (see §3.1). A Persian-only, Bazaar-only smash title at 50K+ cannot be ruled out from indexed search.
- No Iranian download/revenue figure for any smash title — AppBrain Iran ranks are ordinal, not install counts, for the Iran chart.
- No Persian-language review sentiment: what Iranian players complain about in destruction games is inferred from global reviews, not from Bazaar comments.
- The Game 02 live check (6 Dec 2026) is the closest verified datapoint and it covered repair/home, not smash.

---

# 4. ASO — CAFE BAZAAR / MYKET

- **Title: Smash Lab — آزمایشگاه خرابکاری** (roadmap name, kept; English short + Persian subtitle per branding.md §8).
- **Never title it "Royal Smash فارسی"** — same rule as Game 02 ("never Cozy Repair فارسی"). Zero copy of name, art, or text. Cypher has filed the ROYAL SMASH trademark (US 6 Nov 2026, EU 14 Aug 2026); using the word "Royal" anywhere near the title is both a brand and a legal risk.
- **Subtitle:** «بازی خراب کردن و آرامش | فیزیک و اسلوموشن» — smash + calm + physics + slow-mo in one line; "آرامش" borrows the proven ASMR keyword equity, "اسلوموشن" is the differentiator.
- **Keywords (Persian):** خراب کردن، تخریب، شکستن، بازی آرامش‌بخش، ضد استرس، ASMR، فیزیک، اسلوموشن، آزمایشگاه، ابزار عجیب، بازی بدون اینترنت، بازی آفلاین، بازی دخترانه آرام، بازی ریلکس، سماور، چای، بازی خنده‌دار، تخریب خانه، بازی سرگرم‌کننده
- **Store copy — first 3 lines:** «یه آزمایشگاه داری، پر از چیزای شکستنی! با چکش، توپ بولینگ، موشک کوچولو — هرچی دم دستته — بزن و ببین چطور همه‌چی تو اسلوموشن می‌ریزه. بدون تایمر، بدون جان، بدون استرس؛ فقط صدای شکستن و آرامش بعدش. هر مرحله رو خودت بساز و بفرست برای دوستات!»
- **Icon rule — ONE object:** a single giant **purple hammer** (Zing purple #6C2BFF) mid-swing on the Zing Yellow #FFD60A background, with one white crack-star burst at its head. No cannon (that is Royal Smash's icon language), no laboratory, no text, no house. The hammer must read at 2 metres, per branding.md §3.
- **Screenshots 1–3:** (1) **The slow-mo shatter, full-screen, NO UI chrome** — a tea glass mid-explosion, shards frozen, one shard catching the light; (2) the weird-tools shelf — hammer, bowling ball, tiny rocket, frying pan, boxing glove — five tools, one row, pick one; (3) a shareable level card — "مرحله‌ی من" with a friend's name on it, rubble + 3 stars. The Wednesday video winner decides screenshot 1, same rule as Game 02.

---

# 5. WEDNESDAY VIDEO TEST — 15-SECOND SCRIPT

Format: vertical 9:16, 15s, understandable with sound OFF (Persian text on screen), tool sounds only in the first 5 seconds — no music, no narrator. Same format as Game 02.

## Cut A — the samovar hook (primary)

| Time | Shot | On-screen Persian text |
|---|---|---|
| 0–2s | Extreme close-up: a dull copper samovar, full-screen. A finger taps it — it wobbles. Second tap — a crack spiders across it. | «این سماور رو یادته؟» |
| 2–5s | Hammer falls in slow motion; samovar bursts; copper shards + steam hang in the air, then fall one by one. Pure smash sound. | — (sound only) |
| 5–9s | Fast cuts: tea glass shatters, old radio crumples, watermelon explodes in slow-mo. Each cut ~1s. | «بدون تایمر. بدون جان.» |
| 9–12s | Whole shelf collapses in one chain reaction; coins/confetti pop; a cat (Mishi, carried over from Game 02) watches from the corner, unimpressed. | «فقط بزن و تماشا کن» |
| 12–15s | Title card: hammer icon + «آزمایشگاه خرابکاری» + Bazaar/Myket badge. | «Smash Lab — بزن بریم!» |

## Cut B — the weird-tool hook (challenger)

| Time | Shot | On-screen Persian text |
|---|---|---|
| 0–2s | A tiny rocket, a frying pan and a bowling ball sit in a row. Finger picks the **frying pan**. | «با ماهیتابه؟ جدی؟» |
| 2–5s | Frying pan swings in slow-mo, smashes a stack of plates; plates spin and shatter. | — (sound only) |
| 5–15s | **Identical to Cut A from 5s onward.** Only 0–5s differs, so the hook variable is isolated. | (same as A) |

**Decision rule (same as Game 02):** both cuts under 2% = kill the game; one above 2% = that cut wins and leads store screenshot 1; both above 2% = higher CTR wins. **CTR kill line: 2% — PROVISIONAL ESTIMATE. No Bus Rush video CTR benchmark exists on file** (same caveat as Game 02 GDD §3). If a Bus Rush benchmark surfaces before Wednesday, it replaces 2%.

---

# 6. RISKS

1. **Timing (HIGH).** The wave is 5½ months old with six titles sharing ~6.5M installs/month. Week 3 is the last on-time week. Slip to Week 4/January = NO-GO on timing alone (see §7).
2. **Seasonality — January launch (MEDIUM).** The January picture is mixed, not simply bad: Moloco's 2025 holiday analysis (via GameAnalytics, Nov 2026) has downloads peaking over Christmas/New Year at **40%+ above the start of Q4**, then falling; AppTweak (via Playio, Oct 2026) has Apple Ads generic cost-per-tap at **−10.3% in January, the lowest of the year**, and Liftoff (2024 data, via Playio) has CPI hitting its year-end low in the week of New Year's Day; InvestGame's LiveOps Report 2025 notes **January–February is the visible decline** in casual event density. Net: a **late-December launch catches the Q5 cheap-CPI window (25 Dec–mid-Jan)**; a **mid/late-January launch catches the cold organic dip with no holiday tailwind**. Launch date inside January matters more than the month itself.
3. **Ad-density trap (HIGH — the most actionable finding, same as Game 02).** Royal Smash reviews, summarised from the 40 most helpful Google Play reviews (Pup10, 22 Oct 2026) and App Store reviews: *"ads become frequent, long, and hard to close"*; *"you have to watch ads when you lose, and more ads when you win… if you have an hour of free play you get about 30 min of playing time"*; *"ad-heavy… ads could definitely be shorter"*; rewarded ads that **crash the game without granting the reward**; *"lives run out so fast"*. Also: late levels "built to push power-up purchases", coin rewards "very high" cost vs "15 coins for completing average levels" while a continue costs 900. **Do NOT copy this.** Interstitial only after every 3rd level (the ZingPlay house rule from both GDDs), never on the fail screen, none before Level 3, no lives system at all (lives are the #1 complaint generator in this genre), and rewarded ads must be tested to actually grant the reward — a rewarded ad that crashes is a 1★ review, not a revenue event. Early-warning signal for Stage 2: "تبلیغ زیاد" in >10% of Week-1 Bazaar reviews → cut interstitials immediately (same trigger as Game 02).
4. **Thin-loop risk (HIGH).** The genre's own reviews say it: Stack Smash — *"after a while, it's just the same ole thing level after level"* (Google Play, 27 Nov 2026); Room Smash — *"content is limited… no point system or challenges"*; Royal Smash — *"no incentive to do better… only get 15 coins"*. A cannon game has exactly one verb (aim/fire). Our game has exactly one verb too (pick tool / smash) unless Stage 2 adds: (a) **tool choice as the decision** (right tool vs wrong object — hammer vs glass, rocket vs tower), (b) **slow-mo replay as the reward**, (c) **player-built shareable levels as the content engine**. If the twist is cut for time, expected D1 is ~25–32% — at/below the kill line, same judgement as Game 02's bare-clone case.
5. **Quality risk — physics and art (HIGH).** The product IS the physics: weight, collapse, chain reaction, slow-mo. A flat 2D tap-to-break animation will read as fake next to Royal Smash's 3D collapse, and Iranian players spot cheap AI art instantly (Game 02 finding, repeated here with more force — a "Persian" object drawn wrong, e.g. a samovar with the spigot on the wrong side, is a 1★ review and a screenshot on social media). Two non-negotiables for Stage 2: the collapse must be *real physics* (debris with mass, not a canned animation), and every Iranian object must pass a silhouette test — remove the pattern and it must still read as Iranian. Pillowfort-generated art is a specific risk here: if the build target cannot do convincing physics + correct Iranian objects, that is a Stage 2 engineering decision, flagged now, not solved here.
6. **Size/performance risk (MEDIUM).** Royal Smash is ~395 MB; Stack Smash ~398 MB on iOS; Angry Smash ~181 MB. Our ≤70–80 MB target is an advantage only if the physics still feels good at that size. If Stage 2 finds it cannot, the game must shrink scope (fewer materials, 2D physics done honestly) rather than bloat the APK.
7. **Monetisation shape (MEDIUM — for the monetisation senior, flagged not decided).** The genre's global price anchor is high (Remove Ads ~$8; IAP up to $399.99), but Game 02's logic applies: an Iranian ad-tolerant audience pays less for ad removal. Suggested anchor only: Remove Ads **29,000 Toman** (Game 02's locked price), hero = a **weird-tools pack** (not coins), rewarded = slow-mo replay / extra tool / double coins. The genre's proven weakness — thin coin rewards vs expensive continues — must not be repeated: no pay-to-continue wall, no lives.

---

# 7. VERDICT: CONDITIONAL GO

**CONDITIONAL GO — build the Iranian weird-tools lab game in Week 3, not a cannon clone.**

The trend is still Top 3 and still growing in absolute terms (2.5M/month), the Iran chart proves the adjacent demand (ASMR #3, Bulldozer #2 arcade, Royal Smash #9 grossing), and no Persian competitor is visible. But the window is months, not weeks, old — this is a **weaker GO than Game 02** (which was 19 days into its trend; this is ~165 days in), and the condition is load-bearing: **the twist IS the game**. A cannon reskin with a Persian flag on it is a NO-GO, and the team should not build it.

**The verdict flips to NO-GO if any one of these happens:**

- (a) The live Bazaar/Myket check finds a Persian smash/destruction game at scale (50K+ installs, or ranked in the top charts).
- (b) The build slips to Week 4 / January (past the trend window and into the post-holiday dip) — timing alone kills it.
- (c) The Wednesday video CTR fails (<2% provisional) and the team wants "another thumbnail" instead of killing.
- (d) The weird-tools + slow-mo + shareable-levels twist is cut for time, leaving a bare cannon clone — expected D1 ~25–32%, at/below the kill line.
- (e) Cypher, Tripledot or Flow ships a tools mode, a slow-mo mode, or a Middle-East/Iranian-themed smash update before our launch.
- (f) Stage 2 finds the physics cannot be made to feel real (collapse, weight, chain reaction) inside the build target and APK budget — a fake-physics smash game is worse than no smash game.

**To STRONG GO:** Cut A or B beats 2% CTR on Wednesday **and** the live Bazaar/Myket check confirms no Persian competitor **and** the prototype's first collapse (one tap → slow-mo shatter) makes a playtester laugh out loud. That laugh is the whole game.

**Kill/scale (unchanged house rules):** Kill if D1 <30%, session <3 min, rating <4.0, or Wednesday CTR <2% provisional. Scale if D1 >40%, D7 >10%, rating >4.5. Early-warning signals for the GDD: (1) Level-10 completion rate — if players finish Level 1 but not Level 10, the loop is thin, not the marketing; (2) "تبلیغ زیاد" in >10% of Week-1 Bazaar reviews → cut interstitials immediately.

## Sources (all accessed 6 Dec 2026)

AppBrain — Royal Smash! page (26 Nov 2026); US Top Free Casual (3 Dec 2026); Iran Top Free Casual / Top Free Games / Top Grossing Casual (29 Nov–3 Dec 2026); Angry Smash, Knock Out, Smash Land!, Smash Fest!, Splash Buster, Stack Smash, Kick the Buddy pages (Nov–Dec 2026). GameDropDaily — Royal Smash page, store data refreshed 4 Dec 2026. AppGoblin — Royal Smash page, crawled 5 Dec 2026 (model estimates flagged as such). GamingRoute — "12 Best Physics Puzzle Games" (26 Oct 2026). Pup10 — "Royal Smash! Review" (22 Oct 2026). App Store — Royal Smash reviews page; Knock Out / Stack Smash listings. Google Play — Stack Smash, Room Smash, Angry Smash listings (Nov 2026). RoyaSmashReels — Key Features / Gameplay Review (crawled 30 Nov 2026). akta.pro — Cypher Games profile (crawled 3 Dec 2026). EUIPO / USPTO via TrademarkDashboard — ROYAL SMASH filings (14 Aug 2026 / 6 Nov 2026). Playio blog — Q4/CPI seasonality (Oct 2026, citing AppTweak, Liftoff, GeistM). GameAnalytics — holiday spending (Nov 2026, citing Moloco, Sensor Tower, AppsFlyer). InvestGame — LiveOps Report 2025. Internal: roadmap-12-weeks.md; gdd-bus-rush.md v1.1; gdd-fix-my-room.md v1.0 (locked 6 Dec 2026); game-02-fix-my-room-before-analysis.md §2.2 (pattern); branding.md v1.0.

---

# تحلیل مرحله ۱ — بازی ۰۳: Smash Lab / آزمایشگاه خرابکاری

**نقش: تحلیلگر ارشد بازار و ترندها — رای: تایید مشروط (CONDITIONAL GO).** این فقط مرحله ۱ است. GDD نوشته نشده است.

**رای در یک خط:** موج توپ‌وپرخریب هنوز واقعی است، هنوز روزی حدود ۸۳ هزار نصب می‌گیرد و هنوز رتبه ۳ کژوال آمریکاست — اما ۵ ماه و نیم از آن گذشته، پنج کلون مستقیم هر کدام ۱ تا ۵ میلیون نصب دارند، و یک کپی خالیِ توپ که در هفته سوم منتشر شود ششمین نفر خواهد بود. فقط به‌عنوان بازی ایرانی «آزمایشگاه ابزارهای عجیب» بسازید — خرد کردن اشیای آشنای ایرانی با ابزارهای عجیب، در اسلوموشن، در مرحله‌های قابل‌اشتراک — یا به‌عنوان بازی ۰۳ نسازید.

## ۱. رویال اسمش — خودِ ترند

**هویت و مقیاس (همه با منبع، ۶ دسامبر ۲۰۲۶):** ناشر **Cypher Games** (استانبول، تاسیس ۲۰۲۲، ۴۳٫۲ میلیون دلار جذب سرمایه در ۳ مرحله، از جمله سری A سی میلیون دلاری در اکتبر ۲۰۲۵) — AppBrain؛ akta.pro، ۳ دسامبر ۲۰۲۶. انتشار گوگل‌پلی **۲۴ ژوئن ۲۰۲۶**، iOS **۳۰ ژوئن ۲۰۲۶** — AppstoreSpy؛ GamingRoute، ۲۶ اکتبر ۲۰۲۶. نصب کل **۱۶ میلیون** (رده فروشگاه: ۱۰ میلیون+) — AppBrain، ۲۶ نوامبر ۲۰۲۶. **۳۰ روز اخیر: ۲٫۵ میلیون نصب، روزی حدود ۸۳ هزار** — همان منبع. امتیاز **۴٫۶۴ از ۵۲۹٬۸۰۸ رای** (اندروید) و **۴٫۷ از حدود ۱۸۷ هزار رای** (iOS). آخرین نسخه v1.22.2.1101 در **۲ دسامبر ۲۰۲۶**. حجم **۳۹۴٫۶ مگابایت** (AppBrain) — برای یک بازی کژوال بسیار بزرگ. خرید درون‌برنامه‌ای **۰٫۹۹ تا ۳۹۹٫۹۹ دلار**؛ حذف تبلیغات حدود **۷٫۹۹ دلار در iOS / حدود ۸ دلار** — GamingRoute، ۲۶ اکتبر؛ Pup10، ۲۲ اکتبر ۲۰۲۶. برآورد درآمد **حدود ۲۰۰ هزار دلار+ در ماه، ۷۵٪ خرید / ۲۵٪ تبلیغ، حدود ۸۵۴ هزار کاربر فعال ماهانه — برآورد مدل است، نه رقم گزارش‌شده** — AppGoblin، ۵ دسامبر ۲۰۲۶. علامت تجاری «ROYAL SMASH» در آمریکا **۶ نوامبر ۲۰۲۶** و در اتحادیه اروپا **۱۴ اوت ۲۰۲۶** ثبت شده است.

**رتبه‌ها همین حالا (دسامبر ۲۰۲۶) — هنوز بالا، نه در حال محو شدن:** رتبه **۳ کژوال رایگان آمریکا** (AppBrain، ۳ دسامبر)، رتبه ۳ کانادا، ۶ آلمان، ۱۷ روسیه؛ رتبه **۱۳ بازی‌های رایگان آمریکا** با ۵۶۷ هزار رای (GameDropDaily، ۴ دسامبر)؛ رتبه **۲۲ پازل رایگان اپ‌استور آمریکا**؛ رتبه **۹ پردرآمدترین کژوال ایران** (AppBrain، ۳ دسامبر ۲۰۲۶). روند AppGoblin: هفتگی **+۵۰۱ هزار نصب، «ثابت»**؛ ماهانه **+۲٫۷ میلیون، «ثابت»**.

**خط زمانی رشد:** ۲۴ ژوئن انتشار؛ **۳۱ اوت: بیش از ۵ میلیون دانلود** (تبلیغات فیس‌بوک)؛ **۲۶ اکتبر: بیش از ۱۰ میلیون** و رتبه ۱۹ آیفون آمریکا؛ **۳ دسامبر: ۱۶ میلیون**. فاز انفجاری **ژوئیه تا سپتامبر ۲۰۲۶** بود (۰ تا حدود ۱۰ میلیون در ۴ ماه). از اکتبر به بعد ماهانه حدود **۲٫۵ میلیون ثابت** اضافه می‌کند — **نه شتاب بیشتر، نه افت**. یک جایگاه تثبیت‌شده در رتبه ۳ با به‌روزرسانی هفتگی است.

**مکانیک دقیق:** یک سازه سه‌بعدی رنگی (قوطی، شیشه، بلوک سنگی، جعبه چوبی، تیر فلزی) روی میز است. بازیکن **با کشیدن انگشت زاویه توپ را تنظیم می‌کند، قدرت را با لغزنده می‌گذارد و رها می‌کند** — تعداد توپ در هر مرحله محدود است. مواد فرق می‌کنند: چوب می‌شکند، شیشه خرد می‌شود، سنگ فرو می‌ریزد، فلز مقاوم است. برداشتن تکیه‌گاه باربر کل برج را فرو می‌ریزد. **واکنش زنجیره‌ای خودِ محصول است:** یک شلیک درست برج را می‌اندازد، آوار به سازه بعدی می‌خورد، بشکه‌های انفجاری تقویتش می‌کنند. ستاره برای کارایی / توپ‌های باقی‌مانده داده می‌شود. آفلاین است، صدها مرحله دارد.

**چرا ترکید:** نوستالژی Angry Birds با اجرای ۲۰۲۶ (توپ به‌جای تیرکمان، سه‌بعدی رنگی به‌جای دوبعدی)؛ فروپاشی خودش تبلیغ است — یک ویدیوی ۳ ثانیه‌ای از ریختن برج نیاز به توضیح ندارد؛ یادگیری صفر و سقف مهارت بالا (زاویه + قدرت + نقطه ضعف)؛ آفلاین و مرحله‌های کوتاه؛ تبلیغات پولی سنگین و تهاجمی.

**پنجره ترند: هفته سوم داخل است یا دیر؟ دیر برای کپی، به‌زحمت داخل برای بازی متفاوت.** با بازی ۰۲ مقایسه کنید: Cozy Repair هنگام تحلیل **۱۹ روزه** بود با پنجره ۲ تا ۴ هفته. رویال اسمش **حدود ۵ ماه و نیمه** است؛ پنجره «یک بازی توپ دیگر» حوالی سپتامبر بسته شد، وقتی Angry Smash و Stack Smash و Smash Land و Splash Buster در چند هفته هم‌زمان آمدند. چیزی که در هفته سوم (اواسط دسامبر ۲۰۲۶) هنوز باز است: خود ژانر هنوز رتبه ۳ است و ماهانه ۲٫۵ میلیون نصب می‌گیرد؛ **هیچ کلونی به ایران بومی‌سازی نشده**؛ هیچ کلونی هویت «ابزار / اسلوموشن / مرحله قابل‌اشتراک» ندارد — همه ریسکین توپ در برابر برج‌اند. **لغزش به ژانویه = دیر.** موج ۶ تا ۷ ماهه می‌شود، تقاضای پس از تعطیلات می‌افتد و Tripledot/Flow یک چرخه ریسکین دیگر می‌زنند. هفته سوم آخرین هفته به‌موقع است؛ هفته چهارم فقط به‌خاطر زمان NO-GO است.

## ۲. رقابت — همه عناوین تخریب/فیزیکِ در حال رشد در ۶۰ روز اخیر

همه ارقام AppBrain، اوایل دسامبر ۲۰۲۶. «۳۰ روز اخیر» سیگنال رشد است.

| بازی (ناشر، انتشار) | کل / ۳۰ روز اخیر | امتیاز | چه چیزی را می‌شکند | چه فرقی می‌کند |
|---|---|---|---|---|
| **Royal Smash!** (Cypher، ۲۴ ژوئن ۲۰۲۶) | **۱۶ میلیون / ۲٫۵ میلیون** (روزی ~۸۳ هزار) | ۴٫۶۴★، ۵۳۰ هزار | قوطی، شیشه، برج سنگی | اصل بازی. تم سلطنتی، فیزیک سه‌بعدی، واکنش زنجیره‌ای |
| **Splash Buster: Smash Fest 3D** (Nebula Studio، ژوئیه ۲۰۲۶) | **۵٫۳ میلیون / ۲٫۵ میلیون** (روزی ~۸۳ هزار) | **۴٫۹۴★**، ۱۸۳ هزار | پازل آب/توپ، برج | **در ۳۰ روز اخیر با رویال اسمش مساوی سریع‌ترین رشد است.** بالاترین امتیاز کلون‌ها |
| **Smash Land!** (Flow Games استانبول، اوت ۲۰۲۶) | **۳٫۱ میلیون / ۸۵۰ هزار** (روزی ~۲۸ هزار) | ۴٫۵۵★، ۱۲۰ هزار | برج، مانع | **سریع‌ترین رشد کلون خالص در ۳۰ روز اخیر بعد از Splash Buster.** انتشار دوباره Smash Fest |
| **Smash Fest!** (Flow Games، ژوئن ۲۰۲۶) | **۳٫۱ میلیون، بعد حذف از گوگل‌پلی در ۳۰ ژوئیه ۲۰۲۶** | ۴٫۵۷★، ۱۵۱ هزار | توپ در برابر برج | همان رقم ۳٫۱ میلیون Smash Land — تقریباً قطعاً همان محصول با نام تازه. ناشری که بدون تردید حذف/انتشار دوباره می‌کند |
| **Stack Smash** (Tripledot، ۱۳ ژوئیه ۲۰۲۶) | **۱٫۹ میلیون / ۲۰۰ هزار** | **۴٫۹۰★**، ۵۶ هزار | انبار مزرعه: بشکه، شیشه مربا، کاه، میوه | «مزرعه بامزه و آرام» — تنها کلونی که ژانر را به سمت سارا نرم کرد. اثبات تقاطع آرام/خراب‌کردن |
| **Angry Smash** (Tripledot، ۲۱–۲۹ ژوئیه ۲۰۲۶) | **۱٫۳ میلیون / ۲۴۰ هزار** | **۴٫۹۳★**، ۶۰ هزار | جزیره استوایی / برج دزدان دریایی | اولین کلون Tripledot؛ رویداد هالووین ۲۰ اکتبر تا ۱ نوامبر |
| **Knock Out** (Combo Games، ۳۰ ژوئن ۲۰۲۶) | **۱٫۴ میلیون / ۱۸۰ هزار** | ۴٫۶۹★، ۱۰ هزار (اندروید)؛ ۴٫۷۷★، ۳۹ هزار (iOS) | بلوک‌های رنگی، شلیک برای پاک کردن | شلیک بلوکی، فیزیک کمتر، رنگ بیشتر. نسخه سبک |
| **Market Smash** (Weegoon، ۲۰۲۶) | تازه؛ رقم نصب قابل‌اعتماد پیدا نشد | — | قفسه سوپرمارکت، قوطی، بطری | ریسکین تم: سوپرمارکت. نشان می‌دهد تعویض تم چقدر ارزان است |
| **Smash Cafe Crash** (Skytek) | تازه؛ ۶۰ مرحله در انتشار | — | فنجان کافه، لیوان چای | ۴ کافه (از جمله باغ چای استانبول)، گربه کافه، آفلاین. نزدیک‌ترین پسرعموی تماتیک نسخه ایرانی — و چای را انتخاب کرد، نه ایران را |

**غول‌های بادوام مجاور:** Kick the Buddy (Playgendary، ۲۰۱۸) — **۵۳۰ میلیون نصب، ۴٫۰۸★ از ۳٫۰۳ میلیون رای، هنوز ۲٫۲ میلیون در ۳۰ روز اخیر**؛ Antistress (JindoBlu) — **۳۷۰ میلیون نصب، ۴٫۷★**. Room Smash (Paradyme) — **۴٫۶★ از حدود ۱۰۲ هزار رای**، سندباکس تخریب — و شکایت اصلی‌اش درس ماست: «محتوا محدود است… سیستم امتیاز یا چالش نیست». **سندباکس بدون مرحله می‌میرد؛ مرحله بدون چرخش خسته می‌کند.**

**اندازه کل ژانر در ۳۰ روز اخیر:** فقط این شش عنوان حدود **۶٫۵ میلیون نصب در ماه** — استخر تقاضا بزرگ است، اما همین حالا شش‌تکه شده است.

**محتمل‌ترین «خورنده»:** (۱) **Tripledot Studios — شماره ۱.** همین حالا دو بازی اسمش دارد (Angry Smash و Stack Smash، هر دو ۴٫۹★) و ماشین تبلیغاتی اثبات‌شده. اگر نسخه «ابزار عجیب» جایی خوب تست بخورد، Tripledot می‌تواند پیش از پایان هفته سوم ما «Tool Smash» بدهد. (۲) **Flow Games (استانبول) — شماره ۲.** سریع‌ترین چرخه ریسکین ژانر (حذف و انتشار دوباره Smash Land با ۸۵۰ هزار در ماه)، از نظر جغرافیایی و فرهنگی نزدیک‌ترین به ایران. (۳) **خود Cypher — شماره ۳.** ۴۳٫۲ میلیون دلار سرمایه، ثبت علامت تجاری، به‌روزرسانی هفتگی. به ایران بومی‌سازی نمی‌کند — اما می‌تواند در یک به‌روزرسانی «حالت ابزار» یا «اسلوموشن» به رویال اسمش اضافه کند و تمایز ما را یک‌شبه پاک کند. (۴) **یک کلون ایرانی — سریع‌ترین خورنده در عمل.** وقتی لیست بازار ما دیده شد، یک استودیوی محلی می‌تواند ایده (اشیای ایرانی + خراب کردن) را در چند روز کپی کند. تنها دفاع سرعت انتشار + دیده شدن در بازار است، مثل بازی ۰۲.

## ۳. ایران

**آیا بازی فارسی خراب کردن/تخریب در مقیاس وجود دارد؟ در جستجوی نمایه‌شده هیچ‌کدام پیدا نشد (۶ دسامبر ۲۰۲۶) — اما این یک «عدم رقیب» تاییدشده نیست.** جستجوی فارسی («خراب کردن»، «تخریب»، «شکستن» + بازار/مایکت) هیچ عنوان فارسی تخریبی در هیچ مقیاسی برنگرداند و فقط عناوین انگلیسی جهانی را نشان داد. **کاتالوگ بازار و مایکت در وب باز نمایه نمی‌شود** — همان محدودیت بازی ۰۲. بررسی زنده بازی ۰۲ (۶ دسامبر ۲۰۲۶، ~۰۱:۱۰) برای تعمیر/خانه بود، نه برای اسمش. **پیش از نوشتن GDD، یک جستجوی زنده در بازار/مایکت برای «خراب کردن»، «تخریب»، «شکستن»، «ضد استرس»، «آرامش»، «آزمایشگاه» الزامی است.** تا آن زمان «بدون رقیب فارسی» یک فرض کاری است، نه یک واقعیت.

**چارت ایران چه تقاضای مجاوری را ثابت می‌کند** (AppBrain، ۲۹ نوامبر تا ۳ دسامبر ۲۰۲۶): Skincare ASMR **رتبه ۳ کژوال رایگان ایران** (۴٫۸★، ۲٫۲ میلیون نصب، **۱٫۲ میلیون اخیر**)؛ رویال اسمش **رتبه ۹ پردرآمدترین کژوال ایران** — در ۳۰ رتبه برتر رایگان نیست، اما در پردرآمد رتبه ۹ است: یعنی دسترسی رایگانش در ایران کم است (گوگل‌پلی فروشگاه اصلی ایران نیست)، اما ایرانی‌هایی که بازی می‌کنند **پول می‌دهند**. Bulldozer Master: Crush & Mine **رتبه ۲ آرکید رایگان ایران** (۱۲ میلیون نصب، **۴٫۲ میلیون اخیر**) — خرد کردنِ صریح همین حالا بازی شماره ۲ آرکید ایران است. Antistress رتبه ۶۵ بازی‌های رایگان ایران (۳۷۰ میلیون نصب)؛ Tidy Room! رتبه ۲ بازی‌های رایگان ایران (اپ‌استور)؛ Project Makeover رتبه ۱۰ پردرآمدترین کژوال ایران. الگو: چارت ایران زیر سلطه **لمس لذت‌بخش + ASMR + آرامش + خرد کردن** است. اسمش در تقاطع هر چهارتاست. تقاضا ثابت شده؛ عرضه فارسی (ظاهراً) صفر است.

**بازیکن ایرانی از بازی اسمش چه می‌خواهد** (استنتاج از شواهد چارت + پرسوناهای بازی ۰۲، نه از نظرسنجی ایرانی که در پرونده نیست): (۱) **اول تخلیه استرس، بعد پازل.** اثبات Antistress/Kick the Buddy و رتبه ۲ Bulldozer می‌گویند بازیکن ایرانی بازی تخریب را برای خالی کردن حرص باز می‌کند، نه برای حل امتحان فیزیک. مرحله‌های پایانی رویال اسمش دقیقاً به‌خاطر استرس‌زا شدن نقد می‌شوند. بازی ما باید سمت آرامش خط بماند: شلیک‌های سخاوتمندانه، بدون شرمِ باخت، اسلوموشن به‌عنوان جایزه. (۲) **طنز، نه خشونت.** Kick the Buddy صریح می‌گوید «عروسک پارچه‌ای… بدون آسیب واقعی» و با ۵۳۰ میلیون نصب کار می‌کند. طنز ملایم تهرانی/روزمره (branding.md §۴) می‌خواند: استکانی که جیغ می‌زند، سماوری که آه می‌کشد. هرگز انسان به‌عنوان هدف؛ هرگز خون. (۳) **تشخیص — «این خونه‌ی خودمه / این وسیله‌ی خودمه».** برتری بازی ۰۲ که اینجا قوی‌تر هم هست: هیچ‌کس بازی توپ را به آپارتمان تهرانی بومی‌سازی نمی‌کند. اشیایی که می‌شکنند باید فوراً ایرانی باشند — **استکان، سماور، قوری، بشقاب، گلدان، تلویزیون قدیمی، رادیو، بخاری گازی، هندوانه**. بازیکنی که شیء را می‌شناسد، ضربه را ده برابر بیشتر حس می‌کند. این تنها خندق دفاع‌پذیر است. (۴) **آفلاین + کوچک + گوشی پایین‌رده.** رویال اسمش حدود ۳۹۵ مگابایت است. هدف ≤۷۰–۸۰ مگابایت ما در ایران یک سلاح رقابتی است، نه یک جزئیات فنی. (۵) **قابل‌اشتراک، نه رقابتی.** امیر (۲۳ ساله، شکارچی وایرال) «حل کردن پازل فیزیک» را به اشتراک نمی‌گذارد؛ کلیپ اسلوموشن انفجار سماور یا مرحله‌ای که خودش ساخته را به اشتراک می‌گذارد. «مرحله قابل Share» در نقشه راه درست‌ترین غریزه است — تنها مکانیک وایرال این ژانر که کلون‌ها ندارند. سارا فروپاشی لذت‌بخش + آرامش بعدش را می‌خواهد؛ مریم ۵ دقیقه آرام بدون تایمر و بدون تمام شدن جان را می‌خواهد (شکایت اصلی رویال اسمش).

**چه چیزی تایید نشد:** هیچ جستجوی زنده بازار/مایکت برای اسمش؛ هیچ رقم دانلود/درآمد ایرانی برای هیچ عنوان اسمش (رتبه‌های ایران ترتیبی‌اند، نه تعداد نصب)؛ هیچ تحلیل احساسات فارسی — شکایت‌های بازیکن ایرانی از روی نظرات جهانی استنتاج شده، نه از کامنت‌های بازار.

## ۴. ASO — کافه‌بازار / مایکت

- **عنوان: Smash Lab — آزمایشگاه خرابکاری** (نام نقشه راه، حفظ شد).
- **هرگز «Royal Smash فارسی»** — همان قانون بازی ۰۲. صفر کپی نام/آرت/متن. Cypher علامت ROYAL SMASH را ثبت کرده است (آمریکا ۶ نوامبر ۲۰۲۶، اروپا ۱۴ اوت ۲۰۲۶)؛ کلمه «Royal» نزدیک عنوان هم ریسک برند و هم ریسک حقوقی است.
- **زیرعنوان:** «بازی خراب کردن و آرامش | فیزیک و اسلوموشن»
- **کلمات کلیدی (فارسی):** خراب کردن، تخریب، شکستن، بازی آرامش‌بخش، ضد استرس، ASMR، فیزیک، اسلوموشن، آزمایشگاه، ابزار عجیب، بازی بدون اینترنت، بازی آفلاین، بازی دخترانه آرام، بازی ریلکس، سماور، چای، بازی خنده‌دار، تخریب خانه، بازی سرگرم‌کننده
- **متن فروشگاه — سه خط اول:** «یه آزمایشگاه داری، پر از چیزای شکستنی! با چکش، توپ بولینگ، موشک کوچولو — هرچی دم دستته — بزن و ببین چطور همه‌چی تو اسلوموشن می‌ریزه. بدون تایمر، بدون جان، بدون استرس؛ فقط صدای شکستن و آرامش بعدش. هر مرحله رو خودت بساز و بفرست برای دوستات!»
- **قانون آیکون — یک شیء تنها:** یک **چکش غول‌پیکر بنفش زینگ** (#6C2BFF) در وسط تاب روی پس‌زمینه زرد زینگ (#FFD60A)، با یک ستاره ترک سفید در سر چکش. بدون توپ (زبان آیکون رویال اسمش است)، بدون آزمایشگاه، بدون متن، بدون خانه. باید از ۲ متری خوانا باشد (branding.md §۳).
- **اسکرین‌شات ۱ تا ۳:** (۱) **شکستن اسلوموشن، تمام‌صفحه، بدون هیچ کروم UI** — لیوان چای وسط انفجار، خرده‌ها در هوا یخ زده‌اند؛ (۲) قفسه ابزارهای عجیب — چکش، توپ بولینگ، موشک کوچک، ماهیتابه، دستکش بوکس؛ (۳) کارت مرحله قابل‌اشتراک — «مرحله‌ی من» با آوار و ۳ ستاره. برنده تست ویدیوی چهارشنبه اسکرین‌شات ۱ را تعیین می‌کند، مثل بازی ۰۲.

## ۵. تست ویدیوی چهارشنبه — اسکریپت ۱۵ ثانیه‌ای

قالب: عمودی ۹:۱۶، ۱۵ ثانیه، با صدای قطع قابل‌فهم (متن فارسی روی تصویر)، فقط صدای ابزار در ۵ ثانیه اول — بدون موسیقی، بدون راوی.

**برش A — قلاب سماور (اصلی):** ۰–۲ ثانیه نمای بسیار نزدیک سماور مسی کدر تمام‌صفحه؛ انگشت ضربه می‌زند — سماور تکان می‌خورد؛ ضربه دوم — ترک روی آن می‌دود؛ متن: «این سماور رو یادته؟» | ۲–۵ ثانیه چکش در اسلوموشن می‌افتد؛ سماور می‌ترکد؛ خرده‌های مس و بخار در هوا معلق می‌مانند و یکی‌یکی می‌ریزند؛ فقط صدای شکستن | ۵–۹ ثانیه برش‌های سریع: استکان می‌شکند، رادیو قدیمی مچاله می‌شود، هندوانه در اسلوموشن می‌ترکد؛ متن: «بدون تایمر. بدون جان.» | ۹–۱۲ ثانیه کل قفسه در یک واکنش زنجیره‌ای فرو می‌ریزد؛ سکه/کانفتی؛ گربه میشی (از بازی ۰۲) از گوشه بی‌تفاوت تماشا می‌کند؛ متن: «فقط بزن و تماشا کن» | ۱۲–۱۵ ثانیه کارت عنوان: آیکون چکش + «آزمایشگاه خرابکاری» + نشان بازار/مایکت؛ «Smash Lab — بزن بریم!»

**برش B — قلاب ابزار عجیب (چالشگر):** ۰–۲ ثانیه یک موشک کوچک، یک ماهیتابه و یک توپ بولینگ در ردیف‌اند؛ انگشت **ماهیتابه** را برمی‌دارد؛ متن: «با ماهیتابه؟ جدی؟» | ۲–۵ ثانیه ماهیتابه در اسلوموشن می‌چرخد و یک دسته بشقاب را می‌شکند؛ فقط صدای شکستن | ۵–۱۵ ثانیه **دقیقاً مثل برش A از ثانیه ۵ به بعد** — فقط ۰ تا ۵ ثانیه فرق می‌کند تا متغیر قلاب ایزوله بماند.

**قاعده تصمیم (مثل بازی ۰۲):** هر دو برش زیر ۲٪ = کشتن بازی؛ یکی بالای ۲٪ = همان برنده است و اسکرین‌شات ۱ فروشگاه را هدایت می‌کند؛ هر دو بالای ۲٪ = CTR بالاتر برنده است. **خط CTR: ۲٪ — موقت و تخمینی. هیچ بنچمارک CTR ویدیوی Bus Rush در پرونده موجود نیست.**

## ۶. ریسک‌ها

۱. **زمان‌بندی (بالا).** موج ۵ ماه و نیمه است و شش عنوان ماهانه حدود ۶٫۵ میلیون نصب را تقسیم می‌کنند. هفته سوم آخرین هفته به‌موقع است. لغزش به هفته چهارم / ژانویه = NO-GO فقط به‌خاطر زمان.
۲. **فصلی بودن — انتشار ژانویه (متوسط).** تصویر ژانویه مخلوط است، نه صرفاً بد: Moloco (از طریق GameAnalytics، نوامبر ۲۰۲۶) دانلودها را در اوج کریسمس/سال نو **۴۰٪+ بالاتر از ابتدای Q4** می‌داند و بعد افت؛ AppTweak (از طریق Playio، اکتبر ۲۰۲۶) هزینه هر کلیک تبلیغات اپل را در **ژانویه ‎−۱۰٫۳٪، پایین‌ترین ماه سال** می‌داند و Liftoff پایین‌ترین CPI سال را در هفته سال نو می‌داند؛ InvestGame (گزارش LiveOps ۲۰۲۵) **ژانویه–فوریه را افت محسوس** در چگالی رویدادهای کژوال می‌داند. جمع: **انتشار اواخر دسامبر پنجره ارزان Q5 (۲۵ دسامبر تا اواسط ژانویه) را می‌گیرد؛ انتشار اواسط/اواخر ژانویه افت ارگانیک سرد را بدون باد تعطیلات می‌گیرد.** تاریخ دقیق داخل ژانویه مهم‌تر از خود ماه است.
۳. **تله تبلیغات (بالا — قابل‌اقدام‌ترین یافته، مثل بازی ۰۲).** نظرات رویال اسمش (جمع‌بندی ۴۰ نظر مفید گوگل‌پلی، Pup10، ۲۲ اکتبر ۲۰۲۶؛ نظرات اپ‌استور): «تبلیغ‌ها زیاد، طولانی و سخت برای بستن می‌شوند»؛ «وقتی می‌بازی تبلیغ می‌بینی، وقتی می‌بری هم تبلیغ می‌بینی… از یک ساعت بازی رایگان حدود ۳۰ دقیقه‌اش بازی است»؛ «تبلیغ زیاد… تبلیغ‌ها قطعاً می‌توانند کوتاه‌تر باشند»؛ تبلیغ جایزه‌دار که **بازی را کرش می‌کند بدون اینکه جایزه را بدهد**؛ «جان‌ها خیلی سریع تمام می‌شوند». همین‌طور: مرحله‌های پایانی «ساخته شده‌اند تا خرید تقویت‌کننده را تحمیل کنند» و پاداش سکه «خیلی کم» است (۱۵ سکه برای مرحله معمولی در برابر ۹۰۰ سکه برای ادامه). **این را کپی نکنید.** تبلیغ بین‌مرحله‌ای فقط بعد از هر سومین مرحله (قانون خانه از هر دو GDD)، هرگز روی صفحه باخت، هرگز پیش از مرحله ۳، اصلاً سیستم جان نداشته باشید (جان موتور شماره ۱ تولید شکایت در این ژانر است)، و تبلیغ جایزه‌دار باید تست شود که واقعاً جایزه را می‌دهد — تبلیغ جایزه‌داری که کرش می‌کند یک نظر ۱ ستاره است، نه درآمد. سیگنال هشدار زودهنگام: «تبلیغ زیاد» در بیش از ۱۰٪ نظرات هفته اول بازار → فوراً تبلیغ‌های بین‌مرحله‌ای را کم کنید (همان ماشه بازی ۰۲).
۴. **ریسک حلقه نازک (بالا).** نظرات خود ژانر می‌گویند: Stack Smash — «بعد از مدتی همان چیز تکراری است، مرحله بعد از مرحله» (گوگل‌پلی، ۲۷ نوامبر ۲۰۲۶)؛ Room Smash — «محتوا محدود است… سیستم امتیاز یا چالش نیست»؛ رویال اسمش — «انگیزه‌ای برای بهتر شدن نیست… فقط ۱۵ سکه می‌گیری». بازی توپ دقیقاً یک فعل دارد (نشانه بگیر/شلیک کن). بازی ما هم یک فعل دارد (ابزار بردار/بشکن) مگر اینکه مرحله ۲ اضافه کند: (الف) **انتخاب ابزار به‌عنوان تصمیم** (ابزار درست در برابر شیء اشتباه)، (ب) **پخش اسلوموشن به‌عنوان جایزه**، (ج) **مرحله‌های ساخته بازیکن و قابل‌اشتراک به‌عنوان موتور محتوا**. اگر چرخش به‌خاطر زمان حذف شد، D1 موردانتظار حدود ۲۵ تا ۳۲٪ است — نزدیک یا زیر خط کشتن، همان قضاوت بازی ۰۲ برای کپی خالی.
۵. **ریسک کیفیت — فیزیک و آرت (بالا).** محصول خودِ فیزیک است: وزن، فروپاشی، واکنش زنجیره‌ای، اسلوموشن. یک انیمیشن دوبعدی «ضربه بزن تا بشکند» کنار فروپاشی سه‌بعدی رویال اسمش جعلی خوانده می‌شود، و بازیکن ایرانی آرت ارزان AI را فوراً می‌شناسد (یافته بازی ۰۲، اینجا با شدت بیشتر — سماوری که شیرش جای اشتباه کشیده شده یک نظر ۱ ستاره و یک اسکرین‌شات در شبکه اجتماعی است). دو قانون غیرقابل مذاکره برای مرحله ۲: فروپاشی باید **فیزیک واقعی** باشد (آوار با جرم، نه انیمیشن از پیش‌ساخته)، و هر شیء ایرانی باید تست سیلوئت را بگذراند — بدون الگو هم باید ایرانی خوانده شود. آرت تولیدشده با Pillowfort اینجا ریسک مشخصی است: اگر هدف ساخت نتواند فیزیک قانع‌کننده + اشیای ایرانی درست بدهد، این یک تصمیم مهندسی مرحله ۲ است که اینجا پرچم می‌خورد، نه حل می‌شود.
۶. **ریسک حجم/عملکرد (متوسط).** رویال اسمش حدود ۳۹۵ مگابایت است؛ Stack Smash در iOS حدود ۳۹۸ مگابایت؛ Angry Smash حدود ۱۸۱ مگابایت. هدف ≤۷۰–۸۰ مگابایت ما فقط وقتی برتری است که فیزیک با آن حجم هنوز خوب حس شود. اگر مرحله ۲ نتوانست، باید دامنه کوچک شود (مواد کمتر، فیزیک دوبعدی صادقانه) نه اینکه APK باد کند.
۷. **شکل درآمد (متوسط — برای تحلیلگر درآمد، اینجا فقط پرچم می‌خورد، نه تصمیم).** لنگر جهانی ژانر بالاست (حذف تبلیغات حدود ۸ دلار؛ خرید تا ۳۹۹٫۹۹ دلار)، اما منطق بازی ۰۲ اعمال می‌شود: مخاطب ایرانیِ تحمل‌کننده تبلیغ برای حذف تبلیغ کمتر پول می‌دهد. فقط پیشنهاد لنگر: حذف تبلیغات **۲۹٬۰۰۰ تومان** (قیمت قفل‌شده بازی ۰۲)، قهرمان = **بسته ابزارهای عجیب** (نه سکه)، جایزه تبلیغ = پخش اسلوموشن / ابزار اضافه / سکه دوبرابر. ضعف اثبات‌شده ژانر — پاداش سکه نازک در برابر ادامه گران — نباید تکرار شود: هیچ دیوار پولی «ادامه بده»، هیچ جان.

## ۷. رای: تایید مشروط (CONDITIONAL GO)

**تایید مشروط — بازی ایرانی آزمایشگاه ابزارهای عجیب را در هفته سوم بسازید، نه یک کلون توپ.**

ترند هنوز رتبه ۳ است و هنوز در مقادیر مطلق رشد می‌کند (۲٫۵ میلیون در ماه)، چارت ایران تقاضای مجاور را ثابت می‌کند (ASMR رتبه ۳، Bulldozer رتبه ۲ آرکید، رویال اسمش رتبه ۹ پردرآمد)، و هیچ رقیب فارسی دیده نمی‌شود. اما پنجره ماه‌هاست که باز است، نه هفته‌ها — این یک GO **ضعیف‌تر از بازی ۰۲** است (که ۱۹ روز از ترندش گذشته بود؛ این یکی حدود ۱۶۵ روز)، و شرط باربر است: **چرخش خودِ بازی است.** یک ریسکین توپ با پرچم فارسی NO-GO است و تیم نباید آن را بسازد.

**رای به NO-GO برمی‌گردد اگر هر یک اتفاق بیفتد:**

- (الف) بررسی زنده بازار/مایکت یک بازی فارسی اسمش/تخریب در مقیاس پیدا کند (۵۰ هزار+ نصب یا رتبه در چارت‌های برتر).
- (ب) ساخت به هفته چهارم / ژانویه بلغزد (گذشته از پنجره ترند و داخل افت پس از تعطیلات) — فقط زمان آن را می‌کشد.
- (ج) CTR ویدیوی چهارشنبه شکست بخورد (زیر ۲٪ موقت) و تیم به‌جای کشتن، «تامبنیل دیگر» بخواهد.
- (د) چرخش ابزارهای عجیب + اسلوموشن + مرحله‌های قابل‌اشتراک به‌خاطر زمان حذف شود و یک کلون توپ خالی بماند — D1 موردانتظار حدود ۲۵ تا ۳۲٪، نزدیک یا زیر خط کشتن.
- (هـ) Cypher یا Tripledot یا Flow پیش از انتشار ما یک حالت ابزار، حالت اسلوموشن یا به‌روزرسانی تم خاورمیانه/ایرانی منتشر کند.
- (و) مرحله ۲ بفهمد فیزیک نمی‌تواند واقعی حس شود (فروپاشی، وزن، واکنش زنجیره‌ای) در هدف ساخت و بودجه APK — یک بازی اسمش با فیزیک جعلی بدتر از نبودن بازی اسمش است.

**به GO قوی تبدیل می‌شود اگر:** برش A یا B در چهارشنبه CTR بالای ۲٪ بگیرد **و** بررسی زنده بازار/مایکت نبود رقیب فارسی را تایید کند **و** نمونه اولیه اولین فروپاشی (یک ضربه ← خرد شدن اسلوموشن) تست‌کننده را با صدای بلند بخنداند. آن خنده کل بازی است.

**کشتن/مقیاس (قوانین خانه، بدون تغییر):** کشتن اگر D1 زیر ۳۰٪، سشن زیر ۳ دقیقه، امتیاز زیر ۴٫۰، یا CTR چهارشنبه زیر ۲٪ موقت. مقیاس اگر D1 بالای ۴۰٪، D7 بالای ۱۰٪، امتیاز بالای ۴٫۵. سیگنال‌های هشدار زودهنگام برای GDD: (۱) نرخ تکمیل مرحله ۱۰ — اگر بازیکنان مرحله ۱ را تمام می‌کنند اما مرحله ۱۰ را نه، حلقه نازک است، نه بازاریابی؛ (۲) «تبلیغ زیاد» در بیش از ۱۰٪ نظرات هفته اول بازار → فوراً تبلیغ‌های بین‌مرحله‌ای را کم کنید.

**منابع (همه در ۶ دسامبر ۲۰۲۶ خوانده شدند):** AppBrain — صفحه Royal Smash! (۲۶ نوامبر ۲۰۲۶)؛ رتبه‌بندی کژوال رایگان آمریکا (۳ دسامبر)؛ رتبه‌بندی ایران (۲۹ نوامبر تا ۳ دسامبر)؛ صفحات Angry Smash، Knock Out، Smash Land!، Smash Fest!، Splash Buster، Stack Smash، Kick the Buddy (نوامبر–دسامبر ۲۰۲۶). GameDropDaily — صفحه Royal Smash، داده فروشگاه به‌روز شده ۴ دسامبر ۲۰۲۶. AppGoblin — صفحه Royal Smash، ۵ دسامبر ۲۰۲۶ (برآوردهای مدل، مشخص شده). GamingRoute — «۱۲ بازی پازل فیزیک برتر» (۲۶ اکتبر ۲۰۲۶). Pup10 — «نقد Royal Smash!» (۲۲ اکتبر ۲۰۲۶). اپ‌استور — صفحه نظرات Royal Smash؛ لیست‌های Knock Out / Stack Smash. گوگل‌پلی — لیست‌های Stack Smash، Room Smash، Angry Smash (نوامبر ۲۰۲۶). RoyaSmashReels — ویژگی‌های کلیدی / نقد گیم‌پلی (۳۰ نوامبر ۲۰۲۶). akta.pro — پروفایل Cypher Games (۳ دسامبر ۲۰۲۶). EUIPO / USPTO از طریق TrademarkDashboard — پرونده‌های ROYAL SMASH (۱۴ اوت ۲۰۲۶ / ۶ نوامبر ۲۰۲۶). وبلاگ Playio — فصلی بودن Q4/CPI (اکتبر ۲۰۲۶، با استناد به AppTweak، Liftoff، GeistM). GameAnalytics — هزینه تعطیلات (نوامبر ۲۰۲۶، با استناد به Moloco، Sensor Tower، AppsFlyer). InvestGame — گزارش LiveOps ۲۰۲۵. داخلی: roadmap-12-weeks.md؛ gdd-bus-rush.md v1.1؛ gdd-fix-my-room.md v1.0 (قفل‌شده ۶ دسامبر ۲۰۲۶)؛ game-02-fix-my-room-before-analysis.md §2.2 (الگو)؛ branding.md v1.0.

---

**Note to coordinator (not part of the analysis):** No GDD was written, per the task. Two things Stage 2 / the tech senior must resolve that sit outside market analysis: (1) whether the build target can deliver *real* physics collapse + correct Iranian objects inside the ≤70–80 MB budget — if not, scope must shrink honestly rather than ship fake physics; (2) the live Bazaar/Myket smash search listed in §3.1/§7(a) — I could not do it from indexed web search, and it is a NO-GO gate before the GDD.

---

# STAGE 1 — BEFORE-ANALYSIS (MONETIZATION): Game 03 — Smash Lab / آزمایشگاه خرابکاری

**Senior Monetization / Economy Designer — Stage 1 only. No GDD was written.**
**Verdict up front: YES, BUT MORE AD-HEAVY THAN EITHER PREDECESSOR — 88–92% ads / 8–12% IAP in Week 3.** The economy below is sound, the gap is honest (1,725 coins), and the strongest rewarded moment in any ZingPlay game so far belongs to this game (Slow-Mo Replay). But the audience is the youngest and least likely to pay of the three games, and the no-repeat-sink problem is *worse* here than in Fix My Room — because smash levels are shorter, a fast player finishes the collection in ~7 days. Without a signed 2-week lab/tool drop cadence, this is a ~3-week revenue game.

Full analysis also saved at [game-03-smash-lab-before-analysis-monetization.md](sandbox://workspace/zingplay/game-03-smash-lab-before-analysis-monetization.md). All sums below were recomputed by script (275 objects, win Σ 7,375, level total 10,625, ladder 1,500/week, Week-1 4,725, grand free 15,525, collection 17,250, gap 1,725).

---

# PART A — ENGLISH

## 1. Assumptions (all stated — nothing hidden)

1. **50 levels at launch**, 5 labs × 10: Kitchen Lab (L1–10) → Garage (L11–20) → Living Room (L21–30) → Bathroom (L31–40) → Rooftop Finale (L41–50). Zone completion = 200 coins each (same as Fix My Room — deliberate, comparable).
2. **~4 levels/day for an active player** (same planning assumption as Games 01–02, so the three economies stay comparable). Sensitivity: smash levels are shorter (~20–40s vs ~25–60s repair), so 5–6 levels/day is plausible — the ad-volume section models both.
3. **NO energy system in v1.** Argued, not assumed: (a) the viral loop *is* "one more smash + share the slow-mo" — an energy gate kills the exact impulse this game sells; (b) the natural limiter already exists — the throw budget per level (see §2); (c) energy adds save-state complexity that Pillowfort has already shown it invents around. Revisit only if Day-1 data shows sessions >6 min *and* D7 falling — energy as a cure for over-play, never as a launch gate.
4. **Coins buy cosmetics only** — tool skins + lab decor. Never: lab unlocks, stars, level skips, extra throws, slow-mo.
5. **Stars are never sold.** Stars are skill only (see §2 for thresholds).
6. **Average player = 2★ per level** for all headline totals (same convention as Fix My Room). Best case (all 3★) and worst case (all 1★) are shown wherever they change a decision.
7. **One throw can smash multiple objects** via physics chains. This is load-bearing: at high levels there are more objects (8) than throws (5), so chain smashes are *required*, not lucky.
8. **All conversion-rate figures are ILLUSTRATIVE, not verified** — no ZingPlay game has live IAP conversion data yet. Every revenue illustration is labelled as such.

## 2. Sources: the coin formula (exact numbers — Pillowfort must copy these, not invent them)

**Per-level formula — the ONLY three in-level coin sources:**
- **Smashed object: +10 coins each.**
- **Win bonus: 20 + 5 × level number** (L1 = 25, L10 = 70, L25 = 145, L50 = 270).
- **Star bonus: 3★ +20 / 2★ +10 / 1★ +0.**

**Throws & stars (the mechanic the formula sits on):**
- Throw budget: L1–10 = 3 throws, L11–25 = 4 throws, L26–50 = 5 throws.
- Objects per level: L1–5 = 3, L6–15 = 4, L16–25 = 5, L26–35 = 6, L36–45 = 7, L46–50 = 8.
- Win = smash all objects before throws run out. Fail = throws run out first (fail state EXISTS in this game — unlike Fix My Room — which is what makes Continue-After-Fail a real placement, §6).
- **3★** = win with ≥1 throw unused. **2★** = win on the last throw. **1★** = win after a Continue (ad or 100 coins). No timer is involved in stars.

**Per-level table (spot values — QA must reproduce exactly these):**

| Level | Objects | Object coins (×10) | Win bonus | Base (no star) | 1★ | 2★ | 3★ |
|---|---|---|---|---|---|---|---|
| L1 | 3 | 30 | 25 | **55** | 55 | 65 | 75 |
| L2 | 3 | 30 | 30 | **60** | 60 | 70 | 80 |
| L3 | 3 | 30 | 35 | **65** | 65 | 75 | 85 |
| L5 | 3 | 30 | 45 | **75** | 75 | 85 | 95 |
| L10 | 4 | 40 | 70 | **110** | 110 | 120 | 130 |
| L15 | 4 | 40 | 95 | **135** | 135 | 145 | 155 |
| L20 | 5 | 50 | 120 | **170** | 170 | 180 | 190 |
| L25 | 5 | 50 | 145 | **195** | 195 | 205 | 215 |
| L30 | 6 | 60 | 170 | **230** | 230 | 240 | 250 |
| L40 | 7 | 70 | 220 | **290** | 290 | 300 | 310 |
| L50 | 8 | 80 | 270 | **350** | 350 | 360 | 370 |

**Level earnings 1–50, step by step:**
- Objects: L1–5: 5 × 3 = 15; L6–15: 10 × 4 = 40; L16–25: 10 × 5 = 50; L26–35: 10 × 6 = 60; L36–45: 10 × 7 = 70; L46–50: 5 × 8 = 40. Total objects = 15 + 40 + 50 + 60 + 70 + 40 = **275 objects**. Object coins = 275 × 10 = **2,750**.
- Win bonuses: Σ(20 + 5L) for L = 1 to 50 = (20 × 50) + 5 × ΣL = 1,000 + 5 × 1,275 = 1,000 + 6,375 = **7,375**. (Σ1..50 = 50 × 51 / 2 = 1,275 — verified.)
- Star bonuses at average 2★: 50 × 10 = **500**. (Ceiling, all 3★: 1,000. Floor, all 1★: 0.)
- **Level earnings total = 2,750 + 7,375 + 500 = 10,625 coins. Average = 10,625 ÷ 50 = 212.5 coins/level.**

**Daily ladder (justified, not copied):** Day 1: 100, 2: 125, 3: 175, 4: 200, 5: 250, 6: 300, 7: 350 + Lab Crate. **Week total = 100 + 125 + 175 + 200 + 250 + 300 + 350 = 1,500 coins.**
- Why 1,500 and not Bus Rush's 1,900 or Fix My Room's 1,200: Bus Rush (1,900) is the loosest ladder — it finishes its own 11,200-coin collection almost for free, which is why Bus Rush's IAP has no reason to exist. Fix My Room (1,200) deliberately cut 700/week because a cozy game must not feel like a daily job. Smash Lab sits *between* them on purpose: the audience is arcade, sessions are short, daily return needs a stronger pull than a cozy game — but copying Bus Rush's 1,900 would cut the endgame gap by 800 over two weeks (2 × 400) and leave a ~925-coin gap, i.e. a free finish for any player who also watches ads. 1,500 is the midpoint with a reason, not a compromise without one.

**Chest — "Scrap Crate / جعبه قراضه", every 5 levels (L5, L10, …, L50 = 10 chests): +75 coins + 25% chance of 1 free tool skin** (cheapest unowned skin priced ≤600 only, never prestige). 10 chests = 750 coins + expected 2.5 free skins.
- Why +75, not +100: the daily ladder is already 300/week richer than Fix My Room's; raising the chest to 100 as well would add another 250 coins over 50 levels straight off the gap. +75 is the gap-protecting choice, same reasoning as Fix My Room §8.6.
- Why 25%, deliberately not 50%: at 50%, expected free skins = 10 × 50% = 5, worth roughly 1,500+ coins of sink destroyed (the five cheapest skins are 150 + 300 + 450 + 600 + 750 = 2,250; a player who hasn't bought them yet expects ~half of that value free). At 25% the expected sink destruction is ~2.5 skins worth ~450–900 coins (only ≤600 skins eligible, and the player buys the cheap ones first, so the remaining pool shrinks as they play). The gap survives at 25%; it does not survive at 50%.

**Zone completion bonus:** 200 coins × 5 labs = **1,000**.

## 3. Sinks: the collection, priced item by item

**Main collection — Tool Skins (15 paid items, 5 free).** The 5 free skins unlock by reaching levels (not by coins). The 15 paid skins:

| # | Price (coins) | # | Price (coins) | # | Price (coins) |
|---|---|---|---|---|---|
| 1 | 150 | 6 | 900 | 11 | 1,600 ★ |
| 2 | 300 | 7 | 1,050 | 12 | 1,700 ★ |
| 3 | 450 | 8 | 1,200 | 13 | 1,800 ★ |
| 4 | 600 | 9 | 1,350 | 14 | 1,900 ★ |
| 5 | 750 | 10 | 1,500 | 15 | 2,000 ★ |

**Collection total, step by step:** 150 + 300 = 450; + 450 = 900; + 600 = 1,500; + 750 = 2,250; + 900 = 3,150; + 1,050 = 4,200; + 1,200 = 5,400; + 1,350 = 6,750; + 1,500 = 8,250; + 1,600 = 9,850; + 1,700 = 11,550; + 1,800 = 13,350; + 1,900 = 15,250; + 2,000 = **17,250 coins.**
- **Prestige (level-gated, ★):** 1,600 unlocks at L25, 1,700 at L30, 1,800 at L35, 1,900 at L40, 2,000 "Diamond Hammer / چکش الماسی" at L40. Price alone is never enough — level is also required. (Fix My Room's fix for the same weakness: a rich early player must not buy ahead and run out of goals.)
- The ladder is deliberately *steeper at the top* than Fix My Room's (which topped at 1,800): the last 3 items (1,800 + 1,900 + 2,000 = **5,700 coins**) are the Week-3–4 tail, bigger than Fix My Room's 5,100 tail, because a smash player earns faster and would otherwise finish too early.

**Second sink — Lab Decor (8 items, cosmetic only, NOT counted in collection %):** 300 / 450 / 600 / 750 / 900 / 1,050 / 1,200 / 1,350. Sum: 300 + 450 = 750; + 600 = 1,350; + 750 = 2,100; + 900 = 3,000; + 1,050 = 4,050; + 1,200 = 5,250; + 1,350 = **6,600 coins.** Lab decor changes the lab background/props only. No gameplay effect, no star effect.

**Coin drain (the only one): Continue After Fail = 100 coins** (alternative: 1 rewarded ad). Estimate ~500 coins over 50 levels at 1 fail per 10 levels. **NOT in headline totals** (same treatment as Fix My Room) — it is a leak the player chooses, not income the model promises.

**Deliberately NOT sinks:** lab unlocks, stars, level skips, extra throws for coins (extra throw is rewarded-ad only, 1×/level — selling throws for coins would be pay-to-win and would trip the <4.0 rating kill line), slow-mo (never sold — it is the game's identity, not a product).

## 4. Key math — all recomputed, step by step

**4.1 First paid item (150 coins) — best case AND worst case:**
- Best case (3★ every level): L1 75 + L2 80 = **155 ≥ 150 → affordable after 2 levels.**
- Worst case (1★ only): L1 55 + L2 60 = 115 < 150; + L3 65 = **180 ≥ 150 → affordable after 3 levels.**
- The "first spendable reward" onboarding beat is therefore **Level 3**, not Level 2 (same corrected finding as Fix My Room — its Stage 1 had also said 2, and was wrong).

**4.2 Week 1 (Levels 1–20 + full 7-day streak):**
| Source | Coins |
|---|---|
| Levels 1–20 (objects 80 × 10 = 800; win Σ(20+5L) L1–20 = 400 + 5×210 = 1,450; stars avg 2★ = 200) | 2,450 |
| Daily ladder (7 days) | 1,500 |
| Chests (4 × 75) | 300 |
| Day-7 Lab Crate | 75 |
| Zone bonuses (2 zones × 200) | 400 |
| **Week-1 total** | **4,725** |
- First 7 paid skins cost 150 + 300 + 450 + 600 + 750 + 900 + 1,050 = **4,200** → remainder **525 coins**. **Result: the player owns 7 of 15 paid skins (47%) in Week 1, with 525 left.** Generous, not finished — and slightly more generous than Fix My Room (7/15 with 75 left), which is correct: smash levels are faster, so Week-1 progress *should* feel faster.

**4.3 Grand free total (50 levels + 14 days) and the gap:**
| Source | Coins |
|---|---|
| 50 levels (avg 2★) | 10,625 |
| Daily ladder (14 days = 2 × 1,500) | 3,000 |
| Chests (10 × 75) | 750 |
| Day-7 crates (2 × 75) | 150 |
| Zone bonuses (5 × 200) | 1,000 |
| **Grand free total** | **15,525** |
| Paid collection | 17,250 |
| **Gap** | **1,725** |
- The gap is **inside the healthy band (500–3,000)** — no rebalance needed. It is deliberately *larger* than Fix My Room's corrected 1,075: this game's audience is younger and more ad-tolerant, so a bigger ad-closable gap is the right shape (see §4.4).
- **Honest caveat — the gap is a ceiling, not a floor:** chests give an expected 2.5 free skins (≤600 only), worth ~450–900 coins of sink depending on which cheap skins remain unowned. The effective gap for a typical player is therefore **~825–1,275 coins**, and 1,725 is the worst case (zero chest luck). Pack pricing is set against the ceiling so a lucky player never feels forced to pay.

**4.4 Exactly how the gap closes:**
- Average level earns 212.5 coins, so one Double-Coins rewarded ad on an average level is worth ~212.5 extra coins. **1,725 ÷ 212.5 ≈ 8.1 → ~8 rewarded Double-Coins ads close the gap.** (Early levels are worth less — ~55–110 — so a player closing the gap in Week 1 needs ~10–12 ads; a player closing it at L40+ needs ~6.)
- **Or 1 Medium coin pack (3,500)** closes it with 1,775 coins to spare.
- **Or Small pack (800) + ~5 ads:** 1,725 − 800 = 925; 925 ÷ 212.5 ≈ 4.4 → ~5 ads.
- A free player who never watches ads and never pays finishes at ~Level 55–60 equivalent — i.e. in the first lab drop, not in the launch content. That is the intended pressure: small, closable, never a wall.

## 5. IAP — Iran

**Remove Ads: 29,000 Toman (launch price). The case — my own, not Fix My Room's:**
- Fix My Room chose 29,000 because a cozy audience finds ads *less* painful (low willingness to pay). That argument does **NOT** transfer to Smash Lab — and I do not pretend it does. The smash case for 29,000 is different: (a) **the audience is the youngest and most price-sensitive of the three games** (Amir, 23, viral hunter — Bazaar IAP friction hits this segment hardest); (b) **ZingPlay price consistency** — two games at 29,000 and one at 49,000 looks arbitrary to a player who owns all three; (c) the conversion arithmetic below.
- **The counter-case, stated honestly:** smash sessions are 30-second dopamine loops, so an interstitial between levels interrupts *more* painfully than in a 60-second cozy repair — which argues willingness to pay is *higher* here, and 49,000 is defensible. I am not ignoring that; I am betting against it for launch because audience age + Bazaar friction outweigh loop-interruption in Iran.
- **Illustrative conversion math (ILLUSTRATIVE, not verified):** at 10,000 installs — 49,000 × 1% = 4,900,000 Toman; 29,000 × 2% = 5,800,000 Toman; 29,000 × 1.5% = 4,350,000 Toman. **Break-even: 29,000 wins only if conversion at 29,000 is >1.69× conversion at 49,000** (49,000 ÷ 29,000 = 1.69). If the true lift is only 1.5×, 49,000 wins. Launch at 29,000; **test 49,000 only if conversion at 29,000 exceeds 3%.**

**Coin packs (amount AND price — both must appear in the spec text; Pillowfort invents amounts from prices alone):**
| Pack | Coins | Price (Toman) | Toman/coin |
|---|---|---|---|
| Small | **800** | 19,000 | 23.75 |
| Medium | **3,500** | 49,000 | 14.0 |
| Large | **8,000** | 89,000 | 11.125 |
- Same three packs as Fix My Room (800 / 3,500 / 8,000 at 19,000 / 49,000 / 89,000) — deliberate storefront consistency across ZingPlay, and deliberate gap design: **Small (800) is BELOW the 1,725 gap on purpose** — the smallest pack never fully closes the gap, so the player needs ~5 ads or upgrades to Medium. That is the intended purchase ladder, not a pricing error.
- Toman/coin check: 19,000 ÷ 800 = 23.75; 49,000 ÷ 3,500 = 14.0; 89,000 ÷ 8,000 = 11.125.

**HERO — Golden Slipper Pack / پک دمپایی طلایی: 69,000 Toman.** Contents: 3 exclusive gold tool skins **NOT buyable with coins** (Golden Slipper / دمپایی طلایی, Golden Frying Pan / ماهیتابه طلایی, Golden Broom / جاروی طلایی) + 1,000 coins. **Priced ABOVE Remove Ads on purpose** (69,000 vs 29,000), same rule as Fix My Room's Heritage Pack — the hero must be the identity purchase, or players buy it first and never return to the shop.
- Why the slipper: it is the most Iranian, most shareable object in the game. Every Iranian recognises the slipper (دمپایی مامان) — it is funny, it is identity, it is the screenshot. Fix My Room's hero sold *heritage*; Smash Lab's hero sells *the joke every Iranian already knows*. It must never include a coin-earning boost, a throw, or a star — cosmetic only, or it trips the pay-to-win line.

**Global ($ prices):** Remove Ads **$1.99** | Small **$0.99** | Medium **$2.99** | Large **$4.99** | Golden Slipper Pack (hero) **$3.99**. (Same ladder as Fix My Room — consistency again.)

## 6. Ads

**Rewarded — 6 placements, each hard-capped:**
| Placement | Where | Cap |
|---|---|---|
| **Slow-Mo Replay + Share** — watch to replay your best smash in slow-mo and share the clip/card | Win screen, on your best smash | **1×/level** |
| Double Coins | Win screen | **1×/level** |
| Extra Throw (+1 throw mid-level) | Inside level, when throws run out | **1×/level** |
| Continue After Fail | Fail screen | **1×/level** |
| Open Crate Early | Crate popup | **1×/day** |
| Daily Lab Bonus 2× | Daily job | **1×/day** |
- **Strongest rewarded moment for THIS game: Slow-Mo Replay + Share — not Double Coins.** Double Coins is generic (every game has it). Slow-Mo Replay is the game's signature: it is emotional (it is *your* best smash), social (the share is the point — shareable levels are the roadmap's stated twist), and it monetises the exact second the player is proudest. The button copy writes itself: "Watch to replay it in slow-mo + share it." Double Coins is the reliable second.
- **Absolute bans:** rewarded never gives a skin directly, a star, a level skip, a lab unlock, or a full lab. Extra Throw is ad-only, never coins.
- **Leak guard (same as Fix My Room):** dashboard alert if average rewarded ads per DAU exceeds **3/day** — above that, players are watching ads *for* coins and coin-pack IAP is dead. Note the leak is *designed* (8 ads ≈ the gap) but must stay bounded.

**Interstitial: mirror Bus Rush exactly** — only after every 3rd level (3, 6, 9, …), **never mid-smash**, **never on the fail screen**, **none before Level 3**, never stacked with a rewarded ad in the same level.
- **Volume estimate:** at ~4 levels/day ≈ **1.3 interstitials + ~2 rewarded = ~3.3 impressions / DAU / day** (same headline as Fix My Room, same assumption). **Sensitivity:** smash levels are shorter, so if the real pace is 5–6 levels/day, that becomes ~1.7–2.0 interstitials + ~2.5–3 rewarded ≈ **4.2–5.0 impressions / DAU / day**. This is the one place Smash Lab beats Fix My Room on ad volume — shorter levels, more levels, more impressions per minute played. The 3.3 figure is the conservative planning number; 4–5 is the upside if pace holds.

## 7. Retention

| Mechanic | Rule for Smash Lab |
|---|---|
| Daily ladder | §2 amounts (1,500/week). **Miss = PAUSE, not reset — my position.** Fix My Room's locked GDD also chose pause, and I agree for a smash-specific reason on top of the cozy one: this audience is viral-casual (Amir finds the game on Instagram, plays in bursts) — punishing a missed day churns exactly the player the share loop needs. The retention driver here is the Day-7 crate + the next tool, not streak fear. The reset hook that Fix My Room's monetization senior argued for trades a small Day-7 uplift for a larger Day-2 churn in this audience; I would not take that trade in Week 3. |
| Chest cadence | Every 5 levels, 25% skin chance — deliberately not 50% (§2 math: 50% destroys ~1,500+ coins of sink). |
| Collection pressure | Last 3 skins = 5,700 coins (Week-3–4 tail) + level-gated prestige (§3). The tail is *bigger* than Fix My Room's 5,100 because the player earns faster. |
| Daily Smash Job | 1 bonus level/day, **2× coins**, gone if missed (does not roll over). **Excluded from headline totals** — it is upside, not promised income. |
| Shop rotation | 1 item at **50% off for 24h**, rotating. Guarantee: the 3 most expensive skins appear ≥1×/week. **Honest leak note:** rotation is a deliberate, bounded leak — a typical player uses it for 1–2 mid items, saving ~300–600 coins, which the 1,725 ceiling absorbs. **Dashboard alert: if >40% of purchases happen at discount, players are waiting, not buying — the gap is fictional and prices must be revisited.** |
| Next-area teaser | Next lab visible but locked (tease, don't gate) **plus next-tool silhouette** ("Coming at Level 11: the Broom!") — the tool teaser is Smash Lab's version of Fix My Room's room teaser, and it is stronger, because a new tool changes *how* you play, not just where. |
| Shareable levels | Every level's best smash produces a shareable slow-mo card/clip. This is the retention driver Bus Rush and Fix My Room both lack in video form (Fix My Room has a static Before/After card; Smash Lab has motion). The share loop is the D1→D7 bridge: a player who shares Day 1 comes back Day 2 to beat their own clip. |

**One correction vs Fix My Room, flagged for Stage 2:** Fix My Room's GDD lists a "Daily Special — 1 decor item for a fixed 100 coins" with **no gap adjustment**. If a 1,500-coin item can be bought for 100 coins, the 1,075 gap is fiction. Smash Lab does **NOT** copy this: there is no fixed-100 special here — only the 50%-off rotation with the leak guard above. Recommend the same fix be applied to Fix My Room's GDD (price the special as "cheapest unowned ≤300 for 100" or drop it).

## 8. vs Bus Rush and vs Fix My Room — honestly

| Dimension | vs Bus Rush | vs Fix My Room |
|---|---|---|
| Level earnings (50 levels) | Bus Rush ~22,000+ (loose — finishes its 11,200 collection for free). Smash 10,625 is *tighter and better designed*. | Near-identical (10,625 vs 10,375) — deliberate; the three games should feel equally generous per level. |
| Daily ladder | 1,500 vs 1,900 — tighter, better. Bus Rush's ladder is the loosest in the portfolio. | 1,500 vs 1,200 — richer, justified by arcade pace (§2). |
| Gap | Bus Rush has effectively *no* gap (collection finishes free) — no IAP reason. Smash 1,725 is a real, closable gap. | 1,725 vs 1,075 — bigger, because this audience tolerates ads better and pays less; the gap is closed by ads, not by wallet. |
| Strongest rewarded moment | Bus Rush: extra life / 2× coins (generic). Smash: **Slow-Mo Replay + Share — the best in the portfolio.** | Fix My Room: Double Coins on the Before/After reveal (strong, emotional). Smash's slow-mo beats it: motion + pride + share in one placement. |
| Viral loop | Bus Rush: none. | Fix My Room: static Before/After card. Smash: **shareable slow-mo clip — the only true video viral loop in the portfolio.** |
| Fail-state monetization | Bus Rush has lives (extra-life rewarded). Smash has throws (Continue + Extra Throw) — comparable. | Fix My Room has NO fail state, so no Continue placement at all. Smash is stronger here. |
| Collection emotion | Buses are collectible but impersonal. Tool skins are funnier but also less *personal* than a home. | **Weaker:** decorating *your home* is more emotional than owning a golden slipper. The slipper is funnier; the home is stickier. Expect lower skin attachment and lower IAP conversion than Fix My Room. |
| Audience & IAP conversion | Bus Rush skews older/female (Sara) — more willing to pay. Smash skews youngest — least willing to pay. | Fix My Room's cozy audience will pay for identity (Heritage Pack). Smash's audience will watch ads instead. **Lowest IAP conversion of the three — plan for it, don't fight it.** |
| Session driver | Bus Rush has no energy either, but lives create return tension. Smash has throw-budget tension per level, no between-session driver. | Same weakness as Fix My Room (no energy, no lives) — mitigated by daily job + ladder + tool teasers, not solved. |
| Novelty decay | Sorting stays fresh via colour/speed. Smashing decays *fastest* of the three — destruction is a thinner loop than repair+reveal. | **Weakest long-term loop in the portfolio.** The 2-week drop cadence is not optional polish here; it is the retention plan. |

## 9. The structural risk: no repeat sink — worse here than in Fix My Room

**State it plainly:** once the 15 skins (17,250) + 8 decor items (6,600) are bought, coins have nowhere to go. The collection is a one-time purchase with no repeat sink — the same structural flaw Fix My Room carries. **It is worse in Smash Lab for one reason: speed.** At 4 levels/day, 50 levels take ~12.5 days in both games — but smash levels are shorter, so a committed player at 6–8 levels/day finishes the launch collection in **~7 days**, a full week faster than Fix My Room's committed player. The revenue cliff arrives sooner.
- **Mitigation (the only real one): a new lab + tool drop every 2 weeks after launch** — each drop = 10 new levels + 1 new weird tool (free, level-unlocked) + 3 new paid skins + 2 new decor items. A drop is ~2 days of work if the pipeline holds (same tool/skin template, new numbers only). This must be a **signed content commitment before launch, not a marketing promise** — same rule Fix My Room set, more urgent here.
- **What happens without it:** coins pile up with nothing to buy → Double Coins becomes worthless (nothing to spend on) → rewarded views collapse → revenue falls to interstitial-only (~1.3/day/DAU) within a month → the game becomes a 3-week earner and Bus Rush remains the portfolio's earner. There is no pricing fix for this; only content fixes it.
- **Secondary mitigation:** the Golden Slipper Pack survives collection completion (it is NOT buyable with coins), so the hero remains sellable after the coin economy ends — the same role Fix My Room's Heritage Pack plays.

## 10. Verdict

**Can it make money in Iran in Week 3? Yes — but less from IAP than either predecessor, and almost entirely from ads. Honest split: 88–92% ads / 8–12% IAP in Week 3** (Fix My Room: 85–90 / 10–15; Bus Rush target: 70 / 30). The split is more ad-heavy for two stated reasons: the audience is the youngest/least likely to pay, and the strongest monetization moment in the game (Slow-Mo Replay) is an *ad*, not a purchase.
- **Threshold, stated before launch so nobody is surprised:** without **10,000+ installs and D1 >40%**, Week-3 revenue in Iran is **small regardless of pricing** — same rule as Fix My Room §8.11. The economy converts retained players well (~3.3 ad impressions/DAU/day, upside 4–5; a 1,725 gap closable by ~8 ads or 1 Medium pack); it does not *create* retained players. That is the retention, level-quality and drop-cadence job.
- **The one structural advantage Week 3 has over Week 2:** cross-promotion. Bus Rush + Fix My Room's installed base is a free acquisition channel no pricing decision can replace — a "Play Smash Lab" card in both games' menus at launch is worth more than any price change in this document.
- **Ship this economy if and only if:** Remove Ads launches at 29,000 (test 49,000 only above 3% conversion), Double Coins + Slow-Mo Replay are capped at 1×/level, the 2-week lab/tool drop is signed, and the Pillowfort guard sentence (§11) is pasted verbatim into the GDD. Otherwise this is a 3-week revenue game with Bus Rush remaining the earner.

## 11. Pillowfort guard — MUST be pasted verbatim into the Stage 2 GDD

> **COIN SOURCES — COMPLETE AND CLOSED LIST. The ONLY ways to earn coins are: (1) +10 coins per smashed object; (2) win bonus 20 + 5 × level number; (3) star bonus 3★ +20 / 2★ +10 / 1★ +0; (4) daily ladder 100 / 125 / 175 / 200 / 250 / 300 / 350 (+ Lab Crate +75 on Day 7); (5) Scrap Crate +75 coins every 5 levels; (6) zone-completion bonus +200 coins per lab. There is NO combo system, NO streak bonus, NO smash multiplier, NO chain-reaction bonus, NO other coin source. If a build shows coins from any other source, it is a DEFECT, not a feature.**

**Pillowfort-fragile numbers — the QA audit MUST verify each of these against the live build (Pillowfort invented every one of these categories in Games 01–02):**
1. Coin-pack amounts: **800 / 3,500 / 8,000** (Pillowfort invented 500/1,500/4,000 for Fix My Room) — amounts AND Toman prices must both appear in spec text.
2. Win-bonus formula **20 + 5 × level** (Bus Rush's invented combo paid +10/+20/+30… and broke the coin math — the win screen showed +380 while far fewer coins were added).
3. Per-object **+10** (not per-throw, not per-chain).
4. Star bonus **+20 / +10 / +0**.
5. Daily ladder amounts **100 / 125 / 175 / 200 / 250 / 300 / 350**.
6. Chest **+75 coins and 25%** skin chance (never 50%, never a prestige skin).
7. Zone bonus **+200**.
8. Hero pack contents (**3 gold skins + 1,000 coins**) and price **69,000**.
9. Remove Ads **29,000**.
10. Interstitial cadence (every 3rd level, none before Level 3) and rewarded caps (1×/level, 1×/day).
11. The closed coin-source list itself (§11 box) — any coin source not on the list is a defect.

## 12. Open questions for Stage 2 / the coordinator (not decisions — flags)

1. **Throw budget vs object count at L46–50 (8 objects, 5 throws):** chain smashes are *required*. If playtesting shows chains are too luck-dependent, the fix is +1 throw (6), not more coins — but that changes the 3★ rate and the star-bonus total, so the economy must be recomputed if throws change.
2. **Daily Smash Job 2× coins is excluded from headline totals.** If Stage 2 makes the job a *replayable* level rather than a fixed bonus level, its expected value (~212 × 2 = ~425/day) must be added to the model and the gap re-opened.
3. **Fix My Room Daily Special leak (§7):** recommend the same fix there — do not let two games ship the same unmodelled leak.
4. **Remove Ads 29,000 vs 49,000 is a bet, not a fact** (§5 break-even 1.69×). The coordinator should record the test trigger (3% conversion → test 49,000) in the GDD so it is not re-argued from memory.

---

# PART B — PERSIAN TRANSLATION / ترجمه فارسی (same content / همان محتوا)

## ۱. فرض‌ها (همه stated — هیچ چیز پنهان نیست)

۱. **۵۰ مرحله در لانچ**، ۵ آزمایشگاه × ۱۰ مرحله: آشپزخونه (۱–۱۰) ← گاراژ (۱۱–۲۰) ← اتاق نشیمن (۲۱–۳۰) ← حمام (۳۱–۴۰) ← بام نهایی (۴۱–۵۰). تکمیل هر آزمایشگاه = ۲۰۰ سکه (مثل Fix My Room — عمدی و قابل‌مقایسه).
۲. **حدود ۴ مرحله در روز برای بازیکن فعال** (همان فرض بازی‌های ۰۱ و ۰۲ تا سه اقتصاد قابل‌مقایسه بمانند). حساسیت: مرحله‌های خرابکاری کوتاه‌ترند (~۲۰–۴۰ ثانیه در برابر ~۲۵–۶۰ ثانیه تعمیر)، پس ۵–۶ مرحله در روز محتمل است — بخش تبلیغات هر دو حالت را مدل می‌کند.
۳. **بدون سیستم انرژی در نسخه ۱.** استدلال‌شده، نه فرض‌شده: (الف) حلقه وایرال دقیقاً «یه خرابکاری دیگه + اشتراک اسلوموشن» است — قفل انرژی همان انگیزه‌ای را می‌کشد که بازی می‌فروشد؛ (ب) محدودکننده طبیعی از قبل هست — بودجه پرتاب در هر مرحله (بخش ۲)؛ (ج) انرژی پیچیدگی ذخیره‌سازی اضافه می‌کند که Pillowfort قبلاً نشان داده دورش اختراع می‌کند. فقط اگر داده روز اول نشان داد سشن‌ها بالای ۶ دقیقه‌اند *و* D7 دارد می‌افتد، بازبینی می‌شود — انرژی درمان بازیِ بیش‌ازحد است، نه قفل لانچ.
۴. **سکه فقط ظاهر می‌خرد** — اسکین ابزار + دکور آزمایشگاه. هرگز: باز کردن آزمایشگاه، ستاره، رد کردن مرحله، پرتاب اضافه، اسلوموشن.
۵. **ستاره هرگز فروخته نمی‌شود.** ستاره فقط مهارت است (آستانه‌ها در بخش ۲).
۶. **بازیکن میانگین = ۲ ستاره در هر مرحله** برای همه جمع‌های اصلی (همان قرارداد Fix My Room). بهترین حالت (همه ۳ ستاره) و بدترین حالت (همه ۱ ستاره) هر جا که تصمیم را عوض می‌کند نشان داده شده است.
۷. **یک پرتاب می‌تواند چند شیء را بشکند** با زنجیره فیزیک. این فرض باربر است: در مرحله‌های بالا شیءها (۸) از پرتاب‌ها (۵) بیشترند، پس خرابکاری زنجیره‌ای *لازم* است، نه شانس.
۸. **همه اعداد نرخ تبدیل، تصویری و تاییدنشده‌اند** — هنوز هیچ بازی ZingPlay داده زنده تبدیل IAP ندارد. هر تصویر درآمدی با همین برچسب آمده است.

## ۲. منابع: فرمول سکه (اعداد دقیق — Pillowfort باید همین‌ها را کپی کند، نه اینکه اختراع کند)

**فرمول هر مرحله — تنها سه منبع سکه داخل مرحله:**
- **شیء خراب‌شده: +۱۰ سکه برای هر شیء.**
- **پاداش برد: ۲۰ + ۵ × شماره مرحله** (مرحله ۱ = ۲۵، ۱۰ = ۷۰، ۲۵ = ۱۴۵، ۵۰ = ۲۷۰).
- **پاداش ستاره: ۳ ستاره +۲۰ / ۲ ستاره +۱۰ / ۱ ستاره +۰.**

**پرتاب‌ها و ستاره‌ها (مکانیکی که فرمول رویش سوار است):**
- بودجه پرتاب: مرحله ۱–۱۰ = ۳ پرتاب، ۱۱–۲۵ = ۴ پرتاب، ۲۶–۵۰ = ۵ پرتاب.
- شیء در هر مرحله: ۱–۵ = ۳، ۶–۱۵ = ۴، ۱۶–۲۵ = ۵، ۲۶–۳۵ = ۶، ۳۶–۴۵ = ۷، ۴۶–۵۰ = ۸.
- برد = خراب کردن همه شیءها پیش از تمام‌شدن پرتاب‌ها. باخت = تمام‌شدن پرتاب‌ها قبل از آن (حالت باخت در این بازی *وجود دارد* — برخلاف Fix My Room — و همین است که «ادامه بعد از باخت» را به یک جای تبلیغ واقعی تبدیل می‌کند، بخش ۶).
- **۳ ستاره** = برد با حداقل ۱ پرتاب باقی‌مانده. **۲ ستاره** = برد با آخرین پرتاب. **۱ ستاره** = برد بعد از یک ادامه (تبلیغ یا ۱۰۰ سکه). تایمر در ستاره دخالتی ندارد.

**جدول هر مرحله (مقادیر نمونه — QA باید دقیقاً همین‌ها را بازتولید کند):**

| مرحله | شیء | سکه شیء (×۱۰) | پاداش برد | پایه (بدون ستاره) | ۱★ | ۲★ | ۳★ |
|---|---|---|---|---|---|---|---|
| ۱ | ۳ | ۳۰ | ۲۵ | **۵۵** | ۵۵ | ۶۵ | ۷۵ |
| ۲ | ۳ | ۳۰ | ۳۰ | **۶۰** | ۶۰ | ۷۰ | ۸۰ |
| ۳ | ۳ | ۳۰ | ۳۵ | **۶۵** | ۶۵ | ۷۵ | ۸۵ |
| ۵ | ۳ | ۳۰ | ۴۵ | **۷۵** | ۷۵ | ۸۵ | ۹۵ |
| ۱۰ | ۴ | ۴۰ | ۷۰ | **۱۱۰** | ۱۱۰ | ۱۲۰ | ۱۳۰ |
| ۱۵ | ۴ | ۴۰ | ۹۵ | **۱۳۵** | ۱۳۵ | ۱۴۵ | ۱۵۵ |
| ۲۰ | ۵ | ۵۰ | ۱۲۰ | **۱۷۰** | ۱۷۰ | ۱۸۰ | ۱۹۰ |
| ۲۵ | ۵ | ۵۰ | ۱۴۵ | **۱۹۵** | ۱۹۵ | ۲۰۵ | ۲۱۵ |
| ۳۰ | ۶ | ۶۰ | ۱۷۰ | **۲۳۰** | ۲۳۰ | ۲۴۰ | ۲۵۰ |
| ۴۰ | ۷ | ۷۰ | ۲۲۰ | **۲۹۰** | ۲۹۰ | ۳۰۰ | ۳۱۰ |
| ۵۰ | ۸ | ۸۰ | ۲۷۰ | **۳۵۰** | ۳۵۰ | ۳۶۰ | ۳۷۰ |

**درآمد مرحله‌های ۱–۵۰، قدم‌به‌قدم:**
- شیءها: ۱–۵: ۵ × ۳ = ۱۵؛ ۶–۱۵: ۱۰ × ۴ = ۴۰؛ ۱۶–۲۵: ۱۰ × ۵ = ۵۰؛ ۲۶–۳۵: ۱۰ × ۶ = ۶۰؛ ۳۶–۴۵: ۱۰ × ۷ = ۷۰؛ ۴۶–۵۰: ۵ × ۸ = ۴۰. جمع شیءها = ۱۵ + ۴۰ + ۵۰ + ۶۰ + ۷۰ + ۴۰ = **۲۷۵ شیء**. سکه شیء = ۲۷۵ × ۱۰ = **۲٬۷۵۰**.
- پاداش‌های برد: Σ(۲۰ + ۵L) برای L=۱ تا ۵۰ = (۲۰ × ۵۰) + ۵ × ΣL = ۱٬۰۰۰ + ۵ × ۱٬۲۷۵ = ۱٬۰۰۰ + ۶٬۳۷۵ = **۷٬۳۷۵**. (Σ۱ تا ۵۰ = ۵۰ × ۵۱ ÷ ۲ = ۱٬۲۷۵ — تاییدشده.)
- پاداش ستاره با میانگین ۲ ستاره: ۵۰ × ۱۰ = **۵۰۰**. (سقف، همه ۳ ستاره: ۱٬۰۰۰. کف، همه ۱ ستاره: ۰.)
- **جمع درآمد مرحله‌ها = ۲٬۷۵۰ + ۷٬۳۷۵ + ۵۰۰ = ۱۰٬۶۲۵ سکه. میانگین = ۱۰٬۶۲۵ ÷ ۵۰ = ۲۱۲٫۵ سکه در هر مرحله.**

**نردبان روزانه (توجیه‌شده، نه کپی‌شده):** روز ۱: ۱۰۰، ۲: ۱۲۵، ۳: ۱۷۵، ۴: ۲۰۰، ۵: ۲۵۰، ۶: ۳۰۰، ۷: ۳۵۰ + صندوق آزمایشگاه. **جمع هفته = ۱۰۰ + ۱۲۵ + ۱۷۵ + ۲۰۰ + ۲۵۰ + ۳۰۰ + ۳۵۰ = ۱٬۵۰۰ سکه.**
- چرا ۱٬۵۰۰ و نه ۱٬۹۰۰ Bus Rush یا ۱٬۲۰۰ Fix My Room: Bus Rush (۱٬۹۰۰) شل‌ترین نردبان است — کلکسیون ۱۱٬۲۰۰ سکه‌ای خودش را تقریباً مجانی تمام می‌کند، و به همین دلیل IAP آن دلیلی برای وجود ندارد. Fix My Room (۱٬۲۰۰) عمداً ۷۰۰ در هفته کم کرد چون بازی آرام نباید حس «کار روزانه» بدهد. Smash Lab عمداً *بین* آن دو می‌ایستد: مخاطب آرکید است، سشن‌ها کوتاه‌اند، برگشت روزانه کشش قوی‌تری از بازی آرام می‌خواهد — اما کپی ۱٬۹۰۰ Bus Rush شکاف پایان بازی را در دو هفته ۸۰۰ تا کم می‌کرد (۲ × ۴۰۰) و شکافی حدود ۹۲۵ سکه‌ای می‌گذاشت، یعنی تمام‌شدن مجانی برای هر بازیکنی که تبلیغ هم می‌بیند. ۱٬۵۰۰ نقطه میانیِ دلیل‌دار است، نه سازش بی‌دلیل.

**صندوق — «جعبه قراضه»، هر ۵ مرحله (۵، ۱۰، …، ۵۰ = ۱۰ صندوق): +۷۵ سکه + ۲۵٪ شانس ۱ اسکین ابزار رایگان** (فقط ارزان‌ترین اسکینِ هنوزنخریده با قیمت ≤۶۰۰، هرگز پرستیژ). ۱۰ صندوق = ۷۵۰ سکه + انتظار ۲٫۵ اسکین رایگان.
- چرا +۷۵ و نه +۱۰۰: نردبان روزانه از قبل ۳۰۰ در هفته از Fix My Room غنی‌تر است؛ بالا بردن صندوق به ۱۰۰ هم ۲۵۰ سکه دیگر مستقیم از شکاف کم می‌کرد. +۷۵ انتخابِ حافظ شکاف است، همان استدلال Fix My Room بخش ۸٫۶.
- چرا ۲۵٪ و عمداً نه ۵۰٪: در ۵۰٪، اسکین‌های رایگان موردانتظار = ۱۰ × ۵۰٪ = ۵، به ارزش حدود ۱٬۵۰۰+ سکه مخزن نابودشده (پنج اسکین ارزان‌قیمت ۱۵۰ + ۳۰۰ + ۴۵۰ + ۶۰۰ + ۷۵۰ = ۲٬۲۵۰؛ بازیکنی که هنوز آن‌ها را نخریده حدود نصف این ارزش را مجانی می‌گیرد). در ۲۵٪ نابودی موردانتظار مخزن حدود ۲٫۵ اسکین به ارزش ~۴۵۰–۹۰۰ سکه است (فقط اسکین‌های ≤۶۰۰ واجدند و بازیکن ارزان‌ها را اول می‌خرد، پس مخزن باقی‌مانده با بازی کوچک می‌شود). شکاف در ۲۵٪ زنده می‌ماند؛ در ۵۰٪ نمی‌ماند.

**پاداش تکمیل آزمایشگاه:** ۲۰۰ سکه × ۵ آزمایشگاه = **۱٬۰۰۰**.

## ۳. مصرف: کلکسیون، قلم‌به‌قلم با قیمت

**کلکسیون اصلی — اسکین ابزار (۱۵ قلم پولی، ۵ رایگان).** ۵ اسکین رایگان با رسیدن به مرحله‌ها باز می‌شوند (نه با سکه). ۱۵ اسکین پولی:

| # | قیمت (سکه) | # | قیمت (سکه) | # | قیمت (سکه) |
|---|---|---|---|---|---|
| ۱ | ۱۵۰ | ۶ | ۹۰۰ | ۱۱ | ۱٬۶۰۰ ★ |
| ۲ | ۳۰۰ | ۷ | ۱٬۰۵۰ | ۱۲ | ۱٬۷۰۰ ★ |
| ۳ | ۴۵۰ | ۸ | ۱٬۲۰۰ | ۱۳ | ۱٬۸۰۰ ★ |
| ۴ | ۶۰۰ | ۹ | ۱٬۳۵۰ | ۱۴ | ۱٬۹۰۰ ★ |
| ۵ | ۷۵۰ | ۱۰ | ۱٬۵۰۰ | ۱۵ | ۲٬۰۰۰ ★ |

**جمع کلکسیون، قدم‌به‌قدم:** ۱۵۰ + ۳۰۰ = ۴۵۰؛ + ۴۵۰ = ۹۰۰؛ + ۶۰۰ = ۱٬۵۰۰؛ + ۷۵۰ = ۲٬۲۵۰؛ + ۹۰۰ = ۳٬۱۵۰؛ + ۱٬۰۵۰ = ۴٬۲۰۰؛ + ۱٬۲۰۰ = ۵٬۴۰۰؛ + ۱٬۳۵۰ = ۶٬۷۵۰؛ + ۱٬۵۰۰ = ۸٬۲۵۰؛ + ۱٬۶۰۰ = ۹٬۸۵۰؛ + ۱٬۷۰۰ = ۱۱٬۵۵۰؛ + ۱٬۸۰۰ = ۱۳٬۳۵۰؛ + ۱٬۹۰۰ = ۱۵٬۲۵۰؛ + ۲٬۰۰۰ = **۱۷٬۲۵۰ سکه.**
- **پرستیژ (قفل سطحی، ★):** ۱٬۶۰۰ در مرحله ۲۵، ۱٬۷۰۰ در ۳۰، ۱٬۸۰۰ در ۳۵، ۱٬۹۰۰ در ۴۰، ۲٬۰۰۰ «چکش الماسی» در ۴۰ باز می‌شود. قیمت به‌تنهایی کافی نیست — مرحله هم لازم است. (همان اصلاح Fix My Room برای همان ضعف: بازیکن پولدارِ اول بازی نباید جلوتر بخرد و بی‌هدف بماند.)
- نردبان عمداً در بالا *تندتر* از Fix My Room است (که سقفش ۱٬۸۰۰ بود): سه قلم آخر (۱٬۸۰۰ + ۱٬۹۰۰ + ۲٬۰۰۰ = **۵٬۷۰۰ سکه**) دُم هفته سوم و چهارم‌اند، بزرگ‌تر از دُم ۵٬۱۰۰ Fix My Room، چون بازیکن خرابکاری سریع‌تر درآمد دارد وگرنه زود تمام می‌کند.

**مصرف دوم — دکور آزمایشگاه (۸ قلم، فقط ظاهری، در درصد تکمیل حساب نمی‌شود):** ۳۰۰ / ۴۵۰ / ۶۰۰ / ۷۵۰ / ۹۰۰ / ۱٬۰۵۰ / ۱٬۲۰۰ / ۱٬۳۵۰. جمع: ۳۰۰ + ۴۵۰ = ۷۵۰؛ + ۶۰۰ = ۱٬۳۵۰؛ + ۷۵۰ = ۲٬۱۰۰؛ + ۹۰۰ = ۳٬۰۰۰؛ + ۱٬۰۵۰ = ۴٬۰۵۰؛ + ۱٬۲۰۰ = ۵٬۲۵۰؛ + ۱٬۳۵۰ = **۶٬۶۰۰ سکه.** دکور فقط پس‌زمینه/وسایل آزمایشگاه را عوض می‌کند. هیچ اثر گیم‌پلی و ستاره‌ای ندارد.

**تخلیه سکه (تنها یکی): ادامه بعد از باخت = ۱۰۰ سکه** (جایگزین: ۱ تبلیغ جایزه‌دار). برآورد ~۵۰۰ سکه در ۵۰ مرحله با ۱ باخت در هر ۱۰ مرحله. **در جمع‌های اصلی نیست** (همان برخورد Fix My Room) — نشتیِ انتخابی بازیکن است، نه درآمدی که مدل قول می‌دهد.

**به‌عمد مصرف نیستند:** باز کردن آزمایشگاه، ستاره، رد کردن مرحله، پرتاب اضافه با سکه (پرتاب اضافه فقط با تبلیغ جایزه‌دار است، ۱ بار در هر مرحله — فروش پرتاب با سکه Pay-to-Win است و خط کشتنِ امتیاز زیر ۴٫۰ را فعال می‌کند)، اسلوموشن (هرگز فروخته نمی‌شود — هویت بازی است، نه کالا).

## ۴. ریاضی کلیدی — همه بازمحاسبه‌شده، قدم‌به‌قدم

**۴٫۱ اولین قلم پولی (۱۵۰ سکه) — بهترین حالت و بدترین حالت:**
- بهترین حالت (هر مرحله ۳ ستاره): مرحله ۱: ۷۵ + مرحله ۲: ۸۰ = **۱۵۵ ≥ ۱۵۰ → قابل‌خرید بعد از ۲ مرحله.**
- بدترین حالت (فقط ۱ ستاره): مرحله ۱: ۵۵ + مرحله ۲: ۶۰ = ۱۱۵ < ۱۵۰؛ + مرحله ۳: ۶۵ = **۱۸۰ ≥ ۱۵۰ → قابل‌خرید بعد از ۳ مرحله.**
- پس نقطه «اولین پاداش خرج‌کردنی» در آنبوردینگ **مرحله ۳** است، نه مرحله ۲ (همان یافته اصلاح‌شده Fix My Room — مرحله ۱ آن هم گفته بود ۲ و اشتباه بود).

**۴٫۲ هفته اول (مرحله‌های ۱–۲۰ + نردبان کامل ۷ روزه):**
| منبع | سکه |
|---|---|
| مرحله‌های ۱–۲۰ (شیء ۸۰ × ۱۰ = ۸۰۰؛ برد Σ(۲۰+۵L) برای ۱–۲۰ = ۴۰۰ + ۵×۲۱۰ = ۱٬۴۵۰؛ ستاره میانگین ۲★ = ۲۰۰) | ۲٬۴۵۰ |
| نردبان روزانه (۷ روز) | ۱٬۵۰۰ |
| صندوق‌ها (۴ × ۷۵) | ۳۰۰ |
| صندوق روز ۷ | ۷۵ |
| پاداش آزمایشگاه (۲ آزمایشگاه × ۲۰۰) | ۴۰۰ |
| **جمع هفته اول** | **۴٬۷۲۵** |
- ۷ اسکین پولی اول: ۱۵۰ + ۳۰۰ + ۴۵۰ + ۶۰۰ + ۷۵۰ + ۹۰۰ + ۱٬۰۵۰ = **۴٬۲۰۰** → باقی‌مانده **۵۲۵ سکه**. **نتیجه: بازیکن در هفته اول ۷ از ۱۵ اسکین پولی (۴۷٪) را دارد و ۵۲۵ سکه باقی می‌ماند.** سخاوتمندانه، نه تمام‌شده — و کمی سخاوتمندانه‌تر از Fix My Room (۷ از ۱۵ با ۷۵ باقی‌مانده)، که درست است: مرحله‌های خرابکاری سریع‌ترند، پس پیشرفت هفته اول *باید* سریع‌تر حس شود.

**۴٫۳ جمع کل رایگان (۵۰ مرحله + ۱۴ روز) و شکاف:**
| منبع | سکه |
|---|---|
| ۵۰ مرحله (میانگین ۲★) | ۱۰٬۶۲۵ |
| نردبان روزانه (۱۴ روز = ۲ × ۱٬۵۰۰) | ۳٬۰۰۰ |
| صندوق‌ها (۱۰ × ۷۵) | ۷۵۰ |
| صندوق‌های روز ۷ (۲ × ۷۵) | ۱۵۰ |
| پاداش آزمایشگاه (۵ × ۲۰۰) | ۱٬۰۰۰ |
| **جمع کل رایگان** | **۱۵٬۵۲۵** |
| کلکسیون پولی | ۱۷٬۲۵۰ |
| **شکاف** | **۱٬۷۲۵** |
- شکاف **داخل باند سالم (۵۰۰–۳٬۰۰۰)** است — نیازی به بازتعادل نیست. عمداً *بزرگ‌تر* از ۱٬۰۷۵ اصلاح‌شده Fix My Room است: مخاطب این بازی جوان‌تر و تبلیغ‌پذیرتر است، پس شکاف بزرگ‌ترِ قابل‌بستن با تبلیغ شکل درست است (بخش ۴٫۴).
- **هشدار صادقانه — شکاف سقف است، نه کف:** صندوق‌ها انتظار ۲٫۵ اسکین رایگان (فقط ≤۶۰۰) می‌دهند، به ارزش ~۴۵۰–۹۰۰ سکه مخزن بسته به اینکه کدام اسکین‌های ارزان باقی مانده‌اند. پس شکاف واقعی برای بازیکن معمولی **حدود ۸۲۵ تا ۱٬۲۷۵ سکه** است و ۱٬۷۲۵ بدترین حالت (صفر شانس صندوق) است. قیمت بسته‌های سکه روی همین سقف تنظیم شده تا بازیکن خوش‌شانس هم احساس اجبار به خرید نکند.

**۴٫۴ شکاف دقیقاً چطور بسته می‌شود:**
- میانگین هر مرحله ۲۱۲٫۵ سکه درآمد دارد، پس یک تبلیغ Double Coins روی یک مرحله میانگین ~۲۱۲٫۵ سکه اضافه می‌دهد. **۱٬۷۲۵ ÷ ۲۱۲٫۵ ≈ ۸٫۱ → حدود ۸ تبلیغ جایزه‌دار Double Coins شکاف را می‌بندد.** (مرحله‌های اول کمتر می‌ارزند — ~۵۵–۱۱۰ — پس بازیکنی که شکاف را در هفته اول می‌بندد ~۱۰–۱۲ تبلیغ لازم دارد؛ بازیکنی که در مرحله ۴۰+ می‌بندد ~۶ تبلیغ.)
- **یا ۱ بسته سکه متوسط (۳٬۵۰۰)** که با ۱٬۷۷۵ سکه اضافه شکاف را می‌بندد.
- **یا بسته کوچک (۸۰۰) + حدود ۵ تبلیغ:** ۱٬۷۲۵ − ۸۰۰ = ۹۲۵؛ ۹۲۵ ÷ ۲۱۲٫۵ ≈ ۴٫۴ → ~۵ تبلیغ.
- بازیکن رایگانی که هرگز تبلیغ نمی‌بیند و هرگز نمی‌پردازد، در معادل ~مرحله ۵۵–۶۰ تمام می‌کند — یعنی در اولین دراپ آزمایشگاه، نه در محتوای لانچ. این همان فشار موردنظر است: کوچک، قابل‌بستن، هرگز دیوار.

## ۵. خریدهای درون‌برنامه‌ای — ایران

**حذف تبلیغات: ۲۹٬۰۰۰ تومان (قیمت لانچ). استدلال — استدلال خودم، نه Fix My Room:**
- Fix My Room ۲۹٬۰۰۰ را انتخاب کرد چون مخاطب آرام تبلیغ را *کمتر* آزاردهنده می‌داند (تمایل به پرداخت پایین). آن استدلال به Smash Lab **منتقل نمی‌شود** — و وانمود نمی‌کنم که می‌شود. استدلال خرابکاری برای ۲۹٬۰۰۰ فرق می‌کند: (الف) **مخاطب جوان‌ترین و حساس‌ترین به قیمت در میان سه بازی است** (امیر، ۲۳ ساله، شکارچی وایرال — اصطکاک IAP بازار این بخش را سخت‌ترین می‌زند)؛ (ب) **سازگاری قیمت ZingPlay** — دو بازی ۲۹٬۰۰۰ و یکی ۴۹٬۰۰۰ برای بازیکنی که هر سه را دارد دلبخواهی به نظر می‌رسد؛ (ج) حساب تبدیل زیر.
- **استدلال مخالف، صادقانه گفته‌شده:** سشن‌های خرابکاری حلقه‌های دوپامین ۳۰ ثانیه‌ای‌اند، پس تبلیغ بین مرحله‌ای *دردناک‌تر* از تعمیر ۶۰ ثانیه‌ای قطع می‌کند — که می‌گوید تمایل به پرداخت اینجاست *بالاتر* است و ۴۹٬۰۰۰ قابل‌دفاع است. این را نادیده نمی‌گیرم؛ برای لانچ علیه‌اش شرط می‌بندم چون سن مخاطب + اصطکاک بازار در ایران بر قطع‌شدن حلقه می‌چربد.
- **حساب تبدیل تصویری (تصویری، تاییدنشده):** با ۱۰٬۰۰۰ نصب — ۴۹٬۰۰۰ × ۱٪ = ۴٬۹۰۰٬۰۰۰ تومان؛ ۲۹٬۰۰۰ × ۲٪ = ۵٬۸۰۰٬۰۰۰ تومان؛ ۲۹٬۰۰۰ × ۱٫۵٪ = ۴٬۳۵۰٬۰۰۰ تومان. **نقطه سر‌به‌سر: ۲۹٬۰۰۰ فقط وقتی می‌برد که تبدیل در ۲۹٬۰۰۰ بیش از ۱٫۶۹ برابر تبدیل در ۴۹٬۰۰۰ باشد** (۴۹٬۰۰۰ ÷ ۲۹٬۰۰۰ = ۱٫۶۹). اگر جهش واقعی فقط ۱٫۵ برابر باشد، ۴۹٬۰۰۰ می‌برد. لانچ با ۲۹٬۰۰۰؛ **تست ۴۹٬۰۰۰ فقط اگر تبدیل در ۲۹٬۰۰۰ از ۳٪ گذشت.**

**بسته‌های سکه (مقدار و قیمت — هر دو باید در متن مشخصات باشند؛ Pillowfort فقط از روی قیمت مقدار اختراع می‌کند):**
| بسته | سکه | قیمت (تومان) | تومان/سکه |
|---|---|---|---|
| کوچک | **۸۰۰** | ۱۹٬۰۰۰ | ۲۳٫۷۵ |
| متوسط | **۳٬۵۰۰** | ۴۹٬۰۰۰ | ۱۴٫۰ |
| بزرگ | **۸٬۰۰۰** | ۸۹٬۰۰۰ | ۱۱٫۱۲۵ |
- همان سه بسته Fix My Room (۸۰۰ / ۳٬۵۰۰ / ۸٬۰۰۰ با ۱۹٬۰۰۰ / ۴۹٬۰۰۰ / ۸۹٬۰۰۰) — سازگاری عمدی ویترین در ZingPlay، و طراحی عمدی شکاف: **بسته کوچک (۸۰۰) به‌عمد زیر شکاف ۱٬۷۲۵ است** — کوچک‌ترین بسته هرگز شکاف را کامل نمی‌بندد، پس بازیکن یا ~۵ تبلیغ می‌بیند یا به متوسط ارتقا می‌دهد. این نردبان خریدِ آگاهانه است، نه اشتباه قیمت‌گذاری.
- بررسی تومان/سکه: ۱۹٬۰۰۰ ÷ ۸۰۰ = ۲۳٫۷۵؛ ۴۹٬۰۰۰ ÷ ۳٬۵۰۰ = ۱۴٫۰؛ ۸۹٬۰۰۰ ÷ ۸٬۰۰۰ = ۱۱٫۱۲۵.

**قهرمان — پک دمپایی طلایی / Golden Slipper Pack: ۶۹٬۰۰۰ تومان.** محتوا: ۳ اسکین ابزار طلایی انحصاری که **با سکه قابل‌خرید نیستند** (دمپایی طلایی، ماهیتابه طلایی، جاروی طلایی) + ۱٬۰۰۰ سکه. **به‌عمد گران‌تر از حذف تبلیغات قیمت‌گذاری شده** (۶۹٬۰۰۰ در برابر ۲۹٬۰۰۰)، همان قانون پک میراث Fix My Room — قهرمان باید خرید هویت باشد، وگرنه بازیکن اول آن را می‌خرد و هرگز به فروشگاه برنمی‌گردد.
- چرا دمپایی: ایرانی‌ترین و قابل‌اشتراک‌ترین شیء بازی است. هر ایرانی دمپایی (دمپایی مامان) را می‌شناسد — خنده‌دار است، هویت است، اسکرین‌شات است. قهرمان Fix My Room *میراث* می‌فروخت؛ قهرمان Smash Lab *شوخی‌ای را می‌فروشد که هر ایرانی از قبل می‌داند*. هرگز نباید افزایش درآمد سکه، پرتاب یا ستاره داشته باشد — فقط ظاهری، وگرنه خط Pay-to-Win رد می‌شود.

**جهانی (دلار):** حذف تبلیغات **$۱٫۹۹** | کوچک **$۰٫۹۹** | متوسط **$۲٫۹۹** | بزرگ **$۴٫۹۹** | پک دمپایی طلایی (قهرمان) **$۳٫۹۹**. (همان نردبان Fix My Room — باز هم سازگاری.)

## ۶. تبلیغات

**تبلیغ جایزه‌دار — ۶ جایگذاری، هر کدام با سقف سخت:**
| جایزه | محل | سقف |
|---|---|---|
| **تکرار اسلوموشن + اشتراک** — تبلیغ ببین تا بهترین خرابکاری‌ات را اسلوموشن تکرار کنی و کلیپ/کارتش را به اشتراک بگذاری | صفحه برد، روی بهترین خرابکاری | **۱× در هر مرحله** |
| سکه دو برابر | صفحه برد | **۱× در هر مرحله** |
| پرتاب اضافه (+۱ پرتاب وسط مرحله) | داخل مرحله، وقتی پرتاب‌ها تمام شد | **۱× در هر مرحله** |
| ادامه بعد از باخت | صفحه باخت | **۱× در هر مرحله** |
| باز کردن زودهنگام صندوق | پاپ‌آپ صندوق | **۱× در روز** |
| جایزه کار روزانه ۲ برابر | کار روزانه | **۱× در روز** |
- **قوی‌ترین لحظه جایزه‌دار برای این بازی: تکرار اسلوموشن + اشتراک — نه سکه دو برابر.** سکه دو برابر عمومی است (هر بازی دارد). تکرار اسلوموشن امضای بازی است: احساسی است (بهترین خرابکاری *خودت* است)، اجتماعی است (اشتراک همان نکته است — مرحله‌های قابل‌اشتراک چرخش اعلام‌شده نقشه راه‌اند)، و دقیقاً همان ثانیه‌ای را پول می‌کند که بازیکن مغرورترین است. متن دکمه خودش نوشته می‌شود: «تبلیغ ببین تا اسلوموشن تکرارش کنی + به اشتراک بگذاری.» سکه دو برابر دومِ قابل‌اعتماد است.
- **ممنوعیت‌های مطلق:** تبلیغ جایزه‌دار هرگز اسکین مستقیم، ستاره، رد کردن مرحله، باز کردن آزمایشگاه یا یک آزمایشگاه کامل نمی‌دهد. پرتاب اضافه فقط با تبلیغ است، هرگز با سکه.
- **نگهبان نشت (مثل Fix My Room):** هشدار داشبورد اگر میانگین تبلیغ جایزه‌دار در روز برای هر کاربر فعال روزانه از **۳ در روز** گذشت — بالاتر از آن یعنی بازیکنان *برای* سکه تبلیغ می‌بینند و خرید سکه مرده است. توجه: نشت *طراحی‌شده* است (۸ تبلیغ ≈ شکاف) اما باید محدود بماند.

**تبلیغ بینابینی: دقیقاً مثل Bus Rush** — فقط بعد از هر سومین مرحله (۳، ۶، ۹، …)، **هرگز وسط خرابکاری**، **هرگز روی صفحه باخت**، **هرگز قبل از مرحله ۳**، هرگز در همان مرحله با یک تبلیغ جایزه‌دار روی هم انباشته نمی‌شود.
- **برآورد حجم:** با ~۴ مرحله در روز ≈ **۱٫۳ بینابینی + ~۲ جایزه‌دار = ~۳٫۳ نمایش / کاربر فعال روزانه / روز** (همان عدد اصلی Fix My Room با همان فرض). **حساسیت:** مرحله‌های خرابکاری کوتاه‌ترند، پس اگر سرعت واقعی ۵–۶ مرحله در روز باشد، می‌شود ~۱٫۷–۲٫۰ بینابینی + ~۲٫۵–۳ جایزه‌دار ≈ **۴٫۲–۵٫۰ نمایش / کاربر فعال روزانه / روز**. این تنها جایی است که Smash Lab در حجم تبلیغ Fix My Room را می‌برد — مرحله‌های کوتاه‌تر، مرحله‌های بیشتر، نمایش بیشتر در هر دقیقه بازی. عدد ۳٫۳ عدد محافظه‌کارانه برنامه‌ریزی است؛ ۴–۵ سقف خوش‌بینانه اگر سرعت حفظ شود.

## ۷. نگهداشت

| مکانیک | قانون برای Smash Lab |
|---|---|
| نردبان روزانه | مقادیر بخش ۲ (۱٬۵۰۰ در هفته). **جاافتادن = توقف، نه ریست — موضع من.** GDD قفل‌شده Fix My Room هم توقف را انتخاب کرد و من علاوه بر دلیل آرام، یک دلیل مخصوص خرابکاری هم دارم: این مخاطب وایرال-کژوال است (امیر بازی را در اینستاگرام پیدا می‌کند، مقطعی بازی می‌کند) — تنبیه یک روز غیبت دقیقاً همان بازیکنی را می‌راند که حلقه اشتراک به او نیاز دارد. محرک نگهداشت اینجا صندوق روز ۷ + ابزار بعدی است، نه ترس از دست‌دادن نردبان. قلاب ریست که متخصص درآمد Fix My Room استدلالش را کرد، یک افزایش کوچک روز ۷ را با ریزش بزرگ‌تر روز ۲ در این مخاطب عوض می‌کند؛ در هفته سوم این معامله را نمی‌کنم. |
| ریتم صندوق | هر ۵ مرحله، ۲۵٪ شانس اسکین — عمداً نه ۵۰٪ (ریاضی بخش ۲: ۵۰٪ بیش از ۱٬۵۰۰ سکه مخزن را نابود می‌کند). |
| فشار کلکسیون | ۳ اسکین آخر = ۵٬۷۰۰ سکه (دُم هفته سوم و چهارم) + پرستیژ قفل سطحی (بخش ۳). دُم *بزرگ‌تر* از ۵٬۱۰۰ Fix My Room است چون بازیکن سریع‌تر درآمد دارد. |
| کار خرابکاری روزانه | ۱ مرحله اضافه در روز، **سکه ۲ برابر**، اگر آن روز انجام نشد از بین می‌رود (منتقل نمی‌شود). **در جمع‌های اصلی نیست** — سقف خوش‌بینانه است، نه درآمد قول‌داده‌شده. |
| چرخش فروشگاه | ۱ قلم با **۵۰٪ تخفیف برای ۲۴ ساعت**، چرخان. تضمین: ۳ اسکین گران‌قیمت حداقل **۱× در هفته** در چرخش می‌آیند. **یادداشت صادقانه نشت:** چرخش یک نشت عمدی و محدود است — بازیکن معمولی آن را برای ۱–۲ قلم میانی استفاده می‌کند و ~۳۰۰–۶۰۰ سکه صرفه‌جویی می‌کند که سقف ۱٬۷۲۵ جذبش می‌کند. **هشدار داشبورد: اگر بیش از ۴۰٪ خریدها با تخفیف انجام شد، یعنی بازیکنان منتظر می‌مانند نه اینکه می‌خرند — شکاف خیالی است و قیمت‌ها باید بازبینی شوند.** |
| تیزر ناحیه بعد | آزمایشگاه بعدی دیده می‌شود اما قفل است (تیزر، نه دروازه) **به‌علاوه سیلوئت ابزار بعدی** («در مرحله ۱۱ می‌آید: جارو!») — تیزر ابزار نسخه Smash Lab تیزر اتاق Fix My Room است و قوی‌تر است، چون ابزار تازه *نحوه* بازی را عوض می‌کند، نه فقط مکان را. |
| مرحله‌های قابل‌اشتراک | بهترین خرابکاری هر مرحله یک کارت/کلیپ اسلوموشن قابل‌اشتراک می‌سازد. این محرک نگهداشتی است که Bus Rush و Fix My Room هر دو در قالب ویدیو ندارند (Fix My Room کارت ثابت قبل/بعد دارد؛ Smash Lab حرکت دارد). حلقه اشتراک پل D1 به D7 است: بازیکنی که روز اول به اشتراک گذاشت، روز دوم برمی‌گردد تا کلیپ خودش را بشکند. |

**یک اصلاح نسبت به Fix My Room، برای مرحله ۲ ثبت شود:** GDD Fix My Room یک «آیتم ویژه روزانه — ۱ قلم دکور با قیمت ثابت ۱۰۰ سکه» فهرست می‌کند با **هیچ تعدیل شکافی**. اگر یک قلم ۱٬۵۰۰ سکه‌ای را بتوان با ۱۰۰ سکه خرید، شکاف ۱٬۰۷۵ خیالی است. Smash Lab این را کپی **نمی‌کند**: هیچ ویژه ثابت ۱۰۰ سکه‌ای اینجا نیست — فقط چرخش ۵۰٪ با نگهبان نشت بالا. توصیه می‌شود همان اصلاح روی GDD Fix My Room هم اعمال شود (ویژه را «ارزان‌ترین نخریده ≤۳۰۰ با قیمت ۱۰۰» قیمت‌گذاری کنید یا حذفش کنید).

## ۸. در برابر Bus Rush و در برابر Fix My Room — صادقانه

| بُعد | در برابر Bus Rush | در برابر Fix My Room |
|---|---|---|
| درآمد مرحله (۵۰ مرحله) | Bus Rush ~۲۲٬۰۰۰+ (شل — کلکسیون ۱۱٬۲۰۰ خودش را مجانی تمام می‌کند). Smash با ۱۰٬۶۲۵ *سفت‌تر و بهتر طراحی‌شده* است. | تقریباً یکسان (۱۰٬۶۲۵ در برابر ۱۰٬۳۷۵) — عمدی؛ سه بازی باید در هر مرحله به یک اندازه سخاوتمند حس شوند. |
| نردبان روزانه | ۱٬۵۰۰ در برابر ۱٬۹۰۰ — سفت‌تر، بهتر. نردبان Bus Rush شل‌ترینِ مجموعه است. | ۱٬۵۰۰ در برابر ۱٬۲۰۰ — غنی‌تر، توجیه‌شده با سرعت آرکید (بخش ۲). |
| شکاف | Bus Rush عملاً شکاف *ندارد* (کلکسیون مجانی تمام می‌شود) — دلیلی برای IAP نیست. Smash ۱٬۷۲۵ یک شکاف واقعی و قابل‌بستن دارد. | ۱٬۷۲۵ در برابر ۱٬۰۷۵ — بزرگ‌تر، چون این مخاطب تبلیغ را بیشتر تحمل می‌کند و کمتر می‌پردازد؛ شکاف با تبلیغ بسته می‌شود، نه با کیف پول. |
| قوی‌ترین لحظه جایزه‌دار | Bus Rush: جان اضافه / سکه ۲ برابر (عمومی). Smash: **تکرار اسلوموشن + اشتراک — بهترین در کل مجموعه.** | Fix My Room: سکه دو برابر روی نمایش قبل/بعد (قوی، احساسی). اسلوموشن Smash بهتر است: حرکت + غرور + اشتراک در یک جایگذاری. |
| حلقه وایرال | Bus Rush: هیچ. | Fix My Room: کارت ثابت قبل/بعد. Smash: **کلیپ اسلوموشن قابل‌اشتراک — تنها حلقه وایرال ویدیویی واقعی در مجموعه.** |
| درآمد از حالت باخت | Bus Rush جان دارد (تبلیغ جان اضافه). Smash پرتاب دارد (ادامه + پرتاب اضافه) — قابل‌مقایسه. | Fix My Room اصلاً حالت باخت ندارد، پس جای ادامه هم ندارد. Smash اینجا قوی‌تر است. |
| حس کلکسیون | اتوبوس‌ها کلکسیونی‌اند اما غیرشخصی. اسکین ابزار خنده‌دارتر است اما کمتر *شخصی* از یک خانه. | **ضعیف‌تر:** تزئین *خانه خودت* احساسی‌تر از داشتن یک دمپایی طلایی است. دمپایی خنده‌دارتر است؛ خانه چسبنده‌تر است. انتظار دلبستگی کمتر به اسکین و تبدیل IAP کمتر از Fix My Room را داشته باشید. |
| مخاطب و تبدیل IAP | Bus Rush مسن‌تر/زنانه‌تر است (سارا) — بیشتر حاضر به پرداخت. Smash جوان‌ترین است — کمترین تمایل به پرداخت. | مخاطب آرام Fix My Room برای هویت می‌پردازد (پک میراث). مخاطب Smash به‌جای آن تبلیغ می‌بیند. **کمترین تبدیل IAP در میان سه بازی — برایش برنامه‌ریزی کنید، با آن نجنگید.** |
| محرک سشن | Bus Rush هم انرژی ندارد، اما جان‌ها تنش برگشت می‌سازند. Smash تنش بودجه پرتاب در هر مرحله دارد، اما محرک بین‌سشنی ندارد. | همان ضعف Fix My Room (بدون انرژی، بدون جان) — با کار روزانه + نردبان + تیزر ابزار کم شده، نه حل‌شده. |
| فرسایش تازگی | مرتب‌سازی با رنگ/سرعت تازه می‌ماند. خرابکاری *سریع‌ترین* فرسایش را در میان سه بازی دارد — تخریب حلقه نازک‌تری از تعمیر+نمایش است. | **ضعیف‌ترین حلقه بلندمدت در مجموعه.** ریتم دراپ ۲ هفته‌ای اینجا پولیش اختیاری نیست؛ خودِ برنامه نگهداشت است. |

## ۹. ریسک ساختاری: نبود مصرف تکراری — اینجا بدتر از Fix My Room است

**صاف بگویم:** وقتی ۱۵ اسکین (۱۷٬۲۵۰) + ۸ قلم دکور (۶٬۶۰۰) خریده شد، سکه جایی برای رفتن ندارد. کلکسیون یک خرید یک‌باره بدون مصرف تکراری است — همان نقص ساختاری Fix My Room. **در Smash Lab به یک دلیل بدتر است: سرعت.** با ۴ مرحله در روز، ۵۰ مرحله در هر دو بازی ~۱۲٫۵ روز طول می‌کشد — اما مرحله‌های خرابکاری کوتاه‌ترند، پس بازیکن جدی با ۶–۸ مرحله در روز کلکسیون لانچ را در **~۷ روز** تمام می‌کند، یک هفته کامل سریع‌تر از بازیکن جدی Fix My Room. پرتگاه درآمد زودتر می‌رسد.
- **راه‌حل (تنها راه‌حل واقعی): دراپ آزمایشگاه + ابزار تازه هر ۲ هفته پس از عرضه** — هر دراپ = ۱۰ مرحله تازه + ۱ ابزار عجیب تازه (رایگان، قفل سطحی) + ۳ اسکین پولی تازه + ۲ قلم دکور تازه. اگر خط لوله حفظ شود، هر دراپ ~۲ روز کار است (همان قالب ابزار/اسکین، فقط اعداد تازه). این باید **تعهد محتوایی امضاشده پیش از لانچ باشد، نه وعده بازاریابی** — همان قانون Fix My Room، اینجا فوری‌تر.
- **بدون آن چه می‌شود:** سکه‌ها بی‌مصرف انباشته می‌شوند ← سکه دو برابر بی‌ارزش می‌شود (چیزی برای خرج کردن نیست) ← بازدید تبلیغ جایزه‌دار فرو می‌ریزد ← درآمد ظرف یک ماه فقط به بینابینی می‌رسد (~۱٫۳ در روز برای هر کاربر فعال روزانه) ← بازی به یک بازی درآمدی ۳ هفته‌ای تبدیل می‌شود و Bus Rush درآمدزای مجموعه باقی می‌ماند. هیچ اصلاح قیمتی برای این نیست؛ فقط محتوا درستش می‌کند.
- **کاهش‌دهنده ثانویه:** پک دمپایی طلایی بعد از تکمیل کلکسیون هم زنده می‌ماند (با سکه قابل‌خرید نیست)، پس قهرمان بعد از پایان اقتصاد سکه هم فروختنی می‌ماند — همان نقشی که پک میراث در Fix My Room دارد.

## ۱۰. رای نهایی

**آیا در هفته سوم در ایران پول می‌سازد؟ بله — اما از IAP کمتر از هر دو بازی قبلی، و تقریباً کاملاً از تبلیغات. تقسیم صادقانه: ۸۸–۹۲٪ تبلیغات / ۸–۱۲٪ خرید درون‌برنامه‌ای در هفته سوم** (Fix My Room: ۸۵–۹۰ / ۱۰–۱۵؛ هدف Bus Rush: ۷۰ / ۳۰). تقسیم تبلیغاتی‌تر است به دو دلیلِ گفته‌شده: مخاطب جوان‌ترین/کم‌پرداخت‌ترین است، و قوی‌ترین لحظه درآمدی بازی (تکرار اسلوموشن) یک *تبلیغ* است، نه یک خرید.
- **آستانه، پیش از لانچ گفته‌شده تا کسی غافلگیر نشود:** بدون **۱۰٬۰۰۰+ نصب و D1 بالای ۴۰٪**، درآمد هفته سوم در ایران **کم خواهد بود صرف‌نظر از قیمت** — همان قانون بخش ۸٫۱۱ Fix My Room. اقتصاد بازیکنِ مانده را خوب تبدیل می‌کند (~۳٫۳ نمایش تبلیغ در روز برای هر کاربر فعال روزانه، سقف خوش‌بینانه ۴–۵؛ شکاف ۱٬۷۲۵ که با ~۸ تبلیغ یا ۱ بسته متوسط بسته می‌شود)؛ اما بازیکنِ مانده را *نمی‌سازد*. آن کارِ نگهداشت، کیفیت مرحله‌ها و ریتم دراپ است.
- **تنها برتری ساختاری هفته سوم نسبت به هفته دوم:** تبلیغ متقابل. پایگاه نصب‌شده Bus Rush + Fix My Room یک کانال جذب رایگان است که هیچ تصمیم قیمتی جایگزینش نمی‌شود — یک کارت «Smash Lab را بازی کن» در منوی هر دو بازی در زمان لانچ، بیش از هر تغییر قیمت در این سند می‌ارزد.
- **این اقتصاد را فقط در صورتی عرضه کنید که:** حذف تبلیغات با ۲۹٬۰۰۰ لانچ شود (تست ۴۹٬۰۰۰ فقط بالای ۳٪ تبدیل)، سکه دو برابر + تکرار اسلوموشن با سقف ۱× در هر مرحله باشند، دراپ آزمایشگاه/ابزار ۲ هفته‌ای امضا شده باشد، و جمله نگهبان Pillowfort (بخش ۱۱) کلمه‌به‌کلمه در GDD چسبانده شده باشد. در غیر این صورت این یک بازی درآمدی ۳ هفته‌ای است و Bus Rush درآمدزای مجموعه باقی می‌ماند.

## ۱۱. نگهبان Pillowfort — باید کلمه‌به‌کلمه در GDD مرحله ۲ چسبانده شود

> **منابع سکه — فهرست کامل و بسته. تنها راه‌های کسب سکه این‌ها هستند: (۱) +۱۰ سکه برای هر شیء خراب‌شده؛ (۲) پاداش برد ۲۰ + ۵ × شماره مرحله؛ (۳) پاداش ستاره ۳★ +۲۰ / ۲★ +۱۰ / ۱★ +۰؛ (۴) نردبان روزانه ۱۰۰ / ۱۲۵ / ۱۷۵ / ۲۰۰ / ۲۵۰ / ۳۰۰ / ۳۵۰ (+ صندوق آزمایشگاه +۷۵ در روز ۷)؛ (۵) جعبه قراضه +۷۵ سکه هر ۵ مرحله؛ (۶) پاداش تکمیل آزمایشگاه +۲۰۰ سکه برای هر آزمایشگاه. هیچ سیستم کمبو، هیچ پاداش رگبار (Streak)، هیچ ضریب خرابکاری، هیچ پاداش واکنش زنجیره‌ای، هیچ منبع سکه دیگری وجود ندارد. اگر بیلدی سکه را از منبع دیگری نشان داد، نقص است، نه ویژگی.**

**اعداد شکننده در برابر Pillowfort — ممیزی QA باید تک‌تک آن‌ها را با بیلد زنده چک کند (Pillowfort هر یک از این دسته‌ها را در بازی‌های ۰۱–۰۲ اختراع کرد):**
۱. مقادیر بسته سکه: **۸۰۰ / ۳٬۵۰۰ / ۸٬۰۰۰** (Pillowfort برای Fix My Room ۵۰۰/۱٬۵۰۰/۴٬۰۰۰ اختراع کرد) — مقدار و قیمت تومانی هر دو باید در متن مشخصات باشند.
۲. فرمول پاداش برد **۲۰ + ۵ × مرحله** (کمبوی اختراع‌شده Bus Rush +۱۰/+۲۰/+۳۰… می‌پرداخت و ریاضی سکه را شکست — صفحه برد +۳۸۰ نشان می‌داد در حالی که سکه بسیار کمتری اضافه شد).
۳. **+۱۰** برای هر شیء (نه برای هر پرتاب، نه برای هر زنجیره).
۴. پاداش ستاره **+۲۰ / +۱۰ / +۰**.
۵. مقادیر نردبان روزانه **۱۰۰ / ۱۲۵ / ۱۷۵ / ۲۰۰ / ۲۵۰ / ۳۰۰ / ۳۵۰**.
۶. صندوق **+۷۵ سکه و ۲۵٪** شانس اسکین (هرگز ۵۰٪، هرگز اسکین پرستیژ).
۷. پاداش آزمایشگاه **+۲۰۰**.
۸. محتوای پک قهرمان (**۳ اسکین طلایی + ۱٬۰۰۰ سکه**) و قیمت **۶۹٬۰۰۰**.
۹. حذف تبلیغات **۲۹٬۰۰۰**.
۱۰. ریتم بینابینی (هر سومین مرحله، هیچ‌کدام پیش از مرحله ۳) و سقف‌های تبلیغ جایزه‌دار (۱× در هر مرحله، ۱× در روز).
۱۱. خودِ فهرست بسته منابع سکه (جعبه بخش ۱۱) — هر منبع سکه‌ای که در فهرست نیست، نقص است.

## ۱۲. سوال‌های باز برای مرحله ۲ / هماهنگ‌کننده (تصمیم نیستند — پرچم‌اند)

۱. **بودجه پرتاب در برابر تعداد شیء در مرحله‌های ۴۶–۵۰ (۸ شیء، ۵ پرتاب):** خرابکاری زنجیره‌ای *لازم* است. اگر تست بازی نشان داد زنجیره‌ها بیش‌ازحد به شانس وابسته‌اند، اصلاح +۱ پرتاب (۶) است، نه سکه بیشتر — اما آن تغییر نرخ ۳ ستاره و جمع پاداش ستاره را عوض می‌کند، پس اقتصاد باید دوباره محاسبه شود.
۲. **کار خرابکاری روزانه با سکه ۲ برابر در جمع‌های اصلی نیست.** اگر مرحله ۲ کار را به‌جای یک مرحله جایزه ثابت، یک مرحله *قابل‌تکرار* کرد، ارزش موردانتظارش (~۲۱۲ × ۲ = ~۴۲۵ در روز) باید به مدل اضافه و شکاف دوباره باز شود.
۳. **نشت ویژه روزانه Fix My Room (بخش ۷):** همان اصلاح را آنجا هم توصیه می‌کنم — نگذارید دو بازی یک نشت مدل‌نشده را عرضه کنند.
۴. **حذف تبلیغات ۲۹٬۰۰۰ در برابر ۴۹٬۰۰۰ یک شرط است، نه یک واقعیت** (نقطه سر‌به‌سر ۱٫۶۹ برابر در بخش ۵). هماهنگ‌کننده باید ماشه تست (۳٪ تبدیل ← تست ۴۹٬۰۰۰) را در GDD ثبت کند تا از روی حافظه دوباره بحث نشود.

---

**Key numbers for the coordinator (all script-verified):** level earnings 10,625 (avg 212.5/level) · ladder 1,500/week · Week-1 total 4,725 (owns 7/15 skins, 525 left) · first paid item after 2 levels best case / 3 worst case (onboarding beat = Level 3) · grand free total 15,525 · collection 17,250 · **gap 1,725** (effective ~825–1,275 after chest luck) · closes via ~8 Double-Coins ads, 1 Medium pack, or Small pack + ~5 ads · Remove Ads 29,000 (break-even lift 1.69×) · hero Golden Slipper Pack 69,000 · split **88–92% ads / 8–12% IAP** · threshold 10,000+ installs + D1 >40%.

**Two flags needing coordinator action:** (1) Fix My Room's "Daily Special — fixed 100 coins" is an unmodelled gap leak — recommend the same fix there. (2) No GDD was written, per instructions — this is Stage 1 analysis only.

---

# COORDINATOR SYNTHESIS — Stage 1 BEFORE-analysis, Game 03 Smash Lab / آزمایشگاه خرابکاری

**Coordinator: Muse (noor). Stage 1 only. No GDD was written.**
**Sources:** the five senior analyses in this file (Tech/Pillowfort Lead, Game Designer) and appended below (Art Director, Market & Trends, Monetization). Every economy below was recomputed by the coordinator from the primary numbers with a script — all totals verified (see §3). Market figures were sourced by the Market senior and are reported as sourced, not independently re-verified (see §7).

## 0. VERDICT — CONDITIONAL GO (5/5 seniors)

| Senior | Verdict |
|---|---|
| Game Designer | CONDITIONAL GO — tap-only scripted collapse, or do not build it as Game 03 |
| Market & Trends | CONDITIONAL GO — only as an Iranian weird-tools lab game, never a bare cannon clone |
| Art Director | CONDITIONAL GO — only as loud flat-vector with 2-state smash + hard Pillowfort guards |
| Monetization | YES, BUT ad-heavy — 88–92% ads / 8–12% IAP in Week 3 (effectively conditional) |
| Tech / Pillowfort Lead | CONDITIONAL GO — only as a 2D side-view game, never 3D, never a Bazaar launch |

**Overall: CONDITIONAL GO — build Smash Lab in Week 3 only as the game defined in §1.** Two hard gates stand before Stage 2: the live Bazaar/Myket check (§5, item 11) and the user decisions in §5. The full NO-GO list is in §6.

## 1. THE UNIFIED CONCEPT (coordinator's recommendation)

**One-liner (EN):** Tap the weak spot, watch the whole tower come down — smash Iranian household junk with the slipper, the frying pan and the rolling pin, but never break grandma's teacup.

**One-liner (FA):** نقطه‌ی ضعف رو بزن، ببین کل برج می‌ریزه — با دمپایی و ماهیتابه و وردنه وسایل خونه‌ی ایرانی رو بشکن، ولی هیچ‌وقت استکان مامان‌بزرگ رو نشکن.

- **Core verb: TAP-ONLY + scripted collapse (Game Designer).** No cannon, no aiming, no drag, no real physics engine. The puzzle is choosing WHAT to smash: smash the support and the whole tower collapses for free; smash the top first and you waste taps. From L11 every level has something you must NOT break — grandma's gold-rimmed teacup, or Mishi the cat asleep on the tower. *Royal Smash asks "can you aim?" — Smash Lab asks "do you know what holds it up, and what is precious?"*
- **Structure:** 50 levels at launch, 5 zones × 10 levels — Kitchen L1–10 → Storage L11–20 → Yard L21–30 → Rooftop L31–40 → Grand Lab L41–50. Each zone ends with a full-tower collapse showcase + shareable "My Smash" card + 200 coins.
- **Tools (4, tap-only):** Slipper L1 (1 object, 1 damage) → Frying pan L6 (1 object, 2 damage) → Rolling pin L16 (whole row, 1 damage each) → Sledgehammer L26 (1 object, 3 damage + everything above it falls). Locked tools are hidden entirely, never greyed out. No "wrong tool" — every tool works on everything; skill is efficiency.
- **Materials / HP (shown as 1–3 crack lines, never numbers):** glass 1 HP (teacup, plate, vase), wood 2 HP (teapot, kettle, radio, watermelon), stone/metal 3 HP (CRT TV, old samovar, brick).
- **12 smashable objects (closed list):** استکان چای، بشقاب، گلدان، قوری، کتری، رادیو قدیمی، تلویزیون CRT، هندوانه، آجر/سنگ، قوطی کنسرو، ساعت دیواری، سماور کهنه (L26+ "boss" target, 3 HP).
- **Protected (never targets, 2 only):** استکان مامان‌بزرگ (gold rim + ribbon) and میشی the cat (asleep on the tower; disturb her and she jumps off annoyed — comedy, never harmed).
- **Stars (tap-budget grammar):** 3★ = 0 protected hits AND taps used ≤ par; 2★ = everything else that finishes; 1★ = finish with ≥2 protected hits. Fail (taps out) gives no star and a free retry.
- **Fail state: taps run out with targets left → «ای بابا! یه بار دیگه» → free instant retry, no coins lost.** The ONLY fail state. No timer, no lives, no energy — ever. Extra Tap rewarded ad (1×/level) is the pre-fail save offered mid-level. No coin-cost continue (see D8).
- **Slow-mo:** FREE automatic slow-mo on the final hit (the money shot) — always, never gated. Rewarded Slow-Mo Replay + Share (1×/level) replays that free moment and shares it — it never gates it (see D7).
- **Level 1 (zero text):** one big vase on a table, one pulsing crack, slipper already in hand. L2 teaches the chain (tap the box, the cup falls too). L3 teaches looking first (grandma's teacup on one stack). If L1 needs one word of explanation, the design has failed.
- **Meta:** Smash Gallery (12 objects, progress only, cannot be bought) + Tool-skin Shop (14 items, coins only) + daily ladder + Scrap Crate every 5 levels + zone completion + Daily Smash Job (1 bonus level/day, 2× coins, gone if missed, excluded from headline totals) + shop rotation (1 item 50% off / 24 h).
- **Economy base (Game Designer's model — see D2):** level earnings 9,120; free grand total 13,270 (50 levels + 14 days); collection 13,950; **gap 680**; first paid item (150 coins) after 3 levels at 2★.
- **Locked prices:** Remove Ads **29,000 Toman** (test 49,000 only if conversion at 29,000 exceeds 3%); coin packs 800 / 19,000, 3,500 / 49,000, 8,000 / 89,000; hero **Golden Slipper Pack 69,000 Toman** (3 gold tool skins + 1,000 coins, NOT buyable with coins).
- **Art:** Art Director's full spec — flat-vector LOUD (+10% saturation vs Bus Rush, 6–7px outline), front view, bench band bottom 30%, one hero colour per zone, smash timeline ≤1.0 s (impact star-flash → crack → 5–7 large shards → debris + dust → 0.35 s slow-mo freeze → reward + ghost outline), "shatter bloom" hero beat at 0.20 s, ~64 generated images (hard cap 70), red lines: never smash a carpet, Quran, flag, or anything religious / national-symbolic.
- **Mascot: Mishi returns** from Fix My Room (continuity; already Pillowfort-proven). Professor Moushak (Art's lab rat) is held for a later drop.
- **Market positioning:** title **Smash Lab — آزمایشگاه خرابکاری**, never "Royal Smash فارسی" (also a legal risk — "Royal" is trademarked). Subtitle «بازی خراب کردن و آرامش | فیزیک و اسلوموشن». Icon = ONE object: giant clay pot mid-shatter on Zing Yellow (Art's icon; Market's one-object rule). Market it as viral/funny, NOT cozy — this game leans Amir (23, viral hunter) more than Sara (28, cozy).
- **Distribution (Tech §1.5 — structural):** Pillowfort build = **web link only**. No Bazaar/Myket launch, no real IAP, no Tapsell from this build. "Launch" = share the link on Telegram / Instagram / Rubika + the Wednesday 15-second video test as the kill/scale gate. D1 cannot be measured in Bazaar analytics — Stage 2 must define the web proxy (link opens, plays, returning-player rate).
- **Kill / scale:** kill if D1 <30% (web proxy TBD in Stage 2) | session <3 min | rating <4.0 | Wednesday video CTR <2% (provisional). Scale if D1 >40%, D7 >10%, rating >4.5. Game-specific early warnings: L2 completion rate; median taps-used vs par (≥80% 3★ in L1–10 = too easy; ≥30% taps-out fail in L6–10 = budget too tight); "too easy / boring" or "too hard" in >10% of Week-1 reviews → rebalance par/budget immediately.

## 2. DISAGREEMENTS — full table with coordinator resolutions

### D1 — CORE VERB (the decision Stage 2 cannot start without)
- **Designer:** tap-only + scripted collapse. No cannon, no aiming, no physics engine.
- **Tech Lead:** drag-to-aim cannon + real 2D physics (trajectory preview, gravity, falling blocks deal damage).
- **Coordinator resolution: TAP-ONLY (Designer).** Reasons: (1) Brand rule "One Tap. Instant Joy." — Games 01–02 are both tap-only, one hand; (2) Tech's own §1.2 admits Gemini physics is approximate (blocks clip, towers wobble, chains trigger inconsistently) — building the core loop on the platform's least reliable part; (3) Tech's own fallback ("convert failing blocks to scripted break") converges to the Designer's design after losing a day; (4) a tap budget is a single integer — the most Pillowfort-proof tension there is; (5) Pillowfort's proven invention pattern argues for the simplest deterministic loop. Tech's case, stated fairly: drag-aim is closer to Royal Smash, trajectory preview is pure math (not physics), and tap-only loses the aiming skill. **USER DECISION #1 — confirm tap-only, or overturn to drag-aim.**

### D2 — ECONOMY (three complete, mutually inconsistent models — never blend them)
| | Designer (tap-only) | Tech (drag-aim) | Monetization (drag-aim) |
|---|---|---|---|
| Per-smash coins | +5 per target | +2 per block destroyed | +10 per object smashed |
| Win bonus | 30 + 5×L | 30 + 5×L | 20 + 5×L |
| Star bonus | +20 / +10 / 0 | +20 / +10 / 0 | +20 / +10 / 0 |
| Level earnings 1–50 (avg 2★) | 9,120 | 10,155 | 10,625 |
| Daily ladder / week | 1,200 (FMR amounts) | 1,200 (FMR amounts) | 1,500 (100/125/175/200/250/300/350) |
| Free grand total (50 lv + 14 d) | 13,270 | 14,455 | 15,525 |
| Collection (paid items) | 13,950 (14 items) | 15,750 (15 items) | 17,250 (15 skins) + 6,600 decor |
| Gap | 680 | 1,295 | 1,725 |
| Week-1 total / owns | 4,000 / 6 of 14 | 4,225 / 7 of 15 (75 left) | 4,725 / 7 of 15 (525 left) |
| First paid item (150) | after 3 lv (2★), 4 lv (1★) | after 3 lv (1★) | after 2 lv (3★), 3 lv (1★) — beat = L3 |
- **Coordinator resolution: adopt the DESIGNER'S complete model as the Stage 2 base** — it is the only one that matches the tap-only core loop (targets, not blocks), it is internally consistent, and its gap (680) sits inside the healthy 500–3,000 band. Carry over Monetization's RULES (not numbers): small pack below the gap; prestige level-gating; 50%-off rotation with the >40%-at-discount leak alert; 2-week lab/tool drop cadence; 3% conversion test trigger for Remove Ads; 3.3 ad impressions/DAU/day planning figure (upside 4–5). Monetization's 1,500 ladder + 17,250 collection belong to the drag-aim model and are NOT adopted as numbers — if Stage 2 adopts the 1,500 ladder, the collection must be recomputed upward to keep a gap ≥500. Tech's model is the fallback if the user overturns D1. **Stage 2 must recompute from the adopted model — never average the three.**
- **Wrinkle the coordinator caught:** under the adopted Designer model the Small pack (800 coins) is BIGGER than the gap (680) — a Small pack alone closes the gap, which breaks Monetization's "small pack never fully closes the gap" rule (it holds in Tech's and Monetization's models: 800 < 1,295 and 800 < 1,725). Stage 2 rule: raise the collection so the gap exceeds 800 (collection ≥ 14,071; e.g. lift the top items) OR accept that Small closes the gap. The exact ladder is Stage 2's, the rule is locked here.

### D3 — ZONES (four different sets; only Kitchen + Rooftop appear in all four)
- Designer: Kitchen / Storage / Yard / Rooftop / Grand Lab. Tech: Courtyard / Kitchen / Bazaar / Workshop / Lab. Art: Kitchen / Living / Workshop / Basement / Rooftop. Monetization: Kitchen / Garage / Living Room / Bathroom / Rooftop Finale.
- **Resolution: Designer's names** (the level table is built on them) + **Art's colour-per-zone system** (one hero colour per zone). Bazaar (Tech — strongest single Iranian read) and Basement (Art) recorded as Stage-2 alternatives. **USER DECISION #5.**

### D4 — TOOLS (four lists)
- Designer: 4 tools, unlocks L1/6/16/26 (slipper, pan, rolling pin, sledgehammer). Art: 6 tools, unlocks L1/6/11/16/21/26 (same first four + brick L21 + bowling ball L26). Tech: 5 cannon balls (cannonball, heavy, bouncy, bomb, multi-ball). Monetization: hero pack includes a "Golden Broom" — a broom is NOBODY'S tool.
- **Resolution: Designer's 4 tools with Designer's unlock spacing** (a new tool every ~10 levels keeps the 50-level arc even). Art's brick + bowling ball are held for Drop 1 — which also serves Monetization's 2-week drop cadence (the drop needs new tools anyway). The broom is dropped from the hero pack. **USER DECISION #5.**

### D5 — SMASHABLE OBJECTS (three 12-lists; Designer ∩ Art = 10/12)
- Designer: teacup, plate, vase, teapot, kettle, old radio, CRT TV, watermelon, brick/stone, tin can, wall clock, old samovar. Art: vase, samovar, CRT TV, teapot+teacup, radio, sewing machine, wall clock, kettle, flower pot, patterned plate, watermelon, arched frame. Tech: crate, glass pane, clay pot, watermelon, stone block, metal beam, copper pot, CRT TV, samovar, tire, explosive barrel, cardboard box.
- **Resolution: Designer's 12** (matches the tap-only design; 10/12 agree with Art). Art's sewing machine + arched frame are Stage-2 swap candidates (vs brick, can). Tech's objects belong to the physics design; explosive barrel + copper pot noted as Drop-1 candidates.

### D6 — MASCOT
- Designer: Mishi the cat returns from Fix My Room (sleeps on the tower). Art: Professor Moushak, a tiny lab rat in oversized yellow safety goggles (max 160px, 3 poses). Tech/Monetization: no mascot proposed.
- **Resolution: MISHI.** Continuity across games, already Pillowfort-proven in Fix My Room, zero new-character risk. Art's own cut condition supports this: if Pillowfort can't draw the rat consistently, cut the rat. Moushak held for a later drop.

### D7 — SLOW-MO: free vs rewarded (apparent conflict — actually compatible)
- Tech: slow-mo is FREE (auto on final target + 1×/level manual from L11) — never a consumable, never a purchase; gating it kills the Wednesday video hook.
- Monetization: Slow-Mo Replay + Share is a REWARDED placement (1×/level) — the strongest rewarded moment in the portfolio.
- **Resolution: BOTH.** The slow-mo itself is always free (Tech's requirement stands). The rewarded placement replays that free moment and shares it (Monetization's placement). They are different things: the moment vs its replay. Stage 2 must word the spec so Pillowfort cannot gate slow-mo behind the ad — that misreading is the exact failure mode to guard against.

### D8 — FAIL STATE / CONTINUE (real conflict + one internal contradiction)
- Designer: taps out → free instant retry, no coins lost (kindness; FMR proved soft punishment works).
- Monetization: Continue After Fail = 100 coins or 1 rewarded ad; Extra Throw (+1, ad only, 1×/level).
- Tech: Extra Ball rewarded as the "Continue" equivalent — BUT Tech's own §2.2 DO NOT ADD #8 says "DO NOT ADD a Continue after fail purchase or rewarded retry. There is no fail screen to continue from", while §4.3 and §3.5 A6 assume an out-of-balls screen. **Internal contradiction in the Tech analysis — Stage 2 must rewrite DO NOT ADD #8 to match the adopted fail design.**
- **Resolution: free instant retry (Designer) + Extra Tap rewarded ad (1×/level) as the pre-fail save; NO coin-cost continue.** Reason: a paywall on retry is exactly the Royal Smash complaint Market documents ("15 coins per level vs 900 to continue") and contradicts FMR's proven no-shame kindness. Monetization's ~500-coin Continue drain disappears — but Monetization also excluded it from headline totals, so no economy recompute is needed. **USER DECISION #4.**

### D9 — HERO PACK (same price, different contents)
- Tech: "Smash Lab Pro Kit" 69,000 T (golden cannon skin + golden wrecking ball + 1,000 coins). Monetization: "Golden Slipper Pack" 69,000 T (3 gold tool skins + 1,000 coins).
- **Resolution: GOLDEN SLIPPER PACK (Monetization)** — Tech's cannon skin is void under tap-only (no cannon exists). Contents: 3 gold skins of the adopted tools (slipper + pan + rolling pin) + 1,000 coins, NOT buyable with coins. Priced above Remove Ads on purpose (hero = identity purchase).

### D10 — REMOVE ADS 29,000 (consensus — LOCKED)
Tech + Monetization agree 29,000 (NOT Bus Rush's 49,000); Designer defers to Monetization. Monetization's case: youngest, most price-sensitive audience + ZingPlay price consistency; counter-case stated honestly (30-second loops make interstitials MORE painful, which argues for 49,000 — bet against it for launch). **Test trigger locked: test 49,000 only if conversion at 29,000 exceeds 3%.** Break-even: 29,000 wins only if conversion is >1.69× conversion at 49,000.

### D11 — COIN PACKS (consensus — LOCKED)
800 / 19,000, 3,500 / 49,000, 8,000 / 89,000 — all three seniors agree (amounts AND prices both in spec text; Pillowfort invented 500/1,500/4,000 for Fix My Room). Small deliberately below the gap in Tech's/Monetization's models — see the D2 wrinkle for the adopted model.

### D12 — DAILY LADDER (1,200 vs 1,500)
- Tech + Designer: FMR amounts 75/100/125/150/200/250/300 + Day-7 chest = 1,200/week. Monetization: 100/125/175/200/250/300/350 + Lab Crate = 1,500/week (argued: arcade audience needs a stronger daily pull than cozy; Bus Rush's 1,900 is too loose).
- **Resolution: keep 1,200 in the Stage 2 base** (the Designer's gap math depends on it). Monetization's 1,500 recorded as a sensitivity: richer daily pull, but the collection must rise ~600 to hold the gap. **USER DECISION (minor).**

### D13 — DISTRIBUTION CONTRADICTION (structural — Tech §1.5)
A Pillowfort build produces a web link, not an APK. No Bazaar/Myket launch, no real IAP, no Tapsell, no D1 in Bazaar analytics. The same contradiction already applies to Fix My Room (web link only); Bus Rush is the only game with a real APK.
- **Resolution: accept web-link launch as Game 03's launch definition** (share link on Telegram/Instagram/Rubika + Wednesday video CTR as kill/scale gate). Stage 2 must NOT write a GDD that promises a Bazaar launch from a Pillowfort build. **USER DECISION #2 — the biggest decision after D1. If the user requires a Bazaar/Myket APK launch in Week 3, the verdict flips to NO-GO for Pillowfort.**

### D14 — SHARE (share card + level code)
- All agree the share card is the feature (Designer: "My Smash" card per zone; Tech: before/after card + level code; Monetization: slow-mo clip/card; Art: ghost outline = "no ghost = no share moment"; Market: shareable levels = the only viral mechanic clones lack).
- **Resolution: share card is the feature; level code (SL-023) is verify-or-cut** (Tech §1.4 — possible in principle, must be verified; if Pillowfort can't build it, cut it, keep the card only). Pillowfort's actual share capability is UNVERIFIED — Stage 2 specifies the screenshot-able card first, the share sheet as a bonus (Designer's fallback). Never let sharing block the core loop.

### D15 — LIVE BAZAAR/MYKET CHECK (blocker, not done)
Market + Designer + Tech all flag it: search «خراب کردن»، «تخریب»، «شکستن»، «ضد استرس»، «آرامش»، «آزمایشگاه» on Cafe Bazaar and Myket. **It needs the live browser — this subagent cannot do it.** If a Persian smash game at 50K+ installs is found, the Market verdict flips to NO-GO before Stage 2.

### D16 — WEDNESDAY VIDEO (three proposals, one test)
- Market: two cuts — A samovar hook («این سماور رو یادته؟») vs B weird-tool hook («با ماهیتابه؟ جدی؟»), identical from 5 s on; decision rule: both <2% CTR = kill; one >2% wins and leads screenshot 1.
- Designer: one cut — tower close-up, slipper taps the bottom box, whole tower collapses in slow-mo, text «یه ضربه، همه‌چی می‌ریزه!».
- Tech: two cuts — A watermelon smash hook, B slow-mo tower collapse.
- **Resolution: Market owns the test** — run Market's A/B structure; Designer's line «یه ضربه، همه‌چی می‌ریزه!» as the shared end-card text; Tech's watermelon/slow-mo visuals as cut material. CTR kill line 2% (provisional — no Bus Rush benchmark exists on file).

### D17 — APP ICON (three proposals, one rule)
- Art: Zing Yellow + giant clay pot mid-shatter (68% of square), fallback coral + CRT TV. Market: ONE object — giant purple hammer mid-swing on Zing Yellow, white crack-star at its head (no cannon — that's Royal Smash's icon language). Tech: Zing Yellow + giant smashing cannonball cracking a clay pot.
- **Resolution: ART'S POT.** The art senior owns the icon; the pot is the game's own visual; hammer and cannonball are Royal Smash's language. Market's "ONE object" rule is kept.

### D18 — SAMOVAR TONE
Designer (open Q4), Art (hero object L1) and Market (Cut A hook) all use the samovar; the samovar is Fix My Room's hero. **Resolution: the samovar appears ONLY as explicitly old/broken (سماور کهنه), never FMR's shiny hero samovar.** Grandma's teacup + Mishi are always protected. **USER to confirm tone.**

### D19 — FIX MY ROOM DAILY SPECIAL LEAK (portfolio follow-up, not Game 03)
Monetization §7: FMR's GDD lists a "Daily Special — 1 decor item for a fixed 100 coins" with NO gap adjustment. If a 1,500-coin item can be bought for 100 coins, the 1,075 gap is fiction. Smash Lab does NOT copy this (only the 50%-off rotation with leak guard). **Coordinator passes to the parent: fix the FMR GDD the same way (price the special as "cheapest unowned ≤300 for 100" or drop it).**

### D20 — AUDIENCE (honest agreement)
Designer: this game leans Amir (23, viral) more than Sara (28, cozy) — destruction is his energy, not hers. Monetization agrees (youngest audience, lowest IAP conversion of the three; plan for ads, don't fight it). Market agrees implicitly (shareable, not competitive; humour not violence). **Resolution: market as viral/funny, never as cozy. D1 ceiling is Amir's segment, not Sara's.**

## 3. NUMBERS THE COORDINATOR VERIFIED (QA-gate, recomputed by script)

All three economies recompute exactly — no arithmetic errors except the one Tech L25 correction below:

| Check | Result |
|---|---|
| Tech win Σ (30+5L, L1–50) | 7,875 ✓ |
| Tech destruction (890 blocks × 2) | 1,780 ✓ |
| Tech level total / free total / gap | 10,155 / 14,455 / 1,295 ✓ |
| Tech Week-1 (2,250 + 1,200 + 300 + 75 + 400) | 4,225 ✓; first 7 items 4,150 → 75 left ✓ |
| Tech first item: L1 47 + L2 52 + L3 57 | 156 ≥ 150 after 3 levels ✓ |
| Designer targets 149; smash 745; level total | 9,120 ✓; free 13,270 ✓; gap 680 ✓ |
| Designer Week-1 (2,100 + 1,200 + 300 + 400) | 4,000 ✓; owns 6 of 14 (3,150), 850 left ✓ |
| Designer par 167; budget 267; collection 13,950 | ✓ |
| Monetization objects 275; object coins 2,750 | ✓ |
| Monetization win Σ (20+5L) 7,375; level total | 10,625 (avg 212.5) ✓ |
| Monetization Week-1 4,725; first 7 skins 4,200 | 525 left ✓ |
| Monetization free 15,525; collection 17,250 | gap 1,725 ✓; decor 6,600 ✓ |
| Monetization gap close: 1,725 ÷ 212.5 ≈ 8.1 ads | ✓; break-even 49,000/29,000 = 1.69 ✓ |

**Consensus numbers (LOCKED across seniors):** Remove Ads 29,000 T; coin packs 800/3,500/8,000 @ 19,000/49,000/89,000 T; hero 69,000 T; chest +75 coins, 25% item chance, every 5 levels (10 chests); zone completion +200; daily miss = PAUSE (not reset — all three agree); star bonus +20/+10/0; interstitial only after every 3rd level, never mid-level, never before L3; 50 levels; 5 zones × 10; 12 smashable objects; no timer, no lives, no energy, no second currency; no combo system; no leaderboard/PvP; no pay-to-win (coins buy appearance only).

## 4. GDD OUTLINE — Stage 2 (15 sections, matching GDD v1.1 / FMR v1.0)

1. **خلاصه بازی (One-liner)** — §1 one-liner + twist line ("Royal Smash asks can you aim — Smash Lab asks do you know what holds it up, and what is precious?"). Owner: Designer.
2. **ژانر و پلتفرم** — Pillowfort web only, portrait 9:16, 2D, tap-only, one hand; NO APK, NO Unity (D13). Owner: Tech.
3. **جامعه هدف** — Amir primary (viral), Sara secondary (comedy + protect-the-precious + zero fail-shame); personas; sessions 2–5 min, 5–8×/day. Owner: Market.
4. **Core Loop (۳۰ ثانیه، تکرارشونده)** — tap → smash → scripted collapse → slow-mo final hit → coins; L1/L2/L3 teaching sequence (zero text). Owner: Designer.
5. **مکانیک کامل** — 4 tools + unlocks; materials/HP + crack-line display; targets vs protected; stars by par + protected hits; fail rule (free retry + Extra Tap); par/budget grammar; DO NOT ADD list (Tech §2.2 rewritten per D8 + Designer §5.4). Owner: Designer + Tech.
6. **مراحل — ۵۰ مرحله لانچ** — Designer §3 band table (targets, objects, protected, par, budget, tools, duration); zone boundaries; difficulty by numbers only; object-reuse rule (last new object سماور کهنه at L26). Owner: Designer.
7. **متا و پیشرفت** — Smash Gallery + Shop; daily ladder (1,200/wk base); Scrap Crate; zone completion; Daily Smash Job; shop rotation (50% off, leak guard); share card + tap-count challenge. Owner: Designer + Monetization.
8. **اقتصاد و درآمد** — Designer's model as base (9,120 / 13,270 / 13,950 / gap 680) + Small-below-gap rule (D2 wrinkle — collection ≥14,071); locked prices; Monetization's rules (prestige gating, rotation leak guard, 2-week drop cadence, 3% test trigger); revenue split 88–92% ads / 8–12% IAP; threshold 10,000+ installs + D1 >40%; cross-promo card in Bus Rush + Fix My Room menus at launch. Owner: Monetization.
9. **آرت دایرکشن** — Art Director's full spec (zones + hero colours, smash timeline, ghost outline, shatter bloom, 12 objects, Mishi, icon, splash guard, image rules, ~64 images cap 70, NEVER list). Owner: Art.
10. **صدا** — GAP: no senior delivered a sound spec. Stage 2 must write one from the Bus Rush/FMR sound sections (smash sound per material, slow-mo whoosh, Mishi meow, coin fly). Flagged, not invented here.
11. **UI/UX — همه صفحات** — 9-page shape (MainMenu, LevelSelect, Collection, Shop, Settings, Gameplay, Win, DailyReward, Chest) + Splash + ZoneComplete as overlays (resolves Designer's "no extra pages" vs Tech's 11-page audit list — Tech's P-10/P-11 checks still apply as overlays). Per-screen branding lines (Tech §2.4). Owner: Designer + Art + Tech.
12. **صحنه‌ها و Inspector / Editor — REPLACED for Pillowfort** — "Pillowfort build spec": short-spec Parts A–D + one-edit-at-a-time list (Tech §1.6); spec architecture rules (Tech §2.1); per-screen branding; image rules (Tech §2.5). No Unity section — Bus Rush §12 / FMR §12 do not apply. Owner: Tech.
13. **تکنیکال** — Pillowfort feasibility (Tech §1: CAN/CANNOT tables); 2D side-view; scripted-collapse state machine (intact → cracked → smashed); save after every level (localStorage — re-verify); share card + level code (verify-or-cut); STUB IAP/ads (no real payments in the web build); 390px mobile check; no backend, no accounts, no server. Owner: Tech.
14. **معیار قبولی (Acceptance Criteria — QA)** — Tech's 29-check audit (A8 + B8 + C5 + D4 + E4); amount audit table (§3.2, corrected L25 = 191/201/211); feature-timing audit (§3.3, adapted to tap-only: tools instead of balls); DONE definition (§3.4 — link opens <5 s, plays at 390px, L1 play-verified, progress saves, no invented systems, unplayed territory NAMED as unverified). Owner: Tech.
15. **فازها** — Mon–Fri Pillowfort week (Tech §6.1: Mon spec, Tue build, Wed video test, Thu fixes, Fri play-verify + share) + slip order (Tech §6.2) + Designer §5.6 scope cuts (share card → static image; slow-mo → 0.5 s freeze; sledgehammer cut → 3 tools; zones 5 → 3; levels 50 → 30; NEVER cut the chain rule, the protected object, or L1 zero-text).
+ **پیوست — اصلاحیه‌های عددی نسبت به مرحله ۱ (audit appendix, FMR pattern)** — Tech L25 correction (190 → 191); Small-below-gap rule + collection floor 14,071; the three-model reconciliation (D2); decisions log (§5).

## 5. DECISIONS NEEDED BEFORE STAGE 2 (for the user / coordinator)

1. **Core verb:** confirm tap-only scripted collapse (D1) — or overturn to drag-aim physics.
2. **Distribution:** is a web-link launch acceptable for Game 03 (D13)? If a Bazaar/Myket APK launch is required in Week 3, the verdict flips to NO-GO for Pillowfort.
3. **Economy base:** confirm the Designer's model (9,120 / 13,950 / gap 680) + Monetization's rules — or the 1,500/week ladder variant (collection must rise with it).
4. **Fail rule:** confirm free instant retry + Extra Tap ad, NO coin-cost continue (D8).
5. **Zones / tools / objects / mascot / icon** as recommended in §1–§2 (D3, D4, D5, D6, D17) — or swap (Bazaar zone, Basement zone, sewing machine / arched frame objects, Moushak mascot).
6. **Samovar tone:** confirm the samovar appears ONLY as explicitly old/broken (سماور کهنه) (D18).
7. **Remove Ads 29,000 + test trigger** (test 49,000 only above 3% conversion) — confirm (D10).
8. **Hero pack:** Golden Slipper Pack — 3 gold skins (slipper + pan + rolling pin) + 1,000 coins, 69,000 T, not buyable with coins (D9).
9. **2-week lab/tool drop cadence:** signed content commitment before launch? (Monetization: without it, this is a ~3-week revenue game; a fast player finishes the collection in ~7 days.)
10. **Wednesday video:** approve Market's two cuts (A samovar hook vs B weird-tool hook) with Designer's end-card line.
11. **BLOCKER — live Bazaar/Myket check** (needs the live browser; parent's side): search «خراب کردن»، «تخریب»، «شکستن»، «ضد استرس»، «آرامش»، «آزمایشگاه». If a Persian smash game at 50K+ is found, the Market verdict flips to NO-GO before Stage 2.
12. **Cross-promo:** "Play Smash Lab" card in Bus Rush + Fix My Room menus at launch (Monetization §10) — needs user go-ahead to touch the two shipped games.

## 6. WHAT FLIPS THIS TO NO-GO (consolidated)

- Live Bazaar/Myket check finds a Persian smash game at 50K+ installs.
- User requires 3D physics, or a Bazaar/Myket APK launch in Week 3.
- Pillowfort cannot do scripted collapse (play-verification shows objects falling randomly or not at all).
- Build slips to Week 4 / January (Market timing gate — Week 3 is the last on-time week).
- Wednesday video CTR <2% and the team wants "another thumbnail" instead of killing.
- The taps-out fail state is cut (without it there is no decision, no game).
- Cypher / Tripledot / Flow ships a tools / slow-mo / Iranian-themed update first.
- Blank collection tiles shipped anyway; build renamed and the team accepts it; re-scoped to 3D physics (Art's NO-GO conditions).
- The 2-week drop cadence is refused AND the user expects revenue past Week 3 (Monetization: it becomes a 3-week revenue game).

## 7. COORDINATOR'S AUDIT NOTES (errors and limits caught in Stage 1)

1. **Tech §3.2 L25 error — FIXED in this file:** the file said "Win L25: 190 / 200 / 210"; the correct values are **191 / 201 / 211** (win 155 + destruction 36 = 191). Tech's own §4.2 already states 191 — the §3.2 table was the only place with 190. Corrected at the source line; Tech's statement "the §3.2 audit table uses 191/201/211" is now true.
2. **Tech internal contradiction (§2.2 #8 vs §4.3 / §3.5 A6):** DO NOT ADD #8 forbids a Continue-after-fail while the economy and audit assume an out-of-balls screen + Extra Ball. Resolved in D8; Stage 2 must rewrite #8.
3. **Small-pack-vs-gap wrinkle (adopted Designer model):** Small pack 800 > gap 680. Stage 2 rule set in D2 (collection ≥ 14,071).
4. **Monetization hero "Golden Broom":** the broom is not a tool in any senior's list. Dropped from the hero pack (D4/D9).
5. **Market figures NOT independently re-verified by the coordinator** (Royal Smash 16M installs, 2.5M/30d, 4.64★/529,808, ~395 MB, ~$200K+/mo model estimate, competitor install figures). They are the Market senior's sourced figures, reported as sourced. The economies, by contrast, were all recomputed by the coordinator (§3).
6. **Sound spec missing:** no senior delivered a sound section. Stage 2 gap — see GDD outline §10.
7. **"First paid item" wording differs by model, not by error:** Designer "after 3 levels at 2★", Tech "after 3 levels at 1★", Monetization "after 2 levels best case / 3 worst case, beat = Level 3". All three are internally consistent within their own models; the adopted model's wording is Designer's.

## 8. FILE MAP (where each senior's full text lives)

- This file: Tech/Pillowfort Lead (§1–§9, first section) + Game Designer (§0–§7) + this coordinator synthesis.
- Appended below in this file: Art Director, Market & Trends, Monetization (full texts, EN + FA as delivered).
- Originals: `~/workspace/agents/814473f2-87ce-497f-9cb3-d53b190cb123/subagent-output/` — Art `ab9b34bf-…-report-81e5e23c1f66.txt`, Market `f98cd3c5-…-report-39a1192c36bc.txt`, Designer `8f729f9f-…-report-ecb4fa67c726.txt`, Tech `bcc2871e-…-report-0be9dfb04a6f.txt`, Monetization `1eac89b5-…-report-a8111f15cb3d.txt` and `~/workspace/zingplay/game-03-smash-lab-before-analysis-monetization.md`.

---

# نسخه فارسی هماهنگ‌کننده (خلاصه تصمیم‌ها — ترجمه بخش‌های کلیدی)

## رای نهایی: تایید مشروط (۵ از ۵ سینیور)

هر پنج سینیور رای «تایید مشروط» دادند: طراح بازی (فقط ضربه‌ای)، بازار (فقط به‌عنوان بازی ایرانی ابزارهای عجیب)، آرت (فقط فلت‌وکتور پررنگ با نگهبان‌های Pillowfort)، درآمد (بله، ولی ۸۸–۹۲٪ تبلیغات)، تکنیکال (فقط دوبعدی، هرگز سه‌بعدی، هرگز لانچ بازار).

## کانسپت یکپارچه (توصیه هماهنگ‌کننده)

**یک خط:** نقطه‌ی ضعف رو بزن، ببین کل برج می‌ریزه — با دمپایی و ماهیتابه و وردنه وسایل خونه‌ی ایرانی رو بشکن، ولی هیچ‌وقت استکان مامان‌بزرگ رو نشکن.

**فعل اصلی: فقط ضربه + فروپاشی اسکریپتی** — بدون توپ، بدون نشانه‌گیری، بدون موتور فیزیک. ۵۰ مرحله، ۵ منطقه (آشپزخانه، انباری، حیاط، پشت‌بام، آزمایشگاه بزرگ). ۴ ابزار: دمپایی (۱)، ماهیتابه (۶)، وردنه (۱۶)، پتک (۲۶). ۱۲ شیء شکستنی؛ ۲ شیء محافظت‌شده: استکان مامان‌بزرگ و میشی گربه. باخت = تمام‌شدن ضربه‌ها → تلاش دوباره رایگان. اسلوموشنِ ضربه آخر همیشه رایگان است؛ تبلیغ جایزه‌دار فقط تکرار و اشتراک آن را می‌فروشد. اقتصاد پایه: درآمد مرحله‌ها ۹٬۱۲۰، جمع رایگان ۱۳٬۲۷۰، کلکسیون ۱۳٬۹۵۰، شکاف ۶۸۰. حذف تبلیغات ۲۹٬۰۰۰ تومان؛ بسته‌های سکه ۸۰۰/۳٬۵۰۰/۸٬۰۰۰؛ پک قهرمان «دمپایی طلایی» ۶۹٬۰۰۰ تومان. لانچ فقط با لینک وب Pillowfort است — بدون بازار/مایکت، بدون IAP واقعی.

## مهم‌ترین اختلاف‌ها و تصمیم هماهنگ‌کننده

| اختلاف | تصمیم |
|---|---|
| فعل اصلی: ضربه‌ای (طراح) در برابر نشانه‌گیری-توپ با فیزیک (تکنیکال) | **ضربه‌ای** — قانون برند «یه لمس»، فیزیک Gemini غیرقابل‌اعتماد است (خود تکنیکال هم اعتراف می‌کند)، و راه‌حل اضطراری تکنیکال هم به اسکریپتی می‌رسد. تصمیم نهایی با کاربر. |
| اقتصاد: سه مدل متفاوت (شکاف ۶۸۰ / ۱٬۲۹۵ / ۱٬۷۲۵) | **مدل طراح** به‌عنوان پایه (با فعل ضربه‌ای جور است) + قوانین درآمد (بسته کوچک زیر شکاف، پرستیژ، چرخش تخفیف، دراپ ۲ هفته‌ای). سه مدل را هرگز با هم قاطی نکنید. |
| باخت و ادامه: تلاش رایگان (طراح) در برابر ادامه ۱۰۰ سکه‌ای (درآمد) | **تلاش دوباره رایگان + پرتاب اضافه با تبلیغ**؛ ادامه پولی نیست. دیوار پولی روی تلاش دوباره همان شکایت کاربران Royal Smash است. |
| اسلوموشن: رایگان (تکنیکال) در برابر تبلیغ جایزه‌دار (درآمد) | **هر دو:** خودِ اسلوموشن همیشه رایگان است؛ تبلیغ فقط تکرار و اشتراک آن را می‌فروشد. |
| منطقه‌ها / ابزارها / اشیاء / نماد | نام‌های طراح + رنگ‌های آرت؛ ۴ ابزار طراح؛ ۱۲ شیء طراح؛ نماد **میشی** (پروفسور موشک برای دراپ بعدی)؛ آیکون **گلدان در حال شکستن** (آرت). |
| توزیع: لانچ بازار یا لینک وب؟ | **فقط لینک وب.** اگر کاربر لانچ بازار را در هفته سوم بخواهد، رای به NO-GO برمی‌گردد. |

## تصمیم‌های لازم پیش از مرحله ۲ (برای کاربر)

۱. فعل اصلی: ضربه‌ای را تایید می‌کنید؟ ۲. لانچ با لینک وب قبول است؟ ۳. مدل اقتصادی طراح + قوانین درآمد؟ ۴. تلاش دوباره رایگان؟ ۵. منطقه‌ها/ابزارها/اشیاء/نماد/آیکون پیشنهادی؟ ۶. سماور فقط کهنه و خراب باشد؟ ۷. حذف تبلیغات ۲۹٬۰۰۰ تومان؟ ۸. پک دمپایی طلایی؟ ۹. تعهد دراپ ۲ هفته‌ای؟ ۱۰. ویدیوی چهارشنبه (دو برش بازار)؟ ۱۱. **مسدودکننده: بررسی زنده بازار/مایکت** (با مرورگر، سمت هماهنگ‌کننده اصلی) — اگر بازی فارسی خرابکاری ۵۰ هزار+ پیدا شد، رای به NO-GO برمی‌گردد. ۱۲. کارت تبلیغ متقابل در Bus Rush و Fix My Room؟

## چه چیزی این را به NO-GO تبدیل می‌کند

بازی فارسی خرابکاری ۵۰ هزار+ در بازار/مایکت؛ درخواست فیزیک سه‌بعدی یا لانچ بازار در هفته سوم؛ ناتوانی Pillowfort در فروپاشی اسکریپتی؛ لغزش به هفته چهارم/ژانویه؛ CTR ویدیوی چهارشنبه زیر ۲٪؛ حذف حالت باختِ تمام‌شدن ضربه؛ آپدیت ابزار/اسلوموشن/ایرانی از طرف سایفر/تریپل‌دات/فلو.

---

## BLOCKER D15 — Live Bazaar/Myket check — RESOLVED (2026-12-06 ~12:56)

Browser task (device browser, 12:52–12:56 Tehran, ~3 min): 14 live searches (7 terms × 2 stores: «خراب کردن», «شکستن», «تخریب», «اسمش», «آزمایشگاه», «فیزیک», "Royal Smash") + detail pages opened for figures. Nothing installed or bought; no sign-in needed. Bazaar detail pages loaded fine this time (the previous «دریافت اطلاعات برنامه با مشکل مواجه شد» error did NOT recur).

**Verdict: NO Persian-language smash / destruction game at 50,000+ installs on Cafe Bazaar or Myket.** No Persian-made or Persian-language smash game found at ANY scale in any of the 14 searches.

Genre demand is proven in Iran — all by foreign games:
- Bazaar: Smash Hit 3,700,000 installs (4.7★, 22,313 ratings), Solar Smash 1,400,000 (4.6★), Melon Smash 210,000 (3.7★).
- Myket: Smash Hit 4,000,000 downloads (4.6★), Solar Smash 3,000,000 (4.6★), City Smash: Sandbox Simulator 700,000 (4.5★), Destroy Buildings – Tear Down 60,000 (3.4★, only 50 reviews).

**Royal Smash itself (Cypher Games): on Myket at only 4,000 downloads, 4.8★, 46 reviews** (myket.ir/app/com.cyphergames.royalsmash, v1.23.1149, updated 1405/09/12, 357 MB, Persian subtitle «بکوب سلطنتی! – پازل فیزیک»). NOT in Bazaar's top 24 results for "Royal Smash". So the exact concept is present in Iran but has NOT scaled there.

**Market senior's CONDITIONAL GO stands.** Blocker D15 closed.
