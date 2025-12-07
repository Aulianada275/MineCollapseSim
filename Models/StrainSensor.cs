//using MineCollapseSim.Models;
//using MineCollapseSim_WinForms.Models;
//using System;
//using System.Xml.Linq;

//namespace _MineCollapseSim_WinForms.Models
//{
//    public class StrainSensor : SensorBase
//    {override
//        public string Name { get; private set; }
//        public int SampleRate { get; }

//        private double K;

//        // Parameter fisik Strain Gauge
//        public double Vex { get; set; } = 5.0;          // Tegangan eksitasi (Volt)
//        public double GaugeFactor { get; set; } = 2.0;  // Gauge Factor (GF)
//        public double Epsilon0 { get; set; } = 1e-6;    // Strain offset (ε0)
//        public double Amplitude { get; set; } = 5e-6;   // Amplitudo strain (A)
//        public double Frequency { get; set; } = 10.0;   // Frekuensi sinyal (Hz)

//        public StrainSensor()
//        {
//            Name = "BF350-3AA Strain Gauge";
//            SampleRate = 1000; // 1 kHz cukup untuk sinyal mekanik
//            K = 1.0;           // Gain tambahan jika diperlukan
//        }

//        // Rumus matematis:
//        // Vs(t) = Vex * GF * ε(t)
//        // ε(t) = ε0 + A * sin(2πf1 * t)
//        public override double[] Generate(double[] time)
//        {
//            int n = time.Length;
//            if (n == 0) return Array.Empty<double>();

//            double[] output = new double[n];

//            for (int i = 0; i < n; i++)
//            {
//                double t = time[i];
//                double strain = Epsilon0 + Amplitude * Math.Sin(2 * Math.PI * Frequency * t);
//                double voltage = Vex * GaugeFactor * strain;
//                output[i] = K * voltage;
//            }

//            return output;
//        }
//    }
//}
