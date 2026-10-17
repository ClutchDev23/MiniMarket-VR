using MiniMarket.Logica;
using NUnit.Framework;

namespace MiniMarket.Tests
{
    /// <summary>
    /// Pruebas de la nota del turno (0-20). Garantizan que la evaluacion que ve el
    /// estudiante sea coherente y justa: mismas fallas → misma nota.
    /// </summary>
    public class EvaluadorTurnoTests
    {
        [Test]
        public void TurnoPerfecto_Saca20()
        {
            Assert.AreEqual(20, EvaluadorTurno.Nota(ventas: 10, quejas: 0, erroresVuelto: 0, abandonos: 0, lentas: 0));
            Assert.AreEqual("¡Excelente!", EvaluadorTurno.Calificacion(20, 10, 0));
            Assert.AreEqual("Sin errores. ¡Sigue asi!", EvaluadorTurno.Consejo(10, 0, 0, 0, 0));
        }

        [Test]
        public void SinVentasNiAbandonos_NoSeEvalua()
        {
            Assert.AreEqual(0, EvaluadorTurno.Nota(0, 0, 0, 0, 0));
            Assert.AreEqual(EvaluadorTurno.SinVentas, EvaluadorTurno.Calificacion(0, 0, 0));
        }

        [Test]
        public void SoloAbandonos_SiSeEvalua()
        {
            // Un cajero que no atendio a nadie pero dejo ir a 2 clientes: 20 - 3*2 = 14
            Assert.AreEqual(14, EvaluadorTurno.Nota(0, 0, 0, 2, 0));
            Assert.AreEqual("Bien", EvaluadorTurno.Calificacion(14, 0, 2));
        }

        [TestCase(1, 0, 0, 0, 18)]   // queja −2
        [TestCase(0, 1, 0, 0, 19)]   // error de vuelto −1
        [TestCase(0, 0, 1, 0, 17)]   // abandono −3
        [TestCase(0, 0, 0, 1, 19)]   // venta lenta −1
        [TestCase(2, 3, 1, 2, 8)]    // 20 −4 −3 −3 −2
        public void CadaFallaDescuentaSuCosto(int quejas, int errores, int abandonos, int lentas, int nota)
        {
            Assert.AreEqual(nota, EvaluadorTurno.Nota(5, quejas, errores, abandonos, lentas));
        }

        [Test]
        public void NotaNuncaBajaDeCero()
        {
            Assert.AreEqual(0, EvaluadorTurno.Nota(3, 10, 10, 10, 10));
        }

        [TestCase(20, "¡Excelente!")]
        [TestCase(18, "¡Excelente!")]
        [TestCase(17, "Bien")]
        [TestCase(14, "Bien")]
        [TestCase(13, "Regular")]
        [TestCase(11, "Regular")]
        [TestCase(10, "Necesitas practicar")]
        [TestCase(0, "Necesitas practicar")]
        public void Calificacion_RespetaLosLimitesDeLaEscala(int nota, string esperado)
        {
            Assert.AreEqual(esperado, EvaluadorTurno.Calificacion(nota, 5, 0));
        }

        [Test]
        public void Consejo_ApuntaALaFallaMasCostosa()
        {
            StringAssert.Contains("vuelto", EvaluadorTurno.Consejo(5, 0, 4, 0, 1));
            StringAssert.Contains("escaneaste", EvaluadorTurno.Consejo(5, 2, 1, 0, 0));
            StringAssert.Contains("rapido", EvaluadorTurno.Consejo(5, 0, 0, 1, 2));
            StringAssert.Contains("escaneo", EvaluadorTurno.Consejo(5, 0, 0, 0, 3));
        }

        [Test]
        public void Consejo_EnEmpate_PriorizaAbandonoSobreVuelto()
        {
            // 1 abandono (−3) empata con 3 errores de vuelto (−3): gana el abandono
            StringAssert.Contains("rapido", EvaluadorTurno.Consejo(5, 1, 3, 1, 0));
        }

        [TestCase(120f, false)]
        [TestCase(120.5f, true)]
        public void VentaLenta_PasaDe120Segundos(float segundos, bool lenta)
        {
            Assert.AreEqual(lenta, EvaluadorTurno.EsLenta(segundos));
        }
    }
}
