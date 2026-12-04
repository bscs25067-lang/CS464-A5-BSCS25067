using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Animator))]
public class DoorController : MonoBehaviour
{
    private static readonly int OpenId = Animator.StringToHash("Open");

    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private Transform player;

    [Header("Timing & Interaction")]
    [SerializeField] private float range = 3f;
    [SerializeField] private float closeDelay = 1.5f;

    [Header("Animation Event Audio")]
    [SerializeField] private AudioClip openClip;
    [SerializeField] private AudioClip closeClip;

    public bool IsOpen { get; private set; }

    private float _leftAt = -1f;
    private AudioSource _fallbackAudio;

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    private void Start()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }
    }

    public void SetOpen(bool value)
    {
        IsOpen = value;
        _leftAt = -1f;
        if (animator != null)
        {
            animator.SetBool(OpenId, value);
        }
    }

    private void Update()
    {
        if (PauseMenu.IsPaused || player == null) return;

        float distSqr = (player.position - transform.position).sqrMagnitude;
        bool inRange = distSqr <= range * range;

        if (inRange && Input.GetKeyDown(KeyCode.E))
        {
            SetOpen(!IsOpen);
            return;
        }

        if (IsOpen)
        {
            if (inRange)
            {
                _leftAt = -1f;
            }
            else if (_leftAt < 0f)
            {
                _leftAt = Time.time;
            }
            else if (Time.time - _leftAt >= closeDelay)
            {
                SetOpen(false);
            }
        }
    }

    // Invoked by Animation Events on Door_Open (0.02 s, "door-open") and Door_Close (0.58 s, "door-shut")
    public void PlayDoorSound(string eventId)
    {
        AudioClip clip = null;
        if (eventId == "door-open")
        {
            clip = openClip;
        }
        else if (eventId == "door-shut")
        {
            clip = closeClip;
        }

        if (clip == null) return;

        if (SfxPlayer.Instance != null)
        {
            SfxPlayer.Instance.Play(clip);
            return;
        }

        if (_fallbackAudio == null)
        {
            _fallbackAudio = gameObject.AddComponent<AudioSource>();
            _fallbackAudio.playOnAwake = false;
            _fallbackAudio.spatialBlend = 0.8f;
        }
        _fallbackAudio.PlayOneShot(clip);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.38f, 0.88f, 0.30f, 0.45f);
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
