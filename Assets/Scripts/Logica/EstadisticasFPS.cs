using System;
using System.Collections.Generic;

namespace MiniMarket.Logica
{
    /// <summary>
    /// ESTADISTICAS DE RENDIMIENTO (logica pura, sin Unity)
    /// ----------------------------------------------------
    /// El promedio de FPS esconde los tirones, y en VR los tirones son los que marean.
    /// Por eso tambien se calculan los percentiles y los cuadros que llegaron tarde.
    /// </summary>
    public struct EstadisticasFPS
    {
        public int Cuadros;
        public float FpsPromedio;    // cuadros / tiempo total
        public float MsP95;          // el 95 % de los cuadros tardo esto o menos
        public float MsP99;
        public float Fps1Bajo;       // FPS del 1 % mas lento
        public float PorcentajeTarde;// cuadros que se saltaron al menos un refresco de la pantalla

        /// <param name="ms">Duracion de cada cuadro en milisegundos.</param>
        /// <param name="hz">Refresco objetivo (72 en Meta Quest).</param>
        public static EstadisticasFPS Calcular(IReadOnlyList<float> ms, float hz)
        {
            var e = new EstadisticasFPS { Cuadros = ms.Count };
            if (ms.Count == 0) return e;

            var orden = new float[ms.Count];
            double total = 0;
            int tarde = 0;
            // Un cuadro a tiempo dura ~1 refresco; si perdio uno, dura ~2. El corte va en medio.
            float corte = 1.5f * 1000f / hz;
            for (int i = 0; i < orden.Length; i++)
            {
                orden[i] = ms[i];
                total += ms[i];
                if (ms[i] > corte) tarde++;
            }
            Array.Sort(orden);
            e.FpsPromedio = (float)(1000.0 * orden.Length / total);
            e.MsP95 = Percentil(orden, 95);
            e.MsP99 = Percentil(orden, 99);
            e.Fps1Bajo = 1000f / e.MsP99;
            e.PorcentajeTarde = 100f * tarde / orden.Length;
            return e;
        }

        // Percentil por rango mas cercano sobre una lista ya ordenada.
        static float Percentil(float[] orden, int p)
        {
            int i = (int)Math.Ceiling(p / 100.0 * orden.Length) - 1;
            return orden[Math.Max(0, i)];
        }
    }
}
