using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// La cara del cliente: gira la cabeza para mirarte y mueve la boca cuando habla.
///
///   - La mirada se suma a la animacion (LateUpdate): el cuerpo sigue con lo suyo y
///     solo giran cuello y cabeza, con limites para que nunca se tuerza.
///   - Los modelos no traen hueso de mandibula ni gestos. Al cargar cada personaje se
///     le agrega una vez el gesto "Boca", bajando la mandibula desde la linea de los
///     labios (en todos, los labios ya vienen separados).
///   - La boca se abre segun el volumen REAL de la voz. Las frases que no tienen audio
///     usan un ritmo de silabas.
/// </summary>
public class RostroCliente : MonoBehaviour
{
    public const float GiroMax = 65f, InclinaMax = 25f, DistanciaMirada = 4.5f;
    const string Gesto = "Boca";

    /// <summary>Donde estan los labios de cada personaje: fila en su foto de frente de 800 px (30 cm de cara).</summary>
    static readonly Dictionary<string, float> Labios = new Dictionary<string, float>
    {
        { "brian", 537f }, { "personaje22", 508f }, { "personaje23", 511f }, { "personaje26", 512f },
        { "remy", 546f }, { "shophie", 487f }, { "suzie", 502f },
    };

    static readonly Dictionary<Mesh, Mesh> mallas = new Dictionary<Mesh, Mesh>();   // una por personaje, compartida
    static readonly Dictionary<Mesh, float> frentes = new Dictionary<Mesh, float>(); // donde quedan los labios (z)

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar() { mallas.Clear(); frentes.Clear(); }

    public bool TieneBoca => piel != null;
    public float Apertura { get; private set; }
    /// <summary>Cuanto te esta mirando ahora (0 = nada, 1 = del todo).</summary>
    public float Atencion { get; private set; }

    Transform cuello, cabeza;
    Quaternion frenteCabeza;              // del hueso al "frente" de la cara
    SkinnedMeshRenderer piel; int gesto;
    MeshRenderer fondo;
    AudioSource voz;
    readonly float[] muestras = new float[256];
    float giro, inclina, semilla;

    /// <summary>Se llama con el personaje recien creado, todavia en pose T.</summary>
    public void Iniciar(Animator anim, string personaje, AudioSource fuente)
    {
        voz = fuente;
        semilla = Random.value * 100f;
        if (anim == null || !anim.isHuman) return;
        cabeza = anim.GetBoneTransform(HumanBodyBones.Head);
        cuello = anim.GetBoneTransform(HumanBodyBones.Neck);
        if (cabeza == null) return;
        frenteCabeza = Quaternion.Inverse(cabeza.rotation) * transform.rotation;
        PrepararBoca(personaje.ToLowerInvariant());
    }

    // ------------------------------------------------------------------ mirada

    /// <summary>Angulos (giro, inclinacion) para mirar un punto, dentro de lo que gira un cuello.</summary>
    public static Vector2 Angulos(Vector3 direccionLocal)
    {
        if (direccionLocal.sqrMagnitude < 1e-6f) return Vector2.zero;
        float y = Mathf.Atan2(direccionLocal.x, direccionLocal.z) * Mathf.Rad2Deg;
        float p = -Mathf.Atan2(direccionLocal.y, new Vector2(direccionLocal.x, direccionLocal.z).magnitude) * Mathf.Rad2Deg;
        return new Vector2(Mathf.Clamp(y, -GiroMax, GiroMax), Mathf.Clamp(p, -InclinaMax, InclinaMax));
    }

