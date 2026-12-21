using UnityEngine;
#if UNITY_EDITOR || UNITY_STANDALONE
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
#endif

/// <summary>
/// JUGAR EN LA PC SIN VISOR (teclado y mouse).
///
/// Sin visor no hay quien mida la altura de la cabeza (la camara queda en el piso) ni
/// sticks para caminar. Este modo pone la camara a la altura de una persona y maneja
/// al jugador con teclado y mouse. Solo se activa si NO hay un visor funcionando, y no
/// se compila en Android: en el Quest no cambia nada.
///
///   W A S D  caminar (Shift: rapido)     E          agarrar / soltar
///   Mouse    mirar y girar               Clic izq.  tocar botones / escanear
///   Escape   pausa                       F1         mostrar u ocultar la ayuda
/// </summary>
[DefaultExecutionOrder(-100)]
public class ModoPC : MonoBehaviour
{
    /// <summary>True mientras se juega con teclado y mouse.</summary>
    public static bool Activo { get; private set; }

#if UNITY_EDITOR || UNITY_STANDALONE
    public float alturaOjos = 1.6f;
    public float velocidad = 2.2f;
    public float velocidadRapida = 4f;
    public float sensibilidad = 0.12f;
    public float alcance = 3f;

    Unity.XR.CoreUtils.XROrigin origen;
    CharacterController cuerpo;
    Camera cam;
    MenuPausa menu;
    ManoPC mano;
    XRGrabInteractable objeto;
    bool dinamicoAntes, ayuda = true;
    float pitch;
    int mirarDesde;
    GUIStyle estilo;
    static readonly RaycastHit[] golpes = new RaycastHit[32];

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoInstalar()
    {
        SceneManager.sceneLoaded += (esc, modo) => Asegurar(esc);
        Asegurar(SceneManager.GetActiveScene());
    }

    static void Asegurar(Scene esc)
    {
        if (!esc.IsValid() || !esc.name.StartsWith("MinimarketXR") || HayVisor()) return;
        if (FindAnyObjectByType<ModoPC>() != null) return;
        var go = new GameObject("Modo PC (teclado y mouse)");
        SceneManager.MoveGameObjectToScene(go, esc);
        go.AddComponent<ModoPC>();
    }

    static bool HayVisor()
    {
        var pantallas = new List<XRDisplaySubsystem>();
        SubsystemManager.GetSubsystems(pantallas);
        foreach (var p in pantallas) if (p.running) return true;
        return false;
    }

    void Start()
    {
        origen = FindAnyObjectByType<Unity.XR.CoreUtils.XROrigin>();
        cam = origen != null && origen.Camera != null ? origen.Camera : Camera.main;
        if (origen == null || cam == null) { enabled = false; return; }

        // El simulador de XRI mueve la misma camara con las mismas teclas: aqui estorba.
        foreach (var s in FindObjectsByType<XRDeviceSimulator>()) s.gameObject.SetActive(false);
        foreach (var s in FindObjectsByType<XRInteractionSimulator>()) s.gameObject.SetActive(false);
        var seguimiento = cam.GetComponent<UnityEngine.InputSystem.XR.TrackedPoseDriver>();
        if (seguimiento != null) seguimiento.enabled = false;

        var go = new GameObject("Mano PC");
        go.transform.SetParent(cam.transform, false);
        go.transform.localPosition = new Vector3(0.2f, -0.2f, 0.6f);
        mano = go.AddComponent<ManoPC>();

        Activo = true;
        ColocarCamara();
        Debug.Log("[ModoPC] Sin visor: se juega con teclado y mouse (ojos a " + alturaOjos.ToString("0.00") + " m).");
    }

