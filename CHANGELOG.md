# Changelog

This file holds only what is not released yet, under `## X.Y.Z`: the release workflow cuts that section out as
the body of the GitHub release (a tag with no section fails the release), and the notes of every released
version live there — https://github.com/AkiEvansDev/NE.Colors/releases.

## 2.0.0

- **Two new colours, and the palette is thirty-two.** `SolarGold` (230, 180, 30) is number 23 in Orange /
  Yellow: a golden yellow that stays golden as it darkens — Shade 3 is 3:1 on `#F2F2F2`, Shade 5 is 4.5:1 —
  where a shaded `NebulaLemon` turns olive. `NE.Standard`, `NE.Home` and a demo had each been writing one of
  their own. `PulsarMagenta` (200, 60, 160) is number 13 in Red / Pink and fills the gap between
  `NebulaViolet` and the pinks. No existing number or value moved.
- **Breaking: `NebulaGold` is now `NebulaLemon`.** It is a lemon yellow, and next to a real gold the old name
  misled. Its number (21) and its value (240, 240, 80) are unchanged, so stored and serialised colours read
  back the same; only source naming it has to change.
- **New: the nearest palette colour to any colour** — `ColorVariant.Nearest(Color)`,
  `ColorVariant.Nearest(red, green, blue, opacity)`, and `ToNearestNamed()` for a variant carrying an explicit
  `Rgb`, such as one read by `TryParseHex`. It returns a name, an adjustment and a factor, measured in OKLab
  rather than in sRGB, so it finds the step that *looks* closest. Opacity is carried over, not matched.
- **Breaking: `IsLight()` follows WCAG contrast** — it is true when black text on the colour has more contrast
  than white. The YIQ brightness it used before disagreed on 26 palette steps; `SolarAmber` and `Flare` are
  now light, as is `NebulaCyan` at Shade 1, where white ink was 3.1:1 and black is 6.8:1.
- **Breaking: `TryParseHex` refuses whitespace between the digits.** `"# 1 2 3"` read as `#010203`.
  Whitespace around the whole value is still trimmed.
- **An unknown `ColorAdjustment` is rejected by `Validate()`**, like an unknown name or a factor out of range,
  and `ToString()` describes it instead of throwing — which it did, against its own promise.
