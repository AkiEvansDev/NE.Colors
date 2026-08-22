# Changelog

## 1.0.3

- **A variant can carry an explicit colour** — `ColorVariant.Rgb`, plus `FromRgb`, `FromColor` and
  `TryParseHex`. A palette name is still what a variant normally carries, and it is what keeps a design
  coherent; this is for the colour the palette cannot answer — one a person picked, or one that arrived from
  outside. Set, it wins over the name, and adjustment, factor and opacity apply to it identically, so a picked
  colour tints and shades like every other.
- **`WithOpacity` keeps everything else**, including an explicit colour, rather than rebuilding the variant
  from its name.
- Nothing changed for a named variant, and nothing was removed.

## 1.0.2

Where this changelog starts: the first release cut after the packaging was settled.

- **Installs from nuget.org** — `dotnet add package NE.Colors`, no credentials and no feed to add first.
- **The package points only at the public mirror**, `github.com/AkiEvansDev/NE.Colors`. No commit hash
  travels in the nuspec or in the assembly's informational version: the sources live in a private repository,
  and a hash out of it resolves to nothing against the URL the package carries.
- **The palette itself is unchanged from 1.0.1.** Version 1.0.0 is unlisted on nuget.org — it was cut while
  the packaging was still being settled.
