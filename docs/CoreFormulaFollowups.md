# Core formula follow-ups — SAM_Mollier PR record

PR: [SAM-BIM/SAM_Mollier#18](https://github.com/SAM-BIM/SAM_Mollier/pull/18). Branch `fix/mollier-core-formulas`; base `sow/2027-Q1` @ `71af0e4f7f676c3d1de4d29b9aa7966fc93f2176`.
Validated content SHA: `b1f4c9cd8a228dbb1b2356f07e3d0fda6e1b45fa`. This record is a subsequent docs-only commit; the PR description identifies the final head and hosted checks.

## Current status

Open for owner review. Implementation complete and locally validated; not merged.

## Work completed

- `PickupTemperature(sfp, density, cp)`: corrected to `sfp / (density * cp)`. For SFP 1 with default air properties, rise goes from 0.8375 K to 0.8292 K. Replaced the two tests that pinned the old formula. **Behavior change:** `UpdateProcesses` uses the one-argument overload, so air handling unit results move by about 1% of the fan temperature rise.
- `SpecificHeatCapacity_Water`: fixed the polynomial to multiply each coefficient by `Pow(T, n)` (expected 4.2200 / 4.1908 / 4.1827 / 4.2231 at 0/20/50/100 °C; old value at 100 °C was 4.0110).
- `RelativeHumidity_ByPartialVapourPressure`: returns percent (1000/2000 Pa -> 50); `RelativeHumidity_ByDryBulbTemperature` inherits the fix. Added missing unit documentation.
- `SaturationDiagramPoint`: returns null for negative humidity ratio; zero input seeds from saturation humidity ratio and finishes valid; positive ordinary inputs follow the unchanged algorithm.

## Files changed

- `SAM_Mollier/SAM.Core.Mollier/Query/PickupTemperature.cs`
- `SAM_Mollier/SAM.Core.Mollier/Query/SpecificHeatCapacity.cs`
- `SAM_Mollier/SAM.Core.Mollier/Query/RelativeHumidity.cs`
- `SAM_Mollier/SAM.Core.Mollier/Query/SaturationDiagramPoint.cs`
- `SAM.Core.Mollier.Tests/Query/PickupTemperatureTests.cs`
- `SAM.Core.Mollier.Tests/Query/CoreFormulaFollowupTests.cs` (new)
- `docs/CoreFormulaFollowups.md` (this record)

## Validation (local, at content SHA `b1f4c9c`)

- Pre-fix targeted suite: **7 failed, 37 passed** (PickupTemperature, water specific heat, RH helpers); zero-humidity `SaturationDiagramPoint` timed out at 5 s and failed.
- `dotnet test SAM.Core.Mollier.Tests\SAM.Core.Mollier.Tests.csproj -c Release --no-build --nologo -v:m` — **45 passed, 0 failed** (22 existing + 23 new/updated).
- `dotnet build SAM_Mollier.sln -c Release --nologo -v:m` — **0 errors**.

## Unresolved issues, risks, blockers

- Hosted checks at the final PR head after this record commit.
- Shared CI test step is in PR #17 (`fix/mollier-json-roundtrip`); merge PR #17 before this PR so CI executes the tests.
- Report-only, not changed: `CoolingProcess_ByEnthalpyDifference` ignores its `efficiency` argument (owner decision needed); two wet-bulb methods remain different (pre-existing).

## Recommended next step

Owner review and merge PR #18 into `sow/2027-Q1` after PR #17 and hosted checks pass. After merge, add the `PROJECT_PROGRESS.md` closeout on `sow/2027-Q1`.
