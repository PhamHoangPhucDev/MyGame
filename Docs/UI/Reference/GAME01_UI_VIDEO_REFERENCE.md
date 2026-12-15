# GAME01 — UI Video Reference

**Status: this is the UI direction for GAME01 from 2026-10-27 on.** Where it conflicts with the earlier kit in `Docs/UI` (README_UI_KIT.md, boards B01–B12, mockups P01–P30 / L01–L30), this reference wins. The old kit stays useful as a sprite source and for screens the videos don't show.

Source: `video_2026-10-19_14-36-38 (4).zip` (30 MP4 clips from Telegram). All clips are TikTok devlogs by **@baredevs** for a top-down 2D pixel action RPG (heroine "Eva", white hair). We copy the **UI style and layout**, not that game's characters, names, icons or art.

Key frames: [`frames/`](frames/). Frame names say what they show.

---

## 1. What the clips are

- All 30 files are 576×1024 portrait video (TikTok format), 11–88 s each. Frames were pulled every 0.5 s (contact sheets every 1.5 s plus every scene change) and reviewed.
- The game itself is **landscape 16:9** (PC, mouse + keyboard: LMB, Shift, keys 1–4 R V C Z F, F1–F5, ESC). Most clips are a centre crop of the landscape screen, so the hotbar is cut off at both sides. V15 shows the whole 16:9 screen letterboxed — use it as the master layout (`frames/01_landscape_full_hud.jpg`).
- **Ignore the TikTok overlays.** The big white/yellow bold words in the middle of the screen ("FEATURE", "GATHERING"…), the TikTok logo, comment-reply stickers (V03) and the profile page (V29) are video editing, not game UI.
- V21 could not be decoded in the in-app browser (two tries; its codec reads as standard H.264). It was **not reviewed**. The other 29 were.

## 2. Each video

