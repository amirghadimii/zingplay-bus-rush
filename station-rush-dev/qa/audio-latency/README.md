# Audio latency fix (2026-12-12) — QA 7/7
User: «صدای بازی دیر میاد».
Diagnosis: AudioContext + BGM/horn media created only on first gesture
(decode delay on first tap); playSfx awaited resume() when suspended;
UI click SFX fired on onclick (pointer-up); synth graph built per tap.
Fix (src/audio.ts, src/ui.ts, src/main.ts audioDebug):
- Context at boot, latencyHint 'interactive'; BGM + horn pool preloaded
  at boot (harness readyState 4 before any gesture).
- All 98 SFX variants pre-rendered to buffers during splash
  (OfflineAudioContext, sequential frame-yielded chunks;
  requestIdleCallback starved under render loop: measured 3/98).
- Playback = BufferSource.start(ctx.currentTime); schedule-then-resume,
  never await resume. Silent warm-up buffer on first gesture.
- Button press SFX on pointerdown; onclick duplicate click deduped 250ms.
Measured (qa.mjs, SwiftShader harness): buffers 98/98; tap->scheduled
max wall 1.3ms, internal max 0.2ms (target <50ms); baseLatency 10ms,
outputLatency 32ms in harness — device output path adds its own latency,
not measurable here. Press click scheduled before pointer release.
Mute/settings paths unchanged. tsc 0, build pass, 0 console/page errors.