    /// <summary>Llamar desde LateUpdate, cuando el Animator ya movio los huesos.</summary>
    public void Actualizar(Vector3? mirarA, bool hablando, float dt)
    {
        if (cabeza == null) return;
        Vector2 meta = Vector2.zero; float atencion = 0f;
        if (mirarA.HasValue)
        {
            var d = transform.InverseTransformDirection(mirarA.Value - cabeza.position);
            float lado = Mathf.Abs(Mathf.Atan2(d.x, d.z)) * Mathf.Rad2Deg;
            if (lado < 110f) { meta = Angulos(d); atencion = 1f; }      // si estas detras, no te mira
        }
        float k = 1f - Mathf.Exp(-6f * dt);
        Atencion = Mathf.Lerp(Atencion, atencion, k);
        giro = Mathf.Lerp(giro, meta.x, k);
        inclina = Mathf.Lerp(inclina, meta.y, k);

        if (Atencion > 0.01f)
        {
            // Lo que ya gira la animacion se descuenta: con atencion 1 la cara apunta justo a ti.
            var f = transform.InverseTransformDirection(cabeza.rotation * frenteCabeza * Vector3.forward);
            var actual = Angulos(f);
            float dy = (giro - actual.x) * Atencion, dp = (inclina - actual.y) * Atencion;
            if (hablando) dp += Mathf.Sin(Time.time * 5f + semilla) * 1.6f;    // asiente un poco al hablar
            if (cuello != null) Girar(cuello, dy * 0.35f, dp * 0.35f, giro);
            Girar(cabeza, cuello != null ? dy * 0.65f : dy, cuello != null ? dp * 0.65f : dp, giro);
        }
        MoverBoca(hablando, dt);
    }

    void Girar(Transform hueso, float y, float p, float rumbo)
    {
        var derecha = transform.rotation * Quaternion.Euler(0f, rumbo, 0f) * Vector3.right;
        hueso.rotation = Quaternion.AngleAxis(y, transform.up) * Quaternion.AngleAxis(p, derecha) * hueso.rotation;
    }

    // ------------------------------------------------------------------ boca

    void MoverBoca(bool hablando, float dt)
    {
        if (piel == null) return;
        float meta = 0f;
        if (voz != null && voz.isPlaying)
        {
            voz.GetOutputData(muestras, 0);
            float s = 0f;
            foreach (var m in muestras) s += m * m;
            meta = Mathf.Clamp01(Mathf.Sqrt(s / muestras.Length) * 7f);
        }
        else if (hablando) meta = Mathf.Clamp01(Mathf.PerlinNoise(Time.time * 7f, semilla) * 1.5f - 0.3f);
        Apertura = Mathf.Lerp(Apertura, meta, 1f - Mathf.Exp(-22f * dt));
        MostrarBoca(Apertura);
    }

    /// <summary>0 = cerrada, 1 = abierta.</summary>
    public void MostrarBoca(float cuanto)
    {
        if (piel == null) return;
        piel.SetBlendShapeWeight(gesto, cuanto * 100f);
        if (fondo != null) fondo.enabled = cuanto > 0.03f;
    }

    void PrepararBoca(string personaje)
    {
        float px = 0f;
        foreach (var l in Labios) if (personaje.Contains(l.Key)) px = l.Value;
        if (px <= 0f) return;                       // caras de dibujo: no tienen labios separados
        SkinnedMeshRenderer cara = null; int hueso = -1, mejor = 0;
        foreach (var r in GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            if (r.sharedMesh == null || !(r.name.EndsWith("Body"))) continue;
            int i = System.Array.IndexOf(r.bones, cabeza);
            if (i >= 0 && r.sharedMesh.vertexCount > mejor) { cara = r; hueso = i; mejor = r.sharedMesh.vertexCount; }
        }
        if (cara == null) return;
        if (!mallas.TryGetValue(cara.sharedMesh, out var malla))
        {
            if (!cara.sharedMesh.isReadable) return;
            var aRaiz = transform.worldToLocalMatrix * cabeza.localToWorldMatrix * cara.sharedMesh.bindposes[hueso];
            malla = ConBoca(cara.sharedMesh, aRaiz, transform.InverseTransformPoint(cabeza.position), px);
            mallas[cara.sharedMesh] = malla;
        }
        cara.sharedMesh = malla;
        piel = cara;
        gesto = malla.GetBlendShapeIndex(Gesto);
        PonerFondo(px);
    }

