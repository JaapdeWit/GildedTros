# Open questions for the Product Owner

Things we would normally confirm with the client/PO before shipping. Until answered, we keep the behavior
below (mostly for **legacy compatibility**: the refactoring must not change existing behavior).
Each entry is enforced in code and pinned by tests, so changing a decision later is deliberate and visible.

Spec = `GildedTrosRequirements.txt`. "Legacy oracle" = `CSharp/GildedTros.Tests/Characterization/LegacyEquivalenceTest.cs`,
which compares every combination of a test grid with a frozen copy of the original algorithm.

| # | Question | Current behavior (kept) | Why | Suggested improvement |
|---|---|---|---|---|
| 1 | Should backstage passes (and other special items) be recognized by **exact name** only? | Exact, case-sensitive matching. Only `"Backstage passes for Re:factor"` and `"Backstage passes for HAXX"` are passes; `"Backstage passes for TAFKAL80ETC"`, `"good wine"`, `null` and `""` are standard items. | Legacy compatibility (`==` in the original code). | Match backstage passes on a prefix (e.g. `StartsWith("Backstage passes")`), or better (strongly recommended): an explicit `Category` property on `Item`, set at item creation, to be discussed with the Item class owner (QA). Name matching is fragile (typos, casing, a new conference silently becomes Standard); an explicit category is verifiable per item, turns new variants into data instead of code changes, and makes behavior auditable. Then `GetCategory()` becomes `item.Category`. |
| 2 | Does Good Wine increase by **2** per day after the sell date? | Yes, `+2` per day after the sell date (`+1` before), capped at 50. | Legacy compatibility; the spec only says it "increases in Quality the older it gets". | Confirm `+2`, or make it a flat `+1`. |
| 3 | What should happen with **out-of-range Quality** (< 0, > 50, or a Keychain that isn't 80)? | No clamping: negative quality stays (standard) or still increases (Good Wine, passes); quality above 50 keeps degrading (standard) or is left as is (Good Wine, passes before the concert); the Keychain keeps whatever quality it has. | Legacy compatibility; the spec states invariants but not how to treat invalid input. | Validate or normalise at the boundary (reject, or clamp to 0..50 and force 80 for legendary items). |
| 4 | Do Smelly items also degrade twice as fast **after** the sell date (`-4` per day)? | *Chosen:* `-2` per day before, `-4` per day after the sell date, never below 0. | Spec: "twice as fast as normal items", and normal items already degrade twice as fast after the sell date. | Confirm `-4` (alternative reading: always `-2`). |
| 5 | Are the backstage thresholds ("10 days or less", "5 days or less") based on SellIn at the **start of the day**? | Yes: `+2` when start-of-day SellIn is 6..10, `+3` when 1..5, `0` when SellIn ≤ 0 (the code checks `< 11` / `< 6` before decrementing). | Legacy compatibility. | Confirm the boundaries; document them in the spec. |
| 6 | Must `SellIn == int.MinValue` behave like the original code? | *Known deviation (after the refactor):* the original code overflows (`SellIn - 1` wraps to `int.MaxValue`, so no double degradation); the new design degrades twice as fast. | Unrealistic input; mimicking an overflow bug is not worth extra code. | Validate SellIn at the boundary, or accept the deviation. |
| 7 | Should a legendary item's SellIn ever change, even when it is negative? | Never changes, whatever its value. | Spec: "never has to be sold"; legacy compatibility. | Confirm; legendary items arguably don't need a SellIn at all. |

## Where it is enforced

| # | Code | Tests (`CSharp/GildedTros.Tests/`) |
|---|---|---|
| 1 | `GildedTros.App/Categorization/ItemNames.cs` (exact `const` names) and `ItemCategorization.cs` (exact `switch`); only the two exact pass names reach `Updaters/BackstagePassItemUpdater.cs` | `BusinessRules/UnrecognizedNameTests.cs`, legacy oracle |
| 2 | `GildedTros.App/Updaters/GoodWineItemUpdater.cs` (`IncreaseQuality(item, SellByDatePassed(item) ? 2 : 1)`) | `GoodWineTests.GoodWine_QualityIncreasesTwiceAsFast_AfterSellDate` |
| 3 | `GildedTros.App/Updaters/ItemUpdater.cs` (`IncreaseQuality`/`DecreaseQuality` only stop at `MaxQuality`/`MinQuality`, never clamp; used by `StandardItemUpdater`, `GoodWineItemUpdater`, `BackstagePassItemUpdater` and `SmellyItemUpdater`); `Updaters/LegendaryItemUpdater.cs` (never touches Quality, so any Keychain quality is kept); `Updaters/BackstagePassItemUpdater.cs` (drop to 0 after the conference also for out-of-range input) | `Updaters/ItemUpdaterTest.cs`, `StandardItemTests.Standard_QualityAbove50_StillDegradesNormally`, `Standard_NegativeQuality_IsLeftUntouched`, `GoodWineTests.GoodWine_QualityAbove50_IsLeftUntouched`, `GoodWine_NegativeQuality_StillIncreases`, `BackstagePassTests.BackstagePass_QualityAbove50_IsLeftUntouchedBeforeConference`, `BackstagePass_NegativeQuality_StillIncreases`, `BackstagePass_QualityDropsToZero_AfterConference`, `LegendaryItemTests.Keychain_KeepsAnyQuality_NotForcedTo80`, `SmellyItemTests.Smelly_QualityAbove50_StillDegrades`, `Smelly_NegativeQuality_IsLeftUntouched` |
| 4 | `GildedTros.App/Updaters/SmellyItemUpdater.cs` (`DecreaseQuality(item, SellByDatePassed(item) ? 4 : 2)`, via named consts) | `BusinessRules/SmellyItemTests.Smelly_QualityDecreasesByFour_AfterSellDate`, `Smelly_QualityNeverBecomesNegative` (the demo items in `ApprovalTest.ThirtyDays` reach 0 before their sell date, so only the rule tests pin `-4`) |
| 5 | `GildedTros.App/Updaters/BackstagePassItemUpdater.cs` (start-of-day `SellIn <= 10` / `<= 5`, before the decrement) | `BackstagePassTests` (boundary rows 11, 10, 6, 5, 1, 0) |
| 6 | `GildedTros.App/Updaters/ItemUpdater.cs` (`SellByDatePassed`, start-of-day `SellIn <= 0`); used by the standard, smelly, Good Wine and backstage pass updaters | `Updaters/ItemUpdaterTest.SellByDatePassed_WhenSellInIsZeroOrLess`; the deviation itself: `StandardItemTests.Standard_SellInAtIntMinValue_DegradesTwiceAndWrapsToIntMaxValue`; to be documented in the README |
| 7 | `GildedTros.App/Updaters/LegendaryItemUpdater.cs` (empty `Update`: no SellIn decrement) | `LegendaryItemTests.Keychain_SellInAndQualityNeverChange` (row SellIn -1) |

Code locations change during the refactoring (updaters in `GildedTros.App/Updaters/`); keep this table up to date.
