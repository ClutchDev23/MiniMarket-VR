using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MiniMarket.Tests
{
    /// <summary>La cara de los clientes: miran al jugador y mueven la boca al hablar.</summary>
    public class RostroClienteTests
    {
        static readonly string[] SinBoca = { "abuela", "nina", "personaje09" };   // caras sin labios separados

        static GameObject[] Personajes()
        {
            var config = Resources.Load("ConfigClientes");
            return Juego.Leer<GameObject[]>(config, "personajes");
        }

        static object Crear(GameObject modelo, out Transform cabeza, out Vector3 frente)
        {
            var go = Object.Instantiate(modelo);
            go.SetActive(true);
            var anim = go.GetComponentInChildren<Animator>(true);
            anim.enabled = false;                       // se prueba la mirada sola, sin animacion
            cabeza = anim.GetBoneTransform(HumanBodyBones.Head);
            frente = cabeza.InverseTransformDirection(go.transform.forward);
            var rostro = go.AddComponent(Juego.Tipo("RostroCliente"));
            Juego.Llamar(rostro, "Iniciar", anim, modelo.name, null);
            return rostro;
        }

        static void Pasar(object rostro, Vector3? punto, bool hablando, int cuadros = 90)
        {
            for (int i = 0; i < cuadros; i++) Juego.Llamar(rostro, "Actualizar", punto, hablando, 1f / 60f);
        }

        [UnityTest]
        public IEnumerator TodosGiranLaCabezaHaciaElJugador()
        {
            foreach (var modelo in Personajes())
            {
                var rostro = Crear(modelo, out var cabeza, out var frente);
                var punto = cabeza.position + Quaternion.Euler(0f, 45f, 0f) * Vector3.forward * 2f * cabeza.position.y;
                Pasar(rostro, punto, false);
                float error = Vector3.Angle(cabeza.TransformDirection(frente), punto - cabeza.position);
                Assert.Less(error, 8f, modelo.name + " no termina mirando al jugador");

                // Detras no: volveria la cabeza como un buho.
                Pasar(rostro, cabeza.position + Vector3.back * 2f, false, 240);
                Assert.Less(Juego.Leer<float>(rostro, "Atencion"), 0.05f, modelo.name + " mira hacia atras");
                Object.Destroy(((Component)rostro).gameObject);
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator LaBocaSeAbreAlHablarYSeCierraAlCallar()
        {
            foreach (var modelo in Personajes())
            {
                var rostro = Crear(modelo, out _, out _);
                bool esperada = !SinBoca.Any(n => modelo.name.ToLowerInvariant().Contains(n));
                Assert.AreEqual(esperada, Juego.Leer<bool>(rostro, "TieneBoca"), modelo.name);
                if (esperada)
                {
                    float maxima = 0f;
                    for (int i = 0; i < 40; i++) { Pasar(rostro, null, true, 1); maxima = Mathf.Max(maxima, Juego.Leer<float>(rostro, "Apertura")); yield return null; }
                    Assert.Greater(maxima, 0.05f, modelo.name + " habla con la boca cerrada");
                    Pasar(rostro, null, false);
                    Assert.Less(Juego.Leer<float>(rostro, "Apertura"), 0.01f, modelo.name + " se queda con la boca abierta");
                }
                Object.Destroy(((Component)rostro).gameObject);
                yield return null;
            }
        }
    }
}
