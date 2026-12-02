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
| Menu (0) | a room with the lights on | #FFFFFF · 0.60 | #4A5568 | none | — | — | [why] |
| 1 | [morning] | [#hex] · [1.10] | [#hex] | [#hex] · [0.000] | [1] · [6 m] | [baked] | [why] |
| 2 | [afternoon] | [#hex] · [0.95] | [#hex] | [#hex] · [0.004] | [2] · [5, 4 m] | [mixed] | [why] |
| 3 | [night fire] | [#hex] · [0.28] | [#hex] | [#hex] · [0.010] | [1] · [9 m] | [realtime] | [why] |
| 4 | [ice cavern] | [#hex] · [0.55] | [#hex] | [#hex] · [0.020] | [1] · [7 m] | [baked] | [why] |
| 5 | [the storm] | [#hex] · [0.50] | [#hex] | [#hex] · [0.030] | [1] · [12 m] | [realtime] | [why] |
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

1. **Which mode my sun and one lamp use, and what that costs me:** [answer]
2. **What my Animator Controller's parameter does, and why the swing is not in the script:** [answer]
3. **What allocated in my Update, and what the fix was:** [answer]
4. **My worst frame before the fix: what it was, what caused it, what it became:** [answer]
5. **What I cut, and why (Part D):** [one piece of polish left out on purpose, not one of Parts A–C, and the reason.]
## Credits

- Sound Effects — Kenney — [Kenney.nl](https://github.com/bscs25067-lang/CS464-A4-BSCS25067/blob/main/Kenney.nl) — CC0
- Music Sound Track — ZHRØ — [freesound.org](https://freesound.org/people/ZHR%C3%98/sounds/668879/) — Attribution 4.0