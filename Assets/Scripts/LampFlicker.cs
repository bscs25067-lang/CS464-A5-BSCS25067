using UnityEngine;

[RequireComponent(typeof(Light))]
public class LampFlicker : MonoBehaviour
{
    [SerializeField] private float amplitude = 0.35f;
    [SerializeField] private float speed = 2.2f;
    [SerializeField] private float seed = 17.3f;

    private Light _lamp;
    private float _baseIntensity;

    private void Awake()
    {
        _lamp = GetComponent<Light>();
        _baseIntensity = _lamp.intensity;
    }

    private void Update()
    {
        float noise = Mathf.PerlinNoise(seed, Time.time * speed) * 2f - 1f;
        _lamp.intensity = Mathf.Max(0f, _baseIntensity + noise * amplitude);
    }
}
