// SPDX-License-Identifier: LGPL-3.0-or-later
// Copyright (c) 2020-2026 Michal Dengusiak & Jakub Ziolkowski and contributors
using SAM.Analytical;
using SAM.Analytical.Mollier;
using SAM.Core.Mollier;
using Xunit;

namespace SAM.Mollier.Extensions.Tests.Query
{
    public class SimpleEquipmentTypeTests
    {
        private const double Pressure = 101325.0;

        private static MollierPoint Start()
        {
            return new MollierPoint(30.0, 0.010, Pressure);
        }

        [Fact]
        public void CoolingProcess_MapsToCoolingCoil()
        {
            CoolingProcess process = SAM.Core.Mollier.Create.CoolingProcess(Start(), 20.0);

            Assert.Equal(typeof(CoolingCoil), process.SimpleEquipmentType());
        }

        [Fact]
        public void HeatingProcess_MapsToHeatingCoil()
        {
            HeatingProcess process = SAM.Core.Mollier.Create.HeatingProcess(Start(), 40.0);

            Assert.Equal(typeof(HeatingCoil), process.SimpleEquipmentType());
        }

        [Fact]
        public void FanProcess_MapsToFan()
        {
            FanProcess process = SAM.Core.Mollier.Create.FanProcess(Start(), 0.8);

            Assert.Equal(typeof(Fan), process.SimpleEquipmentType());
        }

        [Fact]
        public void HeatRecoveryProcess_MapsToHeatRecoveryUnit()
        {
            MollierPoint returnAir = new MollierPoint(22.0, 0.009, Pressure);
            HeatRecoveryProcess process = SAM.Core.Mollier.Create.HeatRecoveryProcess_Supply(Start(), returnAir, 50, 50);

            Assert.Equal(typeof(HeatRecoveryUnit), process.SimpleEquipmentType());
        }

        [Fact]
        public void HumidificationProcess_MapsToHumidifier()
        {
            IsothermalHumidificationProcess process = SAM.Core.Mollier.Create.IsothermalHumidificationProcess_ByHumidityRatioDifference(Start(), 0.002);

            Assert.Equal(typeof(Humidifier), process.SimpleEquipmentType());
        }

        [Fact]
        public void MixingProcess_MapsToMixingSection()
        {
            MollierPoint returnAir = new MollierPoint(22.0, 0.009, Pressure);
            MixingProcess process = SAM.Core.Mollier.Create.MixingProcess(Start(), returnAir, 0.5);

            Assert.Equal(typeof(MixingSection), process.SimpleEquipmentType());
        }

        [Fact]
        public void NullProcess_ReturnsNull()
        {
            Assert.Null(((IMollierProcess)null).SimpleEquipmentType());
        }
    }
}
