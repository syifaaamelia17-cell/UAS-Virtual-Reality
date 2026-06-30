using UnityEngine;

public class EnvironmentBuilder : MonoBehaviour
{
    [Header("Ground")]
    public float groundSize = 500f;
    public Material groundMaterial;

    [Header("Pathways")]
    public Material pathMaterial;
    public float pathWidth = 6f;

    [Header("Trees")]
    public GameObject[] treePrefabs;
    public int treeCount = 40;
    public float treeRadius = 200f;

    public void BuildAll()
    {
        ClearEnvironment();
        BuildGround();
        BuildPathways();
        if (treePrefabs != null && treePrefabs.Length > 0)
            BuildTrees();
    }

    void BuildGround()
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.SetParent(transform, false);
        ground.transform.localScale = new Vector3(groundSize / 10f, 1f, groundSize / 10f);
        ground.transform.localPosition = new Vector3(0, 0, 0);
        if (groundMaterial)
            ground.GetComponent<MeshRenderer>().material = groundMaterial;

        ground.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        ground.isStatic = true;
    }

    void BuildPathways()
    {
        Vector3[] pathPoints = {
            new Vector3(0, 0.05f, -120f),
            new Vector3(0, 0.05f, 120f),
            new Vector3(-120f, 0.05f, 0),
            new Vector3(120f, 0.05f, 0),
        };

        foreach (Vector3 point in pathPoints)
        {
            GameObject path = GameObject.CreatePrimitive(PrimitiveType.Cube);
            path.name = "Pathway";
            path.transform.SetParent(transform, false);
            path.transform.localPosition = point;
            path.transform.localScale = new Vector3(pathWidth, 0.1f, 240f);

            if (point.x != 0)
                path.transform.localScale = new Vector3(240f, 0.1f, pathWidth);

            if (pathMaterial)
                path.GetComponent<MeshRenderer>().material = pathMaterial;
            path.isStatic = true;
        }

        Vector3[] ringPoints = {
            new Vector3(80, 0.05f, 0),
            new Vector3(-80, 0.05f, 0),
            new Vector3(0, 0.05f, 80),
            new Vector3(0, 0.05f, -80),
        };

        foreach (Vector3 point in ringPoints)
        {
            GameObject path = GameObject.CreatePrimitive(PrimitiveType.Cube);
            path.name = "RingPath";
            path.transform.SetParent(transform, false);
            path.transform.localPosition = point;
            path.transform.localScale = new Vector3(5f, 0.1f, 80f);

            if (point.z == 0)
                path.transform.localScale = new Vector3(80f, 0.1f, 5f);

            if (pathMaterial)
                path.GetComponent<MeshRenderer>().material = pathMaterial;
            path.isStatic = true;
        }
    }

    void BuildTrees()
    {
        for (int i = 0; i < treeCount; i++)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float radius = Random.Range(30f, treeRadius);
            Vector3 pos = new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius);

            if (Mathf.Abs(pos.x) < 15f && Mathf.Abs(pos.z) < 15f)
                continue;

            if (Mathf.Abs(pos.x) < 5f || Mathf.Abs(pos.z) < 5f)
                continue;

            GameObject tree = Instantiate(treePrefabs[Random.Range(0, treePrefabs.Length)], transform);
            tree.name = "Tree_" + i;
            tree.transform.localPosition = pos;
            tree.transform.localRotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);
            float scale = Random.Range(0.8f, 1.2f);
            tree.transform.localScale = new Vector3(scale, scale, scale);
            tree.isStatic = true;
        }
    }

    public void ClearEnvironment()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            DestroyImmediate(transform.GetChild(i).gameObject);
    }
}
