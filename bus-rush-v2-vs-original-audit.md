# Bus Rush v2 vs Bus Fever Party (original) — Audit

**Date:** 2026-12-07. **Auditor:** Muse (coordinator) + web-research subagent.
**Original:** Bus Fever Party, Lumi Games, package `gridplus.busjam.carpuzzle`, Play 1.3.5 (27 Nov 2026), 10M+ installs, 3.81★ / 77,246 ratings (falling from 4.46★ in early Oct 2026).
**Our build (v2):** Pillowfort project https://labs.google.com/pillowfort/game/8e62f550-1795-4f0c-8101-7da0f9d0b828 — verified top-down layout, tap-bus loop, flat coin math (L1 win +220, wallet 840→1060), 90 levels, exact city names, MainMenu + Settings match the reference. User played L1–3 (840 coins, current level Tehran 4).

**Method:** web research only (Play listing, bus-fever.com walkthroughs of 32 levels, gamingroute, gamelith, pup10, iosgames, reviews). **Android emulator: NOT feasible on this VM** — no /dev/kvm, no CPU virtualization flags (svm/vmx absent), only ~500 MB RAM available, no emulator tooling, no binder/ashmem. The original was NOT played directly; everything below about the original comes from the cited web sources. Do not treat single-source items as certain — they are flagged.

**Sources:** play.google.com/store/apps/details?id=gridplus.busjam.carpuzzle · bus-fever.com · bus-fever.com/levels/ · gamingroute.com/bus-fever-party-level-34/ · gamelith.com/bus-fever-party-review-a-fun-puzzle-with-too-many-ads · pup10.com/review/bus-fever-party/ · iosgames.net/Bus-Fever-Party · apps.apple.com/ca/app/bus-fever-party/id6746743297

## What v2 got RIGHT (keep)

- Top-down 3-zone layout: passenger ring on top, waiting-bay row in the middle, bus lot with white arrows at the bottom. Matches the reference.
- Core verb is tap-the-bus (not tap-the-passenger). Matches the reference.
- Flat coin math, no combo system, no lives system. (The original also has no combo and no lives.)
- 90 levels with exact city names (Tehran, Isfahan, Shiraz, Tabriz, Kerman, Hormozgan, Gilan, Mazandaran, Baluchestan) — our content layer on top of the reference's structure.
- MainMenu + Settings (Music/Sound/Vibration + Restart) match the reference screenshots.
- Persian-first UI with English toggle (our market choice; the original ships 7–8 languages).

## Gap list — what the original has that v2 lacks or does worse

### CRITICAL — mechanics v2 gets wrong

**G1. Blocked movement is missing (the core puzzle).**
Original: a tapped bus drives out ONLY if the road along its white arrow is clear; if blocked it bumps/shakes and stays put. The whole puzzle is choosing the right ORDER to unblock the lot.
v2: every tapped bus always drives out and parks. There is no blocking, so there is no puzzle — only colour matching.
Fix in v3: implement blocking + bump/shake + dull thud + haptic. A bus whose arrow path crosses another vehicle cannot move.

**G2. Bus capacity is variable, not fixed at 4.**
Original: the number under a parked bus = passengers still to board. Observed values 4, 8, 12, 16, 20, 22, 24, 32, 36, 40. Long buses hold a bay much longer; small cars can be 4-seat.
v2: every bus holds exactly 4.
Fix in v3: capacity mix per level (4/8/12/16/20/40), countdown number under each parked bus, long-bus models for big capacities.

**G3. Win condition is "clear everything", not a target count.**
Original: win when every bus is off the lot / every passenger has boarded.
v2: win when a target count is reached (8 / 12 / 16). A level can be "won" with buses still jammed in the lot.
Fix in v3: win = all passengers boarded and all buses departed. The "target" of a level = the sum of its buses' capacities (see the v3 table).

**G4. No timer in the original — v2's timer is invented.**
Original: no source mentions any countdown; the game is "solved by order, not by speed".
v2: 75s/60s/40s/35s timer from Level 26.
Fix in v3: REMOVE the timer entirely.

**G5. Waiting bays are 1 VIP + 4 grey + 3 green "+", not 1 VIP + 7 grey.**
Original: row of up to 8 outlines — 1 orange VIP spot (left) + 4 grey regular spots (middle) + 3 green "+" extra spots (right). Green spots unlock one at a time for coins or a watched ad and RESET to the standard 4 on the next level. Some levels give 5 grey + 2 green instead.
v2: 1 VIP + 7 grey bays, all free, permanent.
Fix in v3: exact bay layout above; green spots are per-level purchases (coins/ad), reset each level.

**G6. Only the HEAD of the queue boards.**
Original: passengers stand in a winding ring/queue in colour blocks; only the passenger at the head of the queue boards, into a parked bus of the same colour.
v2: "passengers of the same colour walk from the ring and board" — no head-of-queue rule, no per-bus countdown.
Fix in v3: head-of-queue boarding + countdown number under each parked bus.

