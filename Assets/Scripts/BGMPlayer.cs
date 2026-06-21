using UnityEngine;

/// <summary>
/// Plays background music on a loop. Loads audio from Resources folder.
/// </summary>
public class BGMPlayer : MonoBehaviour
{
    [SerializeField] [Range(0f, 1f)] private float volume = 0.5f;

    private AudioSource _audioSource;

    void Awake()
    {
        AudioClip clip = Resources.Load<AudioClip>("bgm");
        _audioSource = gameObject.AddComponent<AudioSource>();
        _audioSource.clip = clip;
        _audioSource.loop = true;
        _audioSource.volume = volume;
        _audioSource.spatialBlend = 0f;
        _audioSource.playOnAwake = false;

        if (clip != null)
            _audioSource.Play();
        else
            Debug.LogWarning("[BGMPlayer] Failed to load bgm from Resources!");
    }
}
