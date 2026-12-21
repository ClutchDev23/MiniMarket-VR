using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using MiniMarket.Logica;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR;
#if UNITY_EDITOR || UNITY_STANDALONE
using UnityEngine.InputSystem;
#endif

/// <summary>
/// MIDE LOS FPS y los guarda en archivos para el informe.
///
///   Quest: instalar el APK de Tools/Minimarket/Build Quest APK (medir FPS). Mide solo.
///   PC:    F3 empieza y termina. O bien, prueba automatica de 60 s girando la vista:
///          CajeroXR.exe -medirfps            (-opti: con OptimizacionQuest; -sincercanos: sin ProductosCercanos)
///
/// Deja dos archivos en Application.persistentDataPath: fps_FECHA.csv (una fila por
/// segundo) y fps_FECHA_resumen.txt. Pasos completos: docs/MEDIR_FPS.md
/// </summary>
public class MedidorFPS : MonoBehaviour
{
    const float Calentamiento = 10f;     // lo que tarda en cargar no cuenta
    const float DuracionAutomatica = 60f;
    const int ClientesAutomatica = 4;    // los que hay a la vez en el dia 3
    const float GuardarCada = 10f;       // si el visor se apaga, no se pierde la medicion

    readonly List<float> ms = new List<float>(72 * 600);
    readonly StringBuilder csv = new StringBuilder();
    string archivo;
    float hz, medido, espera, segundo, peorSegundo, sinGuardar;
    int cuadrosSegundo, perdidosAntes, clientesTraidos;
    bool midiendo, automatico;
    Transform origen;
    ProfilerRecorder triangulos, dibujos;
    double sumaTri, sumaDib;
    long maxTri, maxDib;

    static bool Pedido(string arg) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), arg) >= 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Instalar()
    {
        var go = new GameObject("Medidor FPS");
        DontDestroyOnLoad(go);
        var m = go.AddComponent<MedidorFPS>();
#if MEDIR_FPS
        m.Empezar();
#elif UNITY_STANDALONE && !UNITY_EDITOR
        if (!Pedido("-medirfps")) return;
        m.automatico = true;
        SceneManager.LoadScene("MinimarketXR_Full");
        m.Empezar();
#endif
    }

    void Empezar()
    {
        ms.Clear();
        csv.Clear().AppendLine("segundo,fps,ms_peor,triangulos,cambios_material,clientes,escena");
        archivo = Path.Combine(Application.persistentDataPath, "fps_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss"));
        medido = segundo = peorSegundo = sinGuardar = 0f;
        cuadrosSegundo = 0;
        sumaTri = sumaDib = 0; maxTri = maxDib = 0;
        if (!triangulos.Valid) triangulos = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
        if (!dibujos.Valid) dibujos = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
        espera = Calentamiento;
        midiendo = true;
        Debug.Log("[FPS] Empieza a medir en " + Calentamiento + " s. Archivo: " + archivo);
    }

    void Terminar()
    {
        midiendo = false;
        Guardar();
        Debug.Log("[FPS] Medicion terminada.\n" + Resumen());
    }

    void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        if (!automatico && Keyboard.current != null && Keyboard.current.f3Key.wasPressedThisFrame)
        {
            if (midiendo) Terminar(); else Empezar();
            return;
        }
