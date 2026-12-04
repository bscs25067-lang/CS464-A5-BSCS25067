using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("Score & Audio")]
    [SerializeField] private AudioClip sfxClip;
    [SerializeField] private int value = 1;

    [Header("Arithmetic Motion (No Animator / No Clip)")]
    [SerializeField] private Transform visual;
    [SerializeField] private float degreesPerSecond = 90f;
    [SerializeField] private float bobHeight = 0.12f;
    [SerializeField] private float bobSpeed = 1.5f;
    [SerializeField] private float bobPhase = 0f;

    [Header("Pop In (Zero-Allocation Timer)")]
    [SerializeField] private float popDuration = 0.35f;
    [SerializeField] private float maxStartDelay = 0.2f;

    private Vector3 _targetScale;
    private Vector3 _visualBasePos;
    private Collider _collider;
    private CoinPool _pool;
    private bool _cached;
    private bool _collected;

    private bool _isPopping;
    private float _popDelay;
    private float _popElapsed;

    public void BindPool(CoinPool pool)
    {
        _pool = pool;
    }

    public void SetBobPhase(float phaseRadians)
    {
        bobPhase = phaseRadians;
    }

    private void Awake()
    {
        _targetScale = transform.localScale;
        _collider = GetComponent<Collider>();

        if (visual == null)
        {
            visual = transform.childCount > 0 ? transform.GetChild(0) : transform;
        }

        _visualBasePos = visual.localPosition;
        _cached = true;
    }

    private void OnEnable()
    {
        if (!_cached) return;

        _collected = false;
        _isPopping = true;
        _popDelay = Random.Range(0f, maxStartDelay);
        _popElapsed = 0f;

        transform.localScale = Vector3.zero;
        if (_collider != null) _collider.enabled = false;
    }

    private void Update()
    {
        transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.Self);
        float bob = Mathf.Sin(Time.time * bobSpeed * 2f * Mathf.PI + bobPhase) * bobHeight;
        Vector3 pos = _visualBasePos;
        pos.y += bob;
        visual.localPosition = pos;

        if (_isPopping)
        {
            UpdatePopIn();
        }
    }

    private void UpdatePopIn()
    {
        if (_popDelay > 0f)
        {
            _popDelay -= Time.deltaTime;
            if (_popDelay > 0f) return;
        }

        if (_collider != null && !_collider.enabled)
        {
            _collider.enabled = true;
        }

        _popElapsed += Time.deltaTime;
        if (_popElapsed >= popDuration)
        {
            transform.localScale = _targetScale;
            _isPopping = false;
            return;
        }

        float p = Mathf.Clamp01(_popElapsed / popDuration);
        transform.localScale = _targetScale * EaseOutBack(p);
    }

    private static float EaseOutBack(float x)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float t = x - 1f;
        return 1f + c3 * t * t * t + c1 * t * t;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_collected || !other.CompareTag("Player")) return;
        _collected = true;

        if (GameManager.Instance != null) GameManager.Instance.AddScore(value);
        if (SfxPlayer.Instance != null) SfxPlayer.Instance.Play(sfxClip);

        if (_pool != null)
        {
            _pool.Return(this);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