    void OnDestroy()
    {
        Activo = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        var kb = Keyboard.current;
        var raton = Mouse.current;
        if (kb == null || raton == null) return;
        if (menu == null) menu = FindAnyObjectByType<MenuPausa>();
        bool enPausa = menu != null && menu.estaAbierto;

        if (kb.f1Key.wasPressedThisFrame) ayuda = !ayuda;
        if (enPausa && Cursor.lockState != CursorLockMode.None)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        if (enPausa) pitch = 0f;   // el menu sale a la altura de los ojos: mirando al piso se cortaba

        bool fijo = Cursor.lockState == CursorLockMode.Locked;
        if (fijo && !enPausa && Time.frameCount > mirarDesde) Mirar(raton.delta.ReadValue() * sensibilidad);
        if (!enPausa) Caminar(kb);
        ColocarCamara();

        // Un cliente (o la caja) puede quitarte el objeto de la mano.
        if (objeto != null && !mano.IsSelecting(objeto)) OlvidarObjeto();

        if (raton.leftButton.wasPressedThisFrame)
        {
            if (enPausa) TocarUI(raton.position.ReadValue());
            else if (!fijo) CapturarMouse(raton.position.ReadValue());
            else if (!TocarUI(Centro())) Escanear();
        }
        if (!enPausa && kb.eKey.wasPressedThisFrame)
        {
            if (objeto != null) Soltar(); else Agarrar();
        }
    }

    void CapturarMouse(Vector2 punto)
    {
        // Los clics en la barra o en otras ventanas del editor no cuentan.
        if (!new Rect(0f, 0f, Screen.width, Screen.height).Contains(punto)) return;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        // Al capturarlo, el cursor salta al centro: ese salto no es un giro del jugador.
        mirarDesde = Time.frameCount + 5;
    }

    // ------------------------------------------------------------------ moverse
    void Mirar(Vector2 d)
    {
        origen.transform.Rotate(0f, d.x, 0f, UnityEngine.Space.World);
        pitch = Mathf.Clamp(pitch - d.y, -80f, 80f);
    }

    void Caminar(Keyboard kb)
    {
        float x = (kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f);
        float z = (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f);
        if (x == 0f && z == 0f) return;
        // AjustarLocomocion puede crear el CharacterController despues de este Start.
        if (cuerpo == null) cuerpo = origen.GetComponent<CharacterController>();
        var dir = origen.transform.TransformDirection(new Vector3(x, 0f, z)); dir.y = 0f;
        var paso = dir.normalized * ((kb.leftShiftKey.isPressed ? velocidadRapida : velocidad) * Time.deltaTime);
        if (cuerpo != null && cuerpo.enabled) cuerpo.Move(paso);
        else origen.transform.position += paso;
    }

    void ColocarCamara()
    {
        cam.transform.SetPositionAndRotation(
            origen.transform.position + Vector3.up * alturaOjos,
            origen.transform.rotation * Quaternion.Euler(pitch, 0f, 0f));
    }

