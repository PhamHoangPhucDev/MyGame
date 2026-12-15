# Level 1 manual test

Open this file only after the game window is in front. Click the window once before the first key. If a key types into this document, the game does not have focus.

## Start

1. Double-click `Builds/Level1_Playtest_Windows/Game01_Level1.exe`.
2. Confirm the menu reads GOBLIN CAMP, with PLAY, LEVEL SELECT, CONTINUE, SETTINGS, and EXIT.
3. Save a screenshot as `P7C7B_shots/01_menu.png`.
4. If the window is black or missing art, stop and keep `Player.log` from `%USERPROFILE%\AppData\LocalLow\DefaultCompany\My project\Player.log`.

Before the first victory, export the player save if the key exists:

`reg export "HKCU\Software\DefaultCompany\My project" player_prefs_before.reg`

The editor save is a different key. Do not delete either one.

## Keys

Click PLAY. Wait until the HUD shows L1 and WAVE 1/4. Then:

| Step | Do | Pass when |
| --- | --- | --- |
| F1 | Tap F1 | Class line or hotbar shows Aren |
| F2 | Tap F2 | Brom |
| F3 | Tap F3 | Lyra |
| F4 | Tap F4 | Selene |
| F5 | Tap F5 | Vex, and WASD still moves |
| Move | W A S D, one at a time | The hero leaves the spawn and can stop |
| R | Face a goblin and tap R | HP drops, a damage number appears |
| Space | Same with Space | Same as R |
| 1 to 5 | On Aren, then again after F2 | The matching skill starts only when it is allowed, then shows a cooldown |

Screenshot any key that does nothing while the window is focused: `P7C7B_shots/02_input_fail.png`.

## Victory

Stay on Aren. Fight with R and the number keys. Do not use a debug kill.

1. Clear Wave 1/4, 2/4, 3/4, and 4/4.
2. Screenshot the Level Complete panel: `03_victory.png`.
3. Note the button you get (Continue or Retry) and what the HUD does after it.
4. Confirm there is still one hero and the mobs from the old wave are gone.

## Death

Start Level 1 again. Walk into the goblins and do not attack.

1. Let them reduce the hero HP to zero.
2. Screenshot Game Over: `04_game_over.png`.
3. Click Retry.
4. Screenshot the new life: `05_retry.png`.
5. Pass when there is one hero, Wave 1/4, a full HP bar, and no second copy of the hotbar.

## Tree and aspects

1. Walk under the wider lobed tree on the right side of the path, about (4.70, 1.20). The leaves should fade and the trunk should stay solid. Screenshot `06_tree.png`.
2. Walk back out. The leaves should return.
3. Switch the window to a tall 9:16 size and a wide 16:9 size. Screenshot both if names collide with WAVE, the HP bar, or the skill bar.

## Stop

Quit with EXIT or Alt+F4. Copy `Player.log` next to the screenshots if anything threw an exception. Do not start Level 2 as part of this checklist.
