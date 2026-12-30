// SPDX-License-Identifier: LGPL-3.0-or-later
// Copyright (c) 2020-2026 Michal Dengusiak & Jakub Ziolkowski and contributors
using SAM.Core;
using SAM.Core.Mollier;
using SAM.Geometry.Mollier;
using System.Collections.Generic;
using System.Drawing;
using System.Text.Json.Nodes;
using Xunit;

namespace SAM.Core.Mollier.Tests.Classes
{
    public class JSONRoundTripTests
    {
        private const double Pressure = 101325.0;

        private static MollierPoint Point()
        {
            return new MollierPoint(30.0, 0.010, Pressure);
        }

        private static T RoundTrip<T>(IJSAMObject value) where T : class, IJSAMObject
        {
            JsonObject json = value.ToJsonObject();
            Assert.NotNull(json);

            string text = json.ToJsonString();
            JsonObject parsed = JsonNode.Parse(text) as JsonObject;
            Assert.NotNull(parsed);

            IJSAMObject result = SAM.Core.Query.IJSAMObject(parsed);
            return Assert.IsType<T>(result);
        }

        [Fact]
        public void CoolingProcess_PreservesEfficiency_ThroughJsonObjectTextAndQuery()
        {
            CoolingProcess process = SAM.Core.Mollier.Create.CoolingProcess(Point(), 20.0, 0.8);

            JsonObject json = process.ToJsonObject();
            Assert.Equal(0.8, json["Efficiency"]?.GetValue<double>());
            string text = json.ToJsonString();
            Assert.Contains("\"Efficiency\":0.8", text);

            CoolingProcess result = RoundTrip<CoolingProcess>(process);
            Assert.Equal(0.8, result.Efficiency, 12);
            Assert.Equal(process.Start.DryBulbTemperature, result.Start.DryBulbTemperature, 9);
            Assert.Equal(process.End.DryBulbTemperature, result.End.DryBulbTemperature, 9);
        }

        [Theory]
        [InlineData("Heating")]
        [InlineData("Fan")]
        [InlineData("HeatRecovery")]
        [InlineData("Mixing")]
        [InlineData("IsothermalHumidification")]
        [InlineData("AdiabaticHumidification")]
        [InlineData("SteamHumidification")]
        [InlineData("Room")]
        [InlineData("Undefined")]
        public void ConcreteProcessTypes_RoundTripType(string processType)
        {
            MollierPoint start = Point();
            MollierPoint returnAir = new MollierPoint(22.0, 0.009, Pressure);
            IMollierProcess process;
            switch (processType)
            {
                case "Heating":
                    process = SAM.Core.Mollier.Create.HeatingProcess(start, 40.0);
                    break;
                case "Fan":
                    process = SAM.Core.Mollier.Create.FanProcess(start, 0.8);
                    break;
                case "HeatRecovery":
                    process = SAM.Core.Mollier.Create.HeatRecoveryProcess_Supply(start, returnAir, 50, 50);
                    break;
                case "Mixing":
                    process = SAM.Core.Mollier.Create.MixingProcess(start, returnAir, 0.5);
                    break;
                case "IsothermalHumidification":
                    process = SAM.Core.Mollier.Create.IsothermalHumidificationProcess_ByHumidityRatioDifference(start, 0.002);
                    break;
                case "AdiabaticHumidification":
                    process = SAM.Core.Mollier.Create.AdiabaticHumidificationProcess_ByHumidityRatioDifference(start, 0.002);
                    break;
                case "SteamHumidification":
                    process = SAM.Core.Mollier.Create.SteamHumidificationProcess_ByHumidityRatioDifference(start, 0.002);
                    break;
                case "Room":
                    process = SAM.Core.Mollier.Create.RoomProcess(start, returnAir);
                    break;
                default:
                    process = SAM.Core.Mollier.Create.UndefinedProcess(start, returnAir);
                    break;
            }

            Assert.NotNull(process);
            JsonObject json = process.ToJsonObject();
            Assert.NotNull(json);
            Assert.Equal(processType, json["_type"]?.GetValue<string>()?.Contains(processType) == true ? processType : process.GetType().Name);
            string text = json.ToJsonString();
            JsonObject parsed = JsonNode.Parse(text) as JsonObject;
            IJSAMObject result = SAM.Core.Query.IJSAMObject(parsed);

            Assert.NotNull(result);
            Assert.Equal(process.GetType(), result.GetType());
        }

