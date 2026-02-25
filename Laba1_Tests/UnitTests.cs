using Microsoft.VisualStudio.TestTools.UnitTesting;
using Laba1_Testing_Burchenko;
using System.Drawing;
using static Laba1_Testing_Burchenko.Form1;

namespace Laba1_Tests {
    [TestClass]
    public class GeometryTests {
        private GeometryEngine _engine = new GeometryEngine();

        [TestMethod]
        public void Test_ThreePoints_Triangle() {
            // Пряма 1: y = 0
            var l1 = new LineCoefficients(0, 0, 1, 0);
            // Пряма 2: x = 0
            var l2 = new LineCoefficients(0, 0, 0, 1);
            // Пряма 3: x + y = 2 (через (2,0) з вектором (1,-1))
            var l3 = new LineCoefficients(2, 0, 1, -1);

            var result = _engine.Analyze(l1, l2, l3);

            Assert.AreEqual(SceneCase.ThreePoints, result.Case, "Має бути 3 точки перетину");
            Assert.AreEqual(3, result.Points.Count);
        }

        [TestMethod]
        public void Test_Parallel_Lines() {
            // Три паралельні горизонтальні прямі
            var l1 = new LineCoefficients(0, 0, 1, 0);
            var l2 = new LineCoefficients(0, 2, 1, 0);
            var l3 = new LineCoefficients(0, 4, 1, 0);

            var result = _engine.Analyze(l1, l2, l3);

            Assert.AreEqual(SceneCase.Parallel, result.Case, "Прямі паралельні, точок не має бути");
            Assert.AreEqual(0, result.Points.Count);
        }

        [TestMethod]
        public void Test_OnePoint_Concurrency() {
            // Всі три перетинаються в (0,0)
            var l1 = new LineCoefficients(0, 0, 1, 0); // y=0
            var l2 = new LineCoefficients(0, 0, 0, 1); // x=0
            var l3 = new LineCoefficients(0, 0, 1, 1); // y=x

            var result = _engine.Analyze(l1, l2, l3);

            Assert.AreEqual(SceneCase.OnePoint, result.Case);
            Assert.AreEqual(1, result.Points.Count);
            Assert.AreEqual(0, result.Points[0].X, 1e-7);
            Assert.AreEqual(0, result.Points[0].Y, 1e-7);
        }

        [TestMethod]
        public void Test_BoundaryValues_MaxRange() {
            // Тестуємо граничні значення N=32, діапазон [-132, 132]
            // Пряма 1: Горизонтальна на самій межі y = 132
            var l1 = new LineCoefficients(0, 132, 1, 0);

            // Пряма 2: Вертикальна на самій межі x = 132
            var l2 = new LineCoefficients(132, 0, 0, 1);

            // Пряма 3: Проходить через (0,0) до (132, 132)
            // l=132, m=132 - теж граничні значення
            var l3 = new LineCoefficients(0, 0, 132, 132);

            var result = _engine.Analyze(l1, l2, l3);

            // Очікуємо, що всі три прямі перетнуться в точці (132, 132)
            Assert.AreEqual(SceneCase.OnePoint, result.Case);
            Assert.AreEqual(1, result.Points.Count);
            Assert.AreEqual(132.0, (double)result.Points[0].X, 1e-7);
            Assert.AreEqual(132.0, (double)result.Points[0].Y, 1e-7);
        }
    }
}