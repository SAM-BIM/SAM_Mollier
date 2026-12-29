# Project progress: SAM_Mollier (2027-Q1)

Last updated: 2026-12-29. Active quarter: `sow/2027-Q1`. Frozen quarter: `sow/2026-Q4`.

This file starts the 2027-Q1 record. It does not repeat Q4 history: read the frozen Q4 record with `git show fd59a6ccbdce8bfe212d2574f2d358f01b9ca788:PROJECT_PROGRESS.md`.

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
