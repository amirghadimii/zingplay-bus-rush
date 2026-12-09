# Fix My Room — UI Master Prompt + Cleaning-Mask Fix Spec
## ZingPlay Game 02 | Pillowfort project a5830261-ebc4-4d63-9d43-481c04782a54
## Date: 2026-12-06 | Source of truth: gdd-fix-my-room.md v1.0 (LOCKED 2026-12-06 ~01:26)
## Status: MASTER SPEC FIRST — build UI + spritepack from this, then send ONE conversational edit to Pillowfort. NEVER a new prompt (new prompt replaces the game).

---

## 0. What is broken (user report, 2026-12-06 13:48)
- Game is full of defects, worst in cleaning: tapping the dirt does NOT clean it.
- Cleaning mask must be PRECISE — tap location must match the dirt that fades.
- UI must be rebuilt by Muse and handed to Pillowfort, plus a spritepack.
- Previous audit defects still open: blank Collection thumbnails / Win preview, coin packs differ from GDD (Small 800 / 19,000T, Medium 3,500 / 49,000T, Large 8,000 / 89,000T), splash recreated instead of uploaded splash image, levels 3–50 + room reveals + 5-level chest untested.

## 0b. VERIFIED diagnosis (browser play-test, 2026-12-06 13:49–13:56, 3 full L1 replays + L2 brief, NO edit made)
- NO per-pixel mask, NO scrubbing: progress is ONE scalar per spot, driven by taps inside the pulsing yellow ring. Ring is LARGER than the irregular dirt patch — hit area is the ring, not the dirt.
- Taps do NOT erase at the tap point: whole patch fades uniformly; taps 1–2 on centre show NO visible change at all.
- Dirt and bar OUT OF SYNC: dirt gone while bar only ~40–70% full → 1–2 DEAD taps on visibly clean carpet, no feedback except the bar. Win screen then waits ~5s.
- Off-spot taps LEAK progress: 5 taps on clean carpet only → bar tip ~10–15%, dirt slightly fainter. Hit test is NOT a clean inside/outside gate.
- Star penalty ERRATIC + silent: 1 miss cost 1 star in round 2; 5 misses cost 2 stars in round 3 (lost at taps 1 and 3, none at 2/4/5, sometimes one tap late). L2: 3 misses cost 2 stars. No toast/shake/message for a miss.
- Progress bar MISLEADS: fills right-to-left, purple→yellow→orange→red gradient; light-lavender track looks almost full from the start. No tap counter; "1/1" is a spot count.
- L1 as built has ONLY 1 spot / 1 step (counter 1/1, never changes, no second spot) — GDD requires 2 spots × 3 taps = 6 taps. That is why coins are wrong: L1 3★ = +60 (step 5 + level 35 + star 20), GDD = 65 (2 steps × 5 + 35 + 20). Step +5 and star +20/+10/+0 are correct; the missing 5 coins are the missing second step.
- L2 as built: 1/3 steps, armchair, HAND pre-selected (not sponge). Same uniform fade, ~15–25% bar per on-spot tap, spot cleared after 4 on-spot taps, step advances 1/3→2/3 with +5 credited at once, ring moves to next spot. Tapping dirt SILENTLY switches tool Hand→Sponge (glove becomes sponge, no label).
- UI defects verified: (1) toolbar present in L1 (Hand/Sponge pre-selected/Wrench 🔒16/Brush 🔒6) — GDD: none in L1. (2) Win Before/After panel blank lavender box on all 3 wins. (3) Win Replay label clipped «ی تکرار». (4) Level-map room cards: NO thumbnail art, plain white cards, all 6 rooms. (5) Title Play regressed (مرحله ۷) → (مرحله ۲) after replaying L1 + leaving L2 at 2/3, while house progress still 6/50 — current-level pointer follows last-played, not furthest unlocked. (6) Title bottom menu row clipped by viewport (1920×945, buttons half-visible). (7) Sponge icon sits on dirt's south-east edge, overlapping the dirt. (8) Lock labels 🔒16/🔒6 unexplained; Brush stayed locked in L2. Splash/title art/cat/samovar/carpet DO render. State left: L2 unfinished 2/3, coins 885.