        [Fact]
        public void ConstantValueCurve_PreservesValueAndChartDataType_AndDirectFromJsonDoesNotRecurse()
        {
            JsonObject source = new JsonObject
            {
                { "_type", "SAM.Core.Mollier.ConstantValueCurve, SAM.Core.Mollier" },
                { "MollierPoints", new JsonArray() },
                { "Value", 123.5 },
                { "ChartDataType", "Density" }
            };

            ConstantValueCurve curve = new ConstantValueCurve(source);
            Assert.Equal(123.5, curve.Value, 9);
            Assert.Equal(ChartDataType.Density, curve.ChartDataType);

            ConstantValueCurve reloaded = new ConstantValueCurve(new JsonObject());
            Assert.True(reloaded.FromJsonObject(source));
            Assert.Equal(123.5, reloaded.Value, 9);
            Assert.Equal(ChartDataType.Density, reloaded.ChartDataType);

            JsonObject json = reloaded.ToJsonObject();
            Assert.Equal(123.5, json["Value"]?.GetValue<double>());
            Assert.Equal("Density", json["ChartDataType"]?.GetValue<string>());

            ConstantValueCurve roundTripped = RoundTrip<ConstantValueCurve>(reloaded);
            Assert.Equal(123.5, roundTripped.Value, 9);
            Assert.Equal(ChartDataType.Density, roundTripped.ChartDataType);
        }

        [Fact]
        public void ConstantTemperatureCurve_PreservesPhaseValueAndChartDataType()
        {
            JsonObject source = new JsonObject
            {
                { "_type", "SAM.Core.Mollier.ConstantTemperatureCurve, SAM.Core.Mollier" },
                { "MollierPoints", new JsonArray() },
                { "Value", 12.0 },
                { "ChartDataType", "DryBulbTemperature" },
                { "Phase", "Liquid" }
            };

            ConstantTemperatureCurve curve = new ConstantTemperatureCurve(source);

            Assert.Equal(12.0, curve.Value, 9);
            Assert.Equal(ChartDataType.DryBulbTemperature, curve.ChartDataType);
            Assert.Equal(Phase.Liquid, curve.Phase);

            ConstantTemperatureCurve roundTripped = RoundTrip<ConstantTemperatureCurve>(curve);
            Assert.Equal(12.0, roundTripped.Value, 9);
            Assert.Equal(ChartDataType.DryBulbTemperature, roundTripped.ChartDataType);
            Assert.Equal(Phase.Liquid, roundTripped.Phase);
        }

        [Fact]
        public void ConstantEnthalpyCurve_PreservesPhaseValueAndChartDataType()
        {
            JsonObject source = new JsonObject
            {
                { "_type", "SAM.Core.Mollier.ConstantEnthalpyCurve, SAM.Core.Mollier" },
                { "MollierPoints", new JsonArray() },
                { "Value", 5555.0 },
                { "ChartDataType", "Enthalpy" },
                { "Phase", "Gas" }
            };

            ConstantEnthalpyCurve curve = new ConstantEnthalpyCurve(source);

            Assert.Equal(5555.0, curve.Value, 9);
            Assert.Equal(ChartDataType.Enthalpy, curve.ChartDataType);
            Assert.Equal(Phase.Gas, curve.Phase);

            ConstantEnthalpyCurve roundTripped = RoundTrip<ConstantEnthalpyCurve>(curve);
            Assert.Equal(5555.0, roundTripped.Value, 9);
            Assert.Equal(ChartDataType.Enthalpy, roundTripped.ChartDataType);
            Assert.Equal(Phase.Gas, roundTripped.Phase);
        }

        [Fact]
        public void MollierSensibleHeatRatioLine_PreservesSensibleHeatRatio()
        {
            MollierSensibleHeatRatioLine line = new MollierSensibleHeatRatioLine(Point(), 0.75);

            JsonObject json = line.ToJsonObject();
            Assert.Equal(0.75, json["SensibleHeatRatio"]?.GetValue<double>());

            MollierSensibleHeatRatioLine roundTripped = RoundTrip<MollierSensibleHeatRatioLine>(line);
            Assert.Equal(0.75, roundTripped.SensibleHeatRatio, 12);
            Assert.NotNull(roundTripped.MollierPoints);
            Assert.Single(roundTripped.MollierPoints);
        }

