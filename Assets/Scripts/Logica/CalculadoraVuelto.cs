using System.Collections.Generic;

namespace MiniMarket.Logica
{
    /// <summary>
    /// CALCULADORA DE VUELTO (logica pura, sin Unity)
    /// ----------------------------------------------
    /// Todo el dinero se maneja en CENTIMOS (int) para evitar errores de redondeo
    /// de punto flotante: S/ 23.60 se guarda como 2360.
    ///
    /// Denominaciones vigentes del Sol peruano (BCRP), de mayor a menor:
    ///   billetes S/ 200, 100, 50, 20, 10  ·  monedas S/ 5, 2, 1, 0.50, 0.20, 0.10
    ///
    /// El desglose usa el algoritmo VORAZ (greedy): toma siempre la denominacion mas
    /// grande que cabe. Para este sistema monetario el voraz es optimo (da la menor
    /// cantidad de piezas), lo cual se comprueba en las pruebas contra una solucion
    /// por programacion dinamica.
    ///
    /// Al estar en su propio ensamblado (MiniMarket.Logica.asmdef) se puede probar con
    /// NUnit sin abrir escenas ni el visor de VR.
    /// </summary>
    public static class CalculadoraVuelto
    {
        /// <summary>Billetes y monedas del Sol en centimos, de mayor a menor.</summary>
        public static readonly int[] Denominaciones = { 20000, 10000, 5000, 2000, 1000, 500, 200, 100, 50, 20, 10 };

        /// <summary>La moneda mas chica que existe (S/ 0.10).</summary>
        public const int MonedaMinima = 10;

        /// <summary>Vuelto que corresponde: lo recibido menos el total, nunca negativo.</summary>
        public static int Vuelto(int totalCent, int recibidoCent)
        {
            int v = recibidoCent - totalCent;
            return v > 0 ? v : 0;
        }

        /// <summary>¿Alcanza lo que dio el cliente para pagar el total?</summary>
        public static bool PagoSuficiente(int totalCent, int recibidoCent) => recibidoCent >= totalCent;

        /// <summary>¿El monto se puede entregar exacto con billetes y monedas reales?</summary>
        public static bool EsEntregable(int centimos) => centimos >= 0 && centimos % MonedaMinima == 0;

        /// <summary>
        /// Billetes/monedas (uno por elemento) que suman el monto, de mayor a menor.
        /// Si el monto no es multiplo de S/ 0.10, el resto (menos de 10 centimos) se descarta;
        /// usa <see cref="Resto"/> para saber cuanto quedo sin cubrir.
        /// </summary>
        public static List<int> Desglose(int centimos)
        {
            var r = new List<int>();
            int resto = centimos;
            foreach (var d in Denominaciones)
                while (resto >= d) { r.Add(d); resto -= d; }
            return r;
        }

        /// <summary>Cantidad de cada denominacion, en el mismo orden que <see cref="Denominaciones"/>.</summary>
        public static int[] Conteo(int centimos)
        {
            var n = new int[Denominaciones.Length];
            int resto = centimos > 0 ? centimos : 0;
            for (int i = 0; i < Denominaciones.Length; i++)
            {
                n[i] = resto / Denominaciones[i];
                resto -= n[i] * Denominaciones[i];
            }
            return n;
        }

        /// <summary>Centimos que no se pueden entregar con monedas (redondeo).</summary>
        public static int Resto(int centimos) => centimos > 0 ? centimos % MonedaMinima : 0;

        /// <summary>Suma de una lista de billetes/monedas.</summary>
        public static int Sumar(IEnumerable<int> piezas)
        {
            int s = 0;
            foreach (var p in piezas) s += p;
            return s;
        }

        /// <summary>Compara lo que entrego el cajero con el vuelto correcto.</summary>
        public static ResultadoVuelto Verificar(int vueltoCent, int entregadoCent)
        {
            if (entregadoCent == vueltoCent) return ResultadoVuelto.Exacto;
            return entregadoCent < vueltoCent ? ResultadoVuelto.Incompleto : ResultadoVuelto.Excedido;
        }
    }

    public enum ResultadoVuelto { Exacto, Incompleto, Excedido }
}
