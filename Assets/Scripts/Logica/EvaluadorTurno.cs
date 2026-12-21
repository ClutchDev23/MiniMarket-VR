namespace MiniMarket.Logica
{
    /// <summary>
    /// EVALUADOR DEL TURNO (logica pura, sin Unity)
    /// --------------------------------------------
    /// Convierte las fallas del turno en una nota vigesimal (0 a 20), una
    /// calificacion y un consejo que apunta a la falla que mas puntos costo.
    ///
    /// Rubrica de descuentos (se parte de 20):
    ///   queja del cliente ............ −2   (cobro mal hecho o metodo equivocado)
    ///   error de vuelto .............. −1   (entrego de menos o de mas)
    ///   cliente que se fue sin pagar . −3   (lo mas grave: venta perdida)
    ///   venta lenta (&gt; 120 s) ......... −1
    ///
    /// Escala: 18-20 Excelente · 14-17 Bien · 11-13 Regular · 0-10 Necesitas practicar.
    /// </summary>
    public static class EvaluadorTurno
    {
        public const int NotaMaxima = 20;
        public const int CostoQueja = 2;
        public const int CostoErrorVuelto = 1;
        public const int CostoAbandono = 3;
        public const int CostoVentaLenta = 1;
        public const float SegundosVentaLenta = 120f;

        public const string SinVentas = "Sin ventas todavia";

        public static bool EsLenta(float segundos) => segundos > SegundosVentaLenta;

        /// <summary>Nota de 0 a 20. Sin ventas ni abandonos no hay nada que evaluar: 0.</summary>
        public static int Nota(int ventas, int quejas, int erroresVuelto, int abandonos, int lentas)
        {
            if (ventas == 0 && abandonos == 0) return 0;
            int puntos = NotaMaxima
                         - CostoQueja * quejas
                         - CostoErrorVuelto * erroresVuelto
                         - CostoAbandono * abandonos
                         - CostoVentaLenta * lentas;
            if (puntos < 0) return 0;
            return puntos > NotaMaxima ? NotaMaxima : puntos;
        }

        public static string Calificacion(int nota, int ventas, int abandonos)
        {
            if (ventas == 0 && abandonos == 0) return SinVentas;
            if (nota >= 18) return "¡Excelente!";
            if (nota >= 14) return "Bien";
            if (nota >= 11) return "Regular";
            return "Necesitas practicar";
        }

        /// <summary>Consejo segun la falla mas costosa (en caso de empate: abandono &gt; queja &gt; vuelto &gt; lentitud).</summary>
        public static string Consejo(int ventas, int quejas, int erroresVuelto, int abandonos, int lentas)
        {
            if (ventas == 0 && abandonos == 0) return "Atiende a un cliente para ver tu evaluacion.";
            int pQ = CostoQueja * quejas, pV = CostoErrorVuelto * erroresVuelto;
            int pA = CostoAbandono * abandonos, pL = CostoVentaLenta * lentas;
            int peor = Max(Max(pQ, pV), Max(pA, pL));
            if (peor == 0) return "Sin errores. ¡Sigue asi!";
            if (peor == pA) return "Atiende mas rapido: los clientes se cansan de esperar.";
            if (peor == pQ) return "Revisa que escaneaste TODO y el metodo de pago antes de cobrar.";
            if (peor == pV) return "Usa el boton Ayuda para armar el vuelto exacto.";
            return "Practica el escaneo: algunas ventas pasaron de 2 minutos.";
        }

        static int Max(int a, int b) => a > b ? a : b;
    }
}
