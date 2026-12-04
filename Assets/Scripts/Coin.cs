using System.Collections;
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

    [Header("Pop In")]
    [SerializeField] private float popDuration = 0.35f;
    [SerializeField] private float maxStartDelay = 0.2f;

    private Vector3 _targetScale;
    private Vector3 _visualBasePos;
    private Collider _collider;
    private bool _cached;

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
        StartCoroutine(PopIn());
    }

    private void Update()
    {
        transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.Self);
        float bob = Mathf.Sin(Time.time * bobSpeed * 2f * Mathf.PI + bobPhase) * bobHeight;
        Vector3 pos = _visualBasePos;
        pos.y += bob;
        visual.localPosition = pos;
    }

    private IEnumerator PopIn()
    {
        transform.localScale = Vector3.zero;
        if (_collider != null) _collider.enabled = false;

        float delay = Random.Range(0f, maxStartDelay);
        if (delay > 0f) yield return new WaitForSeconds(delay);

        if (_collider != null) _collider.enabled = true;

        float elapsed = 0f;
        while (elapsed < popDuration)
        {
            elapsed += Time.deltaTime;
            float p = Mathf.Clamp01(elapsed / popDuration);
            transform.localScale = _targetScale * EaseOutBack(p);
            yield return null;
        }

        transform.localScale = _targetScale;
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
        if (!other.CompareTag("Player")) return;

        GameManager.Instance.AddScore(value);
        SfxPlayer.Instance.Play(sfxClip);

        Destroy(gameObject);
    }
}