| # | Length | What it shows (UI-relevant) |
|---|---|---|
| V01 | 40 s | Fire meteor + freeze AoE skills. Many small enemy HP bars with a level number, orange burn damage numbers, telegraph rings. |
| V02 | 16 s | Weather (drizzle / rain / storm). Full hotbar with 10 skill icons, cyan EXP strip "5/30". |
| V03 | 68 s | Sprint speed update. Hotbar, target bar at top, white/yellow damage numbers, "xN HITS" combo. |
| V04 | 23 s | **Death + revive.** Red vignette, desaturated world, "You have died", two flat buttons "Closest Shrine" / "Town". Revive light beam. |
| V05 | 25 s | Character colour presets (no game UI). |
| V06 | 54 s | **Minimap**: square, top-right, thin maroon frame, red player dot, cyan zone label "North Exit". Quest/journal button bottom-right with "!" badge. Later: the cyan gauge fills 22/30 → 30/30 and turns white; faint objective line "Defeat 3 Owlbears". |
| V07 | 45 s | **HUD editing mode** (player can move HUD parts): portrait + HP 340/340 + EXP %, F1–F5 slots, BUFFS / DEBUFFS boxes (blue outline / red outline). Then the **skill tree** (Actives / Passives / Aspects tabs, list rows). **Aspect detail** panel: "SXP: 0/100", Refund (slate) and Save* (gold-green) buttons, gold cost line, green "SELECTED – Save to apply"; selected tiles get a light-blue outline. |
| V08 | 53 s | Resource gathering (fibres). Yellow harvest progress bar over the node, "Harvest Fox" prompt. |
| V09 | 24 s | **Damage Test panel**: dark bottom panel, "LIVE", big gold "DPS 552.9", DMG / TIME, RESET / PAUSE / PLAY buttons. Buff timers top-left. |
| V10 | 35 s | Mining a rock: yellow progress bar above the node, pickaxe icon. |
| V11 | 55 s | Two-player co-op; **boss bar** "CYCLOPS" full-width at the top; red AoE telegraph circles; buff icons above hotbar. |
| V12 | 31 s | **Treasure event**: event title (small gold caps) + objective line; listen-ring effect around the hero. |
| V13 | 57 s | **Ward event / waves**: "WARD AWAKENED" → "Remain inside the circle and defeat the waves", "2 REMAINING 00:50", "WAVE 1 CLEARED" (blue), "FINAL WAVE" (orange). Combo, damage numbers, total "802 DAMAGE". |
| V14 | 56 s | **Level-up**: "LEVEL UP Lv.5" (gold), "NEW SKILL UNLOCKED" + skill name, "NEW PASSIVE SKILL UNLOCKED", "WAYPOINT UNLOCKED Grasslands Shrine". Close-up of hero HUD. |
| V15 | 29 s | **Full landscape screen**: complete HUD + "NEW SUBQUEST ACTIVATED / Report to the Guild" + quest tracker on the right. Speech bubbles. |
| V16 | 11 s | Guild building art (empty hotbar only). |
| V17 | 67 s | **"Juice" devlog**: HP bar with white delayed-damage chunk, bar punch on hit, damage-number spring. Tiny code cards. |
| V18 | 61 s | **Tutorial**: tooltip cards "Primary Attack / Roll / Sprint" with gold key names, target bar "Goblin Lv.1", training dummy speech bubble "First, footwork..". |
| V19 | 24 s | Goblin camp entrance, hotbar (3 skills). |
| V20 | 88 s | New goblin enemies; target bar "Gob Archer Lv.8"; red aim line telegraph. |
| V21 | — | Not decoded (see §1). |
| V22 | 52 s | "Souls: 0" counter over a cauldron; elite tag "ELITE Cyclops Lv.8" in red over the enemy; big red AoE ring. Counter fills "Souls: 6 / 10" → "10 / 10" as enemies die. |
| V23 | 37 s | Town shops; "[E] Interact" prompt (gold key) next to NPC; cream speech bubble; shop sign art. |
| V24 | 36 s | Hotbar **cooldowns** (dark slot + number 4.3), tree fade when the hero walks behind it, editor footage. |
| V25 | 31 s | **Skill tree grid** (icon nodes with "?", "+", "1/25") and **Skill Preview / Skill Mastery** detail panel with a looping video preview. Active-slot gold outline on hotbar. |
| V26 | 40 s | Cyclops fight; enemy name + small HP bar over the enemy; "1,710" damage totals. |
| V27 | 39 s | **Farming mode**: "FARMING [ESC]" mode label (green, top-centre), "TILL LMB" / "WATER LMB" hints, dashed tile cursor, seed picker Q ◂ [slot] ▸ E "Wheat Seeds x4". |
| V28 | 52 s | **Housing / build mode**: left plum sidebar "SELECT ✕" with building cards, green grid ghost (valid) / red (invalid), "2.0x Speed" fast-forward indicator. Later: terrain/decoration lists in the same sidebar ("Small Oak x0", "Flower x7"). |
| V29 | 74 s | 1,000-follower thanks; crowd of enemies (no new UI). |
| V30 | 27 s | **Boss intro cutscene**: cinematic black bars, typewriter speech bubble, shaking big word "DIE", HUD hidden. |

## 3. Screens and HUD elements seen

**In-game HUD (always on)**
1. Hero block, top-left: face portrait (no frame, bust cut off at the bottom) · "Lv.20" under it · big "340 / 340" number above a thick red HP bar · thin EXP strip under HP with "EXP" in the middle and "0.00%" on the right.
2. Consumable row F1–F5 under the hero block: 5 small square slots, item count bottom-right, key label under each.
3. Secondary strip under that: light-cyan bar with "0/30" (souls / resource gauge).
4. BUFFS / DEBUFFS rows under the hero block: small square icons with a timer number.
5. Hotbar, bottom-centre: 9–10 square slots (keys 1 2 3 4 R V C Z F). Key letter under each slot.
6. Active buff/consumable icons: small slots floating just above the hotbar centre, timer top-right.
7. Minimap: top-right square (only in some areas), zone name inside top-right in cyan.
8. Quest tracker: right side, plain text, no panel: `[MAIN]` gold, `[SUB]` cyan, quest name white, highlighted words gold/cyan.
9. Journal/menu button: bottom-right, scroll icon with a white "!" badge.

