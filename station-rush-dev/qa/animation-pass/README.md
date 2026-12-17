# Animation & Interactivity Pass — QA (2026-12-12)
Splash: hero bus drives in with suspension bounce, sunburst glow,
drifting clouds, skyline staggered pop, mini bus drives along loading
bar to real progress (verified left=100%), touch parallax, seamless
handoff/min-brand/warm-resume preserved.
Buttons: press squash + release overshoot (R5), shine sweep on hero/
primary, pulse only primary CTA (Play/Next/Retry), locked shake +
warning SFX, hit areas unchanged.
Home: hero tap = honk bounce + sparkle burst + bus_tap SFX (verified),
sky tap = star burst + sparkle (verified), Play pulse.
Map city cards float, shop/collection stagger pop-in + equipped glow,
HUD coin spin on earn, booster bob, driver chip blink.
Reduced-motion: animations off (media query), mute respected,
transform/opacity only, input never delayed.
Evidence: splash-412.png, home-412.png, map-412.png,
collection-412.png via qa/publish/qa.mjs. tsc 0, build passes.
