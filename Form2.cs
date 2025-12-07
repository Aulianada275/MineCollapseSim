using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics; // Ensure System.Numerics is referenced
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace NuclearLeakSim_WinForms
{
    public partial class Form2 : Form
    {
        // =========================================================
        // CORE SIMULATION STATE
        // =========================================================
        private Timer _simTimer;
        private double _dt = 0.05; // 50ms simulation step
        private double _globalTime = 0;
        private const int BUFFER_SIZE = 100; // Number of points on chart

        // Sensor Instances
        private StrainSensor _strain = new StrainSensor();
        private VibrationSensor _vib = new VibrationSensor();
        private AcousticSensor _acoustic = new AcousticSensor();
        private GasSensor _gas = new GasSensor();
        private PressureSensor _pressure = new PressureSensor();

        // Data Buffers (Rolling windows)
        private List<double> _strainData = new List<double>();
        private List<double> _vibData = new List<double>();
        private List<double> _acousticData = new List<double>();
        private List<double> _gasData = new List<double>();
        private List<double> _pressureData = new List<double>();

        // Currently selected sensor for S/Z Domain Analysis
        private SensorBase _selectedSensor;

        public Form2()
        {
            InitializeComponent();
            _selectedSensor = _strain; // Default selection
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // 1. Setup Timer
            _simTimer = new Timer();
            _simTimer.Interval = 50; // 50ms
            _simTimer.Tick += SimTimer_Tick;
            _simTimer.Start();

            // 2. Setup Charts
            SetupTimeChart(TimeDomain_Strain, Color.DarkGreen);
            SetupTimeChart(TimeDomain_Vibration, Color.DarkRed);
            SetupTimeChart(TimeDomain_Acoustic, Color.DarkBlue);
            SetupTimeChart(TimeDomain_Gas, Color.DarkOrange);
            SetupTimeChart(TimeDomain_Pressure, Color.Purple);

            SetupFreqChart(FrekuensiDomain_Strain);
            SetupFreqChart(FrekuensiDomain_Vibration);
            SetupFreqChart(FrekuensiDomain_Acoustic);
            SetupFreqChart(FrekuensiDomain_Gas);
            SetupFreqChart(FrekuensiDomain_Pressure);

            SetupPoleZeroCharts();

            // 3. Initialize Trackbar Labels/Defaults
            UpdateSensorParams();
        }

        // =========================================================
        // CHART SETUP HELPERS
        // =========================================================
        private void SetupTimeChart(Chart c, Color color)
        {
            c.Series.Clear();
            var s = c.Series.Add("Signal");
            s.ChartType = SeriesChartType.FastLine;
            s.Color = color;
            s.BorderWidth = 2;
            c.ChartAreas[0].AxisX.LabelStyle.Enabled = false;
            c.ChartAreas[0].AxisY.IsStartedFromZero = false;
            c.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.LightGray;
            c.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.LightGray;
        }

        private void SetupFreqChart(Chart c)
        {
            c.Series.Clear();
            var s = c.Series.Add("Magnitude");
            s.ChartType = SeriesChartType.Column;
            s.Color = Color.SteelBlue;
            c.ChartAreas[0].AxisX.LabelStyle.Enabled = false;
            c.ChartAreas[0].AxisY.LabelStyle.Enabled = false;
            c.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            c.ChartAreas[0].AxisY.MajorGrid.Enabled = false;
        }

        private void SetupPoleZeroCharts()
        {
            // S-Domain
            SDomain.Series.Clear();
            var sPoles = SDomain.Series.Add("Poles");
            sPoles.ChartType = SeriesChartType.Point;
            sPoles.MarkerStyle = MarkerStyle.Cross;
            sPoles.MarkerSize = 12;
            sPoles.Color = Color.Red;

            SDomain.ChartAreas[0].AxisX.Title = "Re(s)";
            SDomain.ChartAreas[0].AxisY.Title = "Im(s)";
            SDomain.ChartAreas[0].AxisX.Crossing = 0;
            SDomain.ChartAreas[0].AxisY.Crossing = 0;
            SDomain.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.LightGray;
            SDomain.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.LightGray;

            // Z-Domain
            ZDomain.Series.Clear();
            // Draw Unit Circle
            var sCircle = ZDomain.Series.Add("UnitCircle");
            sCircle.ChartType = SeriesChartType.FastLine;
            sCircle.Color = Color.Gray;
            sCircle.BorderDashStyle = ChartDashStyle.Dash;
            for (double angle = 0; angle <= 360; angle += 5)
            {
                double rad = angle * Math.PI / 180;
                sCircle.Points.AddXY(Math.Cos(rad), Math.Sin(rad));
            }

            var zPoles = ZDomain.Series.Add("Poles");
            zPoles.ChartType = SeriesChartType.Point;
            zPoles.MarkerStyle = MarkerStyle.Circle;
            zPoles.MarkerSize = 10;
            zPoles.Color = Color.Blue;

            ZDomain.ChartAreas[0].AxisX.Title = "Re(z)";
            ZDomain.ChartAreas[0].AxisY.Title = "Im(z)";
            ZDomain.ChartAreas[0].AxisX.Crossing = 0;
            ZDomain.ChartAreas[0].AxisY.Crossing = 0;
        }

        // =========================================================
        // MAIN SIMULATION LOOP
        // =========================================================
        private void SimTimer_Tick(object sender, EventArgs e)
        {
            _globalTime += _dt;

            // 1. Read Inputs from Trackbars
            UpdateSensorParams();

            // 2. Generate Data & Update TextBoxes
            ProcessSensor(_strain, _strainData, txtsensor1, TimeDomain_Strain, FrekuensiDomain_Strain);
            ProcessSensor(_vib, _vibData, textBox2, TimeDomain_Vibration, FrekuensiDomain_Vibration);
            ProcessSensor(_acoustic, _acousticData, textBox3, TimeDomain_Acoustic, FrekuensiDomain_Acoustic);
            ProcessSensor(_gas, _gasData, textBox4, TimeDomain_Gas, FrekuensiDomain_Gas);
            ProcessSensor(_pressure, _pressureData, textBox5, TimeDomain_Pressure, FrekuensiDomain_Pressure);

            // 3. Update System Analysis (Poles/Zeros) for the Selected Sensor
            UpdateSystemAnalysis();
        }

        private void UpdateSensorParams()
        {
            // Strain: Freq (Kecepatan) & Amp (Strain)
            _strain.Param1_Freq = Map(ButtonKecepatan.Value, 1, 20, 0.5, 10.0);
            _strain.Param2_Amp = Map(ButtonStrain.Value, 0, 10, 1.0, 50e-6); // Correct scaling for Micro-strain

            // Vibration: Amp
            _vib.Param1_Freq = 50.0; // Fixed resonance
            _vib.Param2_Amp = Map(ButtonLevelGetaran.Value, 0, 10, 0, 100);

            // Acoustic: Amp
            _acoustic.Param1_Freq = 440.0;
            _acoustic.Param2_Amp = Map(Buttongelomangaudio.Value, 0, 10, 0, 10);

            // Gas: Concentration
            _gas.Param2_Amp = Map(Buttonkonsentrasigas.Value, 0, 10, 0, 500); // PPM

            // Pressure: Offset
            _pressure.Param2_Amp = Map(Buttontekananabsolut.Value, 0, 10, 900, 1100); // hPa
        }

        // Helper to Process Single Sensor
        private void ProcessSensor(SensorBase sensor, List<double> buffer, TextBox txt, Chart tChart, Chart fChart)
        {
            if (!sensor.IsActive) return;

            // 1. Generate Sample
            double val = sensor.Tick(_dt);

            // 2. Update Buffer
            buffer.Add(val);
            if (buffer.Count > BUFFER_SIZE) buffer.RemoveAt(0);

            // 3. Update UI Text
            txt.Text = val.ToString("F4"); // F4 for better precision on small numbers

            // 4. Update Time Chart
            tChart.Series[0].Points.SuspendUpdates();
            tChart.Series[0].Points.Clear();
            for (int i = 0; i < buffer.Count; i++)
                tChart.Series[0].Points.AddY(buffer[i]);
            tChart.Series[0].Points.ResumeUpdates();

            // 5. Update Freq Chart (Simple simulated FFT visual)
            // Only update every 5th tick to save CPU
            if (_globalTime % 0.25 < _dt)
            {
                UpdateFFT(fChart, buffer, sensor.SampleRate);
            }
        }

        private void UpdateFFT(Chart chart, List<double> data, double fs)
        {
            chart.Series[0].Points.SuspendUpdates();
            chart.Series[0].Points.Clear();

            // Just visualize 10 bins for the dashboard look
            int bins = 10;
            double[] spectrum = new double[bins];

            // Simple DFT for a few bins to show activity
            for (int k = 0; k < bins; k++)
            {
                double freq = k * (fs / 2) / bins;
                double sumCos = 0;
                double sumSin = 0;
                for (int n = 0; n < data.Count; n++)
                {
                    double angle = 2 * Math.PI * k * n / data.Count;
                    sumCos += data[n] * Math.Cos(angle);
                    sumSin += data[n] * Math.Sin(angle);
                }
                spectrum[k] = Math.Sqrt(sumCos * sumCos + sumSin * sumSin);
                chart.Series[0].Points.AddXY(freq, spectrum[k]);
            }
            chart.Series[0].Points.ResumeUpdates();
        }

        private void UpdateSystemAnalysis()
        {
            if (_selectedSensor == null) return;

            // 1. Get Poles
            var poles = _selectedSensor.GetPoles();

            // 2. Plot S-Domain
            SDomain.Series["Poles"].Points.Clear();
            foreach (var p in poles)
            {
                SDomain.Series["Poles"].Points.AddXY(p.Real, p.Imaginary);
                // If complex, add conjugate
                if (Math.Abs(p.Imaginary) > 0.001)
                    SDomain.Series["Poles"].Points.AddXY(p.Real, -p.Imaginary);
            }
            SDomain.Titles.Clear();
            SDomain.Titles.Add($"{_selectedSensor.Name} (S-Domain)");

            // 3. Plot Z-Domain (Mapping z = e^(sT))
            ZDomain.Series["Poles"].Points.Clear();
            foreach (var p in poles)
            {
                Complex z = Complex.Exp(p * _dt);
                ZDomain.Series["Poles"].Points.AddXY(z.Real, z.Imaginary);
                if (Math.Abs(p.Imaginary) > 0.001)
                {
                    Complex zConj = Complex.Exp(new Complex(p.Real, -p.Imaginary) * _dt);
                    ZDomain.Series["Poles"].Points.AddXY(zConj.Real, zConj.Imaginary);
                }
            }
        }

        private double Map(double val, double inMin, double inMax, double outMin, double outMax)
        {
            return outMin + (val - inMin) * (outMax - outMin) / (inMax - inMin);
        }

        // =========================================================
        // EVENT HANDLERS (Wiring Buttons & Clicks)
        // =========================================================

        // Toggle Buttons
        private void Toggle(Button b, SensorBase s)
        {
            s.IsActive = !s.IsActive;
            b.Text = s.IsActive ? "ON" : "OFF";
            b.BackColor = s.IsActive ? Color.LightGreen : Color.LightSalmon;
            if (s.IsActive) _selectedSensor = s; // Auto-select on activation
        }

        // IMPORTANT: Ensure these event names match your Designer properties!
        private void button1_Click(object sender, EventArgs e) => Toggle(BF350, _strain); // BF350
        private void SW420_Click(object sender, EventArgs e) => Toggle(SW420, _vib);
        private void KY038_Click(object sender, EventArgs e) => Toggle(KY038, _acoustic);
        private void MQ135_Click(object sender, EventArgs e) => Toggle(MQ135, _gas);
        private void BMP280_Click(object sender, EventArgs e) => Toggle(BMP280, _pressure);

        // Chart Click Handlers (Select sensor for analysis)
        private void Select(SensorBase s) => _selectedSensor = s;

        private void Plot_StrainSensor_Time_Click(object sender, EventArgs e) => Select(_strain);
        private void chart4_Click(object sender, EventArgs e) => Select(_strain);

        private void chart2_Click(object sender, EventArgs e) => Select(_vib);
        private void chart5_Click(object sender, EventArgs e) => Select(_vib);

        private void chart3_Click(object sender, EventArgs e) => Select(_acoustic); // Corrected name assumption
        private void chart6_Click(object sender, EventArgs e) => Select(_acoustic);

        private void Plot_GasSensor_Time_Click(object sender, EventArgs e) => Select(_gas);
        private void chart8_Click(object sender, EventArgs e) => Select(_gas);

        // Unused/Placeholder events
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void TopControlPanel_Paint(object sender, PaintEventArgs e) { }

        private void FrekuensiDomain_Pressure_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void SDomain_Click(object sender, EventArgs e)
        {

        }
    }

    // =========================================================
    // INTERNAL MODELS (Previously Separate Files)
    // =========================================================

    public abstract class SensorBase
    {
        public string Name { get; set; } = "Sensor";
        public bool IsActive { get; set; } = true;

        // Use double for SampleRate to handle high freq
        public double SampleRate { get; set; } = 100;

        // Generic Parameters updated by Sliders
        public double Param1_Freq { get; set; } = 1.0;
        public double Param2_Amp { get; set; } = 1.0;

        protected double CurrentVal = 0;
        protected double Time = 0;
        protected Random Rnd = new Random();

        public abstract double Tick(double dt);
        public abstract List<Complex> GetPoles(); // For S-Domain
    }

    public class StrainSensor : SensorBase
    {
        // Properties specific to the Strain Gauge physics you requested
        public double Vex { get; set; } = 5.0;          // Excitation Voltage
        public double GaugeFactor { get; set; } = 2.0;  // Gauge Factor
        public double Epsilon0 { get; set; } = 1e-6;    // Strain offset

        public StrainSensor()
        {
            Name = "Strain (BF350)";
            SampleRate = 1000;
        }

        public override double Tick(double dt)
        {
            Time += dt;

            // Map the Generic Params (from Sliders) to Physics Params
            // Param1 = Frequency
            // Param2 = Amplitude (Strain)

            // Physics Equation: Vs(t) = Vex * GF * (epsilon0 + A * sin(2πft))
            double strain = Epsilon0 + Param2_Amp * Math.Sin(2 * Math.PI * Param1_Freq * Time);
            double voltage = Vex * GaugeFactor * strain;

            // Add a tiny bit of noise
            double noise = (Rnd.NextDouble() - 0.5) * (voltage * 0.01);

            CurrentVal = voltage + noise;
            return CurrentVal;
        }

        public override List<Complex> GetPoles()
        {
            // Model: 2nd Order System (Mass-Spring) representing the structure
            double wn = Param1_Freq * 2 * Math.PI;
            double zeta = 0.3; // Underdamped
            double real = -zeta * wn;
            double imag = wn * Math.Sqrt(1 - zeta * zeta);
            return new List<Complex> { new Complex(real, imag) };
        }
    }

    public class VibrationSensor : SensorBase
    {
        public VibrationSensor() { Name = "Vibration (SW420)"; SampleRate = 2000; }

        public override double Tick(double dt)
        {
            Time += dt;
            // Param2 = Amplitude
            double vibration = (Rnd.NextDouble() - 0.5) * Param2_Amp;
            vibration += (Param2_Amp * 0.5) * Math.Sin(2 * Math.PI * 50 * Time);
            CurrentVal = vibration;
            return CurrentVal;
        }

        public override List<Complex> GetPoles()
        {
            double wn = 50 * 2 * Math.PI;
            double zeta = 0.1;
            double real = -zeta * wn;
            double imag = wn * Math.Sqrt(1 - zeta * zeta);
            return new List<Complex> { new Complex(real, imag) };
        }
    }

    public class AcousticSensor : SensorBase
    {
        public AcousticSensor() { Name = "Acoustic (KY038)"; SampleRate = 8000; }

        public override double Tick(double dt)
        {
            Time += dt;
            double tone = Math.Sin(2 * Math.PI * 440 * Time);
            double envelope = Math.Abs(Math.Sin(Time));
            CurrentVal = tone * envelope * Param2_Amp;
            return CurrentVal;
        }

        public override List<Complex> GetPoles()
        {
            return new List<Complex> { new Complex(-10, 440 * 2 * Math.PI) };
        }
    }

    public class GasSensor : SensorBase
    {
        private double _state = 0;
        public GasSensor() { Name = "Gas (MQ135)"; SampleRate = 10; }

        public override double Tick(double dt)
        {
            double target = Param2_Amp;
            double tau = 2.0;
            _state = _state + (dt / tau) * (target - _state);
            CurrentVal = _state + (Rnd.NextDouble() - 0.5) * 5.0;
            return CurrentVal;
        }

        public override List<Complex> GetPoles()
        {
            return new List<Complex> { new Complex(-0.5, 0) };
        }
    }

    public class PressureSensor : SensorBase
    {
        public PressureSensor() { Name = "Pressure (BMP280)"; SampleRate = 20; }

        public override double Tick(double dt)
        {
            Time += dt;
            double drift = Math.Sin(Time * 0.1) * 2.0;
            CurrentVal = Param2_Amp + drift + (Rnd.NextDouble() - 0.5);
            return CurrentVal;
        }

        public override List<Complex> GetPoles()
        {
            return new List<Complex> { new Complex(-0.5, 0) };
        }
    }
}