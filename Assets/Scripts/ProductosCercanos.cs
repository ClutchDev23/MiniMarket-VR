using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Solo los productos CERCA del jugador se pueden agarrar.
///
/// POR QUE
/// -------
/// XR Interaction Toolkit recorre en cada cuadro TODOS los objetos agarrables activos,
/// y la tienda llena tiene mas de 6 000. Eso ocupaba la CPU aunque nadie los tocara: los
/// FPS eran los mismos mirando a la pared que a los estantes (ver docs/VALIDACION.md).
///
/// Los lejanos siguen dibujandose y los clientes los siguen tomando; solo se apaga su
/// XRGrabInteractable, que se vuelve a prender al acercarse. Los que ya se agarraron una
/// vez (Liberado) quedan siempre activos.
///
/// Para comparar: CajeroXR.exe -medirfps -sincercanos
/// </summary>
public class ProductosCercanos : MonoBehaviour
{
    public float radio = 4f;          // mas que el alcance del modo PC (3 m)
    public float margen = 0.5f;       // evita prender y apagar en el borde
    public float revisarCada = 0.2f;

    struct Item { public ProductoEstante p; public XRGrabInteractable g; public Vector3 pos; }
    readonly List<Item> items = new List<Item>();
    Transform cam;
    float proxima;

    public int Activos { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoInstalar()
    {
        SceneManager.sceneLoaded -= AlCargar;
        SceneManager.sceneLoaded += AlCargar;
        AlCargar(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    static void AlCargar(Scene e, LoadSceneMode modo)
    {
        if (!e.IsValid() || !e.name.StartsWith("MinimarketXR") || FindAnyObjectByType<ProductosCercanos>() != null) return;
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-sincercanos") >= 0) return;
        var go = new GameObject("Productos Cercanos");
        SceneManager.MoveGameObjectToScene(go, e);
        go.AddComponent<ProductosCercanos>();
    }

    void Start()
    {
        foreach (var p in FindObjectsByType<ProductoEstante>())
        {
            var g = p.GetComponent<XRGrabInteractable>();
            if (g != null && g.enabled && !p.Liberado) items.Add(new Item { p = p, g = g, pos = p.transform.position });
        }
    }

    void Update()
    {
        if (Time.unscaledTime < proxima) return;
        if (cam == null) { var c = Camera.main; if (c == null) return; cam = c.transform; }
        proxima = Time.unscaledTime + revisarCada;
        Revisar(cam.position);
    }

    /// <summary>Prende los productos cercanos a ese punto y apaga los demas.</summary>
    public void Revisar(Vector3 jugador)
    {
        float prende = radio * radio, apaga = (radio + margen) * (radio + margen);
        Activos = 0;
        for (int i = items.Count - 1; i >= 0; i--)
        {
            var it = items[i];
            if (it.p == null || it.g == null) { items.RemoveAt(i); continue; }
            // Agarrado alguna vez: ya no esta en su sitio, asi que queda activo.
            if (it.p.Liberado) { it.g.enabled = true; items.RemoveAt(i); continue; }
            float d = (it.pos - jugador).sqrMagnitude;
            bool activo = d < (it.g.enabled ? apaga : prende);
            if (activo != it.g.enabled) it.g.enabled = activo;
            if (activo) Activos++;
        }
    }
}
