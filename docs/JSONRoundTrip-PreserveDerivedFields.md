# JSON round-trip preserves derived fields — SAM_Mollier PR record

PR: [SAM-BIM/SAM_Mollier#17](https://github.com/SAM-BIM/SAM_Mollier/pull/17). Branch `fix/mollier-json-roundtrip`; base `sow/2027-Q1` @ `71af0e4f7f676c3d1de4d29b9aa7966fc93f2176`.
Validated content SHA: `93f4feeb62c4a41bf34a15ca471ab55d6fc2e5f2`. This record is a subsequent docs-only commit; the PR description identifies the final head and hosted checks.

## Current status

Open for owner review. Implementation complete and locally validated; not merged.

## Work completed

- Root cause: subclasses declared `FromJsonObject` / `ToJsonObject` without `override`, creating new virtual slots. Base JSON constructors and virtual/interface calls bypassed derived fields.
- Added `override` in `MollierProcess`, `ConstantValueCurve`, `ConstantTemperatureCurve`, `ConstantEnthalpyCurve`, `MollierLine`, `MollierSensibleHeatRatioLine`, `UICoolingProcess`, `UIMollierPoint`, and `UIMollierZone`.
- Fixed recursive `FromJsonObject` calls in the three constant-curve classes to call `base.FromJsonObject`.
- Added public `JsonObject` constructors to `MollierLine` and `MollierSensibleHeatRatioLine`, so `Query.IJSAMObject` creates the concrete line instead of `JSAMObjectWrapper`.
- Existing files containing `Efficiency` now load the stored value (for example 0.8) instead of falling back to 1. JSON key names unchanged.
- Added Geometry project reference to `SAM.Core.Mollier.Tests` and a solution-wide CI test step in `.github/workflows/build.yml`.

## Files changed

- `SAM_Mollier/SAM.Core.Mollier/Classes/ConstantEnthalpyCurve.cs`, `ConstantTemperatureCurve.cs`, `ConstantValueCurve.cs`, `MollierLine.cs`, `MollierProcess.cs`, `MollierSensibleHeatRatioLine.cs`
- `SAM_Mollier/SAM.Geometry.Mollier/Classes/UICoolingProcess.cs`, `UIMollierPoint.cs`, `UIMollierZone.cs`
- `.github/workflows/build.yml`
- `SAM.Core.Mollier.Tests/SAM.Core.Mollier.Tests.csproj`
- `SAM.Core.Mollier.Tests/Classes/JSONRoundTripTests.cs` (new)
- `docs/JSONRoundTrip-PreserveDerivedFields.md` (this record)

## Decisions and assumptions

- Kept all existing JSON key names.
- Checked field initializers do not overwrite loaded values (including `CoolingProcess.Efficiency = 0.8` and `UICoolingProcess.Realistic = true`).
- `MollierGroup.GetEnumerator` CS0108 left unchanged as instructed.

## Validation (local, at content SHA `93f4fee`)

- Pre-fix reproduction in temporary detached worktree at `71af0e4` (same tests, excluding the direct-recursion test): **7 failed, 10 passed** — CoolingProcess efficiency, ConstantTemperatureCurve, ConstantEnthalpyCurve, MollierSensibleHeatRatioLine, UICoolingProcess, UIMollierPoint, UIMollierZone lost data. Direct `ConstantValueCurve.FromJsonObject` self-recursed pre-fix.
- `dotnet test SAM_Mollier.sln -c Release --no-build --nologo -v:m` — **54 passed, 0 failed** (22 existing + 32 new cases).
- `dotnet build SAM_Mollier.sln -c Release --no-incremental --nologo -v:m` — **0 errors, 0 CS0114 warnings**; CS0108 on `MollierGroup.GetEnumerator` left alone.
- Tests cover ToJsonObject -> JSON text -> `SAM.Core.Query.IJSAMObject` for concrete process, curve and line types; `UIMollierProcess` holding `CoolingProcess` with efficiency 0.8; `UIMollierPoint` and `UIMollierZone` called through base references; older JSON without the new keys.

## Unresolved issues, risks, blockers

- Hosted checks are evaluated at the final PR head after this record commit.
- PRs B and C depend on this PR's shared solution-wide CI test step; merge this PR first.

## Recommended next step

Owner review and merge PR #17 into `sow/2027-Q1` after hosted checks pass. After merge, add the `PROJECT_PROGRESS.md` closeout on `sow/2027-Q1`.
