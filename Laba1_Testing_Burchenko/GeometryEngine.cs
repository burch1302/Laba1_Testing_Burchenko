using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Laba1_Testing_Burchenko.Form1;

namespace Laba1_Testing_Burchenko {

    public enum SceneCase {
        Coincident,
        Parallel,
        OnePoint,
        TwoPoints,
        ThreePoints
    }

    public class CalculationResult {
        public SceneCase Case { get; set; }
        public List<PointF> Points { get; set; } = new List<PointF>();

        public string GetFormattedMessage() {
            return Case switch {
                SceneCase.Coincident => "Прямі співпадають",
                SceneCase.Parallel => "Прямі не перетинаються",
                SceneCase.OnePoint => $"Єдина точка перетину прямих (x0, y0), x0= {Points[0].X:F2}, y0= {Points[0].Y:F2}",
                SceneCase.TwoPoints => $"Дві точки перетину прямих (x1, y1) = ({Points[0].X:F2}, {Points[0].Y:F2}), (x2, y2) = ({Points[1].X:F2}, {Points[1].Y:F2})",
                SceneCase.ThreePoints => $"Три точки перетину прямих: ({Points[0].X:F2}, {Points[0].Y:F2}), ({Points[1].X:F2}, {Points[1].Y:F2}), ({Points[2].X:F2}, {Points[2].Y:F2})",
                _ => ""
            };
        }
    }
    public class GeometryEngine {
        private const double EPS = 1e-8;

        public CalculationResult Analyze(LineCoefficients l1, LineCoefficients l2, LineCoefficients l3) {
            var result = new CalculationResult();

            if (AreCoincident(l1, l2) && AreCoincident(l2, l3)) {
                result.Case = SceneCase.Coincident;
                return result;
            }

            var points = new List<PointF>();
            AddUniquePoint(points, GetIntersection(l1, l2));
            AddUniquePoint(points, GetIntersection(l2, l3));
            AddUniquePoint(points, GetIntersection(l1, l3));

            result.Points = points;

            result.Case = points.Count switch {
                0 => SceneCase.Parallel,
                1 => SceneCase.OnePoint,
                2 => SceneCase.TwoPoints,
                3 => SceneCase.ThreePoints,
                _ => SceneCase.Parallel
            };

            return result;
        }

        public PointF? GetIntersection(LineCoefficients l1, LineCoefficients l2) {
            double det = l1.A * l2.B - l2.A * l1.B;
            if (Math.Abs(det) < EPS) return null;

            double x = (l1.B * l2.C - l2.B * l1.C) / det;
            double y = (l2.A * l1.C - l1.A * l2.C) / det;
            return new PointF((float)x, (float)y);
        }

        public bool AreCoincident(LineCoefficients l1, LineCoefficients l2) {
            bool parallel = Math.Abs(l1.A * l2.B - l2.A * l1.B) < EPS;
            bool sameC_A = Math.Abs(l1.A * l2.C - l2.A * l1.C) < EPS;
            bool sameC_B = Math.Abs(l1.B * l2.C - l2.B * l1.C) < EPS;

            return parallel && sameC_A && sameC_B;
        }

        private void AddUniquePoint(List<PointF> list, PointF? newPoint) {
            if (!newPoint.HasValue) return;
            foreach (var p in list) {
                if (Math.Abs(p.X - newPoint.Value.X) < EPS && Math.Abs(p.Y - newPoint.Value.Y) < EPS)
                    return;
            }
            list.Add(newPoint.Value);
        }
    }
}
