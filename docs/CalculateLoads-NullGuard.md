# CalculateLoads optional-input null guard — SAM_Mollier PR record

PR: [SAM-BIM/SAM_Mollier#15](https://github.com/SAM-BIM/SAM_Mollier/pull/15). Branch `feature/fix-calculate-loads-null-guard`, base `sow/2027-Q1` @ `c3957d90104e125356f7f2b5e7485c7a69a41467`.
Validated content SHA: `19b7fe0b400d88041ddbe109d9da22010c955015` (`fix: guard optional Mollier load inputs`). This record is a subsequent docs-only commit; the PR description identifies the final PR head and hosted check status.

## Current status

Open for owner review. Implementation complete, locally validated including a live headless Rhino 8 + Grasshopper host test, not merged. No correction to `19b7fe0` was needed.

## Work completed

- `Grasshopper/SAM.Analytical.Grasshopper.Mollier/Component/SAMMollierCalculateLoads.cs`: guarded the pressure check with `inside != null && outside != null`.
- Root cause: `inside_` and `outside_` are optional Grasshopper inputs; `SolveInstance` sets missing inputs to `null`; the previous `if (inside.Pressure != outside.Pressure)` dereferenced `null` when either input was missing.
- Behavior: when either optional input is missing, the pressure check and infiltration calculation are skipped (infiltration gains stay 0) with no runtime error; when both are present, the existing pressure-mismatch error and infiltration calculation are unchanged.
- Checked callers/helpers: `TryGetInfiltrationGains`, `SensibleLoad` and `LatentLoad` already null-guard their inputs.
- No other source, project, workflow, parameter metadata or test file changed. No automated test added: the only test project (`SAM.Core.Mollier.Tests`) targets `SAM.Core.Mollier` and no test project covers Grasshopper components; a new Grasshopper test project is not proportionate for this one-line guard.

## Decisions and assumptions

- Kept the fix as a one-line guard in the existing condition rather than restructuring `SolveInstance`.
- Exact pressure equality (`!=`) is existing behavior and was left unchanged per task scope.
- A standalone `GH_Component` harness outside the host cannot construct the component and hung; live verification was done in a real headless Rhino 8 + Grasshopper host using McNeel `Rhino.Testing` in a temporary project outside the repository. `%APPDATA%\Grasshopper\Libraries\SAM.ghlink` was temporarily redirected to the worktree `build\` directory for the run and then restored byte-for-byte (SHA-256 verified); installed `%APPDATA%\SAM` was not modified.

## Files changed

- `Grasshopper/SAM.Analytical.Grasshopper.Mollier/Component/SAMMollierCalculateLoads.cs` (1 line, content commit `19b7fe0`)
- `docs/CalculateLoads-NullGuard.md` (this PR record, docs-only commit)

## Validation (local, at content SHA `19b7fe0`)

- `git show --check 19b7fe0`: clean, exit 0.
- `dotnet build SAM_Mollier.sln -c Release --nologo -v:m` with `APPDATA` set to a temporary directory (so PostBuild copies went to temp, not installed `%APPDATA%\SAM`): Build succeeded, 0 errors, 25 pre-existing warnings.
- `dotnet test SAM.Core.Mollier.Tests\SAM.Core.Mollier.Tests.csproj -c Release --no-build`: Passed 22, Failed 0, Skipped 0.
- Installed `%APPDATA%\SAM\SAM.Analytical.Grasshopper.Mollier.dll` verified unchanged (timestamp unchanged; build output written to temp APPDATA and repo `build\`).
- Live headless Rhino 8 + Grasshopper host test (machine-local temporary project `C:\Users\michal\AppData\Local\Temp\opencode\mollier-null-guard\RhinoTest`, `dotnet test RhinoTest.csproj --nologo -v:minimal`): **6/6 passed** with the worktree-built `SAM.Analytical.Grasshopper.Mollier.gha` (SHA-256 `5C62105D734F9DB86C0D0B4E13424C4A9F4BC932812D17D6007F18704D95F4A7`) loaded by Grasshopper from the worktree build path and emitted by `ComponentGuid`. Real Grasshopper `CollectData`/`ComputeData` cases: both inputs missing, only inside missing, only outside missing (no exception, no runtime errors, infiltration outputs 0), both present with equal pressure (no errors, outputs set), both present with different pressure (existing error message and early return, no outputs).
- Three independent review passes:
  1. Bug/behavior: PASS — base source at `c3957d9` normalizes missing inputs to `null` then dereferences `inside.Pressure`/`outside.Pressure`; the guard prevents the `NullReferenceException`.
  2. Edge cases: PASS — both null, only inside present, only outside present skip the pressure check and infiltration; both present with equal pressure keeps the existing infiltration path; both present with different pressure keeps the existing error and early return.
  3. Scope/minimality/regression: PASS — one file, one line; no API/GUID/parameter/version change; branch based on `origin/sow/2027-Q1` `c3957d9`; working tree clean before the record commit.
- Glimmer IQ2_XS read-only task cards 1 and 2 independently confirmed the fix is correct/minimal and no extra guard or test is needed. Effective reasoning setting: `low` with a 1,024-token budget (SAM Offline manager override).

## Unresolved issues, risks, blockers

- No known product risk. Hosted CI on the final record commit remains the last check; `build` and `spdx` passed on the prior head `650f004`.

## Recommended next step

Owner review and merge the PR into `sow/2027-Q1` after hosted checks pass. After merge, add the `PROJECT_PROGRESS.md` closeout on `sow/2027-Q1` with the merge SHA as a docs-only `[skip ci]` commit.
