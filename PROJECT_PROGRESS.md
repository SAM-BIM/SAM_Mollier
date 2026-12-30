# Project progress: SAM_Mollier (2027-Q1)

Last updated: 2026-12-30. Active quarter: `sow/2027-Q1`. Frozen quarter: `sow/2026-Q4`.

This file starts the 2027-Q1 record. It does not repeat Q4 history: read the frozen Q4 record with `git show fd59a6ccbdce8bfe212d2574f2d358f01b9ca788:PROJECT_PROGRESS.md`.

## Closeout: SAM_Mollier#19 (equipment, weather and Grasshopper follow-ups) - 2026-12-30

- **PR/status:** [SAM_Mollier#19](https://github.com/SAM-BIM/SAM_Mollier/pull/19) merged into `sow/2027-Q1` as `af34dd6afd5486d7e24348f09e9b6b311d19fe0e` on 2026-12-30, on the owner's instruction. Original base `71af0e4f7f676c3d1de4d29b9aa7966fc93f2176`; validated content SHA `a19fe8272a3667720fc363600c1dbb4dead40583`; PR head after merging updated `sow/2027-Q1` `46db66132b71850b0a786f6e83e175f30e39759d`.
- **Work:** fixed BUG-07/08/09/11: `SimpleEquipmentType` checks `FanProcess` before `HeatingProcess`; `WeatherYear.WeatherMollierPoints` advances `dateTime` with `AddDays(1)`; Grasshopper `SAMMollierEpsilonByWaterTemperature` outputs temperature-dependent `epsilon` and fixed `epsilon_cw0` to the existing output; `BoundingBox` casts base `MollierGroup`. Added sibling `SAM.Mollier.Extensions.Tests` project with SimpleEquipmentType and WeatherMollierPoints tests; added it to `SAM_Mollier.sln` and ignored its output.
- **Files changed:** `SAM_Mollier/SAM.Analytical.Mollier/Query/SimpleEquipmentType.cs`; `SAM_Mollier/SAM.Weather.Mollier/Query/WeatherMollierPoints.cs`; `Grasshopper/SAM.Core.Grasshopper.Mollier/Component/SAMMollierEpsilonByWaterTemperature.cs`; `Grasshopper/SAM.Geometry.Grasshopper.Mollier/Query/BoundingBox.cs`; new `SAM.Mollier.Extensions.Tests/` project and tests; `SAM_Mollier.sln`; `.gitignore`; PR record `docs/EquipmentWeatherGrasshopperFollowups.md`.
- **Decisions/assumptions:** added no workflow edit to avoid conflict; #17's solution-wide CI test step runs both test projects. Grasshopper items compile/static only; no Rhino/Grasshopper host run. Report-only owner decisions unchanged: `CoolingProcess_ByEnthalpyDifference` ignores `efficiency`; wet-bulb methods differ; Grasshopper `epsilon_cw0` rounding may be intended.
- **Validation:** local pre-fix 3 failed/5 passed in Extensions; post-fix Extensions 8/8 and Core 36/36; pre-merge combined check with #17/#18 63 + 8 passed. Hosted PR checks at head `46db661`: `build` pass (2m47s), log shows "Run tests" ran both projects — Extensions 8 passed, Core 63 passed; `spdx` pass (4s). Post-merge `sow/2027-Q1` build run [52754331735](https://github.com/SAM-BIM/SAM_Mollier/actions/runs/52754331735) passed, both projects 63 + 8 passed at `af34dd6a`. This closeout is docs-only `[skip ci]`; no post-closeout build is triggered.
- **Remaining gaps/risks:** Grasshopper fixes in #19 have not been run in Rhino/Grasshopper; no other known gap.
- **Exact next step:** none open for #17–#19; continue from `sow/2027-Q1`. Report-only owner decisions remain as recorded in the workspace ledger.

## Closeout: SAM_Mollier#18 (core formula follow-ups) - 2026-12-30

- **PR/status:** [SAM_Mollier#18](https://github.com/SAM-BIM/SAM_Mollier/pull/18) merged into `sow/2027-Q1` as `4dc8981c1d14a2c460ef0c9e4db463608a760351` on 2026-12-30, on the owner's instruction. Original base `71af0e4f7f676c3d1de4d29b9aa7966fc93f2176`; validated content SHA `b1f4c9cd8a228dbb1b2356f07e3d0fda6e1b45fa`; PR head after merging updated `sow/2027-Q1` `46e923dc9c7944c71dc23f9f9977d8288f53ceda`.
- **Work:** fixed BUG-03/04/05/06: `PickupTemperature(sfp, density, cp)` now uses `sfp / (density * cp)`; `SpecificHeatCapacity_Water` multiplies each coefficient by `Pow(T, n)`; `RelativeHumidity_ByPartialVapourPressure` returns percent (and `RelativeHumidity_ByDryBulbTemperature` inherits it) with unit docs; `SaturationDiagramPoint` returns null for negative input and fixes the zero-humidity infinite loop while leaving positive results unchanged. Replaced the two tests that pinned the old PickupTemperature formula.
- **Files changed:** `SAM_Mollier/SAM.Core.Mollier/Query/PickupTemperature.cs`, `SpecificHeatCapacity.cs`, `RelativeHumidity.cs`, `SaturationDiagramPoint.cs`; `SAM.Core.Mollier.Tests/Query/PickupTemperatureTests.cs`; new `SAM.Core.Mollier.Tests/Query/CoreFormulaFollowupTests.cs`; PR record `docs/CoreFormulaFollowups.md`.
- **Decisions/assumptions:** behavior note — `UpdateProcesses` uses the one-argument PickupTemperature overload, so AHU results move by about 1% of the fan temperature rise. Left report-only owner decisions unchanged: `CoolingProcess_ByEnthalpyDifference` ignores `efficiency`; wet-bulb methods remain different.
- **Validation:** local pre-fix 7 failed/37 passed (zero-humidity saturation timed out at 5 s); post-fix 45 passed on content `b1f4c9c`; pre-merge combined check with #17/#19 63 passed. Hosted PR checks at head `46e923d` (after merging updated `sow/2027-Q1`): `build` pass (2m26s), log shows "Run tests" ran 63 passed; `spdx` pass (4s). Post-merge `sow/2027-Q1` build run [52753273295](https://github.com/SAM-BIM/SAM_Mollier/actions/runs/52753273295) passed, 63 tests passed at `4dc8981c`. This closeout is docs-only `[skip ci]`; no post-closeout build is triggered.
- **Remaining gaps/risks:** report-only owner decisions listed above; none known for these fixes.
- **Exact next step:** merge #19 (updated from `sow/2027-Q1` so CI runs its tests and shows both test projects).

## Closeout: SAM_Mollier#17 (JSON round trips preserve derived fields) - 2026-12-30

- **PR/status:** [SAM_Mollier#17](https://github.com/SAM-BIM/SAM_Mollier/pull/17) merged into `sow/2027-Q1` as `f700610f8053d05a304a79b0a18cc99d1f5f71d9` on 2026-12-30, on the owner's instruction. Base `71af0e4f7f676c3d1de4d29b9aa7966fc93f2176`; validated content SHA `93f4feeb62c4a41bf34a15ca471ab55d6fc2e5f2`; final PR head `b67ac4a5b472a28d2197c4c597fcdaf9ea170553`.
- **Work:** fixed BUG-02/BUG-10 JSON hiding: added `override` to `FromJsonObject`/`ToJsonObject` in `MollierProcess`, `ConstantValueCurve`, `ConstantTemperatureCurve`, `ConstantEnthalpyCurve`, `MollierLine`, `MollierSensibleHeatRatioLine`, `UICoolingProcess`, `UIMollierPoint`, `UIMollierZone`; fixed recursive constant-curve calls; added `JsonObject` constructors to `MollierLine` and `MollierSensibleHeatRatioLine`; added solution-wide "Run tests" step to `.github/workflows/build.yml` and referenced `SAM.Geometry.Mollier` from `SAM.Core.Mollier.Tests`. JSON key names unchanged.
- **Files changed:** the nine classes above; `.github/workflows/build.yml`; `SAM.Core.Mollier.Tests/SAM.Core.Mollier.Tests.csproj`; new `SAM.Core.Mollier.Tests/Classes/JSONRoundTripTests.cs`; PR record `docs/JSONRoundTrip-PreserveDerivedFields.md`.
- **Decisions/assumptions:** kept existing JSON keys and field initializers; left pre-existing CS0108 on `MollierGroup.GetEnumerator` unchanged; this PR's CI test step is shared infrastructure for #18/#19.
- **Validation:** local `dotnet build SAM_Mollier.sln -c Release --no-incremental` 0 errors / 0 CS0114; `dotnet test SAM_Mollier.sln -c Release --no-build --nologo -v:m` 54/54 passed (22 existing + 32 new); pre-fix 7 failed/10 passed. Hosted at PR head: `build` pass (2m46s), `spdx` pass (3s). Post-merge `sow/2027-Q1` build run [52752332968](https://github.com/SAM-BIM/SAM_Mollier/actions/runs/52752332968) passed; log shows "Run tests" ran 54 passed at `f700610f`. This closeout is docs-only `[skip ci]`; no post-closeout build is triggered.
- **Remaining gaps/risks:** none known. Follow-ups #18/#19 use this PR's test step.
- **Exact next step:** merge #18 (updated from `sow/2027-Q1` so CI runs its tests), then #19.

## Closeout: SAM_Mollier#16 (wet-bulb to dry-bulb inverse) - 2026-12-30

- **PR/status:** [SAM_Mollier#16](https://github.com/SAM-BIM/SAM_Mollier/pull/16) merged into `sow/2027-Q1` as `4fe971b1173bc9046dce99cc222fd8952803bd6d` on 2026-12-30, on the owner's instruction. Base `ed8a7246df3f90f7c894b6e4863aec05840429b1`; validated content SHA `e62c647e4ad16503eb096533cd884a82e545d66b`; final PR head `a08c6afbd51de7b75511d68051e4ddba0958c36c`.
- **Work:** fixed `Query.DryBulbTemperature_ByWetBulbTemperatureAndHumidityRatio` in `SAM_Mollier/SAM.Core.Mollier/Query/DryBulbTemperature.cs`. The method used the ASHRAE IP formula (1093/0.556/0.240/0.444) with SI Celsius/Pa inputs; `30/20/101325` returned 38.4757 °C. It now exactly inverts the SI `HumidityRatio_ByWetBulbTemperature` equations for both `Twb >= 0` and `Twb < 0`, with NaN/Infinity/zero-denominator guards. Added SPDX/copyright header to the changed C# file. Added 14 round-trip/boundary/NaN tests in `SAM.Core.Mollier.Tests/Query/DryBulbTemperatureByWetBulbTemperatureAndHumidityRatioTests.cs`. No API/parameter/unit change; no unrelated source changed.
- **Files changed:** `SAM_Mollier/SAM.Core.Mollier/Query/DryBulbTemperature.cs`; new `SAM.Core.Mollier.Tests/Query/DryBulbTemperatureByWetBulbTemperatureAndHumidityRatioTests.cs`; PR record `docs/WetBulbDryBulbInverse.md`. This closeout is the only additional `PROJECT_PROGRESS.md` change.
- **Decisions/assumptions:** kept the existing SI wet-bulb correlation as the source of truth and solved it algebraically; kept the PR single-defect and left other deep-review findings as separate follow-ups recorded in the machine-local ledger `C:\Users\michal\Documents\GitHub\SAM-BIM\SAM_Mollier-deep-review-findings-2026-12-30.md`.
- **Validation:** local `git show --check` and `git diff --check` clean; `dotnet build SAM_Mollier.sln -c Release --nologo -v:m` (temporary `APPDATA`, installed `%APPDATA%\SAM` untouched) 0 errors/25 pre-existing warnings; `dotnet test SAM.Core.Mollier.Tests\SAM.Core.Mollier.Tests.csproj -c Release --no-build --nologo -v:m` 36/36 passed (22 existing + 14 new); post-fix harness returned 30.0000 °C; 3 independent review passes accepted (orchestrator plus two fresh Glimmer IQ2_XS 32K high sessions); GitHub checks at final PR head: `build` pass, `spdx` pass.
- **Remaining gaps/risks:** none known for this fix. Other confirmed deep-review defects are recorded in the machine-local ledger as follow-ups and are not part of this PR. This closeout is a docs-only `[skip ci]` commit; no post-closeout build is triggered.
- **Exact next step:** continue from `sow/2027-Q1`; handle the separate deep-review follow-ups outside this closeout. No open follow-up for #16.

## Closeout: SAM_Mollier#15 (CalculateLoads optional-input null guard) - 2026-12-29

- **PR/status:** [SAM_Mollier#15](https://github.com/SAM-BIM/SAM_Mollier/pull/15) merged into `sow/2027-Q1` as `ac84e488b2d88b8e3fef4f36447e73d2a4d4e6de` on 2026-12-29, on the owner's instruction. Base `786675bbc484314722ff7b4cc1a90cd8c8d46d61`; validated content SHA `19b7fe0b400d88041ddbe109d9da22010c955015`; final PR head `1aa54227d1f7aa9cb3c9ee2ef1b74614d9068d87`.
- **Work:** one-line null guard in `Grasshopper/SAM.Analytical.Grasshopper.Mollier/Component/SAMMollierCalculateLoads.cs` (`inside != null && outside != null && inside.Pressure != outside.Pressure`). Missing optional `inside_`/`outside_` inputs now skip infiltration without a `NullReferenceException`; both-present pressure mismatch error and infiltration behavior are unchanged. No other source, project, workflow or parameter metadata changed.
- **Files changed:** `Grasshopper/SAM.Analytical.Grasshopper.Mollier/Component/SAMMollierCalculateLoads.cs`; PR record `docs/CalculateLoads-NullGuard.md`.
- **Decisions/assumptions:** kept the one-line guard; exact pressure equality (`!=`) left unchanged; repository has no test project covering Grasshopper components, so live host verification was done in a temporary `Rhino.Testing` project outside the repo.
- **Validation:** local `git show --check`; `dotnet build SAM_Mollier.sln -c Release` (0 errors, 25 pre-existing warnings; temporary APPDATA so installed `%APPDATA%\SAM` was untouched); `dotnet test SAM.Core.Mollier.Tests` (22/22 passed); live headless Rhino 8 + Grasshopper host test via McNeel `Rhino.Testing` (6/6 passed: both missing, either missing, equal pressure, different pressure; worktree GHA SHA-256 `5C62105D734F9DB86C0D0B4E13424C4A9F4BC932812D17D6007F18704D95F4A7`; machine-local evidence `C:\Users\michal\AppData\Local\Temp\opencode\mollier-null-guard\RhinoTest`); 3 independent review passes accepted; Glimmer IQ2_XS read-only task cards accepted. GitHub checks at final PR head: `build` pass, `spdx` pass.
- **Remaining gaps/risks:** none known. This closeout is a docs-only `[skip ci]` commit; no post-closeout build is triggered.
- **Exact next step:** continue new work from `sow/2027-Q1`; no open follow-up for this fix.

## Closeout: SAM_Mollier#14 (2027-Q1 bootstrap) - 2026-12-29

- **PR/status:** [SAM_Mollier#14](https://github.com/SAM-BIM/SAM_Mollier/pull/14) merged into `sow/2027-Q1` at `c3957d90104e125356f7f2b5e7485c7a69a41467` on 2026-12-29, on the owner's instruction.
- **Work:** agent files restored from Q4 with 2027-Q1 references (stale Q4 wording corrected before merge), progress record started, 3 deferred internal files removed (lists in the PR).
- **Validation:** PR checks passed; post-merge runs: [Build (Windows) success](https://github.com/SAM-BIM/SAM_Mollier/actions/runs/52579445372).
- **Remaining gaps:** no review was posted. Removed files remain on `sow/2026-Q4`.
- **Follow-up:** keep `sow/2027-Q1` open until the end of March 2027, then release to `master` through `release/2027-Q1` without the internal agent files.

## Frozen Q4 reference

- Frozen branch: `sow/2026-Q4` at `fd59a6ccbdce8bfe212d2574f2d358f01b9ca788`. Do not commit to it, except a post-merge docs-only closeout the owner has approved.
- Q4 release: `master` at `c046e8fa06ea59fecf086d9c4fef68d69f90d5e1` after [SAM-BIM/SAM_Mollier#13](https://github.com/SAM-BIM/SAM_Mollier/pull/13) (release PR, merged by the owner).

## Unfinished work carried into 2027-Q1

- No open item is named in the Q4 release entry. Check open PRs and the frozen Q4 record before starting 2027-Q1 work.

## Log

- 2026-12-29: `sow/2027-Q1` created from `master`. `AGENTS.md` and `CLAUDE.md` restored from the frozen Q4 commit; quarter references updated. Deferred internal documents removed in the bootstrap PR (lists in its description).
