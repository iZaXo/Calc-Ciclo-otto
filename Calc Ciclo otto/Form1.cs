using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Calc_Ciclo_otto
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            chart1.Series.Clear();

            chart1.ChartAreas[0].AxisX.Title = "Volumen (m³)";
            chart1.ChartAreas[0].AxisY.Title = "Presión (kPa)";

            chart1.ChartAreas[0].AxisX.MajorGrid.Enabled = true;
            chart1.ChartAreas[0].AxisY.MajorGrid.Enabled = true;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                

                double cilindrada_cc = double.Parse(txtCilindrada.Text);
                double r = double.Parse(txtCompresion.Text);
                double Pa_kPa = double.Parse(txtPresion.Text);
                double tempC = double.Parse(txtTemperatura.Text);
                double calorPorGramo = double.Parse(txtCalor.Text);
                double rpm = double.Parse(txtRPM.Text);

                

                double gamma = 1.4;
                double R = 286.9;
                double cv = 718;

               

                double Pa = Pa_kPa * 1000; // Pa
                double Ta = tempC + 273.15; // Kelvin


                double Va = cilindrada_cc / 1_000_000.0;
                double Vb = Va / r;
                double Vc = Vb;

                

                double Pb = Pa * Math.Pow(r, gamma);

                double Tb = Ta * Math.Pow(r, gamma - 1);


                double masa = (Pa * Va) / (R * Ta);

                double masaGramos = masa * 1000;


                double Qin = masaGramos * calorPorGramo;


                double Tc = Tb + (Qin / (masa * cv));


                double Pc = (masa * R * Tc) / Vc;


                double eficienciaDecimal =
                    1 - (1 / Math.Pow(r, gamma - 1));

       
                double eficiencia = eficienciaDecimal * 100;

               

                double Wnet = eficienciaDecimal * Qin;


                double ciclosPorSegundo = (rpm / 60.0) / 2.0;

                double potenciaW = Wnet * ciclosPorSegundo;

                double potenciaKW = potenciaW / 1000.0;

                double CV = potenciaW / 735.5;

     

                lblResultados.Text =
                    "RESULTADOS:\n\n" +
                    $"Volumen A: {Va:F6} m³\n" +
                    $"Volumen B: {Vb:F6} m³\n\n" +

                    $"Presión B: {Pb / 1000:F2} kPa\n" +
                    $"Temperatura B: {Tb:F2} K\n\n" +

                    $"Masa mezcla: {masaGramos:F2} g\n" +
                    $"Calor agregado: {Qin:F2} J\n\n" +

                    $"Temperatura C: {Tc:F2} K\n" +
                    $"Presión C: {Pc / 1000:F2} kPa\n\n" +

                    $"Trabajo neto: {Wnet:F2} J\n" +
                    $"Eficiencia: {eficiencia:F2} %\n\n" +

                    $"Potencia: {potenciaKW:F2} kW\n" +
                    $"Potencia: {CV:F2} CV";
                rtbFormulas.Text =
                    "FÓRMULAS UTILIZADAS\n\n" +

                    "1) Relación de compresión\n" +
                    "r = Va / Vb\n\n" +

                    "2) Presión adiabática\n" +
                    "Pb = Pa * r^γ\n\n" +

                    "3) Temperatura adiabática\n" +
                    "Tb = Ta * r^(γ-1)\n\n" +

                    "4) Ecuación de gas ideal\n" +
                    "m = (P * V) / (R * T)\n\n" +

                    "5) Calor agregado\n" +
                    "Qin = masa(g) * calorPorGramo\n\n" +

                    "6) Temperatura después de combustión\n" +
                    "Tc = Tb + Qin / (m * Cv)\n\n" +

                    "7) Presión en C\n" +
                    "Pc = (m * R * Tc) / Vc\n\n" +

                    "8) Trabajo neto\n" +
                    "Wnet = ((Pc - Pb)(Vc - Va)) / (1 - γ)\n\n" +

                    "9) Eficiencia térmica\n" +
                    "η = (Wnet / Qin) * 100\n\n" +

                    "10) Potencia\n" +
                    "Potencia = Wnet * ciclosPorSegundo";

                chart1.Series.Clear();

                Series ciclo = new Series("Ciclo Otto");

                ciclo.ChartType = SeriesChartType.Line;
                ciclo.BorderWidth = 3;
                ciclo.Color = Color.Red;

                ciclo.MarkerStyle = MarkerStyle.Circle;
                ciclo.MarkerSize = 10;
                ciclo.MarkerColor = Color.Black;
                ciclo.SmartLabelStyle.Enabled = true;
                ciclo.IsValueShownAsLabel = false;

        
                int A = ciclo.Points.AddXY(Va, Pa / 1000);
                ciclo.Points[A].Label = "A";
                ciclo.Points[A].Font = new Font("Arial", 12, FontStyle.Bold);
                ciclo.Points[A].LabelForeColor = Color.Blue;
                ciclo.Points[A].LabelAngle = 0;


                int B = ciclo.Points.AddXY(Vb, Pb / 1000);
                ciclo.Points[B].Label = "B";
                ciclo.Points[B].Font = new Font("Arial", 12, FontStyle.Bold);
                ciclo.Points[B].LabelForeColor = Color.Blue;
                ciclo.Points[B].LabelAngle = 0;

    
                int C = ciclo.Points.AddXY(Vc, Pc / 1000);
                ciclo.Points[C].Label = "C";
                ciclo.Points[C].Font = new Font("Arial", 12, FontStyle.Bold);
                ciclo.Points[C].LabelForeColor = Color.Blue;
                ciclo.Points[C].LabelAngle = 0;

   
                double Pd = Pc / Math.Pow(r, gamma);

                int D = ciclo.Points.AddXY(Va, Pd / 1000);
                ciclo.Points[D].Label = "D";
                ciclo.Points[D].Font = new Font("Arial", 12, FontStyle.Bold);
                ciclo.Points[D].LabelForeColor = Color.Blue;
                ciclo.Points[D].LabelAngle = 0;


                ciclo.Points.AddXY(Va, Pa / 1000);

                chart1.Series.Add(ciclo);
            }
            catch
            {
                MessageBox.Show("Ingresa valores válidos.");
            }
        }
    }
}