**Target / world UI**
10. Target bar: enemy name + "Lv.N" centred at the very top, red bar under it (no frame, fills from left).
11. Boss bar: full-width dark band at the top, boss name in caps above, thick red fill, thin yellow second bar under it (stagger/poise).
12. Enemy labels: tiny "Satyr Lv.2" name over each enemy; small dark HP bar with red fill once damaged.
13. Elite tag: red "ELITE" + red name.
14. Damage numbers: big chunky numbers; white normal, yellow crit/big hits, orange burn, light blue for freeze. Fade-up and stack.
15. Combo counter: "x17 HITS" right of the hero, white with dark outline; becomes "802 DAMAGE" total when the combo ends.
16. Interact prompt: "[E] Interact" — key in gold, word in white, next to the NPC, no plate.
17. Harvest/mine progress: small yellow bar with dark track over the node.
18. Telegraphs: red filled circles / rings, red aim lines, orange rings.

**Banners (centre-top, text only)**
19. Event start: small gold caps title ("TREASURE EVENT", "WARD AWAKENED") + white objective line.
20. Wave tracker: "2 REMAINING   00:50"; results "WAVE 1 CLEARED" (light blue), "FINAL WAVE" (orange).
21. Level-up stack: skill icon → "LEVEL UP  Lv.5" (gold, larger) → "NEW SKILL UNLOCKED" (white caps, small) → skill name (white, mixed case).
22. Unlock lines: "WAYPOINT UNLOCKED" + place name; "NEW SUBQUEST ACTIVATED" + quest.
23. Mode label: "FARMING [ESC]" (green), with action hints "TILL LMB" (yellow) at the cursor.

**Panels / menus**
24. Tutorial tooltip card (bottom-left): dark navy, thin light border, title, divider line, body text with key names in gold brackets `[Shift]`.
25. NPC speech bubble: cream/white bubble with a tail, dark text, name label above ("Training Dummy"), typewriter text.
26. Death screen: red vignette + dim world, "You have died", two wide flat buttons (plum fill, thin light border; focused one gets a brighter border).
27. Skill tree (full screen): near-black slate background, title top-left "EVA SKILL TREE", tabs Actives / Passives / Aspects, nodes as rounded icon tiles, "Skill Points" top-right in gold, hint line "- Click to level. Drag to equip" in light blue.
28. Skill detail panel: "SKILL PREVIEW" / "SKILL MASTERY" header, icon or looping gameplay clip, then coloured sections (§5).
29. Damage Test panel: bottom docked, dark, "✕" close, stat line + 3 buttons (PLAY in green).
30. Build menu: left sidebar, plum, "SELECT ✕", category label, building cards with a picture and a name, scrollbar.
31. Cutscene: black letterbox bars top and bottom, HUD hidden.

## 4. Layout

### Landscape 16:9 (primary — the game is built for this)

```
┌──────────────────────────────────────────────────────────────┐
│[face] 115/115            Goblin Lv.1 (target)     ┌minimap┐ │
│ Lv.7 [████HP████]        ███████████              │  zone │ │
│      [EXP ──────  %]                              └───────┘ │
│ F1 F2 F3 F4 F5          NEW SUBQUEST ACTIVATED              │
│ [souls 0/30]            Report to the Guild    [MAIN] quest │
│ BUFFS / DEBUFFS                                [SUB]  quest │
│                                                             │
│                          (hero)   x6 HITS                   │
│                                                             │
│ ┌tutorial card┐            [buff][buff]                     │
│ └─────────────┘   [1][2][3][4][R][V][C][Z][F]          [!≡] │
└──────────────────────────────────────────────────────────────┘
```

- Hero block takes ~25% width, top-left, flush to a small margin (~2% of height).
- Hotbar is centred at the bottom, ~45% of width; slots ~1/18 of screen height.
- Everything else is text floating over the world. The centre of the screen stays empty.
- Boss fights swap the target bar for the full-width boss band at the top.

### Portrait 9:16 (GAME01 mobile profile)

