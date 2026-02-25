using System.Windows.Forms.DataVisualization.Charting;

namespace Laba1_Testing_Burchenko
{
    public partial class Form1 : Form {
        private const double EPS = 1e-8;
        private Chart chartLines;
        public Form1() {
            InitializeComponent();
            InitChart();
        }

        public class LineCoefficients {
            public double A, B, C;
            public LineCoefficients(double x0, double y0, double l, double m) {
                A = m;
                B = -l;
                C = l * y0 - m * x0;
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e) {
            rtbResult.Clear();
            chartLines.Series.Clear();
            try {
                var l1 = CreateLine(numX0_1, numY0_1, numL_1, numM_1, "Пряма 1");
                var l2 = CreateLine(numX0_2, numY0_2, numL_2, numM_2, "Пряма 2");
                var l3 = CreateLine(numX0_3, numY0_3, numL_3, numM_3, "Пряма 3");

                var engine = new GeometryEngine();
                var result = engine.Analyze(l1, l2, l3);

                rtbResult.Text = result.GetFormattedMessage();

                AddLineToChart(l1, "Пряма 1", Color.Red);
                AddLineToChart(l2, "Пряма 2", Color.Blue);
                AddLineToChart(l3, "Пряма 3", Color.Green);

                if (result.Points.Count > 0) {
                    DrawIntersectionPoints(result.Points);
                }
            } catch (Exception ex) {
                MessageBox.Show($"Помилка: {ex.Message}\nДії: Перевірте значення параметрів l та m, вони не можуть бути нульовими одночасно. Також переконайтеся, що числа входять у діапазон [-132, 132].");
            }
        }

        private LineCoefficients CreateLine(NumericUpDown x0, NumericUpDown y0, NumericUpDown l, NumericUpDown m, string name) {
            double dvL = (double)l.Value;
            double dvM = (double)m.Value;

            if (Math.Abs(dvL) < EPS && Math.Abs(dvM) < EPS)
                throw new Exception($"Некоректні дані для {name}: l та m не можуть бути рівні нулю одночасно.");

            return new LineCoefficients((double)x0.Value, (double)y0.Value, dvL, dvM);
        }

        private void InitChart() {
            chartLines = new Chart();
            chartLines.Parent = this;
            chartLines.Location = new Point(12, 342);
            chartLines.Size = new Size(985, 338);

            ChartArea area = new ChartArea("MainArea");
            area.AxisX.Crossing = 0;
            area.AxisY.Crossing = 0;
            area.AxisX.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;

            area.AxisX.Minimum = -10;
            area.AxisX.Maximum = 10;
            area.AxisY.Minimum = -10;
            area.AxisY.Maximum = 10;

            chartLines.ChartAreas.Add(area);
            this.Controls.Add(chartLines);
        }

        private void AddLineToChart(LineCoefficients ln, string name, Color color) {
            Series series = new Series(name);
            series.ChartType = SeriesChartType.Line;
            series.Color = color;
            series.BorderWidth = 2;

            if (Math.Abs(ln.B) > EPS) {
                series.Points.AddXY(-10, (-ln.C - ln.A * -10) / ln.B);
                series.Points.AddXY(10, (-ln.C - ln.A * 10) / ln.B);
            } else {
                series.Points.AddXY(-ln.C / ln.A, -10);
                series.Points.AddXY(-ln.C / ln.A, 10);
            }
            chartLines.Series.Add(series);
        }

        private void DrawIntersectionPoints(List<PointF> points) {
            Series pSeries = new Series("IntersectionPoints");
            pSeries.ChartType = SeriesChartType.Point;
            pSeries.MarkerStyle = MarkerStyle.Circle;
            pSeries.MarkerSize = 12;
            pSeries.Color = Color.Red;
            pSeries.IsValueShownAsLabel = true;

            foreach (var p in points) {
                pSeries.Points.AddXY(p.X, p.Y);
            }
            chartLines.Series.Add(pSeries);
        }
    }
}
