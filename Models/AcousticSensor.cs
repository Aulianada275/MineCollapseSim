using System;

namespace MineCollapseSim.Models
{
    public class AcousticSensor : SensorBase
    {
        Random r = new Random();

        public AcousticSensor()
        {
            Name = "KY-038 Acoustic";
            SampleRate = 8000;
        }

        public override double SampleTimeDomain()
        {
            return Math.Sin(2 * Math.PI * 500 * (DateTime.Now.Millisecond / 1000.0)) + 0.2 * (r.NextDouble() - 0.5);
        }

        public override double SampleFreqDomain()
        {
            return 500 + 50 * (r.NextDouble() - 0.5);
        }

        public override double SampleSDomain()
        {
            return r.NextDouble() * 10;
        }

        public override double SampleZDomain()
        {
            return 0.9 + r.NextDouble() * 0.02;
        }
    }
}
