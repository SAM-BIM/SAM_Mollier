# Equipment, weather and Grasshopper follow-ups — SAM_Mollier PR record

PR: [SAM-BIM/SAM_Mollier#19](https://github.com/SAM-BIM/SAM_Mollier/pull/19). Branch `fix/mollier-equipment-weather-gh`; base `sow/2027-Q1` @ `71af0e4f7f676c3d1de4d29b9aa7966fc93f2176`.
Validated content SHA: `a19fe8272a3667720fc363600c1dbb4dead40583`. This record is a subsequent docs-only commit; the PR description identifies the final head and hosted checks.

## Current status

Open for owner review. Implementation complete and locally validated; not merged.

## Work completed

- `SimpleEquipmentType`: checks `FanProcess` first (returns `SAM.Analytical.Fan`) and then `HeatingProcess` (returns `HeatingCoil`); replaced the erroneous `HeatingCoil` check. Tests cover cooling, heating, fan, heat recovery, humidification and mixing.
- `WeatherYear.WeatherMollierPoints`: assigns `dateTime = dateTime.AddDays(1)`, so days 1, 2 and 365 get correct dates.
- Grasshopper `SAMMollierEpsilonByWaterTemperature`: `epsilon` uses temperature-dependent `SpecificHeat_Water(T)/1000`; `epsilon_cw0` keeps default 4.19 and writes to the existing `epsilon_cw0` output. No parameter rename or GUID change.
- `BoundingBox`: casts `MollierGroup` (base class) instead of `UIMollierGroup`.

## Files changed

- `SAM_Mollier/SAM.Analytical.Mollier/Query/SimpleEquipmentType.cs`
- `SAM_Mollier/SAM.Weather.Mollier/Query/WeatherMollierPoints.cs`
- `Grasshopper/SAM.Core.Grasshopper.Mollier/Component/SAMMollierEpsilonByWaterTemperature.cs`
- `Grasshopper/SAM.Geometry.Grasshopper.Mollier/Query/BoundingBox.cs`
- `SAM.Mollier.Extensions.Tests/SAM.Mollier.Extensions.Tests.csproj` and `Query/SimpleEquipmentTypeTests.cs`, `Query/WeatherMollierPointsTests.cs` (new sibling test project)
- `SAM_Mollier.sln`, `.gitignore`
- `docs/EquipmentWeatherGrasshopperFollowups.md` (this record)

## Validation (local, at content SHA `a19fe82`)

- Pre-fix: `dotnet test SAM.Mollier.Extensions.Tests\SAM.Mollier.Extensions.Tests.csproj -c Release --nologo -v:q` — **3 failed, 5 passed** (HeatingProcess null, FanProcess null, weather dates all Jan 1).
- Post-fix: `SAM.Mollier.Extensions.Tests` **8 passed, 0 failed**; existing `SAM.Core.Mollier.Tests` **36 passed, 0 failed**.
- `dotnet build SAM_Mollier.sln -c Release --no-incremental --nologo -v:m` — **0 errors**.
- Grasshopper items 3 and 4 were compiled and read; headless Rhino.Testing host verification was not run in this session and is not claimed.

## Unresolved issues, risks, blockers

- Hosted checks at the final PR head after this record commit.
- Shared solution-wide CI test step is in PR #17 (`fix/mollier-json-roundtrip`); merge PR #17 before this PR so CI executes `SAM.Mollier.Extensions.Tests`. This branch adds no workflow edit to avoid a conflict.
- Grasshopper items 3 and 4 have compile/static verification only; no Rhino/Grasshopper host run.

## Recommended next step

Owner review and merge PR #19 into `sow/2027-Q1` after PR #17 and hosted checks pass. After merge, add the `PROJECT_PROGRESS.md` closeout on `sow/2027-Q1`.
