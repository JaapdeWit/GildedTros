# AGENTS.md - Gilded Tros Refactoring & Feature Implementation (C#)

## 1. Project Context & Objective
This repository contains the **Gilded Tros** inventory management system (C#).
Our goal is twofold:
1. **Safely refactor** the existing legacy `UpdateQuality` logic into clean, maintainable, SOLID-compliant C# code.
2. **Implement a new feature**: support for **Smelly items** (`"Duplicate Code"`, `"Long Methods"`, `"Ugly Variable Names"`), which degrade in Quality twice as fast as normal items.

## Repository & Tooling
- Only the `CSharp/` folder is in scope; ignore any other language folders.
- Solution: `CSharp/GildedTros.sln`, with a single project `CSharp/GildedTros.App` (`net10.0`) that contains **both** app code and tests (xUnit 2.9.3 + ApprovalTests 7.0.0).
- Run tests with `dotnet test CSharp/GildedTros.sln`.
- `ApprovalTest` uses `DiffReporter`, which opens a diff tool on failure and can hang non-interactive runs. Do not change the reporter without asking.
- `*.received.*` files are git-ignored and must never be committed; `*.approved.*` files must be committed.

## 2. Hard Constraints (DO NOT VIOLATE)
- **NEVER modify the `Item` class** (properties, constructors, methods, or namespace).
- **NEVER alter the `Items` property** signature/type on the main inventory class (making `Items` and `UpdateQuality` `static` is allowed if needed, otherwise keep existing signatures intact).
  - Note: in code, `Items` is actually a private field `IList<Item> Items` on class `GildedTros` (the requirements call it a property). Do not change its name or type.
- **Do not change existing business behavior** for legacy items during refactoring. All existing edge cases must remain 100% identical.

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
Follow this strict sequence. Do not skip steps:

1. **Characterization / Approval Tests First:**
   - Before touching any production code, ensure comprehensive unit tests and/or approval (golden master) tests cover all existing item types, boundary values (`SellIn` around 11, 10, 6, 5, 1, 0, -1; `Quality` around 0, 1, 49, 50, 80), and multi-day simulations (e.g., 30 days).
   - `ApprovalTest.ThirtyDays.approved.txt` already contains the **target** output (requirements incl. Smelly items), not the legacy output, and the test is currently commented out by the user. It is the acceptance test for step 3, not a baseline for step 2. For behavior-preserving refactoring, the legacy characterization must come from separate tests (or a separate legacy approved file).
   - Run `dotnet test` and confirm all baseline characterization tests pass.
2. **Incremental Refactoring:**
   - Refactor `UpdateQuality` in small, behavior-preserving steps.
   - Prefer clean object-oriented design (e.g., Strategy Pattern / Item Updater factory) to eliminate deeply nested `if/else` statements and magic strings.
   - Keep classes small, cohesive, and single-responsibility.
   - Run `dotnet test` after **every** change.
3. **Add Smelly Items Feature:**
   - Write unit tests for `"Duplicate Code"`, `"Long Methods"`, and `"Ugly Variable Names"` (both before and after the sell date, plus `Quality = 0` lower bound).
   - Implement the Smelly item updater cleanly within the refactored architecture without modifying existing item updaters.
4. **Final Verification & Review:**
   - Verify `Item.cs` has zero git diffs (`git diff -- CSharp/GildedTros.App/Item.cs` must be empty).
   - Ensure all tests pass, code formatting is clean, and naming is clear and idiomatic C#.

## 5. Coding Standards (C#)
- Target idiomatic, modern C# consistent with the repository's `.csproj` target framework.
- Use clear, descriptive names; avoid magic numbers and duplicated string literals (use constants).
- Favor composition and polymorphism (e.g., `IItemUpdateStrategy`) over switch/if-else chains on item names.
- Keep methods short and focused on a single level of abstraction.

## 6. Agent Behavior Rules
- **Explain before big structural changes:** Briefly outline the proposed class/pattern structure before creating multiple new files.
- **Small diffs:** Make incremental edits rather than rewriting the entire codebase in a single step.
- **Test-driven verification:** Always run `dotnet test` (or provide the exact command) after code changes and report test results.
- **No unrequested git operations:** Never commit, push or rewrite git history unless the user explicitly asks; keep changes in the working tree for review.
- **Exact name matching:** The legacy code matches Backstage passes, Good Wine and B-DAWG Keychain by **exact** name (`==`), not by prefix. Refactoring must preserve exact-name matching. Generalising (e.g. `StartsWith("Backstage passes")`) is a design decision to make explicitly with the user, not silently.
