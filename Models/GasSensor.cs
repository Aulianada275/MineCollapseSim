using System;

namespace MineCollapseSim.Models
{
    public class GasSensor : SensorBase
    {
        Random r = new Random();

        public GasSensor()
        {
            Name = "MQ-135 Gas";
            SampleRate = 5;
        }

        public override double SampleTimeDomain()
        {
            return 300 + r.NextDouble() * 200;
        }

        public override double SampleFreqDomain()
        {
            return r.NextDouble() * 5;
        }

        public override double SampleSDomain()
        {
            return r.NextDouble() * 3;
        }

        public override double SampleZDomain()
        {
            return 0.95 + r.NextDouble() * 0.01;
        }
    }
}

