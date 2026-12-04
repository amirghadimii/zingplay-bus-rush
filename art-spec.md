# ZingPlay Bus Rush — Art Spec v1.0

## Style
Flat vector, bold dark outline, chubby cute characters, big eyes, soft shadows.
Colors: Yellow #FFD60A, Violet #6C2BFF, Coral #FF4D6D, Cream #FFF8E6, Ink #14101F.
Font: Vazirmatn ExtraBold (FA titles), Nunito ExtraBold (EN). Never bake Persian text into images — text is real UI text in Unity.

## Sprite sheets (in Unity: Assets/Sprites/)
| File | Size | Slice | Contents |
|---|---|---|---|
| Buses.png | 2736x912 | 4 across, 1 row | Red 1, Blue 3, Green 7, Yellow 9 — smiling BRT buses |
| Passengers.png | 2736x912 | 8 across, 1 row | Student, shopper, old man, school kid, green-scarf woman, glasses man, red-hoodie boy, green-dress girl |
| UI/Icons.png | 1920x1280 | 4x3 grid | Coin, Heart, Gem, Star / Play, Settings, Shop, Gift / Trophy, Home, Pause, Sound |
| UI/AppIcon.png | 1600x1600 | 1 | Yellow bus + violet lightning Z on violet — official app icon |
| UI/MenuPreview.png | 1152x2048 | 1 | Main menu art reference (text in image is AI-garbled — do NOT copy it, use real Vazirmatn text) |
| UI/MenuPages.png | 1920x1280 | 1 | Menu pages reference: MainMenu / LevelSelect path / Shop |
| VipChest.png | 2736x912 | 4 across | VIP passenger (gold suit + sunglasses), treasure chest, gold coin, violet gem |
| Drivers.png | 1920x1280 | 4 across | 4 drivers: navy-cap man, violet-uniform woman, grey-beard old man, yellow-uniform woman (GDD §7: 10 drivers total, these 4 are the launch set) |
| UI/Background.png | 1152x2048 | 1 | Gameplay background: Tehran BRT station, road, sidewalk, buildings — no text, no people, no buses |
| UI/WinLose.png | 1920x1280 | 1 | Win panel (trophy + confetti) / Lose panel (sad bus) — buttons are empty, real Vazirmatn text in Unity |
| Buses2.png | 2736x912 | 4 across, 1 row | Violet, Orange, Pink, Teal buses — the other 4 of the 8 Collection buses (Buses.png has the first 4) |
| UI/MenuPanels.png | 2240x1120 | manual rects, NOT a grid | White card panel (left, tall), Yellow / Violet / Coral rounded buttons (top row), round Star button + Toggle ON (violet) + Toggle OFF (grey) + Coin badge (bottom row) — use as button/card backgrounds, never bake text into them |
| UI/MenuHero.png | 1920x1280 | 1 | MainMenu hero: big yellow BRT bus, happy passengers waving, coins + stars, cream background — place above the Play button on MainMenu |
| UI/LevelButtons.png | 2736x912 | 4 across, 1 row | Round level buttons: Yellow star (open), Violet star (current), Grey lock (locked), Coral check (completed) — LevelSelect buttons must use these sprites, with the Persian level number as real RTL text on top |

Import in Unity: Texture Type = Sprite (2D and UI), Sprite Mode = Multiple, slice by cell size (Buses/Passengers: 684x912 each; Icons: 480x426 each approx — verify in Sprite Editor).

## Menu pages (all built by code — SceneBuilder + SceneBuilderMenus)
1. **MainMenu** — logo ZingPlay, slogan «یه لمس، یه دنیا لذت», big «بزن بریم!» button, coins top, Collection/Shop/Settings bottom. Max 3 buttons.
2. **LevelSelect** — 50 round buttons on a winding path, locked = grey + 🔒, current = violet + bus.
3. **Collection** — 8 buses + 10 drivers, owned / price / select.
4. **Shop** — coins packs, remove-ads 49,000 T (Iran) / $2.99 (global), bus skins.
5. **Settings** — sound, music, language FA/EN, reset, version.
6. **Gameplay** — HUD: coins, lives ❤3, level, progress 0/8. Win panel «آفرین!», Lose panel «ای بابا! یه بار دیگه».
7. **DailyReward** — popup on first open each day, 100→500 coins over 7 days.

## Mechanics (complete)
Tap passenger → board matching-color bus (capacity 4) → bus departs → coins.
Wrong tap → -1 life (3 lives). Board target (8/12/16 by level) → Win + bonus.
Levels 1-10: 2 colors. 11-25: 3 colors + VIP (25 coins). 26-50: 4 colors + timer.
Spawn interval shrinks with level (1.6s → 0.7s floor). Daily reward + collection meta keep D30 up.

## Source art (this folder, .webp originals)
bus-sprite-sheet, passenger-sprite-sheet, ui-icon-sheet, menu-pages-preview, bus-rush-art-preview, bus-rush-icon.
PNG copies for Unity are in Assets/Sprites/ — those are the ones Antigravity uses.
