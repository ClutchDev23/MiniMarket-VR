using System.Collections.Generic;
using System.Linq;
using MiniMarket.Logica;
using NUnit.Framework;

namespace MiniMarket.Tests
{
    /// <summary>
    /// Pruebas del calculo de vuelto. Validan que la caja nunca sugiera un vuelto
    /// equivocado: es el error que mas afecta al cliente en un minimarket real.
    /// </summary>
    public class CalculadoraVueltoTests
    {
        [TestCase(1000, 5000, 4000)]   // compra S/ 10, paga S/ 50 → S/ 40
        [TestCase(2640, 5000, 2360)]   // ejemplo del README: vuelto S/ 23.60
        [TestCase(1000, 1000, 0)]      // pago exacto
        [TestCase(1000, 500, 0)]       // pago insuficiente: nunca vuelto negativo
        public void Vuelto_EsRecibidoMenosTotal_NuncaNegativo(int total, int recibido, int esperado)
        {
            Assert.AreEqual(esperado, CalculadoraVuelto.Vuelto(total, recibido));
        }

        [Test]
        public void PagoSuficiente_DetectaPagoIncompleto()
        {
            Assert.IsTrue(CalculadoraVuelto.PagoSuficiente(1990, 2000));
            Assert.IsTrue(CalculadoraVuelto.PagoSuficiente(1990, 1990));
            Assert.IsFalse(CalculadoraVuelto.PagoSuficiente(1990, 1980));
        }

        [Test]
        public void Desglose_EjemploDelReadme()
        {
            // S/ 23.60 → 1 × S/ 20 · 1 × S/ 2 · 1 × S/ 1 · 1 × S/ 0.50 · 1 × S/ 0.10
            CollectionAssert.AreEqual(new[] { 2000, 200, 100, 50, 10 }, CalculadoraVuelto.Desglose(2360));
        }

        [Test]
        public void Desglose_UsaVariasPiezasDeLaMismaDenominacion()
        {
            // S/ 0.40 → 2 × S/ 0.20 ;  S/ 400 → 2 × S/ 200
            CollectionAssert.AreEqual(new[] { 20, 20 }, CalculadoraVuelto.Desglose(40));
            CollectionAssert.AreEqual(new[] { 20000, 20000 }, CalculadoraVuelto.Desglose(40000));
        }

        [Test]
        public void Desglose_CeroOMontoNegativo_EsVacio()
        {
            Assert.IsEmpty(CalculadoraVuelto.Desglose(0));
            Assert.IsEmpty(CalculadoraVuelto.Desglose(-500));
        }

        [Test]
        public void Desglose_SiempreSumaElMonto_ParaTodoMontoEntregable()
        {
            // Barrido exhaustivo: todos los montos de S/ 0.10 a S/ 500.00.
            for (int c = 10; c <= 50000; c += 10)
            {
                var piezas = CalculadoraVuelto.Desglose(c);
                Assert.AreEqual(c, CalculadoraVuelto.Sumar(piezas), "monto " + c);
                Assert.That(piezas, Is.Ordered.Descending, "orden " + c);
                Assert.That(piezas.All(p => CalculadoraVuelto.Denominaciones.Contains(p)), "denominacion invalida en " + c);
            }
        }

        [Test]
        public void Desglose_EsOptimo_ComparadoConProgramacionDinamica()
        {
            // El voraz no siempre es optimo en cualquier sistema monetario; aqui se
            // demuestra que para el Sol si lo es (minima cantidad de piezas).
            const int limite = 50000;
            var minimo = MinimoPiezasDP(limite);
            for (int c = 10; c <= limite; c += 10)
                Assert.AreEqual(minimo[c / 10], CalculadoraVuelto.Desglose(c).Count, "monto " + c);
        }

        [Test]
        public void Conteo_CoincideConDesglose()
        {
            foreach (var c in new[] { 10, 90, 2360, 18870, 38890 })
            {
                var conteo = CalculadoraVuelto.Conteo(c);
                var desglose = CalculadoraVuelto.Desglose(c);
                for (int i = 0; i < conteo.Length; i++)
                    Assert.AreEqual(desglose.Count(p => p == CalculadoraVuelto.Denominaciones[i]), conteo[i]);
            }
        }

        [TestCase(2365, 5)]
        [TestCase(2360, 0)]
        [TestCase(7, 7)]
        [TestCase(0, 0)]
        public void Resto_IndicaCentimosSinMonedaFisica(int monto, int resto)
        {
            Assert.AreEqual(resto, CalculadoraVuelto.Resto(monto));
            Assert.AreEqual(monto - resto, CalculadoraVuelto.Sumar(CalculadoraVuelto.Desglose(monto)));
        }

        [TestCase(2360, true)]
        [TestCase(2365, false)]
        [TestCase(-10, false)]
        public void EsEntregable(int monto, bool esperado)
        {
            Assert.AreEqual(esperado, CalculadoraVuelto.EsEntregable(monto));
        }

        [TestCase(2360, 2360, ResultadoVuelto.Exacto)]
        [TestCase(2360, 2300, ResultadoVuelto.Incompleto)]
        [TestCase(2360, 2400, ResultadoVuelto.Excedido)]
        public void Verificar_ClasificaElVueltoEntregado(int vuelto, int entregado, ResultadoVuelto esperado)
        {
            Assert.AreEqual(esperado, CalculadoraVuelto.Verificar(vuelto, entregado));
        }

        [Test]
        public void Denominaciones_EstanOrdenadasYSinRepetir()
        {
            Assert.That(CalculadoraVuelto.Denominaciones, Is.Ordered.Descending);
            Assert.That(CalculadoraVuelto.Denominaciones, Is.Unique);
            Assert.AreEqual(CalculadoraVuelto.MonedaMinima, CalculadoraVuelto.Denominaciones.Last());
        }

        /// <summary>Minimo numero de piezas para cada monto (en pasos de 10 centimos).</summary>
        static int[] MinimoPiezasDP(int limiteCent)
        {
            int n = limiteCent / 10;
            var dp = new int[n + 1];
            for (int i = 1; i <= n; i++)
            {
                dp[i] = int.MaxValue;
                foreach (var d in CalculadoraVuelto.Denominaciones)
                {
                    int k = d / 10;
                    if (k <= i && dp[i - k] != int.MaxValue && dp[i - k] + 1 < dp[i]) dp[i] = dp[i - k] + 1;
                }
            }
            return dp;
        }
    }
}
