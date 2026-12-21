# Staffwright

**Skyrim Special Edition staff and recipe generator for spell books**

Staffwright helps a Synthesis rebuild choose the same staff or enchantment when several candidates score equally. It applies two ordering changes to [mrudat’s StaffGenerator](https://github.com/mrudat/StaffGenerator/tree/13134f9f29aa14d121d06d18df9ba683dc919fbf).

**AI-generated adaptation.** Mrudat wrote the generator and credits T3nd0’s *The Staff Machine*. The new material here covers the edits, build integration, launch checks and documentation. See [upstream credits](https://github.com/mrudat/StaffGenerator/blob/13134f9f29aa14d121d06d18df9ba683dc919fbf/README.md).

## Requirements and installation

- Skyrim Special Edition with `Skyrim.esm` and `Dragonborn.esm` enabled.
- [Synthesis](https://github.com/Mutagen-Modding/Synthesis/releases) and the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0). Use the project’s pinned Mutagen.Bethesda 0.36.3, Synthesis library 0.22.1 and SkyrimSE FormKeys 2.1.0. Newer forced library versions are unverified.
- The first build uses NuGet and downloads six source files directly from the author’s pinned commit. An offline option is below. Inspect [the build target](Staffwright/Build/StaffSource.targets) before running it.

1. Back up your output and settings. In a test profile, add this Git repository to Synthesis and select [Staffwright.csproj](Staffwright/Staffwright.csproj). Use **Match** to keep the project’s versions.
2. Put spell and spell-book mods before the generated plugin. Use a single staff generator in the group and carry over any settings you want from the original. Run any ID-preservation step after generation.
3. Build the group twice with identical inputs. Compare the generated weapons, enchantments, recipes and links in SSEEdit. Review generated IDs and the plugin’s light capacity before replacing an existing output. Restore the previous output and settings if anything unexpected changes.

## What changes

When enchantments have the same effect-overlap score, the patch orders them by FormKey. It also orders same-template staff candidates by FormKey before applying the original editor ID preference and fallback. Both comparisons use ordinal case-insensitive ordering.

These two changes reduce variation in tied selections. They do not guarantee stable generated IDs after a load-order change, create support for every custom spell, or resolve conflicts between spell overhauls. Verify the output in your own build.

## Source integrity and offline builds

The pinned upstream tree carried no license file. This project supplies [two edit expressions](Staffwright.patch) and its own build files and host adapter. No upstream source files or compiled generator are redistributed here. The project verifies the SHA-256 of each original and the edited program before compiling. A missing or changed input stops the build.

For an offline build, obtain the [exact upstream source ZIP](https://github.com/mrudat/StaffGenerator/archive/13134f9f29aa14d121d06d18df9ba683dc919fbf.zip) directly from the author. Extract it unchanged outside this repository. Point `StaffwrightUpstream` to its inner `StaffGenerator` folder containing `Program.cs`. The NuGet packages must also be cached. From the repository root in PowerShell, adjust the example folder and run

```powershell
$env:StaffwrightUpstream = (Resolve-Path "../StaffGenerator-13134f9f29aa14d121d06d18df9ba683dc919fbf/StaffGenerator").Path
dotnet build Staffwright.sln --configuration Release
```

For an offline GUI build, launch Synthesis with that variable set. If verification fails, check the commit and original file bytes, including line endings. Keep the integrity checks intact.

## Contributors

- [ShadowPandah](https://github.com/ShadowPandah) chose the compatibility goals and maintains this project.
- [OpenAI Codex](https://github.com/codex) contributed the AI-generated adaptation, build checks and documentation.

The linked mods and upstream tools belong to their respective authors.