The videos are not a phone UI; they are crops. For GAME01 portrait, keep the same elements and the same top-left / top-centre / bottom logic, but:
- Hero block top-left (portrait, HP number, HP, EXP, then consumables row under it) — as in `frames/02_hero_hud_portrait_hp_exp_consumables.jpg`.
- Target / boss bar across the top centre; banners under it.
- Minimap and menu buttons top-right.
- Hotbar: the videos have 9–10 slots in one row, which doesn't fit 288 px wide. Use the video slot *look* but keep GAME01's mobile layout (attack button + 5 skill slots on the bottom-right arc, joystick bottom-left) from the current kit. Key labels hidden on mobile.
- Tooltips/speech bubbles go full-width minus margins.

## 5. Colours (sampled from frames, approximate)

| Use | Hex (approx.) |
|---|---|
| HP fill | `#C8303C` red, darker band `#8A1E28` at the bottom |
| HP / bar track | `#1A1A22` near-black |
| Delayed-damage chunk | `#F0EEE6` white, then shrinks |
| EXP strip / souls gauge | `#BFE6EE` pale cyan on `#2A3A44` |
| Boss stagger bar | `#E8C83A` yellow |
| Harvest progress | `#D8B040` gold on `#2A2A2A` |
| Damage number normal | `#F4F4F0` white |
| Damage number big/crit, LEVEL UP, Skill Points, key names | `#F2D84A` gold-yellow |
| Burn damage / FINAL WAVE | `#F08A3A` orange |
| Freeze / WAVE CLEARED / hint text / [SUB] | `#8EC8F0` light blue / `#5ED0E0` cyan |
| Mode label "FARMING", status "Unlocked", PLAY button text | `#7ED67E` green |
| Elite tag, debuff outline | `#E04848` red |
| Text outline / shadow | `#141018` 1 px all round + 1 px drop |
| Menu background (skill tree, damage test) | `#1C1F26` slate, rows `#252A33`, borders `#4A5260` |
| Tutorial card | `#1E2230` with `#AEB6C8` 1 px border |
| Death buttons / build sidebar | plum `#4A3140`, card `#6A4048`, border `#B89AA0` |
| Empty hotbar slot outline | `#7A4A4A` muted maroon, transparent centre |
| Filled hotbar slot | dark `#20202A` with a lighter grey bevel `#5A5E6A` |
| Active (just cast) slot | `#F2D030` 2 px square outline |
| Speech bubble | `#F6EFE2` cream, dark border `#2A2228` |
| Skill icons | dark red/crimson painted icons (`#6E1A1E`–`#E0503A`) |

Overall: muted forest greens in the world; UI is **near-black + white text**, with **gold** for emphasis and **cyan/blue** for secondary info. No wood, no parchment.

## 6. Fonts and pixel style

- **Pixel font, mixed case, narrow.** Body text has lowercase with descenders ("Report to the Guild", "You have died"). It looks like the m5x7 / m6x11 family (single-pixel strokes), not Press Start 2P. Numbers use a heavier, wider pixel face (damage numbers, "340 / 340", "DPS 552.9").
- Banners and labels in caps with wide letter spacing ("NEW SKILL UNLOCKED", "2 REMAINING").
- All floating text: white with a 1 px dark outline (and sometimes a 1 px drop shadow). No backplates behind HUD text.
- Hard pixel edges, no anti-aliasing on UI art, no gradients on bars (flat fill + one darker bottom band).
- UI is drawn at the same pixel size as the world (low-res, chunky), so UI and world feel like one image.
- Icons are full-bleed inside the slot (the art fills the square), painted with a dark red palette.

## 7. Buttons, panels and bars

