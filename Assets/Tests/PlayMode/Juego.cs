using System;
using System.Linq;
using System.Reflection;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MiniMarket.Tests
{
    /// <summary>
    /// Acceso a los scripts del juego desde las pruebas.
    ///
    /// Los scripts viven en Assembly-CSharp y Unity no deja que un ensamblado con asmdef
    /// (como este) lo referencie. Se llega a su API PUBLICA por reflexion: si alguien
    /// renombra un metodo, la prueba falla diciendo cual falta.
    /// </summary>
    static class Juego
    {
        static readonly Assembly ensamblado =
            AppDomain.CurrentDomain.GetAssemblies().First(a => a.GetName().Name == "Assembly-CSharp");

        public static Type Tipo(string nombre) =>
            ensamblado.GetType(nombre) ?? throw new InvalidOperationException("No existe la clase " + nombre);

        public static Object[] Buscar(string tipo) =>
            Object.FindObjectsByType(Tipo(tipo), FindObjectsInactive.Include, FindObjectsSortMode.None);

        public static object Llamar(object objeto, string metodo, params object[] args)
        {
            var m = objeto.GetType().GetMethods().FirstOrDefault(x => x.Name == metodo && x.GetParameters().Length == args.Length)
                    ?? throw new MissingMethodException(objeto.GetType().Name, metodo);
            return m.Invoke(objeto, args);
        }

        public static T Leer<T>(object objeto, string miembro)
        {
            var t = objeto.GetType();
            var p = t.GetProperty(miembro);
            if (p != null) return (T)p.GetValue(objeto);
            var f = t.GetField(miembro) ?? throw new MissingMemberException(t.Name, miembro);
            return (T)f.GetValue(objeto);
        }

        public static object Producto(string clave) =>
            Tipo("BaseDatosProductos").GetMethod("Buscar").Invoke(null, new object[] { clave })
            ?? throw new InvalidOperationException("No hay producto con clave " + clave);
    }
}
