# Echoes Unbound — Trailer Shot List & Cut Script

Target length: ~28–32 seconds (tight portfolio capsule trailer). Framing: landscape 16:9 with the portrait gameplay pillarboxed (centered, side bars filled — see Pillarboxing section below). Music: TBD — cut points are marked so you can nudge them once you pick a track.

---

## Beat 1 — "Defend the land from Robots" (0:00–0:10, ~10s)

Open on action, not a logo. First frame should already have something moving/firing so the trailer doesn't feel like it's starting from a menu.

Shot list (quick cuts, ~1.5–2.5s each, 4–5 clips total):
1. Wide-ish view of a wave in progress on Level 1 — path full of Robots, 2–3 towers actively firing. This is your establishing shot.
2. Closer cut on one echo tower mid-attack (pick a visually distinct one — Emberwyrm or Beam read well on camera because of the projectile/beam effect).
3. A Shielder or Stun Robot doing its thing (shield popping, or a tower getting stunned) — shows enemy variety, not just "things that die in one hit."
4. Cut to Level 2 (different path/visual) for a beat, same energy — reinforces "2 levels," not just one loop.
5. Optional: a tight moment where lives dip and currency/kills recover it — a tiny bit of tension sells "defend" better than a clean stomp.

Text overlay: **"Defend the land from Robots"** — fade in over shot 1, fade out by shot 2 or 3 (don't let it sit on screen the whole beat; let the gameplay breathe once it's read).

---

## Beat 2 — "Collect Echoes to help" (0:10–0:18, ~8s)

1. A weakened Echo enemy (low health bar/visual) with the Catch button visible and pressed.
2. Catch success feedback (whatever animation/flash plays on a successful catch).
3. Cut to the Collection screen, scrolling/panning across a handful of entries — doesn't need to show the whole roster, just enough to read "there's a collection here."

Text overlay: **"Collect Echoes to help"** — in over shot 1, out by shot 2.

---

## Beat 3 — "Fuse Echoes" (0:18–0:25, ~7s)

1. Fusion screen — selecting two echoes to fuse.
2. The fusion result/animation moment (whatever visual plays when a fusion completes).
3. Quick payoff cut: the now-upgraded echo back in gameplay, attacking — this closes the loop (collect → fuse → stronger in battle) in one shot.

Text overlay: **"Fuse Echoes"** — in over shot 1, out by shot 2.

---

## Beat 4 — Title card (0:25–0:30, ~4–5s)

Cut to a clean card: game title/logo (if you have one) with **"Demo out now"** beneath it. Hold for a solid 2–3s — resist the urge to make this quick, it's the one frame people might screenshot or pause on.

Background: match the pillarbox treatment (same side-bar color/texture) so it doesn't feel like a different video was spliced on.

---

## Pillarboxing in DaVinci Resolve

1. New project / timeline at **1920×1080** (standard 16:9), even though your clips are portrait.
2. Drop a portrait clip on the timeline — it'll auto-fit height and leave empty bars on left/right. That's correct, don't stretch it to fill width.
3. For the side bars, two options (pick one and stay consistent for the whole trailer):
   - **Blurred pillarbox (recommended, easy)**: duplicate the clip on a track below the main one, scale it up until it fills the full 1920×1080 frame (cropping top/bottom off-screen), then add Gaussian blur (Color page or the Blur OpenFX) at a fairly heavy radius. The sharp portrait clip sits on top in the center; the blurred, zoomed copy fills the background. Reads as intentional, costs nothing to make.
   - **Solid/branded bars**: flat color (or a simple background graphic) behind the centered clip. Cleaner but less forgiving if the color choice feels off — only do this if you've got a background color/texture you already like from the game's UI.
4. Keep this treatment identical across every clip so cuts don't jolt — set it up once as a timeline template (nested sequence or a saved Fusion/compound clip) and drop each new clip into the same template rather than rebuilding the blur/scale per shot.
5. Text overlays sit in the title-safe area over the centered gameplay, not in the side bars.

## Recording notes (before you cut anything)

- Record in the Windows build (or Editor Play mode) at native resolution, 60fps if your capture tool allows it — smoother motion reads better even cut down to 30fps for export.
- Clean HUD: no debug console, no cursor artifacts sitting mid-frame, no paused/menu state bleeding into a clip's first or last frame.
- Record each listed shot a little longer than you need (3–5s raw per planned 1.5–2.5s cut) so you have in/out room when trimming to the beat.
- Grab 2–3 takes of the "wave in progress" shots especially — that's the one most likely to need a second take for good enemy spacing/variety on screen.
- For the fusion and catch moments, trigger the action yourself mid-recording rather than hoping to catch it live — easier to get a clean take.

## Cut-point summary (for quick reference while editing)

| Time | Beat | Overlay text |
|---|---|---|
| 0:00 | Defend gameplay (Level 1 → Level 2) | "Defend the land from Robots" |
| 0:10 | Catch → Collection screen | "Collect Echoes to help" |
| 0:18 | Fusion screen → payoff | "Fuse Echoes" |
| 0:25 | Title card | "Demo out now" |

Once you've picked music, the main thing worth adjusting is nudging these cut points (especially the beat-1→beat-2 and beat-2→beat-3 transitions) onto a downbeat — everything above will still work as the shot order, just the exact second counts may shift by a beat or two.
