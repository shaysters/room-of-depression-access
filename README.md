# Room of Depression Access

Room of Depression Access is a mod that makes Room of Depression, by FirePillar2, playable without sight. It reads the menus, the story, the phone messages and the credits, describes the pictures, and lets you really play every chapter's small game from the keyboard, by sound and speech.

It speaks through NVDA, JAWS and other Windows screen readers, and falls back to Windows' built-in voices if no screen reader is running.

Please note: the game is about living with depression. It touches on suicide and grief. The game warns about its content when it starts, and the mod reads that warning to you.

- Join the Discord to chat, get help or report problems: <https://discord.gg/KNDXhztGGK>
- Support shaysters on Patreon: <https://patreon.com/ShayMods626>

The whole game can be played from start to finish. The mod is new, and so far it has mostly been tested by Claude in silent runs, so if something goes wrong, please say so on the Discord.

## Requirements

- Room of Depression for 64-bit Windows. On PC it's sold on Steam: <https://store.steampowered.com/app/2056340/>. The Mac version isn't supported.
- Or the free Steam demo, which has the first seven chapters. You'll find it on the same store page.
- An internet connection the first time you start the game with the mod.
- A screen reader such as NVDA or JAWS (optional; without one, the mod uses Windows' built-in speech).

## Installing

1. Close the game if it's running.
2. Download **RoomOfDepressionAccessInstaller.exe** from the [latest release](https://github.com/shaysters/room-of-depression-access/releases/latest).
3. Run it. It finds the game by itself, from Steam, the itch app, Epic, GOG, the Xbox app or another store, and also if you unpacked it in your Downloads, Desktop or Documents folder or in a folder called Games. If you have both the full game and the demo, each needs its own install. If it doesn't find your copy, use the Browse button next to the game folder and choose the folder that contains `Room of Depression.exe`.
4. Choose **Install**.
5. Start the game as usual. The first start takes longer and is silent for a while, because the mod loader, BepInEx, prepares its files once. It needs the internet for that. It took about 25 seconds on the PC it was tested on, and can take a few minutes on a slower one. Then you hear "Room of Depression Access", its version, and "Press h for help". Later starts are quick.

If the installer won't start and mentions `VCRUNTIME140.dll`, install the [Microsoft Visual C++ Redistributable (x64)](https://aka.ms/vs/17/release/vc_redist.x64.exe) and try again.

### Updating and uninstalling

Close the game, run the installer you already have, and choose **Update**. It always gets the newest version by itself, so you don't need to download it again. Your progress and the mod's settings stay as they are. To uninstall, run the installer and choose **Uninstall**.

### Installing by hand

If you'd rather not use the installer, download **RoomOfDepressionAccess.zip** from the same release and extract it into the game folder, the one that contains `Room of Depression.exe`. On a default Steam install that's:

```
C:\Program Files (x86)\Steam\steamapps\common\Room of Depression
```

The demo's folder is called `RoomOfDepressionDemo`.

The zip brings BepInEx 6, the mod loader the mod needs. To uninstall a manual install, delete these from the game folder: the folders `BepInEx` and `dotnet`, the files `winhttp.dll`, `doorstop_config.ini` and `.doorstop_version`, and the two files that start with `RoomOfDepressionAccess`.

The mod doesn't change any of the game's own files, and uninstalling it leaves your progress alone.

### Copies from other stores

The mod doesn't depend on Steam, so a Windows copy from another store should work the same. So far only the full game and the demo from Steam have been tested.

## Playing

The game has 20 short chapters. Most start with pictures and a few lines of story, then a small game, then a walk through a tunnel with notes on its walls.

- **Story:** each line is read as it appears. Enter goes on. Many lines are spoken by an actor in English or Japanese; the mod stays quiet for those, unless you turn on **Read lines that are already voiced**. If the game's sound volume is 0, or the voices speak another language than the text, the mod reads those lines by itself.
- **Pictures:** new pictures are described by themselves. v describes the picture again.
- **The chapter games:** h says what the keys do in the game you're in, and i says how it's going. The game waits while help or the mod's settings are open. You choose things from a list with the arrow keys, or move them by hand and follow the sounds.
- **Switching to another window:** the game stops until you come back.
- **Carrying things:** when you carry something, clicks come from the side it has to go to. They get higher when the place is above you and lower when it's below. Over the right place it stops by itself, and Enter puts it down.
- **The tunnels:** hold Up arrow to walk. The clicks get higher as you come closer to the light. A tone from the left or right means that a note or a picture hangs on that side. When one is beside you the mod says so, and Enter reads it. n reads the notes you've found once more.
- **Auto-walk:** g walks for you. It stops at each note and picture, and g goes on. Any arrow key, or g again, stops it.

Some chapters are hard or unfair on purpose, because that's what the story is about: thoughts get in your way, and some things can't be done right. The mod leaves that as it is, and tells you what happens. If a timed game is too fast, or you don't want to play one, see the settings.

## Keys

| Key | What it does |
|---|---|
| Arrow keys | Move through lists, carry things, walk. |
| Enter | Choose, pick up, put down, next line. |
| Escape | The game's settings, or back (the game's own key). |
| Backspace | Back, or put something back. |
| h | Help: what the keys do right here. |
| i | How the current game is going, or how far it is. |
| v | Describe the picture. |
| r | Repeat the last story line. |
| m | Open or close the mod's settings, with the sound glossary. |
| Number keys | Type digits, where a chapter asks for them. |
| c | Press the button that clears the thoughts away, in the typing chapters. |
| g | In tunnels: auto-walk, on or off. |
| n | In tunnels: read the notes you've found once more. |
| f | In tunnels: face the light, if the mouse turned you. The arrow keys do that by themselves, too. |
| s | Skip a sliding picture, once the game offers it. |
| Ctrl+k | Finish the current chapter's game, if you allowed it in the settings. |

All of these keys are on laptop keyboards too.

## Settings

Press **m** to open the settings.

- Up and Down: move.
- Left and Right: change a setting.
- **m** or Escape: close the list.

Changes are saved immediately.

- **Read lines that are already voiced** (off): your screen reader also reads the lines the actor speaks.
- **Picture descriptions** (on): describes new pictures by themselves. v always works.
- **Hints** (off): says when you can press Enter to go on, not only with a tone.
- **Timed games** (normal): slower and much slower give you more time where the game has a time limit.
- **Mod sounds** (normal): quiet, normal or loud.
- **Allow skipping a chapter's game** (off): when on, Ctrl+k finishes the current game. In a tunnel, it takes you past the rest of the tunnels and their notes.
- **Sound glossary**: press Enter to hear each of the mod's sounds and what it means.

The game's text can be read in all 12 languages the game has. The mod's own words and the descriptions are in English.

## Sound glossary

The mod makes a few short sounds of its own. To hear them, press **m**, go to **Sound glossary** and press Enter.

- Up and Down: go through the sounds. Each one is played the way it comes in the game, and you hear what it means.
- Enter: play it again.
- Escape: go back to the settings.

The game's own sounds and music aren't in the list.

| Sound | What it means |
|---|---|
| Three rising notes | That's right, or it's done. |
| Two falling notes | Something went wrong: a wrong number, or a thought gets in the way. |
| Dull thud | That doesn't work: it doesn't fit, there's no way on, or it's the wrong moment. |
| High tone | The story waits for you. Press Enter to go on. |
| Clicks that climb | You're getting closer: in tunnels to the light, in some chapters to the right place or to the end of what you're doing. |
| Tunnels, repeated high tone from the left or right | A note you haven't read hangs on that side. It gets louder and faster as you come closer. |
| Tunnels, the same tone, but higher | A picture hangs on that side. |
| Phone, short high tone | A new message. In the middle, it's in the chat you have open. From the right, it's in another chat. |
| Carrying something or aiming the camera, clicks from the left or right | The right place is on that side. |
| Carrying or aiming, higher or lower clicks | Higher: the right place is above. Lower: it's below. |
| Carrying or aiming, high tone in the middle | You're over the right place. Press Enter. |
| Chapters 3 and 18, low tones here and there | Another thought drifts over the number pad. |
| Chapter 7, low tone from one side | A thought is there. |
| Chapter 7, high tone | The thought is rubbed away. |
| Chapter 8, high tone from the right | The others make a face. Hold the same one. |
| Chapter 8, one click | That isn't the face the others make. |
| Chapter 9, slow, even clicks | The day scrolls by. |
| Chapter 10, clicks from one side, then a high tone | The clicks come from the side the cutting line is on, and get higher as the knife comes closer. At the high tone it's over the line. |
| Chapter 10, soft low clicks | They tell you which side the spatula is on. |
| Chapter 15, one click | A piece slid, but it isn't in its right place yet. |
| Chapter 19, soft click from one side | A sound of the night is on its way. |
| Chapter 19, high tone from one side | The sound has arrived. Press Enter now. |

## Troubleshooting

**The game starts, but the mod stays silent.** If it's the first start with the mod, wait a few minutes. If there was no internet connection, the mod loader couldn't prepare its files: close the game with Alt+F4, connect, and start it again.

The mod's settings are in `BepInEx\config\RoomOfDepressionAccess-settings.txt` in the game folder, and its log is `BepInEx\LogOutput.log`. If something goes wrong, include the log when you report it on the Discord.

## Thank you

Thank you to everyone who supports shaysters on [Patreon](https://patreon.com/ShayMods626). You help make these mods possible. Special thanks to:

- Minionslayer
- Haru
- Bradley Renshaw

## Credits

This project was developed by [shaysters](https://github.com/shaysters). A lot of the code, and the descriptions, were written with Claude Code, Anthropic's AI coding assistant.

- Speech and braille through [Prism](https://github.com/ethindp/prism) by Ethin Probst, MPL-2.0.
- Mods are loaded by [BepInEx](https://github.com/BepInEx/BepInEx), LGPL-2.1. The licenses of all its parts, and links to their source code, are in `BepInEx\plugins\RoomOfDepressionAccess\BepInEx-licenses` in the game folder.
- The installer is made with [Loadstone](https://github.com/bradjrenshaw/loadstone) by [Brad Renshaw](https://github.com/bradjrenshaw).

Room of Depression is made by FirePillar2. This mod isn't affiliated with or endorsed by FirePillar2.

The mod is under the [MIT license](https://github.com/shaysters/room-of-depression-access/blob/main/LICENSE): you may use, change and share it, as long as the copyright notice and the license stay with it. Parts made by other people, such as Prism, keep their own licenses.

## For developers

Build instructions and how the mod works are in [DEVELOPING.md](DEVELOPING.md).
