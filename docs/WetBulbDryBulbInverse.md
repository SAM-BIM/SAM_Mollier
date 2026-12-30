# Wet-bulb to dry-bulb inverse fix — SAM_Mollier PR record

PR: [SAM-BIM/SAM_Mollier#16](https://github.com/SAM-BIM/SAM_Mollier/pull/16). Branch `fix/wet-bulb-dry-bulb-inverse`; base `sow/2027-Q1` at `ed8a7246df3f90f7c894b6e4863aec05840429b1`.
Validated content SHA: `e62c647e4ad16503eb096533cd884a82e545d66b` (`fix: invert SI wet-bulb humidity ratio for dry-bulb temperature`). This record is a subsequent docs-only commit; the PR description identifies the final PR head and hosted check status.

## Current status

Open for owner review. Implementation complete and locally validated; not merged. No correction to `e62c647` was needed after review.

## Work completed

- Root cause: `SAM_Mollier/SAM.Core.Mollier/Query/DryBulbTemperature.cs` — `Query.DryBulbTemperature_ByWetBulbTemperatureAndHumidityRatio` evaluated the ASHRAE **IP** formula (1093 / 0.556 / 0.240 / 0.444) with **SI** Celsius/Pa inputs, so it did not invert `Query.HumidityRatio_ByWetBulbTemperature`.
- Concrete reproduction before the fix (machine-local harness `C:\Users\michal\AppData\Local\Temp\opencode\mollier-review-harness`): `Tdb = 30 °C`, `Twb = 20 °C`, `p = 101325 Pa` gives `x = 0.010504` from `HumidityRatio_ByWetBulbTemperature`, and the old inverse returned **38.4757 °C** instead of **30 °C**.
- Fix: algebraically invert the existing SI `HumidityRatio_ByWetBulbTemperature` equations for both `Twb >= 0` and `Twb < 0` branches; add NaN/Infinity/zero-denominator guards. No public API, parameter or unit change. Added the repository SPDX/copyright header to the modified C# file (required by the `spdx` workflow for changed `.cs` files).
- Added regression tests covering positive and negative wet-bulb round-trips at multiple pressures, the `Twb = 0` boundary, saturated states and NaN inputs.

## Files changed

- `SAM_Mollier/SAM.Core.Mollier/Query/DryBulbTemperature.cs` (content commit `e62c647`)
- `SAM.Core.Mollier.Tests/Query/DryBulbTemperatureByWetBulbTemperatureAndHumidityRatioTests.cs` (new, 14 tests; content commit `e62c647`)
- `docs/WetBulbDryBulbInverse.md` (this PR record, docs-only commit)

## Decisions and assumptions

- Kept the existing SI correlation in `HumidityRatio_ByWetBulbTemperature` as the source of truth and solved it exactly for dry-bulb temperature, rather than converting the old IP formula from Fahrenheit (which would retain a different coefficient set and break exact round-trip consistency).
- Left other confirmed defects found during the deep review out of this PR so the change remains a single-defect, minimal fix; they are recorded in the machine-local deep-review ledger `C:\Users\michal\Documents\GitHub\SAM-BIM\SAM_Mollier-deep-review-findings-2026-12-30.md`.

## Validation (local, at content SHA `e62c647`)

- `git show --check e62c647` — clean, exit 0.
- `git diff --check` — clean, exit 0.
- `dotnet build SAM_Mollier.sln -c Release --nologo -v:m` with `APPDATA` set to a temporary directory (installed `%APPDATA%\SAM` untouched) — Build succeeded, **0 errors, 25 pre-existing warnings**.
- `dotnet test SAM.Core.Mollier.Tests\SAM.Core.Mollier.Tests.csproj -c Release --no-build --nologo -v:m` — **Passed 36, Failed 0, Skipped 0** (22 existing + 14 new).
- Post-fix machine-local harness reproduction — inverse of `30/20/101325` returns **30.0000 °C**.
- Three independent review passes:
  1. Pass 1 (orchestrator): **PASS** — checked formula derivation for both branches, guards, diff scope, baseline/after build and tests.
  2. Pass 2 (edge cases; fresh `samoffline/Glimmer-IQ2-SAM#high` 32K session): **PASS** — algebra, `Twb = 0` boundary, saturation invariant, NaN/Infinity/zero-denominator guards; targeted 14/14 tests passed.
  3. Pass 3 (scope/regression/minimality; fresh `samoffline/Glimmer-IQ2-SAM#high` 32K session): **PASS** — only intended files changed, no `PROJECT_PROGRESS.md`/`AGENTS.md`/`CLAUDE.md` change, 36/36 tests passed.
- GitHub checks: to be evaluated at the final PR head after this record commit.

## Unresolved issues, risks, blockers

- No known product risk for this fix. Hosted `build` and `spdx` checks remain to be observed on the final PR head.
- Other deep-review findings are follow-ups only and are not changed by this PR.

## Recommended next step

Owner review and merge PR #16 into `sow/2027-Q1` after hosted checks pass. After merge, add the `PROJECT_PROGRESS.md` closeout on `sow/2027-Q1` with the merge SHA as a docs-only `[skip ci]` commit.
