using UnityEngine;

public class SphereSpawner : MonoBehaviour
{
    [SerializeField] private int minCount = 5;
    [SerializeField] private int maxCount = 10;
    [SerializeField] private float spawnRadius = 8f;
    [SerializeField] private float planeHeight = 0.5f;
    [SerializeField] private float moveSpeedMin = 1f;
    [SerializeField] private float moveSpeedMax = 4f;
    [SerializeField] private float sphereRadius = 0.5f;

    private System.Collections.Generic.List<MovingSphere> _spheres = new System.Collections.Generic.List<MovingSphere>();

    private struct MovingSphere
    {
        public Transform tf;
        public Vector3 vel;
    }

    private static readonly Color[] Palette =
    {
        new Color(1f, 0.15f, 0.15f),
        new Color(0.15f, 1f, 0.15f),
        new Color(0.15f, 0.3f, 1f),
        new Color(1f, 0.75f, 0.1f),
        new Color(1f, 0.25f, 0.75f),
    };

    void Start()
    {
        int count = Random.Range(minCount, maxCount + 1);
        for (int i = 0; i < count; i++)
            SpawnOne();
    }

    public void SpawnOne()
    {
        Vector3 pos;
        int attempts = 0;
        do
        {
            Vector2 rand = Random.insideUnitCircle * (spawnRadius - sphereRadius);
            pos = new Vector3(rand.x, planeHeight, rand.y);
            attempts++;
        }
        while (WouldOverlap(pos) && attempts < 50);

        Vector2 d = Random.insideUnitCircle.normalized;
        Vector3 vel = new Vector3(d.x, 0f, d.y) * Random.Range(moveSpeedMin, moveSpeedMax);

        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "Target";
        go.GetComponent<SphereCollider>().isTrigger = false;

        go.AddComponent<TargetHit>();

        Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.SetColor("_BaseColor", Palette[Random.Range(0, Palette.Length)]);
        go.GetComponent<Renderer>().material = mat;

        // Apply position after creation (collider needs to be present for overlap check)
        go.transform.position = pos;

        _spheres.Add(new MovingSphere { tf = go.transform, vel = vel });
    }

    public void RemoveSphere(Transform tf)
    {
        for (int i = _spheres.Count - 1; i >= 0; i--)
        {
            if (_spheres[i].tf == tf)
            {
                _spheres.RemoveAt(i);
                return;
            }
        }
    }

    void Update()
    {
        float dt = Time.deltaTime;
        float minDist = sphereRadius * 2f; // two spheres touching

        for (int i = _spheres.Count - 1; i >= 0; i--)
        {
            var s = _spheres[i];
            if (s.tf == null)
            {
                _spheres.RemoveAt(i);
                continue;
            }

            Vector3 p = s.tf.position + s.vel * dt;

            // --- Boundary bounce ---
            Vector2 flat = new Vector2(p.x, p.z);
            float dist = flat.magnitude;
            float maxDist = spawnRadius - sphereRadius;
            if (dist > maxDist)
            {
                // Push back
                flat = flat.normalized * maxDist;
                p.x = flat.x;
                p.z = flat.y;

                // Reflect velocity
                Vector2 v2 = new Vector2(s.vel.x, s.vel.z);
                v2 = Vector2.Reflect(v2, flat.normalized);
                s.vel = new Vector3(v2.x, 0f, v2.y);
            }

            // --- Sphere-sphere collision (push apart + reflect) ---
            for (int j = _spheres.Count - 1; j > i; j--)
            {
                var other = _spheres[j];
                if (other.tf == null) continue;

                Vector3 delta = p - other.tf.position;
                delta.y = 0f;
                float separation = delta.magnitude;
                if (separation < minDist && separation > 0.0001f)
                {
                    Vector3 n = delta / separation;
                    float overlap = minDist - separation;

                    // Push both apart equally
                    p += n * (overlap * 0.5f);
                    other.tf.position -= n * (overlap * 0.5f);

                    // Reflect velocities along collision normal
                    Vector3 v1 = s.vel;
                    Vector3 v2 = other.vel;
                    float v1n = Vector3.Dot(v1, n);
                    float v2n = Vector3.Dot(v2, n);

                    // Only resolve if spheres are approaching
                    if (v1n - v2n < 0f)
                    {
                        // Swap normal components (elastic-like)
                        s.vel = v1 - n * (v1n - v2n);
                        other.vel = v2 + n * (v1n - v2n);
                    }

                    _spheres[j] = other;
                }
            }

            p.y = planeHeight;
            s.tf.position = p;
            _spheres[i] = s;
        }
    }

    private bool WouldOverlap(Vector3 pos)
    {
        float minDist = sphereRadius * 2f;
        for (int i = _spheres.Count - 1; i >= 0; i--)
        {
            if (_spheres[i].tf == null) continue;
            Vector3 delta = pos - _spheres[i].tf.position;
            delta.y = 0f;
            if (delta.magnitude < minDist)
                return true;
        }
        return false;
    }
}
