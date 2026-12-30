// SPDX-License-Identifier: LGPL-3.0-or-later
// Copyright (c) 2020-2026 Michal Dengusiak & Jakub Ziolkowski and contributors
using SAM.Core.Mollier;
using Xunit;

namespace SAM.Core.Mollier.Tests.Query
{
    /// <summary>
    /// Regression coverage for DryBulbTemperature_ByWetBulbTemperatureAndHumidityRatio: it must invert
    /// HumidityRatio_ByWetBulbTemperature in SI units for both above- and below-freezing wet-bulb branches.
    /// </summary>
    public class DryBulbTemperatureByWetBulbTemperatureAndHumidityRatioTests
    {
        [Theory]
        [InlineData(30.0, 20.0, 101325.0)]
        [InlineData(30.0, 20.0, 85000.0)]
        [InlineData(20.0, 15.0, 100000.0)]
        [InlineData(10.0, 0.0, 101325.0)]
        [InlineData(35.0, 25.0, 101325.0)]
        public void RoundTrip_PositiveWetBulb_RecoversDryBulbTemperature(double dryBulbTemperature, double wetBulbTemperature, double pressure)
        {
            double humidityRatio = SAM.Core.Mollier.Query.HumidityRatio_ByWetBulbTemperature(dryBulbTemperature, wetBulbTemperature, pressure);

            double actual = SAM.Core.Mollier.Query.DryBulbTemperature_ByWetBulbTemperatureAndHumidityRatio(wetBulbTemperature, humidityRatio, pressure);

            Assert.Equal(dryBulbTemperature, actual, 6);
        }

        [Theory]
        [InlineData(5.0, -10.0, 101325.0)]
        [InlineData(0.0, -10.0, 101325.0)]
        [InlineData(10.0, -5.0, 95000.0)]
        public void RoundTrip_NegativeWetBulb_RecoversDryBulbTemperature(double dryBulbTemperature, double wetBulbTemperature, double pressure)
        {
            double humidityRatio = SAM.Core.Mollier.Query.HumidityRatio_ByWetBulbTemperature(dryBulbTemperature, wetBulbTemperature, pressure);

            double actual = SAM.Core.Mollier.Query.DryBulbTemperature_ByWetBulbTemperatureAndHumidityRatio(wetBulbTemperature, humidityRatio, pressure);

            Assert.Equal(dryBulbTemperature, actual, 6);
        }

        [Theory]
        [InlineData(20.0, 101325.0)]
        [InlineData(0.0, 101325.0)]
        [InlineData(-10.0, 95000.0)]
        public void SaturatedState_ReturnsWetBulbTemperature(double wetBulbTemperature, double pressure)
        {
            double humidityRatio = SAM.Core.Mollier.Query.HumidityRatio_ByWetBulbTemperature(wetBulbTemperature, wetBulbTemperature, pressure);

            double actual = SAM.Core.Mollier.Query.DryBulbTemperature_ByWetBulbTemperatureAndHumidityRatio(wetBulbTemperature, humidityRatio, pressure);

            Assert.Equal(wetBulbTemperature, actual, 6);
        }

        [Theory]
        [InlineData(double.NaN, 0.0105, 101325.0)]
        [InlineData(20.0, double.NaN, 101325.0)]
        [InlineData(20.0, 0.0105, double.NaN)]
        public void AnyNaNArgument_ReturnsNaN(double wetBulbTemperature, double humidityRatio, double pressure)
        {
            double actual = SAM.Core.Mollier.Query.DryBulbTemperature_ByWetBulbTemperatureAndHumidityRatio(wetBulbTemperature, humidityRatio, pressure);

            Assert.True(double.IsNaN(actual));
        }
    }
}