    // ------------------------------------------------------------------ manos
    static Vector2 Centro() => new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);

    /// <summary>Lo primero que hay en la mira, sin contar al jugador ni lo que lleva en la mano.</summary>
    bool Mira(out RaycastHit mejor)
    {
        mejor = default;
        float d = float.MaxValue;
        int n = Physics.RaycastNonAlloc(cam.transform.position, cam.transform.forward, golpes, alcance, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < n; i++)
        {
            var t = golpes[i].transform;
            if (golpes[i].distance >= d || t.IsChildOf(origen.transform)) continue;
            if (objeto != null && t.IsChildOf(objeto.transform)) continue;
            d = golpes[i].distance; mejor = golpes[i];
        }
        return d < float.MaxValue;
    }

    void Agarrar()
    {
        if (!Mira(out var h)) return;
        var g = h.collider.GetComponentInParent<XRGrabInteractable>();
        if (g == null || !g.isActiveAndEnabled || g.isSelected || mano.interactionManager == null) return;

        // Con agarre dinamico el objeto se quedaria donde estaba en vez de venir a la mano.
        dinamicoAntes = g.useDynamicAttach;
        g.useDynamicAttach = false;
        objeto = g;
        mano.interactionManager.SelectEnter((IXRSelectInteractor)mano, (IXRSelectInteractable)g);
        if (!mano.IsSelecting(g)) { OlvidarObjeto(); return; }
        ChocarConJugador(g, false);
    }

    void Soltar()
    {
        var g = objeto;
        // Se deja donde apunta la mira (mostrador, bandeja, manos del cliente...).
        if (Mira(out var h)) g.transform.position = h.point + h.normal * 0.06f;
        mano.interactionManager.SelectExit((IXRSelectInteractor)mano, (IXRSelectInteractable)g);
        OlvidarObjeto();
    }

    void OlvidarObjeto()
    {
        if (objeto != null)
        {
            objeto.useDynamicAttach = dinamicoAntes;
            ChocarConJugador(objeto, true);
        }
        objeto = null;
    }

    void ChocarConJugador(XRGrabInteractable g, bool choca)
    {
        if (cuerpo == null) cuerpo = origen.GetComponent<CharacterController>();
        if (cuerpo == null) return;
        foreach (var c in g.colliders)
            if (c != null) Physics.IgnoreCollision(c, cuerpo, !choca);
    }

    void Escanear()
    {
        var lector = objeto != null ? objeto.GetComponent<LectorCodigos>() : null;
        if (lector != null && Mira(out var h)) lector.LeerApuntado(h.collider);
    }

    // ------------------------------------------------------------------ pantallas
    /// <summary>Aprieta lo que haya en ese punto de cualquier pantalla del mundo.</summary>
    bool TocarUI(Vector2 punto)
    {
        if (EventSystem.current == null) return false;
        var datos = new PointerEventData(EventSystem.current) { position = punto, button = PointerEventData.InputButton.Left };
        var lista = new List<RaycastResult>();
        RaycastResult mejor = default;
        foreach (var c in FindObjectsByType<Canvas>())
        {
            if (!c.isRootCanvas || c.renderMode != RenderMode.WorldSpace) continue;
            // En pausa solo cuenta el menu, aunque la pantalla de la caja quede delante.
            if (menu != null && menu.estaAbierto && !c.transform.IsChildOf(menu.transform)) continue;
            var rayos = c.GetComponent<GraphicRaycaster>();
            if (rayos == null)
            {
                // Apagado a proposito: se consulta a mano y asi el mouse no aprieta dos veces.
                rayos = c.gameObject.AddComponent<GraphicRaycaster>();
                rayos.enabled = false;
            }
            if (c.worldCamera == null) c.worldCamera = cam;
            lista.Clear();
            rayos.Raycast(datos, lista);
            foreach (var r in lista)
            {
                if (r.distance > alcance || (mejor.gameObject != null && r.distance >= mejor.distance)) continue;
                if (r.gameObject.GetComponentInParent<Selectable>() == null) continue;
                mejor = r;
            }
        }
        if (mejor.gameObject == null) return false;

        datos.pointerCurrentRaycast = datos.pointerPressRaycast = mejor;
        datos.pressPosition = punto;
        ExecuteEvents.ExecuteHierarchy(mejor.gameObject, datos, ExecuteEvents.pointerDownHandler);
        ExecuteEvents.ExecuteHierarchy(mejor.gameObject, datos, ExecuteEvents.pointerUpHandler);
        ExecuteEvents.ExecuteHierarchy(mejor.gameObject, datos, ExecuteEvents.pointerClickHandler);
        DedoTocar.ContarToque();
        return true;
    }

    void OnGUI()
    {
        if (estilo == null)
            estilo = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleLeft, fontSize = 15, padding = new RectOffset(12, 12, 8, 8), normal = { textColor = Color.white } };
        if (Cursor.lockState == CursorLockMode.Locked)
            GUI.DrawTexture(new Rect(Screen.width * 0.5f - 3f, Screen.height * 0.5f - 3f, 6f, 6f), Texture2D.whiteTexture);
        if (!ayuda) return;
        string texto = Cursor.lockState == CursorLockMode.Locked || (menu != null && menu.estaAbierto)
            ? "W A S D: caminar (Shift: rápido)\nMouse: mirar y girar\nE: agarrar / soltar\nClic: tocar botones / escanear\nEscape: pausa     F1: ocultar ayuda"
            : "Haz CLIC en el juego para empezar a moverte";
        var tam = estilo.CalcSize(new GUIContent(texto));
        GUI.Box(new Rect(12f, Screen.height - tam.y - 12f, tam.x, tam.y), texto, estilo);
    }
#endif
}

#if UNITY_EDITOR || UNITY_STANDALONE
/// <summary>
/// Mano del modo PC. Es un interactor de XRI de verdad: los productos, billetes y el
/// lector reciben los mismos eventos que con los mandos. No busca objetos por su cuenta.
/// </summary>
public class ManoPC : XRBaseInteractor
{
    public override void GetValidTargets(List<IXRInteractable> targets) { targets.Clear(); }
}
#endif
