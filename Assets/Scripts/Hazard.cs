using UnityEngine;

public class Hazard : MonoBehaviour
{
    private enum CyclePhase
    {
        RestAndRecover,
        Warn,
        Strike
    }

    [SerializeField] private int damage = 1;
    [SerializeField] private float knockback = 6f;
    [SerializeField] private float restTime = 1f, warnTime = 0.7f, strikeTime = 0.4f;
    [SerializeField] private GameObject warning;
    [SerializeField] private GameObject active;
    [SerializeField] private ParticleSystem fx;

    [SerializeField] private AudioClip clip;
    [SerializeField] private AudioSource source;

    [Header("Stomp Animation Settings")]
    [SerializeField] private Transform stomper;
    [SerializeField] private float dropDistance = 4f;
    [SerializeField] private float recoverTime = 1f;
    [SerializeField] private AnimationCurve stompEase = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private Vector3 _startLocalPos;
    private Vector3 _slammedLocalPos;
    private Collider _zone;

    private CyclePhase _phase;
    private float _phaseElapsed;
    private float _recoverElapsed;

    private void Awake()
    {
        if (stomper == null)
        {
            stomper = transform;
        }

        _zone = GetComponent<Collider>();
        _startLocalPos = stomper.localPosition;
        _slammedLocalPos = _startLocalPos - new Vector3(0f, dropDistance, 0f);

        if (stompEase.length <= 2)
        {
            stompEase = new AnimationCurve(
                new Keyframe(0f, 0f, 0f, 0f),
                new Keyframe(1f, 1f, 3f, 0f)
            );
        }
    }

    private void Start()
    {
        if (warning != null) warning.SetActive(false);
        if (active != null) active.SetActive(false);
        EnterRestPhase();
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        _phaseElapsed += dt;

        switch (_phase)
        {
            case CyclePhase.RestAndRecover:
                if (restTime > 0f && recoverTime > 0f)
                {
                    _recoverElapsed += dt;
                    float rt = Mathf.Clamp01(_recoverElapsed / recoverTime);
                    stomper.localPosition = Vector3.LerpUnclamped(_slammedLocalPos, _startLocalPos, Mathf.SmoothStep(0f, 1f, rt));
                }
                else
                {
                    stomper.localPosition = _startLocalPos;
                }

                if (_phaseElapsed >= restTime)
                {
                    EnterWarnPhase();
                }
                break;

            case CyclePhase.Warn:
                if (_phaseElapsed >= warnTime)
                {
                    EnterStrikePhase();
                }
                break;

            case CyclePhase.Strike:
                float st = strikeTime > 0f ? Mathf.Clamp01(_phaseElapsed / strikeTime) : 1f;
                stomper.localPosition = Vector3.LerpUnclamped(_startLocalPos, _slammedLocalPos, stompEase.Evaluate(st));

                if (_phaseElapsed >= strikeTime)
                {
                    stomper.localPosition = _slammedLocalPos;
                    if (fx != null) fx.Play();
                    if (source != null && clip != null) source.PlayOneShot(clip);
                    EnterRestPhase();
                }
                break;
        }
    }

    private void EnterRestPhase()
    {
        _phase = CyclePhase.RestAndRecover;
        _phaseElapsed = 0f;
        _recoverElapsed = 0f;

        if (_zone != null) _zone.enabled = false;
        if (active != null) active.SetActive(false);
        if (warning != null) warning.SetActive(false);
    }

    private void EnterWarnPhase()
    {
        _phase = CyclePhase.Warn;
        _phaseElapsed = 0f;
        stomper.localPosition = _startLocalPos;

        if (warning != null) warning.SetActive(true);
    }

    private void EnterStrikePhase()
    {
        _phase = CyclePhase.Strike;
        _phaseElapsed = 0f;

        if (warning != null) warning.SetActive(false);
        if (_zone != null) _zone.enabled = true;
        if (active != null) active.SetActive(true);
    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.TryGetComponent(out Health health) || !health.TakeDamage(damage)) return;

        Rigidbody body = other.attachedRigidbody;
        if (body == null) return;

        Vector3 away = body.position - transform.position;
        away.y = 0f;

        if (away.sqrMagnitude < 0.001f)
            away = Vector3.back;

        body.AddForce(away.normalized * knockback, ForceMode.Impulse);
    }
}