## 1. UI — Design system (LOCKED, from GDD §9 + §11)
- Canvas: Portrait 1080×1920, one hand, readable in dim light, no text tutorial.
- Background: cream #FFF8E6 (never pure white). Titles: purple. Primary button: Zing yellow #FFD60A, min height 56dp / 112px at 1080w, rounded corners 16px, max 2 words, dark text, soft shadow (black 20%, offset 8px down-right, oval-soft).
- Palette per room (hero colour owns 40% of room):
  - Living #C0392B carpet red, wall #FFF8E6 + beige #F5E6C8, floor wood #D9A679, teal cushions #2A9D8F, golden-hour light.
  - Kitchen mint tile #D8EFE6, copper #C67B3A + brass #E8A94A, tomato #E94F37.
  - Bedroom dusty rose #E8A0A8, lavender-grey wall #E6E0F0, purple #6C2BFF max 20% (pillow only).
  - Bathroom turquoise #2EC4B6, wall #EAF6F6, floor #CDEFF0, coral towels #FF7F6B.
  - Balcony brick-coral sunset #E4572E, brick wall #C96F4A, iron rail dark green #2F5D5A, peach sky flat bands #FFC98B (FLAT bands, NO gradient), plants #5A8F5A.
- Style: flat vector, outline 5–6px rounded, rounded joins, corner radius 12–16px, NO sharp 90° corners except room frame, NO gradients, NO 3D, NO photorealism, warm medium saturation (15% less than Bus Rush), flat fill + max 1 pattern per item (ONLY carpet has pattern), slight ¾ top-down view, floor band 35% bottom, one warm light source top-left, radial halo 35% opacity, soft oval shadow black 20% offset 8px down-right.
- Font: Vazirmatn ExtraBold titles / Medium body (Persian), Nunito ExtraBold (English). ALL numbers Persian (۱۲۳). NO Persian text baked into images — all text is real UI text. RTL.
- Mishi the cat: orange-cream, big round eyes, max 180px, bottom corner, IDLE only while repairing (gentle breathing), 4 poses: asleep on carpet, sitting, one eye open (reward moment), jumping (room complete). Tappable in MainMenu only (purr + heart pop). No dialogue, no text on cat.

## 2. UI — Layout, page by page (GDD §11, max 3 primary buttons + Home per page)
- MainMenu: top 30% ZingPlay logo + slogan «یه لمس، یه دنیا لذت», middle 45% hero Living room golden hour (clean shining carpet centre, Mishi asleep on it, samovar steaming behind, sun ray top-left), bottom 25% big yellow PLAY «بزن بریم!» + level dots. Top bar: coins (coin icon + Persian number). Buttons: Play, Collection, Shop, Settings. Hero carpet is ALREADY clean/shining — MainMenu sells the AFTER.
- LevelSelect: 50 round buttons on a path through 5 rooms, each room in its hero colour, header per room with name + room stars. Locked = grey + lock icon, current = purple, completed = tick + stars. One button per level, Back.
- Collection: TWO separate tabs, never merged — (A) «خونه‌ی من» 5 rooms, repaired items in place + grey silhouette of unfinished + earned wallpapers; (B) Shop decor 20 items with price / owned / level-lock. NO blank thumbnails: every slot shows either the item art or its grey silhouette, never an empty box.
- Shop: Small coin pack FIRST visible (800 coins / 19,000 T), Medium 3,500 / 49,000 T, Large 8,000 / 89,000 T, Remove Ads 29,000 T, Golden Tool Set 29,000 T, HERO card largest: Iranian Heritage Room Pack 69,000 T (Tabriz carpet + coal samovar + old fridge + 1,000 coins, NOT buyable with coins), 8 tool skins, Daily Special 100 coins, Daily Rotation 50% off. Buy / Back.
- Settings: sound, music, language FA/EN, reset progress (with confirm), version, about. Auto-save, Home.
- Gameplay HUD (top to bottom): coins top-right, «سطح ۱۲» top-centre, progress (item x/y + step dots, NO numbers/words in L1 — only 2 small dots), LIVE stars (3 stars that dim the instant a wrong-tool tap happens or tap budget is passed), toolbar BOTTOM with only unlocked tools (locked tools NOT shown at all — not grey, not locked), Pause + Home. L1: NO toolbar, NO buttons, NO text — sponge pre-selected in hand.
- Win: «آفرین! 🎉» + Before/After reveal + coin reward + stars WITH reason if a star was lost (e.g. «۱ ابزار اشتباه» or «۴ ضربه‌ی اضافه») + Double Coins (rewarded ad on reveal screen). Buttons: Next Level, Home.
- Lose: DOES NOT EXIST. No lose screen, no fail state, ever.
- DailyReward: popup first time each day, 7-day ladder 75/100/125/150/200/250/300+room chest, missing a day PAUSES the ladder (never resets). Claim button.
- Chest: popup every 5 levels (L5, L10… L50): +75 coins + 25% furniture (cheapest unowned decor ≤600 coins, never prestige). Claim.
- RoomComplete: «تمیز شد!» + 200 coins + room wallpaper + Before/After card + Share button. Share / Continue.
- All coin amounts EXACT per GDD §8: step +5, win 30 + 5×level, 3★ +20 / 2★ +10 / 1★ +0. L1 base 45, 3★ 65. L10 base 100. L25 base 200. L50 base 360.

