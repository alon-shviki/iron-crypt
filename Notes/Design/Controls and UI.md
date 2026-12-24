# Controls and UI

## Desktop

| Action | Input |
|---|---|
| Move | `W` `A` `S` `D` |
| Look | mouse, up and down included (click the game once to capture it); `←` `→` turn |
| Fire | left click, `Space` or `Ctrl` |
| Weapon | `1` `2` `3` `4`, `Q` cycles |
| Reload | `R` |
| Pause | `P` or `Esc` (also when the mouse is released or the tab loses focus) |
| Full map | `Tab` |
| Mute | `M`, or Settings |

## Touch

Controls appear after the first touch (the page adds `body.touch`).

- **Left half of the screen:** a floating move stick, anchored where the thumb lands.
- **Right half:** drag to look, up and down too (vertical is 60% as sensitive, because thumbs drift).
- **FIRE button** bottom right; the thumb that holds it can keep dragging to aim.
- **⇄** cycles weapons, **❙❙** pauses, **MAP** opens the full map. Reload is automatic.

## HUD

Four corners, center kept clear for aiming. Text and bars are DOM (`Components/Hud.razor`); anything attached to the view is drawn in the framebuffer (`Renderer.Hud.cs`).

| Where | What |
|---|---|
| Top left | depth, current objective ("Find the blue key" → "Find the red key" → "Reach the exit"), score, kills out of the level's total, keys held |
| Top right | minimap, and under it the event feed (kills, pickups; last 4, 3.5 s each) |
| Bottom left | health and armor bars; at 25 health or less the screen edge pulses red |
| Bottom right | weapon, magazine / reserve, four weapon slots (hidden on touch, where ⇄ cycles) |
| Center | crosshair that opens with spread and recoil, hit marker (amber = hit, red = kill), red arc pointing at whoever hurt you, reload bar |
| Upper middle | big callouts only: keys, locked doors, new weapons, trickshots |

**Full map** (`Tab` / MAP): the level as explored so far. A cell counts as explored once it was in view or on the minimap. The game keeps running while it is open.

## Screens

- **Title:** logo drawn in code, Descend, Codex, Leaderboard, Settings, seed box (empty = random), best score, sign-in status, and a random enemy with the tip that beats it.
- **Codex:** Controls, Weapons, Enemies, Items, Tricks. Numbers come from the engine's own tables, so balance changes show up by themselves. Also reachable from Pause.
- **Settings:** sensitivity, invert vertical look, effects and music volume, mute, shake/flash off, frame rate. Saved in `localStorage["ic_settings"]`. Also reachable from Pause.
- **Paused:** frozen frame, run statistics, Resume / Codex / Settings / Abandon run. Audio is suspended too.
- **Level complete:** statistics for that level (time, kills, accuracy, headshot kills, tricks, score), run total, Descend. Fire (after a short delay) also continues, so a touch player does not need to find a button.
- **Game over:** what killed you, score, new-best badge, run statistics, whether the score reached the portal, best runs, New crypt / Retry seed / Leaderboard / Main menu.
- **Leaderboard:** top scores from the portal, with Try again when it cannot be reached. Back returns to the screen you came from.

Accuracy counts trigger pulls, not pellets: a shotgun blast that lands one pellet is a hit.

## Menus by keyboard

`↑` `↓` move between controls, `Enter` activates, `Esc` goes back. Opening a screen focuses its main button; the level-complete and game-over screens focus the heading instead, so a key still held from the fight cannot press anything.

## Small screens

Below 900 px the title enemy hides, below 640 px the HUD and panels compact, and under 480 px tall (a phone held sideways) panels go wide so the buttons stay in reach. The internal resolution follows the viewport aspect ratio ([[Tech/Renderer]]).

## Principles

- Nothing important depends on a keyboard: auto-reload, one-thumb weapon cycling, fire to continue.
- Losing focus never lets you die while away: it pauses.
- The cursor is captured only in play; every menu gives it back.
- Color is never the only signal: bars carry numbers, kills are also in the feed.
- `prefers-reduced-motion` stops the pulses and transitions.
