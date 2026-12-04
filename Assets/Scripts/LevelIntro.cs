using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class LevelIntro : MonoBehaviour
{
    [Header("Scene References (Auto-Resolved If Left Empty)")]
    [SerializeField] private LevelLighting levelLighting;
    [SerializeField] private Light sun;
    [SerializeField] private DoorController door;

    [Header("First Two Seconds Timing")]
    [SerializeField] private float sunRiseSeconds = 1.5f;
    [SerializeField] private float doorAtSeconds = 0.9f;
    [SerializeField] private bool gameplayLevelsOnly = true;

    private void Start()
    {
        int buildIndex = gameObject.scene.buildIndex;
        if (gameplayLevelsOnly && (buildIndex < 1 || buildIndex > 5))
        {
            return;
        }

        ResolveReferences();

        if (sun != null)
        {
            float targetIntensity = levelLighting != null && levelLighting.TargetSunIntensity > 0f
                ? levelLighting.TargetSunIntensity
                : sun.intensity;

            StartCoroutine(RiseSun(targetIntensity));
        }

        if (door != null)
        {
            StartCoroutine(OpenDoorAfterDelay());
        }
    }

    private void ResolveReferences()
    {
        if (levelLighting == null)
        {
            levelLighting = GetComponent<LevelLighting>();
            if (levelLighting == null)
            {
                levelLighting = FindFirstObjectByType<LevelLighting>();
            }
        }

        if (sun == null && levelLighting != null)
        {
            sun = levelLighting.Sun;
        }

        if (sun == null)
        {
            sun = RenderSettings.sun;
        }

        if (sun == null)
        {
            Light[] lights = FindObjectsByType<Light>(FindObjectsSortMode.None);
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i].type == LightType.Directional)
                {
                    sun = lights[i];
                    break;
                }
            }
        }

        if (door == null)
        {
            door = FindFirstObjectByType<DoorController>();
        }
    }

    private IEnumerator RiseSun(float targetIntensity)
    {
        sun.intensity = 0f;

        if (sunRiseSeconds <= 0f)
        {
            sun.intensity = targetIntensity;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < sunRiseSeconds)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / sunRiseSeconds);
            sun.intensity = Mathf.SmoothStep(0f, targetIntensity, t);
            yield return null;
        }

        sun.intensity = targetIntensity;
    }

    private IEnumerator OpenDoorAfterDelay()
    {
        yield return new WaitForSeconds(doorAtSeconds);

        if (door != null)
        {
            door.SetOpen(true);
        }
    }
}
