# Bus-reset bug audit — result (2026-12-13)

Owner: «توی مراحل یهو ماشین‌ها ریست میشن».

## Eliminated with evidence
- No timer/interval reloads a level: only autosave `setInterval` (platform.ts:350,
  save-only). Visibility/appStateChange only pause/resume + persist
  (platform.ts:354, native/lifecycle.ts:55). Resize only renderer size + camera
  (stationScene handleResize). Daily/season check: none periodic. Pool reuse:
  passengers/particles only, buses never pooled. Save reload: boot only.
  Booster auto-trigger: none. Restart/retry: explicit buttons only.
- Headless owner-like play (70% matching / 30% random taps), levels
  1/8/15/26/34/50/60/90, per-step bus signature: ZERO illegal transitions
  (no parked/driving/gone→lot, no colour change, no boarded decrease).
  Only L90 lot-position moves = belt slide, by design.
- Stress L8: 60s idle sim + resize 412×915↔915×412 + visibility toggle:
  no reset events, screen stays playing, errors 0.

## Three real sudden-reset paths found & fixed (src/stationScene.ts)
1. **Theme/pack reload mid-level** — `setSeasonTheme` (:6181) and
   `downloadThemePack` (:6192) called `loadLevel(current, isPlaying)`, resetting
   every bus if a theme/pack landed during play. Now: never reload while
   playing; theme applies on next level load (weather particles already live).
2. **Recovery teleport** — `recoverFromOutOfSpots` (:4526) instantly teleported
   all parked buses back to the lot after lose-panel rescue: visually exactly
   "buses suddenly reset". Now they DRIVE back along a path (0.9s,
   `returnToLot` flag :92/:4563, path-end branch :5695).
3. **WebGL context loss** — only `preventDefault` on lost, no restored handler;
   GPU loss on ad return/memory pressure could leave a dead canvas / page kill.
   Added `webglcontextrestored` (:525): resize + camera + render same state,
   never reload.

## Regression (audit.mjs, this folder)
- Levels above: events 0 (except L90 belt), autoRecoveryCount=0, errors 0.
- THEME mid-play: sameBuses=true (ids/colours/passengers unchanged).
- RECOVERY: lose L15 → rescue click → 2 buses driving back immediately,
  after 3s sim parked=0, lot=19, screen=playing.
- L8 careful win: boarded 44/44, coinsDelta **+406** exact.
- tsc PASS, build PASS.

## Honest gap
Spontaneous reset without user action was NOT reproduced in code or sim; if it
still happens on the phone, it is most likely Android killing the WebView under
memory pressure (return = fresh boot). Next step then: persist mid-level
snapshot, or capture owner video of the exact moment.