- **Panels** are flat: one dark fill, 1 px light border, small rounded corners (1–2 px cut), no bevel, no ornaments, no title ribbons. Headers are just text + a 1 px divider line.
- **Buttons**: flat rectangles, dark fill (slate or plum), 1 px light border, centred white text. Primary/positive = green text or green border (PLAY). Focus = brighter border. Close = plain "✕".
- **Tabs**: flat boxes; selected tab lighter fill + light top line; unselected darker.
- **Slots**: square, 1 px rounded corners. Empty = outline only (transparent). Filled = dark tile + icon full-bleed + grey bevel. Cooldown = darker overlay + white number (one decimal) top-right. Just used = gold outline flash. Counts bottom-right in white.
- **Skill-tree nodes**: rounded dark tile with a grey border, "?" top-right (info), "+" bottom-right (level up), "1/25" bottom.
- **Bars**: no frame. Track = near-black. Fill = flat colour. Text over or above the bar. HP bar is thick; EXP is thin with label inside. Boss bar = full-width band. Enemy bars = tiny, appear only after damage.

## 8. Animations and transitions

- **Clip fade**: scenes start/end with a short fade from/to black (~0.5 s).
- **Damage numbers**: pop in big (scale ~1.3 → 1), spring up, drift, fade; repeated hits stack upward.
- **HP bar "juice"** (V17): on hit, fill drops at once, a white chunk shows the lost part and then shrinks after a short delay; the bar does a small vertical punch (y scale 1.3, spring back).
- **Combo counter**: number ticks up per hit; on combo end it turns into "NNN DAMAGE" and fades.
- **Banners**: text fades/slides in at top-centre, holds 2–3 s, fades out. Level-up stack pops in with a sparkle over the skill icon.
- **Cooldowns**: dark overlay + counting-down number; slot flashes gold when cast.
- **Death**: red vignette pulses in, world desaturates/darkens, text and buttons fade in. Revive = light beam from above.
- **Speech**: typewriter text; emphasised words bigger and shaking ("DIE").
- **Cutscene**: black bars slide in top/bottom, HUD hides.
- **Build/farm mode**: grid ghost follows the cursor; green when valid, red when not. Fast-forward shows ">>" chevrons with "2.0x Speed".
- **Tree/roof fade**: world objects in front of the hero fade to semi-transparent (not UI, but keeps the hero visible).

## 9. Menu flow seen

- **Gameplay is HUD-only**; menus open over it and close with ✕ / ESC.
- Level up → banner (no popup, no pause). New skill → banner → skill tree later.
- Skill tree: tabs (Actives / Passives / Aspects) → click a node to level it, drag it to the hotbar to equip; selecting a node fills the right-side detail panel (Preview / Mastery).
- Quest: "NEW SUBQUEST ACTIVATED" banner → appears in the right-side tracker → journal button bottom-right.
- NPC: walk close → "[E] Interact" → speech bubble (typewriter) → shop/service.
- Modes (farming, building) replace part of the HUD: mode label top-centre with "[ESC]" to leave, action hints at the cursor, a sidebar for choices.
- Death → "You have died" → choose "Closest Shrine" or "Town" → fade → revive beam.
- Tutorials: a small card bottom-left per new action; no blocking popup.

## 10. Differences from the current GAME01 UI kit (`Docs/UI`, `Assets/Art/UI/Game01`)