#endif
        if (!midiendo || !SceneManager.GetActiveScene().name.StartsWith("MinimarketXR")) return;
        float dt = Time.unscaledDeltaTime;

        if (automatico)
        {
            // Sin limite de FPS, para saber de cuanto es capaz el equipo.
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
        }
        if (espera > 0f)
        {
            espera -= Mathf.Min(dt, 0.1f);   // una pausa de carga no gasta el calentamiento
            if (automatico) TraerClientes();
            if (espera <= 0f) { hz = Refresco(); Perdidos(out perdidosAntes); }
            return;
        }
        if (automatico) Girar(dt);

        ms.Add(dt * 1000f);
        long tri = triangulos.LastValue, dib = dibujos.LastValue;
        sumaTri += tri; sumaDib += dib;
        if (tri > maxTri) maxTri = tri;
        if (dib > maxDib) maxDib = dib;
        medido += dt; segundo += dt; sinGuardar += dt; cuadrosSegundo++;
        peorSegundo = Mathf.Max(peorSegundo, dt * 1000f);
        if (segundo >= 1f)
        {
            csv.Append(((int)medido).ToString()).Append(',').Append(N(cuadrosSegundo / segundo)).Append(',')
               .Append(N(peorSegundo)).Append(',').Append(tri).Append(',').Append(dib).Append(',').Append(GestorClientes.I != null ? GestorClientes.I.EnTienda : 0).Append(',')
               .AppendLine(SceneManager.GetActiveScene().name);
            segundo = peorSegundo = 0f; cuadrosSegundo = 0;
        }
        if (automatico && medido >= DuracionAutomatica) { Terminar(); Application.Quit(); }
        else if (sinGuardar >= GuardarCada) { sinGuardar = 0f; Guardar(); }
    }

    void TraerClientes()
    {
        var g = GestorClientes.I;
        if (g == null || clientesTraidos >= ClientesAutomatica || espera > Calentamiento - 2f * (clientesTraidos + 1)) return;
        if (g.TraerCliente() != null) clientesTraidos++;
    }

    // Una vuelta completa: asi se miden todas las direcciones y no solo la mas facil.
    void Girar(float dt)
    {
        if (origen == null)
        {
            var o = FindAnyObjectByType<Unity.XR.CoreUtils.XROrigin>();
            if (o == null) return;
            origen = o.transform;
        }
        origen.Rotate(0f, 360f / DuracionAutomatica * dt, 0f);
    }

    static XRDisplaySubsystem Visor()
    {
        var l = new List<XRDisplaySubsystem>();
        SubsystemManager.GetSubsystems(l);
        foreach (var d in l) if (d.running) return d;
        return null;
    }

    static float Refresco()
    {
        var v = Visor();
        return v != null && v.TryGetDisplayRefreshRate(out float r) && r > 0f ? r : 72f;
    }

    static bool Perdidos(out int n)
    {
        n = 0;
        var v = Visor();
        return v != null && v.TryGetDroppedFrameCount(out n);
    }

    void Guardar()
    {
        if (ms.Count == 0) return;
        File.WriteAllText(archivo + ".csv", csv.ToString());
        File.WriteAllText(archivo + "_resumen.txt", Resumen());
    }

    string Resumen()
    {
        var e = EstadisticasFPS.Calcular(ms, hz);
        var s = new StringBuilder();
        s.AppendLine("Equipo: " + SystemInfo.deviceModel + " | " + SystemInfo.graphicsDeviceName + " | " + SystemInfo.processorType);
        s.AppendLine("Pantalla: " + (Visor() != null ? XRSettings.eyeTextureWidth + "x" + XRSettings.eyeTextureHeight + " por ojo (visor)" : Screen.width + "x" + Screen.height + " (sin visor)"));
        s.AppendLine("OptimizacionQuest: " + (FindAnyObjectByType<OptimizacionQuest>() != null ? "si" : "no"));
        var cerca = FindAnyObjectByType<ProductosCercanos>();
        s.AppendLine("ProductosCercanos: " + (cerca != null ? "si (" + cerca.Activos + " activos)" : "no"));
        s.AppendLine("Objetivo: " + N(hz) + " Hz (" + N(1000f / hz) + " ms por cuadro)");
        s.AppendLine("Duracion: " + N(medido) + " s | cuadros: " + e.Cuadros);
        s.AppendLine("FPS promedio: " + N(e.FpsPromedio));
        s.AppendLine("FPS del 1 % mas lento: " + N(e.Fps1Bajo));
        s.AppendLine("Tiempo por cuadro p95: " + N(e.MsP95) + " ms | p99: " + N(e.MsP99) + " ms");
        s.AppendLine("Cuadros tarde: " + e.PorcentajeTarde.ToString("0.00", CultureInfo.InvariantCulture) + " %");
        s.AppendLine("Triangulos por cuadro: promedio " + (long)(sumaTri / ms.Count) + " | maximo " + maxTri);
        s.AppendLine("Cambios de material (SetPass) por cuadro: promedio " + (long)(sumaDib / ms.Count) + " | maximo " + maxDib);
        if (Perdidos(out int n)) s.AppendLine("Cuadros perdidos segun el visor: " + (n - perdidosAntes));
        return s.ToString();
    }

    static string N(float x) => x.ToString("0.0", CultureInfo.InvariantCulture);

    void OnApplicationPause(bool pausa) { if (pausa && midiendo) Guardar(); }   // te quitas el visor
    void OnDestroy() { triangulos.Dispose(); dibujos.Dispose(); }
    void OnApplicationQuit() { if (midiendo) Guardar(); }

#if UNITY_EDITOR || UNITY_STANDALONE
    void OnGUI()
    {
        if (!midiendo) return;
        string t = espera > 0f ? "FPS: empieza en " + Mathf.CeilToInt(espera) + " s"
                               : "Midiendo FPS: " + (int)medido + " s  (F3 termina)";
        GUI.Label(new Rect(Screen.width - 260, 10, 250, 24), t);
    }
#endif
}
