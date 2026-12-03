# Mana Resource Preserver

Mana Resource Preserver is a small RimWorld 1.7 compatibility mod for ISEKAI RPG LEVEL UP and Mana Odyssey. It prevents Mana Odyssey spell damage from damaging selected ISEKAI resources. The patch uses Mana Odyssey's public `ManaOdyssey.SpellHarm.Is(Thing, DamageInfo)` API, so it also recognizes spell damage registered by Mana Odyssey's direct damage and delayed area explosions. Mana Odyssey remains optional.

## Protected resources

The mod protects these exact DefNames (case-insensitively):

- `Isekai_SmallManaCore`, `Isekai_ManaCore`, `Isekai_BigManaCore`, `Isekai_HugeManaCore`
- `Isekai_ReinforcementCore`, `Isekai_ManaEssence`, `Isekai_StarFragment`, `Isekai_RespecOrb`
- `Isekai_HerosAwakeningScroll`, `Isekai_ReincarnationCrystal`, `Isekai_VillainsMask`
- `Isekai_SummoningCircleScroll`, `Isekai_RegressionOrb`
- Every DefName beginning with `Isekai_Rune_` (case-insensitively)

## Behavior

A Harmony prefix checks `Verse.Thing.TakeDamage(DamageInfo)`. It leaves unrelated things and ordinary damage alone. On protected things it asks `SpellHarm.Is` whether the hit is Mana Odyssey spell damage; only a confirmed spell hit is stopped. Physical, fire, environmental, and other mod damage can still destroy the resources. When Mana Odyssey or its API is absent or errors, damage is allowed and a diagnostic warning is written to the game log.

## Build

Requirements: Windows, a .NET SDK (the included .NET Framework 4.8 reference-assemblies NuGet package means the developer pack is not needed), network access for the first NuGet restore, and RimWorld 1.7 installed.

1. Open a terminal in this mod folder.
2. Run `build.bat` or `powershell -ExecutionPolicy Bypass -File .\build.ps1`.
3. To use another installation folder, pass it to the PowerShell script: `.\build.ps1 -RimWorldDir 'D:\Games\RimWorld'`.
4. The script searches recursively for `Assembly-CSharp.dll`, builds the project, and copies the result to `Assemblies\ManaResourcePreserver.dll`.

`Source\ManaResourcePreserver.csproj` targets .NET Framework 4.8 / C# 7.3. It uses Harmony 2.2.2 and does not copy Harmony or RimWorld assemblies into the mod. Build intermediates remain under the ignored `Source\bin` and `Source\obj` folders.

## Install

Copy the whole `ManaResourcePreserver` folder into RimWorld's `Mods` folder (for Steam this is usually next to `Data` under the RimWorld installation). Enable it in the in-game Mods screen and restart the game. Enable ISEKAI RPG LEVEL UP and Mana Odyssey as appropriate for the desired compatibility behavior; there is intentionally no guessed package ID or hard dependency on Mana Odyssey.

## Test in game

1. Back up a save and enable this mod with ISEKAI RPG LEVEL UP and Mana Odyssey.
2. Use a Mana Odyssey spell on a protected resource and verify it takes no spell damage, including a delayed explosion.
3. Hit that resource with ordinary physical or fire/environmental damage and verify it can still lose health and be destroyed.
4. Repeat on an unprotected object and verify Mana Odyssey spells behave normally.
5. Check `Player.log` for the startup message and any `[Mana Resource Preserver]` warnings.

## Limitations

This source project has not been tested inside a running RimWorld session. The game must invoke `Thing.TakeDamage(DamageInfo)` for the damage for the Harmony patch to see it. If Mana Odyssey changes or removes the documented `SpellHarm.Is` API, the compatibility check safely allows damage and reports a warning. The mod does not protect resources from non-Mana-Odyssey effects.