        [Fact]
        public void UICoolingProcess_PreservesRealisticAndCoolingEfficiency()
        {
            CoolingProcess coolingProcess = SAM.Core.Mollier.Create.CoolingProcess(Point(), 20.0, 0.8);
            UICoolingProcess uiProcess = new UICoolingProcess(coolingProcess, Color.Red, true);

            JsonObject json = uiProcess.ToJsonObject();
            Assert.True(json["Realistic"]?.GetValue<bool>());

            UICoolingProcess roundTripped = RoundTrip<UICoolingProcess>(uiProcess);
            Assert.True(roundTripped.Realistic);
            Assert.Equal(0.8, ((CoolingProcess)roundTripped.MollierProcess).Efficiency, 12);
            Assert.NotNull(roundTripped.UIMollierAppearance);
            Assert.Equal(Color.Red.ToArgb(), roundTripped.UIMollierAppearance.Color.ToArgb());
        }

        [Fact]
        public void UIMollierPoint_ViaMollierPointReference_PreservesAppearanceAndGuid()
        {
            UIMollierPoint uiPoint = new UIMollierPoint(new MollierPoint(20.0, 0.008, Pressure), Color.Red, Color.Blue, "Point label");
            MollierPoint baseReference = uiPoint;

            JsonObject json = baseReference.ToJsonObject();
            Assert.True(json.ContainsKey("UIMollierPointAppearance"));
            Assert.True(json.ContainsKey("Guid"));

            UIMollierPoint roundTripped = RoundTrip<UIMollierPoint>(baseReference);
            Assert.Equal(uiPoint.Guid, roundTripped.Guid);
            Assert.NotNull(roundTripped.UIMollierAppearance);
            Assert.Equal(Color.Red.ToArgb(), roundTripped.UIMollierAppearance.Color.ToArgb());
            Assert.Equal("Point label", ((UIMollierPointAppearance)roundTripped.UIMollierAppearance).Label);
        }

        [Fact]
        public void UIMollierZone_ViaMollierZoneReference_PreservesAppearanceAndGuid()
        {
            List<MollierPoint> points = new List<MollierPoint> { Point(), new MollierPoint(20.0, 0.008, Pressure), new MollierPoint(25.0, 0.012, Pressure) };
            UIMollierZone uiZone = new UIMollierZone(new MollierZone(points), Color.Green);
            MollierZone baseReference = uiZone;

            JsonObject json = baseReference.ToJsonObject();
            Assert.True(json.ContainsKey("UIMollierAppearance"));
            Assert.True(json.ContainsKey("Guid"));

            UIMollierZone roundTripped = RoundTrip<UIMollierZone>(baseReference);
            Assert.Equal(uiZone.Guid, roundTripped.Guid);
            Assert.NotNull(roundTripped.UIMollierAppearance);
            Assert.Equal(Color.Green.ToArgb(), roundTripped.UIMollierAppearance.Color.ToArgb());
            Assert.Equal(3, roundTripped.MollierPoints.Count);
        }

        [Fact]
        public void OlderJsonWithoutDerivedKeys_StillLoadsDefaults()
        {
            CoolingProcess coolingProcess = SAM.Core.Mollier.Create.CoolingProcess(Point(), 20.0, 0.8);
            JsonObject coolingJson = coolingProcess.ToJsonObject();
            coolingJson.Remove("Efficiency");
            CoolingProcess loadedCooling = SAM.Core.Query.IJSAMObject(coolingJson) as CoolingProcess;
            Assert.NotNull(loadedCooling);
            Assert.Equal(1.0, loadedCooling.Efficiency, 12);

            UICoolingProcess uiProcess = new UICoolingProcess(coolingProcess, Color.Red, true);
            JsonObject uiJson = JsonNode.Parse(uiProcess.ToJsonObject().ToJsonString()) as JsonObject;
            uiJson.Remove("Realistic");
            UICoolingProcess loadedUi = SAM.Core.Query.IJSAMObject(uiJson) as UICoolingProcess;
            Assert.NotNull(loadedUi);
            Assert.False(loadedUi.Realistic);

            JsonObject curveSource = new JsonObject
            {
                { "_type", "SAM.Core.Mollier.ConstantValueCurve, SAM.Core.Mollier" },
                { "MollierPoints", new JsonArray() }
            };
            ConstantValueCurve loadedCurve = SAM.Core.Query.IJSAMObject(curveSource) as ConstantValueCurve;
            Assert.NotNull(loadedCurve);
            Assert.Equal(0.0, loadedCurve.Value);
            Assert.Equal(ChartDataType.Undefined, loadedCurve.ChartDataType);
        }
    }
}
