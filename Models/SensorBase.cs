using System;

namespace MineCollapseSim.Models
{
    public abstract class SensorBase
    {
        public string Name { get; set; }
        public int SampleRate { get; set; }

        public abstract double SampleTimeDomain();
        public abstract double SampleFreqDomain();
        public abstract double SampleSDomain();
        public abstract double SampleZDomain();
    }
}
