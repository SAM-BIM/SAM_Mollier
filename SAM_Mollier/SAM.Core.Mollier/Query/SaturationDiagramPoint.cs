// SPDX-License-Identifier: LGPL-3.0-or-later
// Copyright (c) 2020-2026 Michal Dengusiak & Jakub Ziolkowski and contributors
namespace SAM.Core.Mollier
{
    public static partial class Query
    {
        public static MollierPoint SaturationDiagramPoint(double dryBulbTemperature, double humidityRatio, double pressure)
        {
            if (double.IsNaN(dryBulbTemperature) || double.IsNaN(humidityRatio) || double.IsNaN(pressure) || humidityRatio < 0)
            {
                return null;
            }

            double diagramTempearture = DiagramTemperature(dryBulbTemperature, humidityRatio, pressure);

            double saturationHumidityRatio = SaturationHumidityRatio(diagramTempearture, pressure);
            if (double.IsNaN(saturationHumidityRatio) || double.IsInfinity(saturationHumidityRatio) || saturationHumidityRatio <= 0)
            {
                return null;
            }

            if (humidityRatio == 0)
            {
                humidityRatio = saturationHumidityRatio;
            }

            while (saturationHumidityRatio - humidityRatio > 0)
            {
                humidityRatio += humidityRatio * 0.01;
                diagramTempearture = DiagramTemperature(dryBulbTemperature, humidityRatio, pressure);
                saturationHumidityRatio = SaturationHumidityRatio(diagramTempearture, pressure);
                if (double.IsNaN(saturationHumidityRatio))
                {
                    return null;
                }
            }

            while (saturationHumidityRatio - humidityRatio < 0)
            {
                humidityRatio -= humidityRatio * 0.001;
                diagramTempearture = DiagramTemperature(dryBulbTemperature, humidityRatio, pressure);
                saturationHumidityRatio = SaturationHumidityRatio(diagramTempearture, pressure);
                if (double.IsNaN(saturationHumidityRatio))
                {
                    return null;
                }
            }

            return new MollierPoint(diagramTempearture, humidityRatio, pressure);
        }
    }
}
