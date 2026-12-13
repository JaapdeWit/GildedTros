# AGENTS.md - Gilded Tros Refactoring & Feature Implementation (C#)

## 1. Project Context & Objective
This repository contains the **Gilded Tros** inventory management system (C#).
Our goal is twofold:
1. **Safely refactor** the existing legacy `UpdateQuality` logic into clean, maintainable, SOLID-compliant C# code.
2. **Implement a new feature**: support for **Smelly items** (`"Duplicate Code"`, `"Long Methods"`, `"Ugly Variable Names"`), which degrade in Quality twice as fast as normal items.

## Repository & Tooling
- Only the `CSharp/` folder is in scope; ignore any other language folders.
- Solution: `CSharp/GildedTros.sln`, with a "Solution Items" folder (`agents.md`, `README.md`, `GildedTrosRequirements.txt`, nested `docs` with `OpenQuestions.md`; keep it in sync when adding or renaming these docs) and three `net10.0` projects:
  - `CSharp/GildedTros.App`: class library with the domain code (`Item.cs`, `GildedTros.cs`).
  - `CSharp/GildedTros.ConsoleApp`: console exe (`Program.cs`, namespace `GildedTros.ConsoleApp`), references App.
  - `CSharp/GildedTros.Tests`: xUnit 2.9.3 + ApprovalTests 7.0.0 tests, references App and ConsoleApp. `*.approved.*` files live next to their test class.
- Run tests with `dotnet test CSharp/GildedTros.sln`; run the app with `dotnet run --project CSharp/GildedTros.ConsoleApp` (optional `-- --days N`, default 30 = `Program.DaysToSimulate`; parsed by the hand-written `CommandLineOptions.TryParseDays` in `CSharp/GildedTros.ConsoleApp/CommandLineOptions.cs`, invalid input → usage on stderr, exit code 1; tested in `GildedTros.Tests/ConsoleApp/`).
- `ApprovalTest` uses `DiffReporter`, which opens a diff tool on failure and can hang non-interactive runs. Do not change the reporter without asking.
- `*.received.*` files are git-ignored and must never be committed; `*.approved.*` files must be committed.

## Design Decisions
- **Strategy:** `internal interface IItemUpdater { void Update(Item item); }` (the factory depends on the interface) with one `internal sealed` updater per category in `CSharp/GildedTros.App/Updaters/`, deriving from the `ItemUpdater` base class: `StandardItemUpdater`, `GoodWineItemUpdater`, `LegendaryItemUpdater`, `BackstagePassItemUpdater`, `SmellyItemUpdater`. Standard and Smelly stay separate classes (separate business categories).
- **Classification is separate from behavior (two-stage dispatch):**
  - `internal enum ItemCategory { Standard, GoodWine, Legendary, BackstagePass, Smelly }`. Categories describe behavior, not individual names.
  - `internal static class ItemCategorization` with extension `public static ItemCategory GetCategory(this Item item)` (effectively internal): a `switch` on the exact `const` names from `internal static class ItemNames`, `_ => ItemCategory.Standard` (covers unknown, `null`, `""` and wrong case).
  - `ItemUpdaterFactory` switches on `ItemCategory`, never on names. One shared stateless instance per updater. No resolver injection, no extra `GildedTros` constructor, no DI.
  - Rationale: each piece has one reason to change (names → category, category → behavior); `Item` stays untouched; if `Item` may ever change, the category can become a property with a mechanical call-site rename.
  - Layout: `ItemNames`, `ItemCategory`, `ItemCategorization` in `CSharp/GildedTros.App/Categorization/`; factory and updaters in `CSharp/GildedTros.App/Updaters/`. Put their `using`s above the namespace (see the `GildedTros` note below).
- **`internal abstract class ItemUpdater : IItemUpdater`** (Template Method base, `CSharp/GildedTros.App/Updaters/`) replaces a static rule class: `protected virtual int MinQuality => 0;`, `protected virtual int MaxQuality => 50;`, `public abstract void Update(Item item)`, `protected void IncreaseQuality(Item item, int amount = 1)`/`DecreaseQuality(Item item, int amount = 1)` = guarded `Math.Min(Quality + amount, MaxQuality)` resp. `Math.Max(Quality - amount, MinQuality)`, applied only when Quality `< MaxQuality` resp. `> MinQuality` (the guard preserves legacy no-clamp: 51/80 stay on increase, -3 stays on decrease, see `docs/OpenQuestions.md #3`, and prevents overflow; never `Math.Clamp`), and `protected static bool SellByDatePassed(Item item) => item.SellIn <= 0` (start-of-day `SellIn`). A future category with a different range overrides `MinQuality`/`MaxQuality`; Legendary overrides both to 80 to document the spec invariant, but its updater never calls the helpers (behavior unchanged; other input quality is kept, `docs/OpenQuestions.md #3`). Every updater decides first, then does `SellIn--` (Legendary does nothing). Strategies express their algorithm in `Update` (e.g. Standard: `DecreaseQuality(item, SellByDatePassed(item) ? 2 : 1); item.SellIn--;`); the base class only owns the range and the guarded helpers; overrides are for limits, not behavior. A parameter/data-driven model was rejected because Backstage and Legendary don't fit it.
- **`GildedTros` stays an instance class:** `Items` and `UpdateQuality` are **not** made static; constructor unchanged. Put `using GildedTros.App.Updaters;` **above** the namespace in `GildedTros.cs` (inside it, `GildedTros` resolves to the class → CS0426).
- **Visibility:** all new types (incl. `ItemCategory`/`ItemCategorization`) are `internal`: no consumer needs them, internal → public later is non-breaking but not vice versa, and a public extension would show up as a member on every `Item` for consumers. The library's public API is `GildedTros` + `UpdateQuality()` + `UpdateQuality(int days, Action<int> onDayCompleted = null)` (multi-day: callback with day 0 = initial state, then each day after its update; negative `days` throws `ArgumentOutOfRangeException`; the console app prints through this callback, so the core stays output-agnostic).
- **Testing internals:** `GildedTros.App.csproj` gets `<ItemGroup><InternalsVisibleTo Include="GildedTros.Tests" /></ItemGroup>` so the name → category mapping gets a direct table test (all `Program.cs` names, `null`, `""`, `"good wine"`, `"Backstage passes for TAFKAL80ETC"`). This is a deliberate, scoped exception to "test through the public API"; updaters stay tested via the public `GildedTros` API (business-rule tests and `ApprovalTest.ThirtyDays`; the legacy oracle served during the refactor and was removed afterwards).
- **3-project layout:** `Item.cs` and `GildedTros.cs` stay in place in `GildedTros.App` (code ownership of `Item`), which is now a class library; the console entry point and the tests live in their own projects. No project or namespace is named `GildedTros.Console`, because it would shadow `System.Console`.
- **`Program` is `public`** so the approval test can call `Program.Main` (returns `int` exit code). `GildedTros.ConsoleApp.csproj` also has `InternalsVisibleTo GildedTros.Tests` for the parser tests. Console-redirecting tests share `[Collection(ConsoleCollection.Name)]`.
- **Decided:** exact name matching (no prefix matching for Backstage passes); unknown/`null`/`""` names are standard items; no clamping of out-of-range `Quality`.
- **Known deviation:** at `SellIn == int.MinValue` the legacy code overflows (`SellIn - 1` wraps, so no double degradation); the new design does degrade twice. Accepted; document it in the README and never claim "100% identical" without this caveat.
- **Known, not fixed:** `.gitignore` line 8 contains a stray `=======`. Clean it up only in a separate, named commit if the user wants.

## 2. Hard Constraints (DO NOT VIOLATE)
- **NEVER modify the `Item` class** (properties, constructors, methods, or namespace).
- **NEVER alter the `Items` property** signature/type on the main inventory class (the requirements allow making `Items` and `UpdateQuality` `static`, but we deliberately keep them instance members with existing signatures).
  - Note: in code, `Items` is actually a private field `IList<Item> Items` on class `GildedTros` (the requirements call it a property). Do not change its name or type.
- **Do not change existing business behavior** for legacy items during refactoring. All existing edge cases must remain identical, except the documented `int.MinValue` deviation (see Design Decisions).

## 3. Domain Rules & Business Logic
At the end of each day, `UpdateQuality` updates `SellIn` and `Quality` for all items:

- **General Rules:**
  - `SellIn` decreases by `1` per day (except legendary items).
  - `Quality` is never negative (`>= 0`).
  - `Quality` is never greater than `50` (except legendary items).
  - Once the sell by date has passed, `Quality` degrades twice as fast.
  - **SellIn reference point:** the legacy code first applies the pre-sell-date change, then decrements `SellIn`, then applies the extra post-sell-date change if the **new** `SellIn < 0`. Equivalently, in terms of `SellIn` at the **start of the day**: the sell date has passed when `SellIn <= 0`. All rules below use start-of-day `SellIn`.
  - The legacy code never clamps existing out-of-range values; it only stops increases at `50` and decreases at `0`. B-DAWG's `80` is simply left untouched. Do not add clamping during refactoring.
- **Standard Items:**
  - `Quality` decreases by `1` per day (`2` when `SellIn <= 0` at start of day).
- **"Good Wine":**
  - Increases in `Quality` by `1` per day (`2` when `SellIn <= 0` at start of day), capped at `50`.
  - The `+2` after the sell date is legacy behavior: not explicit in the requirements, but it must be preserved.
- **"B-DAWG Keychain" (Legendary):**
  - Never has to be sold (`SellIn` does not change).
  - Never decreases in `Quality` and always maintains `Quality = 80`.
- **"Backstage passes" (e.g., `"Backstage passes for Re:factor"`, `"Backstage passes for HAXX"`):**
  - Increases in `Quality` as `SellIn` approaches (start-of-day `SellIn`; the code checks `< 11` / `< 6` before the decrement):
    - `+1` when `SellIn > 10`
    - `+2` when `6 <= SellIn <= 10`
    - `+3` when `1 <= SellIn <= 5`
  - Drops to `0` after the conference (`SellIn <= 0` at start of day).
- **NEW FEATURE — Smelly Items (`"Duplicate Code"`, `"Long Methods"`, `"Ugly Variable Names"`):**
  - Degrade in `Quality` **twice as fast** as normal items:
    - `-2` per day when `SellIn > 0` at start of day
    - `-4` per day when `SellIn <= 0` at start of day
  - Still bounded by `Quality >= 0`.

## 4. Mandatory Workflow (Step-by-Step)
Follow this strict sequence. Do not skip steps. The user makes the commits himself; each step below should leave a reviewable, green working tree (except the explicitly marked RED step).

1. **Characterization (safety net) first:** assertions on actual `Item` values, no text/approval files for characterization.
   - **Differential oracle (removed):** during the refactor, `GildedTros.Tests/Characterization/LegacyEquivalenceTest.cs` ran a frozen verbatim copy of the legacy algorithm (`GildedTros.Tests/Legacy/LegacyGildedTros.cs`, from commit `ece799c`) side by side with the real `GildedTros` for 30 days over a grid of names (all non-Smelly `Program.cs` names plus `null`, `""`, `"good wine"`, `"Backstage passes for TAFKAL80ETC"`), `SellIn` {-1, 0, 1, 5, 6, 10, 11, 15} and `Quality` {-3, -1, 0, 1, 48, 49, 50, 51, 80}. It was removed after the Smelly feature and the test-gap step (the business-rule tests now cover what it pinned); see git history.
   - **Documented business-rule tests** (`GildedTros.Tests/BusinessRules/`, one class per item type plus unrecognized names): explicit expected values for the spec rules and the preserved legacy quirks.
   - No separate LegacyThirtyDays test. `ApprovalTest.ThirtyDays.approved.txt` contains the **target** output (incl. Smelly items) and stayed commented out until the feature step (re-enabled there); it is the acceptance test, not a refactoring baseline.
   - Approval tests that redirect `Console` (ThirtyDays) must not run in parallel with other console-redirecting tests: same class or a shared xUnit `[Collection]`.
   - Run `dotnet test` and confirm the characterization tests pass.
2. **Incremental refactoring (each step green):** introduce `ItemNames` → `ItemCategory` + `GetCategory` + `InternalsVisibleTo` + mapping table test (no behavior change) → `IItemUpdater` + `ItemUpdater` base + `StandardItemUpdater` + `ItemUpdaterFactory` (switching on `ItemCategory`; Smelly → Standard until the feature step; unextracted categories → an interim `LegacyItemUpdater`) as one step → extract the remaining updaters one by one → delete `LegacyItemUpdater`. Run `dotnet test` after **every** change. **Done:** all categories have their own updater, `UpdateQuality` is a single `ItemUpdaterFactory.For(item.GetCategory()).Update(item)` loop, and the legacy if-tree is gone.
3. **RED step (explicitly marked):** add failing Smelly `[Theory]` tests, through the public `GildedTros` API, covering: before sell date `-2`; after sell date `-4` (e.g. `SellIn 0, Quality 10 → 6`); floor at 0 (`Quality 1` and `3` → `0`); `Quality 0` stays `0`. These are the only proof of the `-4` interpretation.
4. **Feature:** add `SmellyItemUpdater` and point the factory's `ItemCategory.Smelly` arm at it (until then that arm returns `StandardItemUpdater`, which preserves legacy behavior while `GetCategory` already maps the Smelly names), without modifying existing updaters; remove the `// these smelly items do not work properly yet` comment in `Program.cs`; re-enable the ThirtyDays test. **Done:** `SmellyItemUpdater` (`-2`, `-4` after the sell date, floor 0) is wired in, all Smelly tests and `ApprovalTest.ThirtyDays` pass. The legacy oracle (step 1) was removed afterwards, once the test gaps were closed.
5. **README (at the end):** run/test commands; design summary; a summary of `docs/OpenQuestions.md`; assumptions (Good Wine `+2` after sell date = legacy; Smelly `-4` after sell date; exact name matching; no clamping; unknown/`null` names = standard); spec-vs-code differences; known deviation (`int.MinValue`); out of scope (Conjured, prefix matching, clamping, DI); AI usage (allowed by the assessment; `AGENTS.md` is intentionally part of the repo).
6. **Final verification:** `git diff -- CSharp/GildedTros.App/Item.cs` must be empty; all tests pass; formatting and naming are clean, idiomatic C#.

## 5. Coding Standards (C#)
- Target idiomatic, modern C# consistent with the repository's `.csproj` target framework.
- Use clear, descriptive names; avoid magic numbers and duplicated string literals (use constants).
- Favor polymorphism (`IItemUpdater`) over if-else chains. Item names are switched on only in `ItemCategorization.GetCategory`; categories only in `ItemUpdaterFactory`.
- Keep methods short and focused on a single level of abstraction.
- Naming: use `SellByDatePassed`, not `IsExpired`.
- The projects have no `ImplicitUsings`: add `using System;` where `Math` is used.
- New `.cs` files must match the existing encoding and line endings (UTF-8 BOM + CRLF).
- **Every test documents the business rule it verifies:**
  - A descriptive name stating the rule, e.g. `GoodWine_QualityIncreasesTwiceAsFast_AfterSellDate`.
  - An XML doc comment quoting or paraphrasing `GildedTrosRequirements.txt` ("Spec: ...") or labelled "Legacy behavior (not in spec), preserved".
  - Arrange/Act/Assert layout, and readable `InlineData` rows (named parameters, a short comment per non-obvious row).
- Prefer assertions on actual `Item` values over text/approval files; the existing `ApprovalTest.ThirtyDays` is the only approval test.

## 6. Agent Behavior Rules
- **Explain before big structural changes:** Briefly outline the proposed class/pattern structure before creating multiple new files.
- **Small diffs:** Make incremental edits rather than rewriting the entire codebase in a single step.
- **Test-driven verification:** Always run `dotnet test` (or provide the exact command) after code changes and report test results.
- **No unrequested git operations:** Never commit, push or rewrite git history unless the user explicitly asks; keep changes in the working tree for review.
- **Log questions for the PO:** Any ambiguity, or any behavior we would normally confirm with the client/PO, must be logged in `docs/OpenQuestions.md` (question, current behavior kept and why, suggested improvement, where it is enforced in code/tests). Code and tests that pin such behavior reference the entry with a one-line comment (`See docs/OpenQuestions.md #n`). Keep the register up to date when code moves; summarize it in the README.
- **Exact name matching:** The legacy code matches Backstage passes, Good Wine and B-DAWG Keychain by **exact** name (`==`), not by prefix. Exact matching is the decided design; do not generalise (e.g. `StartsWith("Backstage passes")`) without the user explicitly asking.
