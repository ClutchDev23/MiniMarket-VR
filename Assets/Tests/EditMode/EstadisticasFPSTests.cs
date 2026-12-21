using System.Linq;
using MiniMarket.Logica;
using NUnit.Framework;

namespace MiniMarket.Tests
{
    public class EstadisticasFPSTests
    {
        [Test]
        public void SinDatos_NoFalla()
        {
            Assert.AreEqual(0, EstadisticasFPS.Calcular(new float[0], 72).Cuadros);
        }

        [Test]
        public void Constante_DaElMismoValor()
        {
            var e = EstadisticasFPS.Calcular(Enumerable.Repeat(10f, 500).ToArray(), 72);
            Assert.AreEqual(100f, e.FpsPromedio, 0.01f);
            Assert.AreEqual(10f, e.MsP99, 0.001f);
            Assert.AreEqual(0f, e.PorcentajeTarde);
        }

        [Test]
        public void Promedio_EsCuadrosSobreTiempo_NoPromedioDeFps()
        {
            // 10 ms + 30 ms = 2 cuadros en 40 ms = 50 FPS (promediar 100 y 33 daria 66).
            Assert.AreEqual(50f, EstadisticasFPS.Calcular(new[] { 10f, 30f }, 72).FpsPromedio, 0.01f);
        }

        [Test]
        public void LosTirones_SeVenEnElPercentilYNoEnElPromedio()
        {
            var ms = Enumerable.Repeat(10f, 98).Concat(new[] { 50f, 50f }).ToArray();
            var e = EstadisticasFPS.Calcular(ms, 72);
            Assert.Greater(e.FpsPromedio, 90f);
            Assert.AreEqual(10f, e.MsP95, 0.001f);
            Assert.AreEqual(20f, e.Fps1Bajo, 0.01f);
            Assert.AreEqual(2f, e.PorcentajeTarde, 0.001f);
        }

        [Test]
        public void VariacionNormalDelReloj_NoCuentaComoTarde()
        {
            // A 72 Hz un cuadro dura 13.9 ms; 15 ms es ruido, 27.8 ms es un refresco perdido.
            Assert.AreEqual(50f, EstadisticasFPS.Calcular(new[] { 15f, 27.8f }, 72).PorcentajeTarde, 0.001f);
        }
    }
}
