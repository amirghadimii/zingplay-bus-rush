# Bus Rush — ZingPlay Game 01 (Unity)

بازار اول: ایران (فارسی) | موتور: Unity 2022.3 LTS | صحنه‌ها با کد ساخته می‌شوند

## چطور بازش کنی (Antigravity / Unity Hub روی ویندوز)
1. Unity Hub → New Project → 2D (یا 3D) → Unity 2022.3 LTS → اسم BusRush
2. پوشه `Assets/` این ریپو را جایگزین `Assets/` پروژه تازه کن.
3. در Unity: منوی بالا **ZingPlay > Build All Scenes**
4. دو صحنه ساخته می‌شود: `Assets/Scenes/MainMenu.unity` و `Assets/Scenes/Gameplay.unity`
5. صحنه Gameplay را باز کن → Play. مرحله ۱ باید بدون هیچ متن آموزشی قابل بازی باشد.
6. File > Build Settings → هر دو صحنه را اضافه کن → Android → Build APK.

## ساختار
- `Assets/Scripts/Core/` — GameManager, Bus, BusManager, Passenger, PassengerSpawner, LevelManager, CoinManager, Monetisation (stub)
- `Assets/Scripts/UI/` — UIManager (فارسی، وزیرمتن در T4 جای Arial می‌آید)
- `Assets/Scripts/Editor/SceneBuilder.cs` — **صحنه‌ساز.** همه آبجکت‌ها، اتوبوس‌ها، Canvas و HUD را با کد می‌سازد.
- `Assets/Scenes/` — خروجی SceneBuilder (در گیت کامیت می‌شود)

## قوانین
- صحنه را دستی در ادیتور درست نکن — فقط SceneBuilder را اصلاح کن، دوباره Build All Scenes بزن.
- تا Core Loop کار نکند، سراغ تبلیغ/IAP نرو (T4).
- هر تسک جدا، با QA-gate — دستور کامل در `antigravity-instruction.md`.

## معیار قبولی بازی ۰۱
- مرحله ۱ بدون آموزش متنی قابل بازی است، D1 تست داخلی بالای ۳۵٪، سشن بالای ۴ دقیقه، صفر کرش در ۵۰ مرحله، APK زیر ۸۰ مگ.
