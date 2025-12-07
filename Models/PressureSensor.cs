using System;

namespace MineCollapseSim.Models
{
    public class PressureSensor : SensorBase
    {
        Random r = new Random();

        public PressureSensor()
        {
            Name = "BMP-280 Pressure";
            SampleRate = 20;
        }

        public override double SampleTimeDomain()
        {
            return 1013.25 + 5 * (r.NextDouble() - 0.5);
        }

        public override double SampleFreqDomain()
        {
            return r.NextDouble() * 3;
        }

        public override double SampleSDomain()
        {
            return 1013 + 10 * (r.NextDouble() - 0.5);
        }

        public override double SampleZDomain()
        {
            return 0.98 + r.NextDouble() * 0.01;
        }
    }
}
