![Remember: you forgot something. Again.](images/social-preview.jpg)

# Remember

**English** · [Português (Brasil)](README.pt-BR.md)

**Your gear is wearing out. Your retainers are done. Your squadron is waiting. Did you notice?**

Remember is a Dalamud plugin for FINAL FANTASY XIV. Your character thinks out loud: a thought balloon appears above their head, they perform `/think`, and you hear their own `/huh` voice.

## Why you want it

- **Catch what the game doesn't shout about:** damaged gear, finished ventures, full spiritbond and more.
- **It sounds like your character,** because it uses their own voice.
- **It doesn't nag.** Each alert shows once when you log in, then only when it happens again.
- **It stays out of your fights.** Nothing appears during combat, cutscenes or loading screens.

## Install

1. In game, type `/xlsettings` and open the **Experimental** tab.
2. Under **Custom Plugin Repositories**, paste the link below, click **+**, tick **Enabled** and save:
   ```
   https://raw.githubusercontent.com/yurammaruy/Remember/main/repo.json
   ```
3. Type `/xlplugins`, search for **Remember** and install it.

## Commands

| Command | What it does |
|---|---|
| `/remember` | Opens the window |
| `/remembertest` | Shows a random fake reminder, to check that everything works |

## Set up the voice

1. Open `/remember` and go to the **Voice** tab.
2. Stand still, away from other players, and click **Use voice**.
3. Your character performs `/huh`. From then on, reminders perform `/think` with that sound.

- If you skip this, the plugin does it by itself on the first reminder.
- The sound plays only on your computer. Other players see the emote but don't hear the sound Remember plays.
- After a Fantasia (new race, gender or voice), it learns the voice again.

## Alerts

| Alert | Details |
|---|---|
| Damaged gear | From 70% damage (adjustable) |
| Adventurer Squadron mission | When the mission is over |
| Adventurer Squadron training | When the training is over |
| Retainer ventures | Open the summoning bell once so the plugin learns the times |
| Submarines and airships | Enter the Free Company workshop once |
| Spiritbond 100% | Equipped gear |
| Inventory almost full | 5 free slots or fewer |
| Levequest allowances | 97 or more |
| Treasure map available | Off by default |
| Wondrous Tails complete | 9 stickers |
| Drink water | Every 90 minutes of play by default; you choose the interval (5 to 600 minutes) |

In the **Alerts** tab you can turn each one on or off and **rewrite its line** in your character's words. The water reminder first shows one interval after you log in, then repeats at that interval. `{0}` is replaced by retainer or vessel names. **Reset** brings back the original text.

## Agenda: your own reminders

- **Calendar:** pick a day and a time and write the reminder. It shows once.
- **Daily:** pick the weekdays and one or more times, such as `09:00, 18:30`.

Reminders appear only while the game is running. A missed calendar reminder shows at your next login. A missed daily reminder shows only if you log in within 60 minutes.

## Settings

Turn the plugin on or off, disable the `/think` emote, and adjust the balloon's duration, size and position.

## Languages

Português (Brasil) is the default. Also 日本語, English, Deutsch and Français, chosen in the **Language** tab. Each language keeps its own rewritten lines.

## Good to know

- Calendar and daily reminders are shared by all your characters. The voice is saved per character.
- Emotes are skipped while you're mounted, flying, swimming, crafting, gathering or busy.

## Troubleshooting

| Problem | Try this |
|---|---|
| No sound | **Voice** tab → **Use voice**. Check the volume there and in the game. |
| The voice is not detected | Open **If it does not work**, click **Capture**, do `/huh` and pick the sound. |
| The balloon is in the wrong place | **Settings** → horizontal and vertical offset |
| A retainer or submarine alert never shows | Open the bell or visit the workshop once |
| Something else | Type `/xllog` and [open an issue](https://github.com/yurammaruy/Remember/issues) with the error |

## Project layout

| Path | Contents |
|---|---|
| `src/Remember/Plugin.cs` | Queue, timing and commands |
| `src/Remember/Core.cs` | Calendar, daily and repeat rules |
| `src/Remember/Game/` | Game detection, voice and emotes |
| `src/Remember/UI/` | Balloon and window |
| `src/Remember/Loc.cs` | All texts in five languages |
| `dist/latest.zip`, `repo.json` | What Dalamud installs |

## Disclaimer

Third-party tools are against Square Enix's Terms of Service. Use at your own risk. The `/think` and `/huh` emotes are performed automatically and are visible to other players.

This is an unofficial fan project, not affiliated with or endorsed by Square Enix. FINAL FANTASY is a registered trademark of Square Enix Holdings Co., Ltd.
