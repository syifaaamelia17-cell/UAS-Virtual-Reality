using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class MonasBuilder : MonoBehaviour
{
    [Header("Dimensions")]
    public float baseWidth = 45f;
    public float baseHeight = 3f;
    public float obeliskBottomWidth = 10f;
    public float obeliskTopWidth = 2.5f;
    public float obeliskHeight = 110f;
    public float deckHeight = 3f;
    public float deckWidth = 8f;
    public float flameHeight = 14f;
    public float flameBaseWidth = 3f;

    [Header("Materials")]
    public Material baseMaterial;
    public Material obeliskMaterial;
    public Material deckMaterial;
    public Material flameMaterial;

    [ContextMenu("Build Monas")]
    public void BuildMonas()
    {
        ClearChildren();

        BuildBase();
        GameObject obelisk = BuildObelisk();
        BuildDeck(obelisk);
        BuildFlame(obelisk);
    }

    void ClearChildren()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            DestroyImmediate(transform.GetChild(i).gameObject);
    }

    void BuildBase()
    {
        GameObject baseObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        baseObj.name = "Base";
        baseObj.transform.SetParent(transform, false);
        baseObj.transform.localScale = new Vector3(baseWidth, baseHeight, baseWidth);
        baseObj.transform.localPosition = new Vector3(0, baseHeight / 2f, 0);
        if (baseMaterial) baseObj.GetComponent<MeshRenderer>().material = baseMaterial;
        baseObj.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;

        GameObject baseRim = GameObject.CreatePrimitive(PrimitiveType.Cube);
        baseRim.name = "BaseRim";
        baseRim.transform.SetParent(transform, false);
        baseRim.transform.localScale = new Vector3(baseWidth + 4f, 0.5f, baseWidth + 4f);
        baseRim.transform.localPosition = new Vector3(0, 0.25f, 0);
        if (baseMaterial) baseRim.GetComponent<MeshRenderer>().material = baseMaterial;
    }

    GameObject BuildObelisk()
    {
        GameObject obelisk = new GameObject("Obelisk");
        obelisk.transform.SetParent(transform, false);

        MeshFilter mf = obelisk.AddComponent<MeshFilter>();
        MeshRenderer mr = obelisk.AddComponent<MeshRenderer>();
        if (obeliskMaterial) mr.material = obeliskMaterial;

        Mesh mesh = new Mesh();
        float hw_bottom = obeliskBottomWidth / 2f;
        float hw_top = obeliskTopWidth / 2f;
        float h = obeliskHeight;
        float y0 = baseHeight;

        Vector3[] vertices = {
            new Vector3(-hw_bottom, y0, -hw_bottom),
            new Vector3( hw_bottom, y0, -hw_bottom),
            new Vector3( hw_bottom, y0,  hw_bottom),
            new Vector3(-hw_bottom, y0,  hw_bottom),

            new Vector3(-hw_top, y0 + h, -hw_top),
            new Vector3( hw_top, y0 + h, -hw_top),
            new Vector3( hw_top, y0 + h,  hw_top),
            new Vector3(-hw_top, y0 + h,  hw_top),
        };

        int[] triangles = {
            0,2,1, 0,3,2,
            4,5,6, 4,6,7,
            0,1,5, 0,5,4,
            1,2,6, 1,6,5,
            2,3,7, 2,7,6,
            3,0,4, 3,4,7
        };

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        mf.mesh = mesh;
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;

        return obelisk;
    }

    void BuildDeck(GameObject obelisk)
    {
        float deckY = baseHeight + obeliskHeight - deckHeight;

        GameObject deckBase = GameObject.CreatePrimitive(PrimitiveType.Cube);
        deckBase.name = "DeckBase";
        deckBase.transform.SetParent(transform, false);
        deckBase.transform.localScale = new Vector3(deckWidth, deckHeight / 2f, deckWidth);
        deckBase.transform.localPosition = new Vector3(0, deckY + deckHeight / 4f, 0);
        if (deckMaterial) deckBase.GetComponent<MeshRenderer>().material = deckMaterial;

        GameObject deckRailing = GameObject.CreatePrimitive(PrimitiveType.Cube);
        deckRailing.name = "DeckRailing";
        deckRailing.transform.SetParent(transform, false);
        deckRailing.transform.localScale = new Vector3(deckWidth + 1f, 0.15f, deckWidth + 1f);
        deckRailing.transform.localPosition = new Vector3(0, deckY + deckHeight / 2f + 0.5f, 0);
        if (deckMaterial) deckRailing.GetComponent<MeshRenderer>().material = deckMaterial;

        for (int i = 0; i < 4; i++)
        {
            GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pillar.name = "RailingPillar";
            pillar.transform.SetParent(transform, false);
            float angle = i * 90f * Mathf.Deg2Rad;
            float radius = deckWidth / 2f + 0.3f;
            pillar.transform.localPosition = new Vector3(Mathf.Cos(angle) * radius, deckY + 1f, Mathf.Sin(angle) * radius);
            pillar.transform.localScale = new Vector3(0.1f, 1f, 0.1f);
            if (deckMaterial) pillar.GetComponent<MeshRenderer>().material = deckMaterial;
        }
    }

    void BuildFlame(GameObject obelisk)
    {
        float flameY = baseHeight + obeliskHeight;

        GameObject flameBase = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        flameBase.name = "FlameBase";
        flameBase.transform.SetParent(transform, false);
        flameBase.transform.localScale = new Vector3(flameBaseWidth, flameBaseWidth * 0.6f, flameBaseWidth);
        flameBase.transform.localPosition = new Vector3(0, flameY + flameBaseWidth * 0.3f, 0);
        if (flameMaterial) flameBase.GetComponent<MeshRenderer>().material = flameMaterial;

        GameObject flame = new GameObject("FlameShape");
        flame.transform.SetParent(transform, false);
        MeshFilter flameMf = flame.AddComponent<MeshFilter>();
        MeshRenderer flameMr = flame.AddComponent<MeshRenderer>();
        if (flameMaterial) flameMr.material = flameMaterial;

        Mesh mesh = new Mesh();
        float fw = 1.5f;
        float fh = flameHeight * 0.7f;
        float fy = flameY + 1f;
        int segments = 16;

        Vector3[] verts = new Vector3[segments * 2 + 1];
        int[] tris = new int[segments * 3];

        verts[0] = new Vector3(0, fy, 0);

        for (int i = 0; i < segments; i++)
        {
            float angle = (float)i / segments * Mathf.PI * 2f;
            float r = Mathf.Lerp(fw, 0.2f, (float)i / segments * 0.5f);
            verts[i + 1] = new Vector3(Mathf.Cos(angle) * fw, fy + fh, Mathf.Sin(angle) * fw);
        }

        for (int i = 0; i < segments; i++)
        {
            tris[i * 3] = 0;
            tris[i * 3 + 1] = i + 1;
            tris[i * 3 + 2] = (i + 1) % segments + 1;
        }

        mesh.vertices = verts;
        mesh.triangles = tris;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        flameMf.mesh = mesh;
        flameMr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;

        GameObject flameParticle = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        flameParticle.name = "FlameGlow";
        flameParticle.transform.SetParent(transform, false);
        flameParticle.transform.localScale = new Vector3(2f, 2.5f, 2f);
        flameParticle.transform.localPosition = new Vector3(0, flameY + flameHeight * 0.5f, 0);
        flameParticle.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }
}
