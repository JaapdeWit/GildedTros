# Gilded Tros Refactoring Kata

The Gilded Tros kata (Axxes' version of the [Gilded Rose kata](https://github.com/emilybache/GildedRose-Refactoring-Kata)): refactor a legacy `UpdateQuality` method and add a new feature. Requirements: [GildedTrosRequirements.txt](GildedTrosRequirements.txt). Only the C# solution ([CSharp/](CSharp/)) is in scope.

## Summary

- Upgraded from .NET 7 (out of support) to **.NET 10**.
- Pinned the existing behavior with characterization tests, then refactored the nested if-tree into a **strategy design**: one small updater per item category.
- Added the new **Smelly items** feature (`Duplicate Code`, `Long Methods`, `Ugly Variable Names`), test-first.
- Added a multi-day `UpdateQuality(days, callback)` and a `--days` console option.
- [`Item.cs`](CSharp/GildedTros.App/Item.cs) is untouched, and so is the `Items` field on `GildedTros`, which is still an instance member.

## Running

```shell
dotnet run --project CSharp/GildedTros.ConsoleApp              # simulates 30 days (same output as before)
dotnet run --project CSharp/GildedTros.ConsoleApp -- --days 10  # or --days=10
dotnet test CSharp/GildedTros.sln
```

`--days N` sets the number of days to simulate (a whole number >= 0; day 0 is the initial state). Without arguments the app simulates 30 days. Invalid input (non-number, negative, missing value, unknown argument) prints usage on stderr and exits with code 1.

## Approach

Small steps, each one committed with all tests green (see `git log`):

1. **Restructure:** split into a class library (`GildedTros.App`), a console app and a test project.
2. **Characterization tests:** a frozen verbatim copy of the legacy algorithm ran side by side with the real code for 30 days over 720 combinations (10 names × 8 SellIn × 9 Quality values), plus documented business-rule tests. The oracle was removed once the rule tests covered everything it pinned.
3. **`ItemNames`** constants, then **`ItemCategory`** (name → category), with no behavior change.
4. **`ItemUpdater` base + `StandardItemUpdater`**, then Good Wine, Legendary and Backstage passes one by one, until the legacy if-tree could be deleted.
5. **Smelly items:** failing tests first (red), then `SmellyItemUpdater` (green), and the ThirtyDays approval test re-enabled.
6. **Multi-day method** and the **`--days`** option.

Thresholds and factors were mutation-checked (temporarily breaking a value, e.g. Smelly `4 → 2`, to confirm the tests fail).

## Design

```mermaid
flowchart LR
    GT["GildedTros.UpdateQuality"] --> Cat["item.GetCategory()<br/>name → ItemCategory"]
    Cat --> Fac["ItemUpdaterFactory<br/>ItemCategory → updater"]
    Fac --> Base["ItemUpdater (abstract)"]
    Base --> Std[Standard]
    Base --> Wine[GoodWine]
    Base --> Leg[Legendary]
    Base --> Pass[BackstagePass]
    Base --> Smelly[Smelly]
```

- **Two-stage dispatch:** [`ItemCategorization`](CSharp/GildedTros.App/Categorization/ItemCategorization.cs) is the only place that switches on names; [`ItemUpdaterFactory`](CSharp/GildedTros.App/Updaters/ItemUpdaterFactory.cs) is the only place that switches on categories. Each has one reason to change.
- **Strategies:** [`ItemUpdater`](CSharp/GildedTros.App/Updaters/ItemUpdater.cs) is an abstract base that owns the Quality range (overridable `MinQuality`/`MaxQuality`, default 0..50), the guarded `IncreaseQuality`/`DecreaseQuality` helpers and `SellByDatePassed`. Each [updater](CSharp/GildedTros.App/Updaters/) implements `Update` in a few spec-readable lines.

Key decisions:

- **Everything new is `internal`:** the public API stays `GildedTros` + `UpdateQuality`. Making a type public later is non-breaking; the reverse is not.
- **No `Math.Clamp`:** the helpers only act while quality is inside the range, so out-of-range input (e.g. 80, -3) is kept as the legacy code did ([#3](docs/OpenQuestions.md)).
- **An explicit `Update` per strategy** rather than a data-driven table: backstage passes and the legendary item don't fit a "delta per day" model.
- **Legendary overrides Min/MaxQuality to 80** to document the invariant; its `Update` never changes anything.
- **`QualityAfterConcert = 0`** is its own constant: a business value, not the range's lower bound.
- **Multi-day method takes a callback** rather than returning a lazy `IEnumerable`, so there are no hidden side effects on enumeration. The core stays output-agnostic.

More detail: [AGENTS.md](AGENTS.md) (design decisions and workflow for the AI agents).

## Testing

131 xUnit tests ([CSharp/GildedTros.Tests/](CSharp/GildedTros.Tests/)):

- **81 business-rule tests** ([BusinessRules/](CSharp/GildedTros.Tests/BusinessRules/)), one class per item type plus unrecognized names. They assert actual `Item` values, and each one quotes the spec or is marked *"Legacy behavior (not in spec), preserved"* / *"Accepted deviation"*.
- **Unit tests** for the name → category mapping, the `ItemUpdater` helpers, the multi-day method and the `--days` parser and console app.
- **`ApprovalTest.ThirtyDays`:** the 30-day console output, approved against the requirements (including Smelly items).

## Open questions for the PO

Behavior we would normally confirm with the client is logged in [docs/OpenQuestions.md](docs/OpenQuestions.md), with what we kept, why, and where it is enforced:

1. Exact, case-sensitive name matching (e.g. `"Backstage passes for TAFKAL80ETC"` is a standard item).
2. Good Wine increases by 2 after the sell date (legacy, not in the spec).
3. Out-of-range Quality is never clamped (legacy).
4. Smelly items degrade by 4 after the sell date (twice the normal rate after the sell date).
5. Backstage thresholds use SellIn at the start of the day.
6. **Accepted deviation:** at `SellIn == int.MinValue` the legacy code overflows and degrades once; the new code degrades twice. This is the only known difference from the legacy behavior.
7. A legendary item's SellIn never changes, even when negative.

## Possible next steps

- An explicit `Category` property on `Item` instead of name matching (to discuss with the owner of `Item`).
- Make the updaters public only if a plugin design is wanted.
- Clamping or validation of Quality/SellIn once the PO answers #3 and #6 (this would also guard the SellIn overflow).

## Use of AI

AI use was allowed for this assessment. GitHub Copilot agents did the implementation under step-by-step direction and review by the author. The author decided the design, reviewed every step and committed it. [AGENTS.md](AGENTS.md) holds the instructions and design decisions given to the agents, and is intentionally part of the repository.

## Credits

Based on the Gilded Rose kata by Terry Hughes; rebranded as Gilded Tros by Axxes IT Consultancy.