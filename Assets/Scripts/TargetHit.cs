using UnityEngine;

public class TargetHit : MonoBehaviour
{
    [SerializeField] private float respawnDelay = 1f;

    private SphereSpawner _spawner;

    void Awake()
    {
        _spawner = FindObjectOfType<SphereSpawner>();
    }

    public void OnShot()
    {
        // Detach from spawner tracking immediately to stop movement
        if (_spawner != null)
            _spawner.RemoveSphere(transform);

        // Hide visually but keep the GameObject alive briefly for the respawn timer
        var renderer = GetComponent<Renderer>();
        if (renderer != null) renderer.enabled = false;

        var collider = GetComponent<Collider>();
        if (collider != null) collider.enabled = false;

        // Respawn after delay, then destroy
        Invoke(nameof(DoRespawn), respawnDelay);
    }

    private void DoRespawn()
    {
        if (_spawner != null)
            _spawner.SpawnOne();
        Destroy(gameObject);
    }
}
