# Difficulty wave v2 + auto-recovery removal (2026-12-12)
User: difficulty not felt/wavy in first 10; auto-recovery removal.
## Auto-recovery REMOVED
Stall 10s recovery + one-free-jam-rescue deleted (performAutoDeadlockRecovery
gone, onAutoRecovery callback + i18n strings gone). Jam = Out of Spots lose
panel: booster / rewarded recovery / green bay / restart. Negar perk:
recovery coin cost -50% (was 7s). Proof: jam L7 + 30s idle sim,
autoRecoveryCount=0, still gameover (qa/panels-redesign 7/7).
## Wave v2 parameters (grey bays = usable bays; mix/colours/target unchanged)
Tehran: L1-3 grey3 teach, L4 hard3, L5 relief3, L6 hard3, L7 hard2,
L8 hard2, L9 relief3, L10 finale2. (Was grey4 all, L10 grey3.)
Cities: pos1-2 grey4 breathe, pos3 medium3, pos4-5 hard3 (late4),
pos6 relief4, pos7-9 hard3 (late4), pos10 finale5.
Super-hard: L15/26 grey3, L34/39 grey4, L90 grey6.
## Measured (normal = careful + 15% decoy mistakes, RUNS=4 Tehran)
Tehran normal fail: L1 0 L2 0 L3 0 L4 25 L5 0 L6 0 L7 50 L8 25 L9 25
L10 0 -> avg 12.5% (target early 5-15), wave peaks/dips visible.
Careful wins: Tehran 10/10, L11, L15 (normal 50%), L20 (75%), L34, L50.
HONEST MISS: careful policy jams L70 (236-272/372) and L90 (204-252/548)
booster-free without rescue; finale levels may need booster/green-bay/ad
for some players. Full 90 careful sweep not run (harness ~1min/level-run
in SwiftShader); sampled only.
## Economy
Mix/target/colours unchanged -> income unchanged (152,730 total),
booster anchors unchanged (L8 100 / L34 380 / L90 890 class), rewards
exactness preserved by construction (passenger/bus counts untouched).
