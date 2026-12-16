using UnityEngine;

// Pooled AudioManager to optimise fast fire rate weapons on planes

// By OS

public class AudioManager : MonoBehaviour
{
    public static AudioManager am { get; private set; }

    [SerializeField] int poolSize;
    [SerializeField] float minDistance;
    [SerializeField] float maxDistance;
    [SerializeField] float pitchVariance;

    AudioSource[] _pool;
    Transform[] _follow;
    int _next;

    // Set singleton reference
    private void Awake()
    {
        if (am != null && am != this)
        {
            Destroy(gameObject);
            return;
        }

        am = this;

        // Set arrays for audio sources and transform targets
        _pool = new AudioSource[poolSize];
        _follow = new Transform[poolSize];

        // Generate audiosources and set their settings
        for (int i = 0; i < poolSize; i++)
        {
           GameObject audio = new GameObject($"Audio_{i}");
            audio.transform.SetParent(transform);

            AudioSource source = audio.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = minDistance;
            source.maxDistance = maxDistance;
            source.dopplerLevel = 0f;
            _pool[i] = source;
        }
    }

    // Public function for playing audio at a set position and volume
    public void Play(AudioClip clip, Transform transform, float volume = 1f)
    {
        if (clip == null || transform == null) return;

        int i = _next;
        _next = (_next + 1) % _pool.Length;

        // Get next avilable audio source from pool
        AudioSource source = _pool[i];

        // Set the follow position to paramater value
        _follow[i] = transform;

        // Set data on audio source from paramaters with randomised pitch
        source.transform.position = transform.position;
        source.pitch = 1f + Random.Range(-pitchVariance, pitchVariance);
        source.clip = clip;
        source.volume = volume;
        source.Play();
    }

    // Move source to follow target
    // Release from target once finished
    void LateUpdate()
    {
        for (int i = 0; i < _pool.Length; i++)
        {
            if (!_pool[i].isPlaying) { _follow[i] = null; continue; }

            if (_follow[i] != null)
                _pool[i].transform.position = _follow[i].position;
        }
    }
}
