# Home map QA (2026-10-28): open issues for Cursor

Claude ran these in Play Mode by calling the game APIs directly (no real key input). The save was snapshotted before the run and restored after.

| Flow | Result |
|---|---|
| Farm: sow / water / grow / harvest (`HomeFarm`) | PASS |
| Eggs: chicken + duck pickup, re-lay timer (`FarmEgg`) | PASS |
| Build: place house, foundation, skip with coins, big house shows, rest (`BuildMode`, `Housing`) | PASS, with bug 1 below |
| Mailbox | NOT IMPLEMENTED (bug 2) |

## Bug 1: "XONG NGAY" does nothing right after placing (`Assets/Scripts/World/BuildMode.cs`)

- **Repro:** open build mode → pick NHA GO → place it (E / `TryPlace()`) → press the **XONG NGAY** button at once.
- **Expected:** the site finishes and the coins are spent.
- **Actual:** nothing happens and no message shows.
- **Cause:** `TryPlace()` ends with `_pick = -1;`. `Skip()` starts with `if (_pick < 0) return false;`, so the button only works after the player picks the card again.
- **Fix idea (any one):**
  - Keep `_pick` (or a `_lastSite` index) after placing.
  - Make `Skip()` target the site under the cursor or the only unfinished site.
  - Hide or disable the Skip button while `_pick < 0`.
  - Also show `WorldServices.Fail(..., "CHON CONG TRINH")` instead of failing silently.

Verified: after `FocusSlot("slot_house")`, `Skip()` returns true, coins go 40 → 20 and `Housing.HasHouse` becomes true.

## Bug 2: mailbox has no logic yet

- **State:** `HomeDistrict` creates the GameObject `Mailbox` (local 4.3, 1.1) with `SpriteRenderer` + `SpriteSorter` only. There is no `WorldInteractable`, no "DOC THU E" prompt, no letter data or window, and the sprite never switches to `HD_Mailbox_NewMail`.
- **To do:** implement the mailbox from `farm/FARM_LIVESTOCK_HANDOFF.md` §7. That covers the art, the window layout, the letter record, the three letter sources (daily gift, quest letters, events), a cap of 10 letters, the flag state and save.

## Not covered by this run

- Scaffold stage at 30–99 % build progress (the skip was used at 0 %).
- Real keyboard input (E/Q/R/ESC) and mobile touch for farm mode, build mode and egg pickup.
