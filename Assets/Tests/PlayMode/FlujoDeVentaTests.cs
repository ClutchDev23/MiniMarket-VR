using System.Collections;
using System.Linq;
using MiniMarket.Logica;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MiniMarket.Tests
{
    /// <summary>
    /// Prueba la CajaRegistradora de verdad (no una copia de su logica) recorriendo la
    /// maquina de estados: escanear, metodo de pago, recibir, vuelto y cierre.
    /// </summary>
    public class FlujoDeVentaTests
    {
        const string Jugo = "juice box 1";      // S/ 5.90
        const string Manzanilla = "tea box 2";  // S/ 3.50

        GameObject go;
        Component caja;
        int diaAntes;
        string claveRanking, rankingAntes;

        string Paso => Juego.Leer<object>(caja, "PasoActual").ToString();
        int Cent(string p) => Juego.Leer<int>(caja, p);
        void Hacer(string metodo, params object[] a) => Juego.Llamar(caja, metodo, a);
        int Ventas => ((ICollection)Juego.Leer<object>(caja, "VentasDelTurno")).Count;
        object Evaluacion => Juego.Llamar(caja, "Evaluar");

        [UnitySetUp]
        public IEnumerator Preparar()
        {
            // Cobrar avanza el dia y el ranking guardados del jugador: se devuelven al final.
            diaAntes = PlayerPrefs.GetInt("dia", 1);
            claveRanking = (string)Juego.Tipo("Ranking").GetField("Clave",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static).GetValue(null);
            rankingAntes = PlayerPrefs.GetString(claveRanking, "");

            go = new GameObject("Caja de prueba");
            caja = go.AddComponent(Juego.Tipo("CajaRegistradora"));
            yield return null;      // Start
            Hacer("NuevoTurno");    // el estado es estatico: cada prueba empieza limpia
        }

        [UnityTearDown]
        public IEnumerator Limpiar()
        {
            Hacer("NuevoTurno");
            Object.Destroy(go);
            PlayerPrefs.SetInt("dia", diaAntes);
            PlayerPrefs.SetString(claveRanking, rankingAntes);
            PlayerPrefs.Save();
            yield return null;
        }

        void Escanear(string clave, int cantidad = 1) => Hacer("AgregarProducto", Juego.Producto(clave), cantidad);

        void CobrarEnEfectivo(int recibido)
        {
            Hacer("IrACobrar");
            Hacer("ElegirEfectivo");
            Hacer("ClienteEntrega", recibido);
            Hacer("ConfirmarRecibido");
        }

        [Test]
        public void Total_SumaPreciosPorCantidad()
        {
            Escanear(Jugo);
            Escanear(Manzanilla, 2);
            Assert.AreEqual(590 + 2 * 350, Cent("TotalCent"));
            Assert.AreEqual(3, Cent("CantidadArticulos"));
        }

        [Test]
        public void Efectivo_ConVueltoExacto_CierraLaVenta()
        {
            Escanear(Jugo);
            CobrarEnEfectivo(5000);
            Assert.AreEqual("EntregarVuelto", Paso);
            Assert.AreEqual(4410, Cent("VueltoCent"));

            foreach (int d in CalculadoraVuelto.Desglose(4410)) Hacer("EntregarDenominacion", d);
            Hacer("ConfirmarVuelto");

            Assert.AreEqual("Completada", Paso);
            Assert.AreEqual(1, Ventas);
            Assert.AreEqual(20, Juego.Leer<int>(Evaluacion, "nota"));
        }

        [Test]
        public void Efectivo_PagoExacto_NoPideVuelto()
        {
            Escanear(Jugo);
            CobrarEnEfectivo(590);
            Assert.AreEqual("Completada", Paso);
        }

        [Test]
        public void VueltoIncorrecto_NoCierra_YDescuentaUnPunto()
        {
            Escanear(Jugo);
            CobrarEnEfectivo(1000);
            Hacer("EntregarDenominacion", 200);      // debia S/ 4.10
            Hacer("ConfirmarVuelto");
            Assert.AreEqual("EntregarVuelto", Paso, "con vuelto incompleto no se puede cerrar la venta");
            Assert.AreEqual(0, Ventas);

            Hacer("EntregarDenominacion", 200);
            Hacer("EntregarDenominacion", 10);
            Hacer("ConfirmarVuelto");
            Assert.AreEqual("Completada", Paso);
            Assert.AreEqual(1, Juego.Leer<int>(Evaluacion, "erroresVuelto"));
            Assert.AreEqual(19, Juego.Leer<int>(Evaluacion, "nota"));
        }

        [Test]
        public void DineroInsuficiente_NoAvanza()
        {
            Escanear(Jugo);
            CobrarEnEfectivo(500);
            Assert.AreEqual("RecibirEfectivo", Paso);
            Assert.AreEqual(90, Cent("FaltaCent"));
        }

        [Test]
        public void SinProductos_NoSePuedeCobrar()
        {
            Hacer("IrACobrar");
            Assert.AreEqual("Escaneando", Paso);
        }

        [Test]
        public void AccionesFueraDePaso_SeIgnoran()
        {
            Escanear(Jugo);
            Hacer("ConfirmarVuelto");
            Hacer("ConfirmarRecibido");
            Hacer("ElegirTarjeta");
            Hacer("EntregarDenominacion", 1000);
            Assert.AreEqual("Escaneando", Paso);
            Assert.AreEqual(0, Cent("EntregadoCent"));
            Assert.AreEqual(0, Ventas);
        }

        [Test]
        public void EscanearDuranteElCobro_ReiniciaElPago()
        {
            Escanear(Jugo);
            CobrarEnEfectivo(1000);
            Escanear(Manzanilla);
            Assert.AreEqual("Escaneando", Paso);
            Assert.AreEqual(0, Cent("RecibidoCent"));
            Assert.AreEqual(940, Cent("TotalCent"));
        }

        [Test]
        public void ClienteSeVa_AnulaLaVenta_YDescuentaTres()
        {
            Escanear(Jugo);
            Hacer("ClienteSeFue");
            Assert.AreEqual(0, Cent("TotalCent"), "el siguiente cliente no debe pagar lo de otro");
            Assert.AreEqual("Escaneando", Paso);
            Assert.AreEqual(17, Juego.Leer<int>(Evaluacion, "nota"));
        }

        [UnityTest]
        public IEnumerator Tarjeta_ElPosApruebaYCierra()
        {
            Escanear(Jugo);
            Hacer("IrACobrar");
            Hacer("ElegirTarjeta");
            Hacer("EnviarPOS");
            float limite = Time.time + 10f;
            while (Paso != "Completada" && Time.time < limite) yield return null;
            Assert.AreEqual("Completada", Paso);
            Assert.AreEqual(1, Juego.Leer<int>(Evaluacion, "tarjeta"));
            Assert.AreEqual(0, Cent("EntregadoCent"));
        }
    }
}
