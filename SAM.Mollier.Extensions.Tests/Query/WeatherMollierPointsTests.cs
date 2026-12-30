// SPDX-License-Identifier: LGPL-3.0-or-later
// Copyright (c) 2020-2026 Michal Dengusiak & Jakub Ziolkowski and contributors
using SAM.Weather;
using SAM.Weather.Mollier;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace SAM.Mollier.Extensions.Tests.Query
{
    public class WeatherMollierPointsTests
    {
        [Fact]
        public void WeatherYear_DaysOneTwoAnd365_HaveCorrectDates()
        {
            WeatherYear weatherYear = new WeatherYear(2027);
            Dictionary<string, double> values = new Dictionary<string, double>
            {
                { WeatherDataType.DryBulbTemperature.ToString(), 20.0 },
                { WeatherDataType.RelativeHumidity.ToString(), 50.0 }
            };

            Assert.True(weatherYear.Add(0, 0, values));
            Assert.True(weatherYear.Add(1, 0, values));
            Assert.True(weatherYear.Add(364, 0, values));

            List<WeatherMollierPoint> points = weatherYear.WeatherMollierPoints();

            Assert.NotNull(points);
            Assert.Equal(3, points.Count);
            Assert.Equal(new DateTime(2027, 1, 1, 0, 0, 0), points[0].DateTime);
            Assert.Equal(new DateTime(2027, 1, 2, 0, 0, 0), points[1].DateTime);
            Assert.Equal(new DateTime(2027, 12, 31, 0, 0, 0), points[2].DateTime);
        }
    }
}
