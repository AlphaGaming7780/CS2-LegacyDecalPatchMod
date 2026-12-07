# Legacy Decal Patch

**Initial release** of a small code mod for **Cities: Skylines II 1.7+** that brings back **pre–1.7-style decal reception** on mesh decal layers the game no longer enables in the rendering pipeline.

## What changed in the game (1.7)

When batch materials are created, the game decides whether a mesh can receive **projected decals** (dirt, markings, mod decals, etc.) from each surface’s **decal layer mask**.

After the **1.7** update, that logic was tightened so only the **low three bits** of the mask are considered receivers—vanilla effectively uses `decalLayerMask & 7`. In practice that means:

| Bit | Decal layer   | Still receives decals in vanilla 1.7+ |
|-----|---------------|----------------------------------------|
| 0   | Terrain       | Yes                                    |
| 1   | Roads         | Yes                                    |
| 2   | Buildings     | Yes                                    |
| 3   | Vehicles      | **No** (removed from the pipeline)     |
| 4   | Creatures     | **No**                                 |
| 5   | Other         | **No**                                 |
| 6–31| (reserved)    | **No**                                 |

So anything on **Vehicles (bit 3)** and above—including the layers many players care about for cars, props, and custom content—**no longer gets decal-capable materials** the way it did before the patch. Mods and assets that relied on those layers can look “stuck” until materials are rebuilt with different rules.

**Legacy Decal Patch** hooks the same decision point vanilla uses (`ManagedBatchSystem.MaterialKey.receivesDecals`) and replaces the `& 7` rule with **your** enabled-bit mask from mod settings.

## What this mod does

1. **Patch** — For each material, a mesh receives decals if its layer mask is unset (`-1`, same as vanilla) **or** if **any enabled bit** in your settings intersects the mesh’s `decalLayerMask`.
2. **Settings** — Under **Options → Legacy Decal Patch → Decal patch**, choose which decal layer bits may receive decals (defaults enable only the six **named** game layers: Terrain, Roads, Buildings, Vehicles, Creatures, Other — mask bits 0–5, `0x3F`).
3. **Apply** — After changing toggles, press **Apply decal layer changes**. The mod invalidates cached batch materials and triggers a managed-batch rebuild so the new rules apply **in the current city** without a full save reload.

Unset layer mask (`-1`) still counts as receiving decals, matching vanilla’s special case.

## Requirements

- **Game:** 1.7.\* (see `LegacyDecalPatchMod.csproj` / workshop listing for the exact bound).

## Install

Subscribe or build from [CS2-LegacyDecalPatchMod](https://github.com/klyte45/CS2-LegacyDecalPatchMod), enable the mod in the content manager, load a city, then open mod settings to adjust layers and **Apply**.

## Technical note

The mod uses a Harmony redirect on the `receivesDecals` getter during `CreateBatch` / material creation. It does **not** change decal projection tools themselves—only which meshes the pipeline marks as decal receivers when materials are built.

## License / source

Source and issues: [github.com/klyte45/CS2-LegacyDecalPatchMod](https://github.com/klyte45/CS2-LegacyDecalPatchMod).