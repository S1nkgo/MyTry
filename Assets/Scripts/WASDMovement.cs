using UnityEngine;

public class WASDMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float lookSpeed = 3f;
    [SerializeField] private float planeHeight = 0.5f;

    [Header("Shooting")]
    [SerializeField] private float recoilJump = 10f;
    [SerializeField] private float recoilRecoverySpeed = 20f;
    [SerializeField] private float fireCooldown = 0.3f;

    private float _yaw;
    private float _recoilOffset;
    private float _lastFireTime = float.MinValue;
    private AudioSource _audioSource;
    private AudioClip _fireSound;

    public float RecoilOffset => _recoilOffset;

    void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        _fireSound = Resources.Load<AudioClip>("gunshot");

        _audioSource = gameObject.AddComponent<AudioSource>();
        _audioSource.spatialBlend = 0f;
        _audioSource.playOnAwake = false;
        _audioSource.volume = 1f;
    }

    void Start()
    {
        _yaw = transform.eulerAngles.y;
    }

    void Update()
    {
        // Mouse look
        _yaw += Input.GetAxis("Mouse X") * lookSpeed;
        transform.rotation = Quaternion.Euler(0f, _yaw, 0f);

        // Shooting
        if (Input.GetMouseButtonDown(0) && Time.time - _lastFireTime >= fireCooldown)
        {
            _lastFireTime = Time.time;
            _recoilOffset += recoilJump;

            if (_fireSound != null)
                _audioSource.PlayOneShot(_fireSound, 1f);
        }

        // Recoil recovery
        if (_recoilOffset > 0.05f)
            _recoilOffset = Mathf.MoveTowards(_recoilOffset, 0f, recoilRecoverySpeed * Time.deltaTime);
        else
            _recoilOffset = 0f;

        // Movement
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 fwd = transform.forward; fwd.y = 0f; fwd.Normalize();
        Vector3 rgt = transform.right;  rgt.y = 0f; rgt.Normalize();

        Vector3 delta = (fwd * v + rgt * h) * moveSpeed * Time.deltaTime;
        Vector3 pos = transform.position + delta;
        pos.y = planeHeight;
        transform.position = pos;
    }
}
