using System;

namespace MineCollapseSim_WinForms.Models
{
    public class CollapseScenario
    {
        public double Duration { get; set; } = 12.0;
        public double PressureSpikeStart { get; set; } = 2.0;
        public double PressureSpikeEnd { get; set; } = 2.5;
        public double PressureSpikeAmp { get; set; } = 25.0;

        public double AcousticStart { get; set; } = 2.2;
        public double AcousticEnd { get; set; } = 3.0;
        public double AcousticAmp { get; set; } = 1.0;

        public double HumidityStart { get; set; } = 2.5;
        public double HumidityEnd { get; set; } = 12.0;
        public double HumidityLow { get; set; } = 40.0;
        public double HumidityHigh { get; set; } = 75.0;

        public double TempStart { get; set; } = 2.5;
        public double TempEnd { get; set; } = 6.0;
        public double TempLow { get; set; } = 20.0;
        public double TempHigh { get; set; } = 26.0;

        public double RadStart { get; set; } = 2.0;
        public double RadEnd { get; set; } = 12.0;
        public double RadBaseLambda { get; set; } = 2.0;
        public double RadLeakLambda { get; set; } = 40.0;

        public (double[] Tenv, double[] Penv, double[] Henv, double[] Aenv, double[] Renv) Generate(double[] time)
        {
            int n = time.Length;
            double[] Tenv = new double[n];
            double[] Penv = new double[n];
            double[] Henv = new double[n];
            double[] Aenv = new double[n];
            double[] Renv = new double[n];

            for (int i = 0; i < n; i++)
            {
                double t = time[i];

                if (t < TempStart) Tenv[i] = TempLow;
                else if (t >= TempEnd) Tenv[i] = TempHigh;
                else Tenv[i] = TempLow + (t - TempStart) / (TempEnd - TempStart) * (TempHigh - TempLow);

                if (t >= PressureSpikeStart && t <= PressureSpikeEnd)
                    Penv[i] = PressureSpikeAmp * Math.Sin(Math.PI * (t - PressureSpikeStart) / (PressureSpikeEnd - PressureSpikeStart));
                else Penv[i] = 0;

                if (t < HumidityStart) Henv[i] = HumidityLow;
                else if (t >= HumidityEnd) Henv[i] = HumidityHigh;
                else Henv[i] = HumidityLow + (t - HumidityStart) / (HumidityEnd - HumidityStart) * (HumidityHigh - HumidityLow);

                if (t >= AcousticStart && t <= AcousticEnd)
                    Aenv[i] = AcousticAmp * Math.Sin(2 * Math.PI * 1500 * t) * Math.Exp(-5 * (t - AcousticStart));
                else Aenv[i] = 0;

                if (t < RadStart) Renv[i] = RadBaseLambda;
                else if (t >= RadEnd) Renv[i] = RadBaseLambda;
                else Renv[i] = RadBaseLambda + (t - RadStart) / (RadEnd - RadStart) * (RadLeakLambda - RadBaseLambda);
            }

            return (Tenv, Penv, Henv, Aenv, Renv);
        }
    }
}


