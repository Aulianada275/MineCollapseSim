using System;

namespace MineCollapseSim.Models
{
    public class VibrationSensor : SensorBase
    {
        Random r = new Random();

        public VibrationSensor()
        {
            Name = "SW-420 Vibration";
            SampleRate = 2000;
        }

        public override double SampleTimeDomain()
        {
            return 0.5 * (r.NextDouble() - 0.5);
        }

        public override double SampleFreqDomain()
        {
            return r.NextDouble() * 60;
        }

        public override double SampleSDomain()
        {
            return r.NextDouble() * 4 - 2;
        }

        public override double SampleZDomain()
        {
            return 0.8 + r.NextDouble() * 0.05;
        }
    }
}