## 3. Cleaning mask — PRECISE spec (the core fix)
This is the defect. Implement exactly this, no approximations.

### 3.1 Single source of truth
- Every dirt/damage spot is ONE record: `{ spotId, centerX%, centerY%, radius% , requiredTaps, toolId }`, in % of the ITEM's own bounding box (not % of screen, not % of room).
- The VISIBLE dirt and the HIT MASK are drawn from the SAME record, in the SAME coordinate space. The dirt overlay image and the mask share the item's transform (position, scale, rotation). If the item scales for a phone width, dirt + mask scale together — never re-compute one without the other.
- Dirt is a SEPARATE overlay layer on top of the clean base item (base + 1 shared damage overlay, per GDD §13.2). Never bake dirt into the base image. Never redraw the item per state.

### 3.2 Hit test (per tap)
1. Convert tap from screen px → item-local % (divide by item box, after its transform).
2. Find the CURRENT active spot only (spots are sequential in L1–L25; from L26 locked spots do not accept taps). Inactive / already-cleaned / locked spots accept NOTHING.
3. Tap counts ONLY if: distance(tap, activeSpotCentre) ≤ activeSpotRadius AND selected tool == spot.toolId.
4. Tap OUTSIDE the radius (even 1px outside, even on clean carpet, even on another part of the same item): NO progress, NO dirt fade, NO step advance. It DOES count as 1 extra tap toward the star budget (budget = required taps + 3). Feedback: short shake only. It is NOT a wrong-tool tap (no star penalty beyond budget).
5. Tap INSIDE radius with WRONG tool: NO progress, wrongToolTaps +1, short shake + correct tool pulses. Star cap: 1 wrong tap = max 2★, 2+ = max 1★.
6. Tap INSIDE radius with CORRECT tool: currentTaps +1 for that spot, dirt fades LOCALLY (see 3.3), +0 coins until the spot/step completes, then +5 coins per completed step.

### 3.3 Local fade — what the eye must see
- Each correct tap erases a CIRCLE centred exactly on the tap point (brush radius = 60px at 1080w, i.e. ~5.5% of screen width), NOT the whole spot, NOT the whole item.
- Alpha inside that circle drops by 1/requiredTaps per tap (L1: 3 taps → −34% / −33% / −33%). After the final tap the circle + the whole spot reach 0% dirt.
- Colour returns left→right 40% → 100% over ≥0.3s per step (GDD §9.4: colour return is THE event, sparkle is decoration). Sequence per tap ≤0.25s animation, animations never queue — next tap registers immediately.
- Spot-complete (0.9s): dust puff out (0.2s) → colour return → crack heals / tilt returns to 0° with 8% overshoot (0.5s) → sparkle burst + shine sweep (0.7s) → shadow returns + scale pop 1.0→1.08→1.0 (0.9s). Coin flies to counter on step complete.
- The pulsing highlight marks ONLY the active spot, and its pulse ring has EXACTLY the spot radius — the ring the player sees IS the hit area. No invisible margin, no smaller visual than hitbox.

### 3.4 Level 1 — exact numbers (acceptance test)
- Scene: ONE Persian carpet, full-screen, + Mishi beside it. No buttons, no text, no toolbar.
- Tool: sponge pre-selected. Step 1: ONE spot, centre (38%, 42%) of carpet, radius 9% of carpet width, 3 taps. Step 2: ONE spot, centre (64%, 58%), radius 9%, 3 taps. Total 6 taps, budget 9.
- Pass: 3 taps exactly on spot 1 centre → spot 1 fully clean, step dots 1/2 → 2/2, +5 coins per step, win 35 + stars → 45 base / 65 with 3★.
- Fail cases that MUST NOT happen: tap on clean carpet cleans anything; tap 20px outside spot edge counts; first tap clears the whole spot; tap on spot 2 before spot 1 is done does anything; dirt fades somewhere other than where the finger touched.

### 3.5 Other levels (same rule, different numbers)
- L2 first tool choice: hand + sponge side by side, correct tool pulses BEFORE the player's first tap (L2-only teaching exception; from L3 correct tool pulses only after one wrong tap).
- From L11 decoys: 2–3 candidate spots, only 1 dirty — decoy looks clean vs dirty, never pulses like the dirty spot; tapping a decoy = extra tap toward budget, no star-tool penalty.
- From L26 sequential steps: next step's spot is locked until current step completes; tapping it = shake + guide, extra tap, NOT a wrong-tool tap.
- Tools unlock: hand L1, sponge L1, wrench L6, brush L16. Locked tools are HIDDEN from the toolbar.

