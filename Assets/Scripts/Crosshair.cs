using UnityEngine;

public class Crosshair : MonoBehaviour
{
    public float size = 10f;
    public float gap = 3f;
    public float thickness = 2f;

    [Header("Raycast")]
    [SerializeField] private float maxDistance = 100f;

    private Texture2D _tex;
    private Camera _cam;

    void Awake()
    {
        _tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        _tex.SetPixel(0, 0, Color.black);
        _tex.Apply();

        _cam = GetComponent<Camera>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            FireRaycast();
        }
    }

    void OnGUI()
    {
        if (_tex == null) return;
        float cx = Screen.width / 2f;
        float cy = Screen.height / 2f;
        GUI.color = Color.black;
        GUI.DrawTexture(new Rect(cx - thickness / 2f, cy - size - gap, thickness, size), _tex);
        GUI.DrawTexture(new Rect(cx - thickness / 2f, cy + gap, thickness, size), _tex);
        GUI.DrawTexture(new Rect(cx - size - gap, cy - thickness / 2f, size, thickness), _tex);
        GUI.DrawTexture(new Rect(cx + gap, cy - thickness / 2f, size, thickness), _tex);
    }

    private void FireRaycast()
    {
        Ray ray = _cam.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance))
        {
            // Check if hit object has a TargetHit component
            TargetHit target = hit.collider.GetComponent<TargetHit>();
            if (target != null)
            {
                target.OnShot();
            }
        }
    }
}
