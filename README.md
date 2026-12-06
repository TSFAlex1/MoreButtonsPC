# MoreButtonsPC

**Overloads your keyboard!** A Beat Saber **PC (1.40.8)** mod that turns the in-game keyboard's number pad into a multi-page, phone-style pad, so you can type every special character (`. , ? ! @ # $ % & ( ) [ ] { } + - * / = < > | ~ _ \` and more) in song search, playlist names, server names and any other text field.

This is a PC port of the Quest mod [MoreButtons by Metalit](https://github.com/Metalit/MoreButtons). It is an independent re-implementation for PC (BSIPA + Harmony); it does not share code with the Quest version.

## Features

- Two new keys next to `0` flip through the number pad pages. Each key shows the label of the page it goes to (the left key goes back a page, the right key forward), and you can always get back to the digits.
- **5 pages, all 32 ASCII symbols covered:**

| Page | Label | Keys (bottom to top: `0`, `1`…`9`) |
|---|---|---|
| Digits | `123` | `0 1 2 3 4 5 6 7 8 9` |
| Punctuation | `?!` | `. , ? ! ' " : ; @ &` |
| Maths | `+=` | `+ - * / = % ^ < > \|` |
| Brackets & more | `$#` | `( ) [ ] { } $ # ~ _` |
| Extras | `°£` | <code>` \ ° £ ¥ © ® § ± ×</code> |

  The number pad is laid out `7 8 9 / 4 5 6 / 1 2 3 / [prev] 0 [next]`, so the first character of a page sits on the `0` key, the second on `1`, and so on.
- **Smarter shift:** the caps key cycles *off → shift for one letter → caps lock → off*. Optionally tinted blue (one-time) / orange (caps lock).
- The keyboard resets to the digit page with shift off every time it opens.
- In-game **settings menu** (Mods tab → MoreButtonsPC) with a *Settings* page and an *About* page.

## Install

1. Install [BSIPA](https://github.com/nike4613/BeatSaber-IPA-Reloaded) and [BeatSaberMarkupLanguage (BSML)](https://github.com/monkeymanatee/BeatSaberMarkupLanguage) (both are in ModAssistant / BSManager).
2. Download `MoreButtonsPC-v1.0.0-bs1.40.8.zip` from the [latest release](https://github.com/TSFAlex1/MoreButtonsPC/releases/latest).
3. Extract it into your Beat Saber folder so that you end up with `Beat Saber\Plugins\MoreButtonsPC.dll`.
4. Start the game and click any text field.

Built for Beat Saber **1.40.8**.

## Settings

| Setting | Default | What it does |
|---|---|---|
| Enabled | on | Turns the extra pages on/off (restart the game to apply). |
| One-time shift | on | Caps key cycles shift → caps lock → off. When off it is a plain caps lock toggle. |
| Colour the caps key | on | Tints the caps key for one-time shift / caps lock. |

## Build from source

Requires the .NET SDK and a Beat Saber 1.40.8 install (the project references the game's assemblies).

```powershell
dotnet build -c Release /p:BeatSaberDir="C:\Path\To\Beat Saber"
```

The DLL is written to `bin\Release\net472\MoreButtonsPC.dll`; copy it to `Beat Saber\Plugins`.

## Credits

- Idea and Quest version: [Metalit/MoreButtons](https://github.com/Metalit/MoreButtons)
- PC port: [TSFAlex1](https://github.com/TSFAlex1)

## License

[MIT](LICENSE)
