# CS464 Assignment 05 · Abdullah Saeed · BSCS25067
**Video (90–180 s):** [YouTube (unlisted) or Google Drive link]
<p>
<img src="Docs/level-1.png" width="320" alt="Level 1 in its own light">
<img src="Docs/level-4.png" width="320" alt="Level 4 in its own light">
<img src="Docs/build-framestats.png" width="240" alt="FrameStats on the HUD of a build">
</p>

## The lights

| Level | Mood | Sun · intensity | Ambient | Fog · density | Lamps · range | Lamp mode | Why |
|---|---|---|---|---|---|---|---|
| Menu (0) | a room with the lights on | `#FFFFFF` · 0.60 | `#4A5568` | none (`0.000`) | — | — | Neutral `#FFFFFF` key at `0.60` and cool slate `#4A5568` ambient keep menu backdrops flat and UI legible without glare or depth fog. |
| 1 | dawn | `#FFF0D4` · 1.10 | `#738FB2` | `#B8CEE6` · 0.000 | 1 · 7 m | baked | Peak `1.10` warm morning sun (`42°`, soft realtime shadows) and sky-blue `#738FB2` ambient keep onboarding clear with `0.000` fog; one `7 m` baked goal lamp (zero runtime light cost, Light Probes for movers) lights the exit while outer tree corners stay shaded. |
| 2 | dusk | `#FFB36B` · 0.92 | `#585E80` | `#C9A98D` · 0.005 | 2 · 6, 5 m | mixed | Low `18°` golden sun at `0.92` against `#585E80` twilight fill casts long platform shadows; `#C9A98D` fog at `0.005` (`90%` at `304 m`) softens far walls while two `Mixed` lamps (`6 m` goal, `5 m` patrol junction, baked shadows) bake bounce yet light the moving ball and patrolling AI. |
| 3 | midnight | `#4E6288` · 0.28 | `#1E263B` | `#0D121F` · 0.014 | 2 · 9, 6 m | realtime | Dimmest `0.28` moon (`3.9:1` below Level 1) and `#1E263B` ambient leave empty floor dark; `#0D121F` fog at `0.014` (`90%` at `109 m`) hides perimeter walls while two `Realtime` lamps (`9 m` Perlin-flickering goal fire with soft shadows, `6 m` unshadowed crusher lamp) pay per-pixel cost to light moving hazards. |
| 4 | glacier | `#B8EBFF` · 0.56 | `#365570` | `#132E42` · 0.022 | 2 · 8, 5 m | baked | Steep `65°` icy `#B8EBFF` sun at `0.56` and teal `#365570` ambient evoke a cold cavern; `#132E42` mist at `0.022` (`90%` at `69 m`) darkens far edges, and two `Baked` lamps (`8 m` goal, `5 m` mid-platform) with Light Probes light the rolling ball and door at zero runtime draw cost (lightmap memory only). |
| 5 | tempest | `#C2CCDB` · 0.48 | `#4B5563` | `#343B44` · 0.030 | 1 · 12 m | realtime | Overcast `#C2CCDB` sun at `0.48`, flat `#4B5563` storm fill, and thickest `#343B44` fog at `0.030` (`90%` at `51 m`) obscure distant hazards in gloom so one `12 m` `Realtime` beacon (Perlin surge, no extra shadow map) cuts through the storm to guide the player to the final exit. |
## The door

| | Value | Why |
|---|---|---|
| Clips · swing | [Door_Open, Door_Close reversed] · [0.6 s] · [92°] | |
| The curve | [an ease with a small overshoot: 68.7° at 0.15 s, peak 96.9° at 0.38 s] | |
| Close delay · range | [1.5 s] · [3 m] | |
| Blend · exit time | [0.08 s] · [at a clip's end only] | |
| Animation Events | [Door_Open 0.02 s door-open] · [Door_Close 0.58 s door-shut] | |
## The pickup

| Spin · bob | Phase across a row | Pooled | Why |
|---|---|---|---|
| [90° a second] · [0.12 m at 1.5 bobs a second] | [bobPhase 0, 1.1, 2.2 … (radians)] | [pooled, 12 prewarmed] | [why] |
## The frame, in a development build

| Reading | Before | After | Cause |
|---|---|---|---|
| Average frame | [ms] | [ms] | |
| Worst frame | [ms] | [ms] | [what made it] |
| Batches | [146] | [14] | [batching, shared materials] |
| GC Allocated In Frame | [B in a gameplay frame] | [0 B] | [the pool] |
## Answers

1. **Which mode my sun and one lamp use, and what that costs me:** My Directional sun uses Realtime mode with soft shadows because `LevelLighting` sets its colour and intensity in `Awake()` and `LevelIntro` ramps it from zero in `Start()`, whereas a Mixed sun would keep stale baked bounce during the sunrise. That costs cascaded shadow-map draws every frame. Conversely, Level 4's `8 m` goal lamp uses Baked mode with Light Probes: it costs zero runtime lighting or shadow passes, paying only lightmap memory and offline bake time.
2. **What my Animator Controller's parameter does, and why the swing is not in the script:** [answer]
3. **What allocated in my Update, and what the fix was:** [answer]
4. **My worst frame before the fix: what it was, what caused it, what it became:** [answer]
5. **What I cut, and why (Part D):** [one piece of polish left out on purpose, not one of Parts A–C, and the reason.]
## Credits

- Sound Effects — Kenney — [Kenney.nl](https://kenney.nl) — CC0
- Music Sound Track — ZHRØ — [freesound.org](https://freesound.org/people/ZHR%C3%98/sounds/668879/) — Attribution 4.0