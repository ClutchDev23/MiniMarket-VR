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

            // Rendimiento: XRI recorre cada objeto agarrable activo en cada cuadro, asi que
            // solo los cercanos lo estan (con los 6 000 activos la PC bajaba a 39 FPS).
            yield return new WaitForSeconds(0.5f);
            var cercanos = Juego.Buscar("ProductosCercanos").Single();
            var agarrables = productos.GetComponentsInChildren<Component>(true)
                .Where(c => c != null && c.GetType().Name == "XRGrabInteractable").Cast<Behaviour>().ToArray();
            var ejemplo = agarrables.First(a => a.GetComponent("ProductoEstante") != null);
            Juego.Llamar(cercanos, "Revisar", ejemplo.transform.position);
            Assert.IsTrue(ejemplo.enabled, "un producto al alcance se tiene que poder agarrar");
            Assert.Less(agarrables.Count(a => a.enabled), agarrables.Length / 2, "los lejanos deben estar apagados");

            Juego.Llamar(cercanos, "Revisar", ejemplo.transform.position + Vector3.up * 100f);
            Assert.IsFalse(ejemplo.enabled, "al alejarse se apaga");
            // La copia que deja un cliente en la caja sale de un producto apagado.
            var copia = Object.Instantiate(ejemplo.gameObject);
            Juego.Tipo("ProductoEstante").GetMethod("ComoSuelto").Invoke(null, new object[] { copia });
            Assert.IsTrue(((Behaviour)copia.GetComponent("XRGrabInteractable")).enabled, "la copia del cliente se agarra");
            Object.Destroy(copia);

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
