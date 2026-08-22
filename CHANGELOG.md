# Changelog

## 1.2.0

- **The SGR parameters, without the wrapper** — `ToAnsiParameters(mode, isBackground)` on both a
  `ColorVariant` and a `ConsoleColor`, returning `38;2;220;80;80` or `91` rather than a whole escape
  sequence. A renderer composes one prefix out of a colour and everything else it is applying — bold, dim,
  a background — and 1.1.0 could only hand it finished sequences, which cannot be joined. `ToAnsiForeground`
  and `ToAnsiBackground` are now wrappers over it and emit exactly the same bytes as before.

## 1.1.0

- **Colours render to a terminal** — a new `NE.Colors.Terminal` namespace: `ConsoleColorMode`
  (`NoColor` / `Ansi16` / `Ansi256` / `TrueColor`), `AnsiColor` with `ToAnsiForeground`, `ToAnsiBackground`,
  `ToConsoleColor`, `ToAnsi256Index` and `Paint`, and the two lookup tables `Ansi16Palette` and
  `Ansi256Palette` behind them. Which mode applies is the caller's decision; detecting the terminal needs
  `System.Console` and belongs to the consumer, not to a palette. A terminal has no alpha channel, so
  `Opacity` is dropped there.
- **`ToString()` no longer throws.** A variant that does not resolve now describes its parts instead, so a
  debugger watch and a log line keep working on exactly the value someone is trying to diagnose. Everything
  that resolves a colour — `ToColor`, `ToHex`, `IsLight`, the terminal layer — still throws as before.
- **`TryParseHex` reads the four-digit shorthand too** — `#RGBA` alongside `#RGB`, `#RRGGBB` and
  `#RRGGBBAA`. Accepting three digits and eight but not four was arbitrary.
- The palette itself is unchanged, and nothing was removed.

## 1.0.2

Where this changelog starts: the first release cut after the packaging was settled.

- **Installs from nuget.org** — `dotnet add package NE.Colors`, no credentials and no feed to add first.
- **The package points only at the public mirror**, `github.com/AkiEvansDev/NE.Colors`. No commit hash
  travels in the nuspec or in the assembly's informational version: the sources live in a private repository,
  and a hash out of it resolves to nothing against the URL the package carries.
- **The palette itself is unchanged from 1.0.1.** Version 1.0.0 is unlisted on nuget.org — it was cut while
  the packaging was still being settled.
