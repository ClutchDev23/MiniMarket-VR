using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MiniMarket.Tests
{
    /// <summary>Carga la tienda de verdad y comprueba que todo queda montado.</summary>
    public class EscenaTiendaTests
    {
        [UnityTest, Timeout(180000)]
        public IEnumerator LaTienda_CargaConSusSistemas()
        {
            yield return SceneManager.LoadSceneAsync("MinimarketXR_Full", LoadSceneMode.Single);
            for (int i = 0; i < 10; i++) yield return null;

            Assert.AreEqual(1, Juego.Buscar("CajaRegistradora").Length, "debe haber una sola caja activa");
            // Regresion: habia dos menus de pausa encimados y "Reanudar" cerraba solo uno.
            Assert.AreEqual(1, Juego.Buscar("MenuPausa").Length, "debe haber un solo menu de pausa");
            Assert.AreEqual(1, Juego.Buscar("DisparadorMenuPausa").Length, "un solo boton de pausa");

            var productos = GameObject.Find("Productos");
            Assert.IsNotNull(productos);
            Assert.Greater(productos.GetComponentsInChildren<Collider>(true).Length, 6000);

            // Cada producto de los estantes tiene que tener precio.
            var buscar = Juego.Tipo("BaseDatosProductos").GetMethod("Buscar");
            var sinPrecio = Juego.Buscar("ProductoEstante").Cast<Component>()
                .Select(p => p.gameObject.name).Distinct()
                .Where(n => buscar.Invoke(null, new object[] { n }) == null).ToArray();
            Assert.IsEmpty(sinPrecio, "productos sin precio: " + string.Join(", ", sinPrecio));

            // Sin visor, la camara va a la altura de una persona y no pegada al piso.
            var modo = Juego.Buscar("ModoPC").Cast<Component>().FirstOrDefault();
            if (modo != null)
            {
                float suelo = Camera.main.transform.root.position.y;
                Assert.Greater(Camera.main.transform.position.y - suelo, 1.4f);
            }
        }
    }
}
