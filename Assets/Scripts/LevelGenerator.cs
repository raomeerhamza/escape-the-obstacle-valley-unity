using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Builds the whole level from code every time the game starts:
/// ground platforms, gaps, walls, hurdles, coins and the finish line.
/// Positions are randomised so every run is different.
/// </summary>
public class LevelGenerator : MonoBehaviour
{
    [Header("Level size")]
    public int sections = 10;
    public float sectionLength = 14f;
    public float platformWidth = 10f;
    public float startPadLength = 10f;
    public float finishPadLength = 8f;

    [Header("Difficulty")]
    [Range(0f, 1f)] public float gapChance = 0.5f;
    public float gapLength = 3f;     // must stay jumpable (about 4.3 max)

    /// <summary>Number of coins generated in the current level.</summary>
    public static int TotalCoins { get; private set; }

    readonly Dictionary<Color, Material> materials = new Dictionary<Color, Material>();

    void Awake()
    {
        Generate();
    }

    public void Generate()
    {
        Clear();
        TotalCoins = 0;
        float z = 0f;

        // Start platform
        Platform(z, startPadLength, new Color(0.35f, 0.7f, 0.35f));
        z += startPadLength;

        for (int i = 0; i < sections; i++)
        {
            // Random gap before the platform
            if (i > 0 && Random.value < gapChance)
            {
                // bonus coin floating over the gap
                SpawnCoin(new Vector3(Random.Range(-3f, 3f), 2.4f, z + gapLength * 0.5f));
                z += gapLength;
            }

            Color ground = (i % 2 == 0) ? new Color(0.55f, 0.55f, 0.6f) : new Color(0.45f, 0.45f, 0.5f);
            Platform(z, sectionLength, ground);

            // Two random obstacles per section
            SpawnObstacle(Random.value < 0.5f, z + sectionLength * 0.45f);
            SpawnObstacle(Random.value < 0.5f, z + sectionLength * 0.80f);

            // Coins at random sideways positions (kept clear of obstacle depth)
            float[] fractions = { 0.12f, 0.27f, 0.62f, 0.95f };
            foreach (float f in fractions)
                SpawnCoin(new Vector3(Random.Range(-4f, 4f), 1f, z + sectionLength * f));

            z += sectionLength;
        }

        // Finish pad + finish line
        Platform(z, finishPadLength, new Color(0.9f, 0.8f, 0.2f));
        SpawnFinish(z + finishPadLength * 0.6f);
    }

    void Clear()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            DestroyImmediate(transform.GetChild(i).gameObject);
        materials.Clear();
    }

    // ---------- builders ----------

    void Platform(float zStart, float length, Color c)
    {
        GameObject g = Make(PrimitiveType.Cube, "Ground",
            new Vector3(0f, -0.5f, zStart + length * 0.5f),
            new Vector3(platformWidth, 1f, length), c);
    }

    void SpawnObstacle(bool wall, float z)
    {
        if (wall)
        {
            // Tall wall: cannot be jumped over, walk around it.
            float x = Random.Range(-2.5f, 2.5f);
            GameObject w = Make(PrimitiveType.Cube, "Wall",
                new Vector3(x, 1.5f, z), new Vector3(4f, 3f, 1f), new Color(0.8f, 0.2f, 0.2f));
            w.AddComponent<Hazard>();
        }
        else
        {
            // Low hurdle spanning the whole path: must be jumped over.
            GameObject h = Make(PrimitiveType.Cube, "Hurdle",
                new Vector3(0f, 0.45f, z), new Vector3(platformWidth, 0.9f, 0.5f), new Color(0.95f, 0.5f, 0.1f));
            h.AddComponent<Hazard>();
        }
    }

    void SpawnCoin(Vector3 pos)
    {
        GameObject c = Make(PrimitiveType.Cylinder, "Coin", pos, new Vector3(0.8f, 0.06f, 0.8f), new Color(1f, 0.85f, 0.1f));
        c.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

        Collider old = c.GetComponent<Collider>();
        if (old != null) DestroyImmediate(old);
        SphereCollider sc = c.AddComponent<SphereCollider>();
        sc.isTrigger = true;
        sc.radius = 1f;

        c.AddComponent<Coin>();
        TotalCoins++;
    }

    void SpawnFinish(float z)
    {
        GameObject f = Make(PrimitiveType.Cube, "FinishLine",
            new Vector3(0f, 2f, z), new Vector3(platformWidth, 4f, 0.5f), new Color(0.1f, 0.9f, 0.3f));
        f.GetComponent<Collider>().isTrigger = true;
        f.AddComponent<FinishPoint>();
    }

    GameObject Make(PrimitiveType type, string name, Vector3 pos, Vector3 scale, Color color)
    {
        GameObject g = GameObject.CreatePrimitive(type);
        g.name = name;
        g.transform.SetParent(transform, false);
        g.transform.localPosition = pos;
        g.transform.localScale = scale;

        Renderer r = g.GetComponent<Renderer>();
        if (!materials.TryGetValue(color, out Material m))
        {
            m = new Material(r.sharedMaterial);
            m.color = color;
            materials[color] = m;
        }
        r.sharedMaterial = m;
        return g;
    }
}