| Area | Current kit | Video reference (follow this) |
|---|---|---|
| Overall look | Wood frames, gold trim, parchment, forest-green ribbons; bevel light top-left | Flat, near-black slate panels with 1 px light borders; most HUD has **no panel at all** |
| HUD text | On baked-alpha backplates | Floating text with 1 px dark outline, no plates |
| Font | Press Start 2P, 8 × integer, caps-heavy | Narrow mixed-case pixel font (m5x7/m6x11-like) for text; heavier pixel digits for numbers. Press Start 2P only if nothing else is available |
| Hero block | Framed portrait 38 + level badge + bar plate | Unframed face bust, level text under it, big "HP / max" number above a thick frameless bar, thin EXP strip with % |
| Bars | Framed, sliced, 9-slice borders | Frameless track + flat fill; white delayed-damage chunk; punch animation |
| Boss bar | Framed bar with ornaments | Full-width dark band at the top, name above, yellow stagger bar under |
| Skill slots | Round attack button + 38 px framed slots on an arc | Square slots with tiny rounded corners, full-bleed icon, number cooldown overlay, gold "cast" outline (keep the arc only for mobile) |
| Icons | Kit's own class icons | Full-bleed painted icons, dark-red family for skills |
| Popups (level complete, reward, level up) | Framed modal panels | Mostly banners at top-centre, no pause, no frame |
| Dialogue | Framed dialogue box with portrait | Cream speech bubble with a tail above the speaker, typewriter text |
| Tooltips / tutorial | Wood/char tooltip | Dark navy card with border, title + divider + body, keys in gold brackets |
| Menus (skill tree etc.) | Wood window with tabs and list rows | Full-screen slate, flat tabs, tile grid, right-side detail panel with coloured section headers |
| Colours | 40-colour wood/gold/parchment palette (B02) | Near-black + white, gold for emphasis, cyan/blue for info, green for go, red for danger/HP (§5). Keep the kit's HP red / EXP ideas, drop wood/parchment |
| Quest tracker | Framed panel under the hero | Plain text, right side, [MAIN]/[SUB] tags in gold/cyan |
| Minimap | Concept framed round/square | Small square, thin maroon border, red dot, cyan zone name |

What stays from the current kit:
- 1 UI px = 1 art px pixel grid, Point filter, PPU 16 rules, Canvas Scaler profiles (288×512 portrait / 640×360 landscape).
- Mobile controls (joystick, attack button, skill arc) — the videos have no touch UI.
- Sprite file pipeline, manifest and naming in `Docs/UI` (re-skin, don't restructure).
- Class kit icons until new skill icons are drawn.

## 11. Rules for future UI work (short)

1. Frameless HUD: text + flat bars over the world; panels only for menus, tooltips and the death screen.
2. Panels: near-black slate or plum, 1 px light border, tiny rounded corners, no ornaments.
3. Text: narrow pixel font, white with 1 px dark outline; gold = emphasis/keys/level-up, cyan = info/secondary, green = positive/mode, red = danger/elite, orange = burn/final.
4. Square slots, full-bleed icons, numeric cooldowns, gold cast flash.
5. Juice: delayed-damage chunk on bars, punch on hit, springy damage numbers, combo "xN HITS".
6. Feedback by banners at top-centre, not modal popups.
7. Landscape layout from `frames/01_landscape_full_hud.jpg`; portrait keeps GAME01's mobile controls.
8. Make it our own: no copying of the reference game's icons, portraits, names or text.

## Key frames

| File | Shows |
|---|---|
| `frames/01_landscape_full_hud.jpg` | Full 16:9 screen: hero block, consumables, quest banner, tracker, hotbar, menu button |
| `frames/02_hero_hud_portrait_hp_exp_consumables.jpg` | Hero block close-up |
| `frames/03_hotbar_cooldown_active_slot.jpg` | Hotbar, cooldown number, gold active outline, buff slot |
| `frames/04_event_objective_wave_timer_combo.jpg` | Event objective, wave count + timer, target bar, combo, damage numbers |
| `frames/05_boss_bar_top.jpg` | Boss band + stagger bar, hotbar with cooldowns |
| `frames/06_level_up_skill_unlock_banner.jpg` | Level-up banner stack |
| `frames/07_tutorial_tooltip.jpg` | Tutorial card, target bar, crit number |
| `frames/08_npc_speech_bubble.jpg` | Speech bubble + name label |
| `frames/09_minimap.jpg` | Minimap + journal button |
| `frames/10_death_screen.jpg` | Death screen |
| `frames/11_skill_tree_grid.jpg` | Skill tree nodes + tabs |
| `frames/12_skill_preview_panel.jpg` | Skill detail panel colours |
| `frames/13_skill_tree_list.jpg` | Skill tree list rows |
| `frames/14_damage_test_panel.jpg` | Bottom panel with buttons |
| `frames/15_build_menu_sidebar.jpg` | Build sidebar |
| `frames/16_farming_mode_hint.jpg` | Mode label + action hint + tile cursor |
| `frames/17_boss_intro_dialogue.jpg` | Cutscene bars + typewriter bubble |