**G7. Level 1 lot is wrong (v2 deviation a).**
Original L1 (video): blue → yellow → red, 3 colours from the start.
v2 verified: 2 blue + 3 red buses, no yellow.
Fix in v3: L1 lot EXACTLY 1 blue, 2 red, 2 yellow (per the user's screenshots); tutorial order blue → yellow → red.

**G8. A regular bus sits in the VIP bay (v2 deviation b).**
Original: ONLY the VIP booster puts a bus in the VIP spot; every normal tap goes to a grey spot.
v2: a regular bus parked in the gold VIP bay.
Fix in v3: normal taps NEVER use the VIP bay; the VIP bay is only filled by the VIP booster. A regular bus in the VIP bay is a bug.

### MAJOR — level design

**G9. Colour ramp is far too slow.**
Original: L1 already has 3 colours (blue, yellow, red); L2 has 4 (purple, orange, pink, green); later levels show ~7 colours (L48), ~8 (L39), ~9 (L58, L205).
v2: 2 colours for L1–10, 3 for L11–25, 4 from L26.
Fix in v3: L1 = 3, L2 = 4, growing to 9 by L71+ (see v3 table).

**G10. Lot density is far too low.**
Original: ~30 buses at L25–26, ~40 at L34/L58, ~50 at L15/L48, ~55 at L106/L130. Even L15 is a dense ~50-vehicle jam.
v2: 5 buses at L1, growing by ~1 per level (old tap-passenger table: "max on screen" 4–8).
Fix in v3: 5 buses at L1 growing to 55 (see v3 table); spike levels 15/26/34/39 mirror the original's notorious spikes.

**G11. No boosters.**
Original: three round booster buttons at the bottom edge with count badges — VIP (unlocks L4), Arrange (L8), Jumble (L13). Each starts with 1 free charge; afterwards coins/ads. VIP: tap VIP, then tap any bus → it flies directly to the VIP spot, ignoring blockers. Arrange: reorders/sorts the passenger queue by colour. Jumble: reshuffles vehicle colours in the jam. (Arrange/Jumble exact effects: single source, not fully confirmed.)
v2: no boosters at all.
Fix in v3: all three boosters with the unlock levels above, 1 free charge each, then coins (VIP 80, Arrange 60, Jumble 60) or a rewarded ad.

**G12. No obstacles / special mechanics.**
Original, with first appearances: covered vehicles — beige colourless shells showing only the arrow, colour uncovers as the jam clears (L11); carrier trucks — big purple trucks with a number, mobile garages that unload more vehicles (L20); garages — purple frame + counter = buses still inside, next rolls out when the one in front leaves (L25, counts 1–4); dark/mystery buses — dark bus with white "?", colour hidden until surrounding buses clear (L25+); curved-arrow / switching buses — round arrow icon, change direction when another bus moves (L67); belt — row of small upright buses between two brick posts (L130); head-to-head pairs — two vehicles with arrows pointing at each other, neither can move; conveyor-belt levels (later, reported buggy).
v2: none of these exist.
Fix in v3: all of them, with the first-appearance levels above (belt adapted to L88/L90 since the original's is L130, beyond our 90 levels).

**G13. Difficulty labels and spikes.**
Original: levels labelled Easy / Medium / Hard / Super Hard; difficulty widely reported as inconsistent — L15 "literally 15 levels in, it just became impossible", L26, L34, L39 most cited; some Hard levels are quick. iOS 1.3.9 added "20 new super hard levels".
v2: E/M/H pattern with flame badges, no Super Hard label.
Fix in v3: Easy/Medium/Hard/Super Hard labels; spike levels 15/26/34/39/90 are Super Hard BY DESIGN (hard but provably solvable with the standard bays — the original is criticised for spikes that feel unsolvable; ours must not be).

### MAJOR — features / meta

**G14. No Fever Pass / seasonal events.**
Original (v1.3.9, Nov 2026): Fever Pass — paid pass unlocking rewards as you play; Thanksgiving event 20–30 Nov 2026; Halloween-themed loading screen.
v2: no pass, no events.
Fix in v3: Fever Pass (seasonal) + event loading screens.

**G15. No leaderboard.**
Original: leaderboard exists ("improved Leaderboard interactions" in v1.3.9); reviewers call the scoring system "unclear".
v2: none.
Fix in v3: weekly leaderboard by levels cleared (scoring defined in v3: 1 point per level cleared + bonus for Super Hard).

**G16. Daily rewards — v2's ladder is invented.**
Original: NOT verified from a reliable source. One Facebook reel summary of the map mentions buttons "Play, ADS Ad Free, Supplies, Spin, Check-In" and a progress bar — single video source only. No amounts or streak mechanics found anywhere.
v2: daily ladder 100/150/200/250/300/400/500 + day-7 chest.
Fix in v3: keep Daily Check-In + Spin wheel on the map screen (labelled as our design; amounts as in v2) — flagged as unverified in the original.

**G17. Collection (8 buses / 10 drivers) — NOT in the original.**
Original: no source mentions a bus/driver collection, skins, or customisation.
v2: 8 collectible buses + 10 drivers.
Decision for v3: KEEP as the ZingPlay meta layer (it does not conflict with the original's gameplay; it is our retention + sink system), clearly labelled as ours, with the rebalanced price ladder (see v3 economy). Parent/user to confirm.

**G18. Stars (1–3 per level) — NOT in the original.**
Original: no source describes a star rating per level.
v2: 1–3 stars per level.
Fix in v3: REMOVE stars. Win screen is "GREAT JOB!" + coins + confetti + celebrating character (as in the original). Decision item for the parent/user — stars can be re-added as our own layer if wanted.

**G19. Economy is far more generous than the original.**
Original: observed level-complete rewards 20 coins (L2) and 80 coins (L218 win screen); VIP use costs 80 coins or one watched ad; reviewers consistently say coin income falls behind booster costs.
v2: L1 win +220 (8×10 boarding + 2×40 departure + 60 win); free coins over 90 levels would be ~403,002 under v3 passenger counts vs the old design's 75,446.
Fix in v3: keep flat coins (+10/passenger, VIP +25, +40/departure) BUT cap the win reward at 300 from L26 and raise the collection sinks to match (bus ladder 0/0/5,000/10,000/20,000/30,000/45,000/60,000; drivers 0/0/2,000/5,000/10,000/15,000/20,000/25,000/30,000/40,000; 9 zone skins ×10,000). Computed balance: free 381,552 vs fixed sinks 407,000 (gap −25,448, −6.7% — collection ~94% free-earnable; booster charges + green spots close the rest). See build_table_v3.py.

**G20. Ads.**
Original: interstitials between levels; rewarded videos for extra spots, VIP use, doubled coins. From ~L100, players report a forced ad (60–90 s) after EVERY level, including on restart. Ads are the #1 complaint (crashes, no payout, no close button).
v2: Remove Ads option only; no ad system specified.
Fix in v3: interstitial after every 3rd level only (deliberately lighter than the original — a competitive advantage, not a gap), rewarded ads for green spots / VIP / doubled coins. Remove Ads option. NEVER copy the original's every-level forced ads.

### MINOR — graphics / design / feel

**G21. Juice and feedback missing.**
Original: buses drive out with white smoke trails; passengers walk from the ring into parked buses; full bus drives off; confetti explosion + celebrating cartoon character on the "GREAT JOB!" win screen; enhanced haptic feedback (v1.3.9); smooth level transitions.
v2: layout verified, but no smoke, no confetti win screen, no haptic, no bump animation confirmed.
Fix in v3: full juice list (see v3 graphics section) — smoke, confetti, haptics, coin fly-to-wallet, bay glow, queue-head marker, screen shake on jam.

**G22. No per-size vehicle models.**
Original: short/long buses, cars, vans, purple carrier trucks, limousines — distinct models per size/capacity.
v2: one bus model in different colours.
Fix in v3: distinct models per capacity (car 4, van 8, short bus 12, bus 16, long bus 20/24, double-long 40) + carrier truck + garage models.

**G23. No map screen with journey.**
Original: home/map screen with a city backdrop and a bridge; level progress shown as a bus marked with the level number + progress bar.
v2: LevelSelect grid with zone banners.
Fix in v3: map screen = a 9-city journey (Tehran → Baluchestan) with a bus marker at the current level + progress bar; zone banners keep the city names.

**G24. Impatient passenger cue.**
Original (user's screenshot): a passenger who waits too long shows a sad face.
v2 prompt mentions the sad face; it was NOT confirmed in verification.
Fix in v3: sad face after ~4 s waiting; the passenger leaves the ring (no penalty) if ignored much longer — keep the queue flowing.

## What the original does WORSE — do NOT copy

- **Ad overload** (top complaint): forced 60–90 s ads after every level from ~L100, ads crashing the game and resetting progress, rewarded ads that never pay out, ads with no close button. Our lighter ad plan (G20) is a deliberate advantage.
- **Paywall difficulty spikes**: L15/L26/L34/L39 feel unsolvable without boosters/ads; players ask the developer to prove L34 is solvable with standard bays. Our spikes must be hard but provably solvable.
- **Bugs**: conveyor levels that never end, frozen cars, covered cars not uncovering, levels repeating verbatim past ~L300.
- **Unclear scoring / economy**: coins minimal vs upgrade costs; passenger groups (12/20/36) not matching vehicle capacities (16/24/40) so buses strand — described as luck-dependent. Our v3 economy (G19) is explicit and computed.
- **Rating trend**: Play 4.46★ → 4.1★ → 3.81★ (Oct → Dec 2026) while App Store holds 4.7★.

## Could NOT verify (do not invent)

- The original was not played (no emulator on this VM — see header). All original behaviour above is from web sources.
- Arrange / Jumble exact effects (single source each).
- Daily reward amounts / streaks, coin-pack contents, Fever Pass contents, leaderboard scoring.
- Star rating: no source describes one; treated as absent.
- Exact early-level bus counts beyond L1–L3 (video summaries only); colour-introduction schedule per band (colours are reshuffled every run, so no fixed per-band colour table exists in the original — only observed counts).
- L34 garage counters differ between sources (5 vs 4) — layouts changed between versions.
- "Bus Crowd" as an alternate name was NOT found; the verified alternate title is "Bus Fever: Car Jam Escape".
