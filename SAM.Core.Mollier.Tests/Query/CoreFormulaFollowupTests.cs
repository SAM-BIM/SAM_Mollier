// SPDX-License-Identifier: LGPL-3.0-or-later
// Copyright (c) 2020-2026 Michal Dengusiak & Jakub Ziolkowski and contributors
using SAM.Core.Mollier;
using System;
using System.Threading.Tasks;
using Xunit;

namespace SAM.Core.Mollier.Tests.Query
{
    public class CoreFormulaFollowupTests
    {
        [Theory]
        [InlineData(0.0, 4.2200)]
        [InlineData(20.0, 4.1908)]
        [InlineData(50.0, 4.1827)]
        [InlineData(100.0, 4.2231)]
        public void SpecificHeatCapacity_Water_MatchesPolynomial(double temperature, double expected)
        {
            double actual = SAM.Core.Mollier.Query.SpecificHeatCapacity_Water(temperature);

            Assert.Equal(expected, actual, 4);
        }

        [Fact]
        public void RelativeHumidity_ByPartialVapourPressure_ReturnsPercent()
        {
            double actual = SAM.Core.Mollier.Query.RelativeHumidity_ByPartialVapourPressure(1000, 2000);

            Assert.Equal(50.0, actual, 9);
        }

        [Fact]
        public void RelativeHumidity_ByDryBulbTemperature_ReturnsPercent()
        {
            double dryBulbTemperature = 20.0;
            double pressure = Standard.Pressure;
            double humidityRatio = SAM.Core.Mollier.Query.HumidityRatio(dryBulbTemperature, 40, pressure);

            double actual = SAM.Core.Mollier.Query.RelativeHumidity_ByDryBulbTemperature(dryBulbTemperature, 40, pressure);

            Assert.InRange(actual, 39.0, 41.0);
            Assert.InRange(SAM.Core.Mollier.Query.RelativeHumidity(dryBulbTemperature, humidityRatio, pressure), 39.0, 41.0);
        }

        [Fact]
        public async Task SaturationDiagramPoint_ZeroHumidityRatio_FinishesWithValidPoint()
        {
            double dryBulbTemperature = 20.0;
            double pressure = Standard.Pressure;

            Task<MollierPoint> task = Task.Run(() => SAM.Core.Mollier.Query.SaturationDiagramPoint(dryBulbTemperature, 0.0, pressure));
            Task completed = await Task.WhenAny(task, Task.Delay(TimeSpan.FromSeconds(5)));
            Assert.Same(task, completed);
            MollierPoint point = await task;

            Assert.NotNull(point);
            Assert.True(point.IsValid());
            Assert.True(point.HumidityRatio > 0);
            Assert.InRange(SAM.Core.Mollier.Query.RelativeHumidity(point.DryBulbTemperature, point.HumidityRatio, pressure, true), 99.0, 101.0);
        }

        [Fact]
        public void SaturationDiagramPoint_NegativeHumidityRatio_ReturnsNull()
        {
            MollierPoint point = SAM.Core.Mollier.Query.SaturationDiagramPoint(20.0, -0.001, Standard.Pressure);

            Assert.Null(point);
        }

        [Fact]
        public void SaturationDiagramPoint_PositiveInput_RemainsValid()
        {
            MollierPoint point = SAM.Core.Mollier.Query.SaturationDiagramPoint(20.0, 0.010, Standard.Pressure);

            Assert.NotNull(point);
            Assert.True(point.IsValid());
            Assert.True(point.HumidityRatio > 0.010);
            Assert.InRange(SAM.Core.Mollier.Query.RelativeHumidity(point.DryBulbTemperature, point.HumidityRatio, Standard.Pressure, true), 99.0, 101.0);
        }
    }
}
