# Pro-player challenge (2026-12-12)
## Merged
Anti Phase2 headToHead solvability (212d79f) + late-city relief into local (b4386de). L70 careful WIN 372/372 (was jam).
## Tuning (grey bays only; economy/rewards untouched)
Peaks pos4/5/7/8/9: cities2-6 grey3->2, late grey4->3. Super-hard 15/26 grey3->2, 34/39 grey4->3, L90 grey6->7. Finale grey5 kept (grey4 jammed careful L60 52/300, L70 152/372).
## Measured (normal 15% mistakes, n=4/level, sampled peaks/relief/finale)
L8 25% L9 25% L15 25% L16 relief 0% L20 0% L26 50% L30 0% L34 25% L39 0% L40 0% L50 25% L80 50%. Careful WIN all sampled except L60/L90.
Relief clearly easier (L16 0% vs peaks 25-50%).
## HONEST GAPS
- L60 careful FAIL 64/300, L90 FAIL 212/548 (greedy 52/300, 260/548) booster-free in this harness; Anti claimed 90/90 with its harness — not reproduced. Jam is blocker-chain/bay pressure, grey7 didn't fix L90. Needs solver-grade policy or level mix fix; do not claim 90/90.
- Normal peaks 25-50%, below 40-70% target at several peaks; finale early cities 0%.
- Full 90 sweep n>=8 not run: harness ~80s/level under parallel load (SwiftShader); sampled 15 levels n=4.
- Pro 5% sweep not run separately.
- autoRecoveryCount=0 all runs. Rewards unchanged by construction (mix/target untouched); exact L8/L9/L10 check only in full-sweep mode, not re-run.