## 4. Spritepack — what Muse builds (GDD §9.6: 69 sprites, shared-overlay rule)
- Rule: 1 base image + 1 shared damage overlay per item (dust / crack / stain / tear / cobweb / rust, re-tinted + re-scaled). NO unique redraw per damage state — if art breaks this rule, levels drop to 30 (locked GDD rule).
- IRANIAN HOME RULE (user, 2026-12-06 13:54 — first pack was too thin / not Iranian enough): an Iranian home is NOT one hero item in an empty room. EVERY room background must carry at least 3 Iranian identity anchors at once — e.g. Living: red carpet + copper samovar + taaghcheh mirror + orosi stained-glass light on the wall; Kitchen: haft-rang turquoise tile + copper tray/kettle + sofreh; Bedroom: termeh/jajim textiles + korsi + miniature frame; Bathroom: turquoise tile + copper bowl + geranium pot; Balcony: brick + clay pots + geranium + sunset. Silhouette-first: if you remove the pattern, the shape alone must still read Iranian (wasp-waist glass, samovar silhouette, arched orosi, korsi, taaghcheh arch).
- Pack v2 total: 8 sheets, 62 elements + 5 room backgrounds + splash (see `art-fix-my-room/spritepack/README.md` for the cell map).
- Pack contents (sheets, transparent PNG, flat vector, outline 5–6px rounded, no gradient):
  - `ui-icons-sheet.png` — 4×3 grid, 12 icons: coin, star, settings, play, pause, home, shop, level, lock, help, sound, gift. (No heart, no gem — no lives/gems in this game.)
  - `tools-sheet.png` — 4 tools: hand, sponge, wrench, brush (+ 2 skin variants each in the same sheet, second row).
  - `items-sheet.png` — 12 hero items, CLEAN base only: carpet (double border + centre medallion, max 9 motifs, red #C0392B / navy #1F2A5A / cream / gold), sofa, CRT TV, radio, fridge, samovar, stove, kettle+teapot (wasp-waist glass is the Iranian read), sewing machine, wall clock (Persian numerals), gas heater, lamp. Hero 600–720px wide, secondary 280–380px, nothing <180px short side, max 5 items visible per level.
  - `damage-overlays-sheet.png` — 6 shared overlays: dust, crack, stain, tear, cobweb, rust.
  - `mishi-sheet.png` — Mishi × 4 poses: asleep, sitting, one eye open, jumping. Max 180px in-game.
  - `effects-sheet.png` — dust puff, sparkle star, shine sweep, confetti, coin fly, paint wave, glue gold seal, steam puff, glow pulse.
  - Backgrounds (ALREADY EXIST, reuse — do NOT regenerate): `art-fix-my-room/media-generation-backgrounds-{living,kitchen,bedroom,bathroom,balcony}-*.png` (5 rooms, 1080×1920). Splash (EXISTS): `media-generation-splash-screen-fix-my-room-*.png` — Pillowfort MUST use this file as the splash, not recreate it.
  - App icon: Zing yellow #FFD60A + one giant copper samovar centre (68% of square) + white sparkle star top-right of chimney. No text.
- Every spritepack image: transparent background, item centred in its cell, cell labels OUTSIDE the art (in the spec text, not baked into the image).

## 5. Pillowfort edit — how to send it (skill: pillowfort_game_build)
- ONE conversational edit at a time, in the SAME project a5830261. NEVER a new prompt / new game idea (that replaces the game).
- Edit text = §3 (mask) first, then §1–2 (UI), then §4 (spritepack — list file names + say images are supplied separately; Pillowfort rejected .md uploads, so paste spec as TEXT).
- After the edit: play-verify L1 tap-by-tap (§3.4) + L2 tool choice + Collection thumbnails + Win preview + coin packs vs §2, and record what is still unverified (L3–50, room reveals, chest).

## 6. Acceptance (GDD §14, L1 only for this fix)
- [ ] AC-1 L1 with no text: new player finishes L1 by tapping only the pulsing spot, sponge pre-selected, no dead buttons.
- [ ] Tap exactly on spot centre → local circular fade at the tap point, 3 taps to clear.
- [ ] Tap outside spot radius → nothing fades, 1 extra tap counted toward budget.
- [ ] Tap with wrong tool → no progress, wrong-tool count +1, correct tool pulses.
- [ ] Win: 45 base / 65 with 3★, stars show the loss reason if any, Before/After shows the real carpet.
- [ ] Collection + Win preview thumbnails all load (no blank boxes).
- [ ] Shop coin packs read 800 / 3,500 / 8,000; Remove Ads 29,000 T; Heritage Pack 69,000 T hero.
- [ ] Splash = uploaded splash file, not a recreation.
