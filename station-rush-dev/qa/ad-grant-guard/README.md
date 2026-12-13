# Ad grant guard — phantom rewarded fix (2026-12-12)

User report: with VPN on, rewarded video did not show but coins were
granted; VPN off, ads work. Web layer grants only on `granted`;
native settled `granted` only from `AdShowListener.onRewarded` — so
the Tapsell SDK fired `onRewarded` without a visible ad (or behind a
failed/black screen) under VPN.

## Fix (`TapsellAdsPlugin.java`)

- `AdShowListener.onOpened` verified in SDK 2.3.3 AAR via javap
  (abstract class, concrete no-op methods: onOpened/onClosed/
  onRewarded/onError).
- Grant only if `onOpened` fired AND `now - openedAt >= 4000ms`
  (MIN_WATCH_MS; rewarded videos run far longer — conservative floor
  rejecting only phantom/instant callbacks).
- Rewarded-without-open or too-fast → settle `failed`, no grant,
  cache cleared by consumption, fresh ad warmed. Web toast shows
  «ویدیو در دسترس نیست» on non-grant (unchanged).
- Preloaded responseIds expire after 10 min (CACHE_TTL_MS,
  elapsedRealtime timestamps for rewarded + interstitial); stale
  cache discarded, fresh request instead — covers VPN/network change
  between preload and show.
- Interstitial: onOpened/closed/error logging only (no reward).
- Log.d tag `TapsellAds`: request/open/rewarded/closed/error +
  elapsed ms. No keys or zone ids logged.

## Scenario table (code inspection)

| Scenario | openedAt | watched | Result |
|---|---|---|---|
| onRewarded, never opened (VPN phantom) | 0 | -1 | failed, no grant |
| opened, onRewarded at 1s | set | 1000ms < 4000 | failed, no grant |
| opened, onRewarded at 20s (real watch) | set | 20000ms | granted |
| closed without reward | any | — | failed (unchanged) |
| show error | any | — | failed (unchanged) |
| preloaded cache 11 min old | — | — | discarded, fresh request |
| preloaded cache 2 min old | — | — | shown from cache |

Settle-once AtomicBoolean unchanged: a rejected phantom settles
`failed` first, so a later onClosed cannot re-settle.

Residual risk: if SDK fires onOpened + onRewarded >=4s later with
nothing visible, guard cannot detect it; logs will show the pattern
on device (adb logcat -s TapsellAds).
