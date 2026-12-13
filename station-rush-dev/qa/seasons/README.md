# Seasons / Weather / Calendar Themes + Addressable Packs + Event Skins

Owner orders 2026-12-13. Master prompt: master-prompt.md.

## Calendar logic (src/seasons.ts, arithmetic Jalali, no network)
- Season from Jalali month; deterministic daily weather (seeded by date):
  winter snow 59/90 days (measured), spring rain/sunny, summer sunny,
  autumn rain/cloudy. Same date = same weather for all players.
- Festival windows: Yalda 23-30 Azar (week before/of Shab-e Yalda),
  Chaharshanbe Suri = last Tuesday of Esfand, window [suri-6, suri]
  (1404: 26 Esfand = Tue 2026-03-17), Nowruz 1-13 Farvardin.
- Themes: Yalda longest-night indigo + fanoos lanterns + pomegranates +
  snow; Suri dusk + fire bowls + rising sparks; Nowruz spring morning +
  haft-sin table (sabzeh/eggs/mirror/candles) + blossom petals + bunting.
  Sunny = sun disc/rays (bigger in summer); rain/snow = 110 pooled points
  (shares 140 cap), reduced-motion freezes weather/flames.
- QA override: ?season=snow|rain|sunny|cloudy|yalda|suri|nowruz|winter|...
  or window.game.setSeasonTheme(name|'auto'); window.game.seasonDebug().
- Tests: qa/seasons/test-dates.mjs 17 PASS (anchors 2025-03-21=1 Farvardin
  1404, 2025-12-21=30 Azar; Suri Tuesday; windows; determinism).

## Addressable theme packs (src/themePacks.ts) — NOT baked into APK
Manifest: {manifestVersion, generatedAt, packs:[{id, version, window,
festival, url, size, sha256, assets[]}]}. Pack file = ThemePackConfig JSON
{weather, skyColor, skyLerp, sunIntensity, props, labelFa/En, skins[]}.
Registry keyed by theme id; lazy download on demand; size+SHA-256 verify;
atomic swap (stage->verify->commit), previous kept; corrupt/failed update
rolls back to installed version; explicit rollback(id); offline fallback =
bundled BASE_THEME. Progress hook onProgress(id, received, total) ->
window.game.themePacks.progress(). Storage: localStorage registry (web);
PackStorage interface for Capacitor Filesystem/Preferences on native.
Game API: window.game.themePacks.{check,download,updateAll,rollback,
installed,progress}; download applies pack to scene immediately.
Tests: qa/seasons/test-packs.mjs 10 PASS (download Yalda v1, update v2,
corrupt rejected + keeps v2, explicit rollback v1, registry persisted,
offline base fallback). Mock packs: public/themes/ (QA, ?themes=themes/manifest.json).

## Hosting (owner ParsPack Alborz host) — upload-ready, NOT uploaded
Game default manifest URL:
https://alborzsarmaayesh.com/busstation/themes/manifest.json
(?themes=<url> overrides for QA; unreachable -> bundled base theme.)
Upload folder: qa/seasons/host-upload/busstation/themes/
  manifest.json
  packs/yalda/1/pack.json  packs/suri/1/pack.json
  packs/nowruz/1/pack.json packs/winter/1/pack.json
Upload steps (owner/FTP, no credentials in agent scope):
1. In ParsPack panel / FTP, open the alborzsarmaayesh.com document root.
2. Create folder busstation/themes/ (sibling of site files, do not touch site).
3. Upload CONTENTS of qa/seasons/host-upload/busstation/themes/ into it,
   preserving packs/<id>/<version>/ structure.
4. Verify https://alborzsarmaayesh.com/busstation/themes/manifest.json
   returns JSON and one pack URL returns its JSON.
5. New version: upload packs/<id>/<newVersion>/pack.json, then update
   manifest.json (version/size/sha256) LAST (atomic for clients).
Regenerate packs+manifest: node qa/seasons/make-mock-packs.mjs, then refresh
host-upload copies (script in git history / README of this front).

## Event skins (src/eventSkins.ts) — PRICES PROPOSALS, owner approval pending
Roof rule kept: side livery pattern + trim + exit effect only.
| skin | event | rarity | coin price* | pass tier* | pattern |
|---|---|---|---|---|---|
| انار یلدا Yalda Pomegranate | Yalda | rare | 4,000 | - | pomegranate |
| فانوس یلدا Yalda Fanoos | Yalda | legendary | 55,000 | 5 | fanoos |
| آتش سوری Suri Fire | Suri | epic | 18,000 | 4 | surifire |
| هفت‌سین Haft-Sin | Nowruz | epic | 22,000 | 5 | haftsin |
| شکوفه بهار Spring Blossom | Nowruz | rare | 3,500 | - | blossom |
| برف زمستان Winter Snow | winter | rare | 3,000 | - | snowflake |
| خورشید تابستان Summer Sun | summer | epic | 14,000 | 3 | sunburst |
*Proposal only, inside existing bands (rare 1-5k/epic 9-26k/legendary
40-85k). No real-money SKUs invented.
Availability: limited-time, festival skins only in festival window,
seasonal in season; owned forever. Collection UI shows event skins only
when available or owned. Skins listed in theme pack config (skins[]) and
manifest assets (skin:<id>) — delivered with the addressable pack.
Preview sprites: public/assets/ui/skin-<event>.png (procedural placeholders,
art pass can replace). BUS_SKINS economy sink unchanged (11 skins).
