using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace MiniMarket.Tests
{
    /// <summary>
    /// Valida la integridad de Assets/Resources/BaseDatosProductos.json, que es lo
    /// que la caja usa para cobrar. Un precio en 0, una clave repetida o un codigo
    /// de barras invalido producirian cobros incorrectos en el juego.
    /// </summary>
    public class BaseDatosProductosTests
    {
        [Serializable] class ProductoDto { public string codigo, clave, nombre, categoria; public float precio; public int stock; }
        [Serializable] class ArchivoDto { public string moneda; public ProductoDto[] productos; }

        static ArchivoDto archivo;

        [OneTimeSetUp]
        public void Cargar()
        {
            string ruta = Path.Combine(Application.dataPath, "Resources", "BaseDatosProductos.json");
            Assert.IsTrue(File.Exists(ruta), "No existe " + ruta);
            archivo = JsonUtility.FromJson<ArchivoDto>(File.ReadAllText(ruta));
            Assert.IsNotNull(archivo?.productos, "El JSON no tiene la lista 'productos'");
        }

        [Test] public void MonedaEsSoles() => Assert.AreEqual("S/", archivo.moneda);

        [Test] public void TieneProductos() => Assert.Greater(archivo.productos.Length, 0);

        [Test]
        public void TodosLosCamposObligatoriosEstanLlenos()
        {
            foreach (var p in archivo.productos)
            {
                Assert.IsFalse(string.IsNullOrWhiteSpace(p.clave), "producto sin clave: " + p.codigo);
                Assert.IsFalse(string.IsNullOrWhiteSpace(p.nombre), "producto sin nombre: " + p.clave);
                Assert.IsFalse(string.IsNullOrWhiteSpace(p.categoria), "producto sin categoria: " + p.clave);
            }
        }

        [Test]
        public void PreciosPositivosYCobrablesConMonedas()
        {
            foreach (var p in archivo.productos)
            {
                int cent = Mathf.RoundToInt(p.precio * 100f);
                Assert.Greater(cent, 0, "precio invalido en " + p.clave);
                Assert.AreEqual(0, cent % 10, p.clave + ": S/ " + p.precio + " no se puede pagar con monedas (minimo S/ 0.10)");
            }
        }

        [Test]
        public void StockNoNegativo()
        {
            foreach (var p in archivo.productos) Assert.GreaterOrEqual(p.stock, 0, p.clave);
        }

        [Test]
        public void ClavesYCodigosUnicos()
        {
            AssertSinRepetidos(archivo.productos.Select(p => p.clave.Trim().ToLowerInvariant()), "clave");
            AssertSinRepetidos(archivo.productos.Select(p => p.codigo), "codigo");
        }

        [Test]
        public void CodigosEAN13ConDigitoVerificadorValido()
        {
            foreach (var p in archivo.productos)
                Assert.IsTrue(EsEan13Valido(p.codigo), p.clave + ": codigo EAN-13 invalido '" + p.codigo + "'");
        }

        static void AssertSinRepetidos(IEnumerable<string> valores, string campo)
        {
            var rep = valores.GroupBy(v => v).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
            Assert.IsEmpty(rep, campo + " repetido: " + string.Join(", ", rep));
        }

        /// <summary>EAN-13 (GS1): 13 digitos; el ultimo es el digito verificador (pesos 1 y 3).</summary>
        public static bool EsEan13Valido(string codigo)
        {
            if (codigo == null || codigo.Length != 13 || !codigo.All(char.IsDigit)) return false;
            int suma = 0;
            for (int i = 0; i < 12; i++) suma += (codigo[i] - '0') * (i % 2 == 0 ? 1 : 3);
            return (10 - suma % 10) % 10 == codigo[12] - '0';
        }
    }
}