    /// <summary>Copia la malla y le agrega el gesto que baja la mandibula.</summary>
    static Mesh ConBoca(Mesh original, Matrix4x4 aRaiz, Vector3 cabeza, float px)
    {
        float alto = 0.30f * cabeza.y / 1.55f;      // tamano de la cara (unos 30 cm en una persona)
        float e = alto / 0.30f;                     // escala del modelo
        float labio = cabeza.y + alto * (0.72f - px / 800f);
        var v = original.vertices;
        var delta = new Vector3[v.Length];
        var aMalla = aRaiz.inverse;

        float frente = float.NegativeInfinity;
        for (int i = 0; i < v.Length; i++)
        {
            var p = aRaiz.MultiplyPoint3x4(v[i]);
            if (Mathf.Abs(p.x - cabeza.x) < 0.01f * e && Mathf.Abs(p.y - labio) < 0.008f * e) frente = Mathf.Max(frente, p.z);
        }
        var abajo = LadoDeAbajo(original, aRaiz, labio, e);
        for (int i = 0; i < v.Length; i++)
        {
            var p = aRaiz.MultiplyPoint3x4(v[i]);
            float x = Mathf.Abs(p.x - cabeza.x) / e, y = (p.y - labio) / e, z = (frente - p.z) / e;
            if (y > 0.012f || y < -0.095f || x > 0.075f || z > 0.085f) continue;
            if (!abajo[i]) continue;
            float boca = Mathf.Clamp01(1f - x * x / (0.031f * 0.031f));                 // comisuras quietas
            float mandibula = Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(0.022f, 0.075f, x));
            float peso = Mathf.Lerp(boca, mandibula, Mathf.Clamp01(-y / 0.030f));
            peso *= Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(0.025f, 0.085f, z));      // no arrastra la oreja
            peso *= Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(-0.052f, -0.095f, y));    // ni el cuello
            delta[i] = aMalla.MultiplyVector(new Vector3(0f, -0.013f, -0.003f) * (e * peso));
        }
        var m = Instantiate(original);
        m.name = original.name + " (con boca)";
        m.AddBlendShapeFrame(Gesto, 100f, delta, null, null);
        frentes[m] = frente;
        return m;
    }

    /// <summary>
    /// Que vertices son del labio de abajo. En la linea de los labios la altura no alcanza
    /// (se tocan), asi que se avanza por los triangulos: cada vertice es del lado al que
    /// esta unido. Las piezas sueltas (dientes) van enteras a un solo lado.
    /// </summary>
    static bool[] LadoDeAbajo(Mesh malla, Matrix4x4 aRaiz, float labio, float e)
    {
        const float duda = 0.007f;
        var v = malla.vertices; var tri = malla.triangles;
        // Los vertices repetidos por las costuras de la textura cuentan como uno.
        var unico = new int[v.Length]; var visto = new Dictionary<Vector3, int>();
        for (int i = 0; i < v.Length; i++) { if (!visto.TryGetValue(v[i], out int j)) visto[v[i]] = j = i; unico[i] = j; }
        var vecinos = new List<int>[v.Length];
        void Unir(int a, int b) { (vecinos[a] ??= new List<int>()).Add(b); (vecinos[b] ??= new List<int>()).Add(a); }
        for (int t = 0; t < tri.Length; t += 3)
        {
            int a = unico[tri[t]], b = unico[tri[t + 1]], c = unico[tri[t + 2]];
            Unir(a, b); Unir(b, c); Unir(c, a);
        }
        var alturas = new float[v.Length];
        for (int i = 0; i < v.Length; i++) alturas[i] = (aRaiz.MultiplyPoint3x4(v[i]).y - labio) / e;

        var lado = new int[v.Length];                       // 0 sin decidir, 1 arriba, 2 abajo
        var cola = new Queue<int>();
        // Piezas sueltas y chicas junto a la boca: enteras a un lado segun su altura media.
        var pieza = new bool[v.Length]; var grupo = new List<int>();
        for (int i = 0; i < v.Length; i++)
        {
            if (pieza[i] || vecinos[i] == null) continue;
            grupo.Clear(); grupo.Add(i); pieza[i] = true;
            float suma = 0f, maximo = 0f;
            for (int k = 0; k < grupo.Count; k++)
            {
                float h = alturas[grupo[k]]; suma += h; maximo = Mathf.Max(maximo, Mathf.Abs(h));
                foreach (int s in vecinos[grupo[k]]) if (!pieza[s]) { pieza[s] = true; grupo.Add(s); }
            }
            if (maximo < 0.04f) { int l = suma < 0f ? 2 : 1; foreach (int k in grupo) lado[k] = l; }
        }
        for (int i = 0; i < v.Length; i++)
            if (vecinos[i] != null && lado[i] == 0 && Mathf.Abs(alturas[i]) >= duda) { lado[i] = alturas[i] < 0f ? 2 : 1; cola.Enqueue(i); }
        while (cola.Count > 0)
        {
            int i = cola.Dequeue();
            foreach (int s in vecinos[i]) if (lado[s] == 0) { lado[s] = lado[i]; cola.Enqueue(s); }
        }
        // Un vertice rodeado por el otro labio estaba mal decidido: se estiraba como un pico.
        for (int vuelta = 0; vuelta < 4; vuelta++)
            for (int i = 0; i < v.Length; i++)
            {
                if (vecinos[i] == null || lado[i] == 0 || Mathf.Abs(alturas[i]) > 0.014f) continue;
                int otros = 0; foreach (int s in vecinos[i]) if (lado[s] != lado[i]) otros++;
                if (otros * 2 > vecinos[i].Count) lado[i] = 3 - lado[i];
            }
        var abajo = new bool[v.Length];
        for (int i = 0; i < v.Length; i++) abajo[i] = lado[unico[i]] == 2;
        return abajo;
    }

    /// <summary>Fondo oscuro detras de los labios: algunas cabezas son huecas y se veia la tienda a traves.</summary>
    void PonerFondo(float px)
    {
        var local = transform.InverseTransformPoint(cabeza.position);
        float alto = 0.30f * local.y / 1.55f, e = alto / 0.30f;
        var go = new GameObject("Fondo de la boca");
        var mf = go.AddComponent<MeshFilter>(); mf.sharedMesh = Ovalo();
        fondo = go.AddComponent<MeshRenderer>();
        var mat = new Material(piel.sharedMaterial) { name = "Fondo boca" };
        foreach (var t in mat.GetTexturePropertyNames()) mat.SetTexture(t, null);
        mat.SetColor("_BaseColor", new Color(0.05f, 0.012f, 0.012f));
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0f);
        fondo.sharedMaterial = mat;
        fondo.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        go.transform.SetParent(transform, false);
        float labio = local.y + alto * (0.72f - px / 800f);
        go.transform.localPosition = new Vector3(local.x, labio - 0.006f * e, frentes[piel.sharedMesh] - 0.030f * e);
        go.transform.localScale = new Vector3(0.036f, 0.022f, 1f) * e;
        go.transform.SetParent(cabeza, true);
        fondo.enabled = false;
    }

    static Mesh ovalo;
    static Mesh Ovalo()
    {
        if (ovalo != null) return ovalo;
        const int lados = 16;
        var v = new Vector3[lados + 1]; var t = new int[lados * 3];
        for (int i = 0; i < lados; i++)
        {
            float a = i * Mathf.PI * 2f / lados;
            v[i + 1] = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
            t[i * 3] = 0; t[i * 3 + 1] = i + 1; t[i * 3 + 2] = (i + 1) % lados + 1;   // mira hacia +Z, como la cara
        }
        ovalo = new Mesh { name = "Ovalo boca", vertices = v, triangles = t };
        ovalo.RecalculateNormals(); ovalo.RecalculateBounds();
        return ovalo;
    }

    void OnDestroy() { if (fondo != null) Destroy(fondo.sharedMaterial); }
}
