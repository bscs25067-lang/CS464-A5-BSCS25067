using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public class LevelLighting : MonoBehaviour
{
    [Serializable]
    public struct LevelLook
    {
        public string mood;
        public Color sun;
        [Range(0f, 2f)] public float intensity;
        public Vector3 sunEulerAngles;
        public Color ambient;
        public Color fog;
        [Range(0f, 0.05f)] public float fogDensity;
        public bool syncCameraBackground;
    }

    [Header("Scene References")]
    [SerializeField] private Light sun;
    [SerializeField] private bool applySunRotation = true;

    [Header("One Row Per Build Index (Row 0 = Menu, Rows 1-5 = Levels 1-5)")]
    [SerializeField] private LevelLook[] looks = CreateDefaultLooks();

    public Light Sun => sun;
    public float TargetSunIntensity { get; private set; }

    private void Reset()
    {
        looks = CreateDefaultLooks();
        ResolveSun();
    }

    private void Awake()
    {
        ApplyForScene(gameObject.scene.buildIndex);
    }

    [ContextMenu("Apply Look To Scene (Edit Mode)")]
    public void ApplyInEditMode()
    {
        int index = gameObject.scene.buildIndex;
        if (index < 0)
        {
            index = GuessIndexFromSceneName(gameObject.scene.name);
        }

        ApplyForScene(index);

#if UNITY_EDITOR
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
#endif
    }

    public void ApplyForScene(int buildIndex)
    {
        if (looks == null || looks.Length == 0)
        {
            looks = CreateDefaultLooks();
        }

        int row = (buildIndex >= 0 && buildIndex < looks.Length) ? buildIndex : 0;
        LevelLook look = looks[row];

        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = look.ambient;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fog = look.fogDensity > 0f;
        RenderSettings.fogColor = look.fog;
        RenderSettings.fogDensity = look.fogDensity;

        ResolveSun();
        TargetSunIntensity = look.intensity;

        if (sun != null)
        {
            sun.color = look.sun;
            sun.intensity = look.intensity;

            if (applySunRotation)
            {
                sun.transform.rotation = Quaternion.Euler(look.sunEulerAngles);
            }
        }

        if (look.syncCameraBackground)
        {
            Camera cam = Camera.main;
            if (cam != null && cam.clearFlags == CameraClearFlags.SolidColor)
            {
                cam.backgroundColor = look.fog;
            }
        }
    }

    private void ResolveSun()
    {
        if (sun != null) return;

        if (RenderSettings.sun != null)
        {
            sun = RenderSettings.sun;
            return;
        }

        Light[] lights = FindObjectsByType<Light>(FindObjectsSortMode.None);
        for (int i = 0; i < lights.Length; i++)
        {
            if (lights[i].type == LightType.Directional)
            {
                sun = lights[i];
                return;
            }
        }
    }

    private static int GuessIndexFromSceneName(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return 0;
        if (sceneName.Contains("1")) return 1;
        if (sceneName.Contains("2")) return 2;
        if (sceneName.Contains("3")) return 3;
        if (sceneName.Contains("4")) return 4;
        if (sceneName.Contains("5")) return 5;
        return 0;
    }

    private static Color Hex(string html)
    {
        return ColorUtility.TryParseHtmlString(html, out Color c) ? c : Color.white;
    }

    private static LevelLook[] CreateDefaultLooks()
    {
        return new LevelLook[]
        {
            // Row 0: Main Menu (also fallback for Credits at build index 6)
            new LevelLook
            {
                mood = "studio",
                sun = Hex("#FFFFFF"),
                intensity = 0.60f,
                sunEulerAngles = new Vector3(50f, -30f, 0f),
                ambient = Hex("#4A5568"),
                fog = Hex("#4A5568"),
                fogDensity = 0.000f,
                syncCameraBackground = false
            },
            // Row 1: Level 1 - Dawn (crisp clear morning, brightest sun 1.10)
            new LevelLook
            {
                mood = "dawn",
                sun = Hex("#FFF0D4"),
                intensity = 1.10f,
                sunEulerAngles = new Vector3(42f, -35f, 0f),
                ambient = Hex("#738FB2"),
                fog = Hex("#B8CEE6"),
                fogDensity = 0.000f,
                syncCameraBackground = true
            },
            // Row 2: Level 2 - Dusk (golden sunset, long shadows, warm haze)
            new LevelLook
            {
                mood = "dusk",
                sun = Hex("#FFB36B"),
                intensity = 0.92f,
                sunEulerAngles = new Vector3(18f, -55f, 0f),
                ambient = Hex("#585E80"),
                fog = Hex("#C9A98D"),
                fogDensity = 0.005f,
                syncCameraBackground = true
            },
            // Row 3: Level 3 - Midnight (dark night arena, dimmest moon 0.28 -> 3.9:1 ratio)
            new LevelLook
            {
                mood = "midnight",
                sun = Hex("#4E6288"),
                intensity = 0.28f,
                sunEulerAngles = new Vector3(58f, 30f, 0f),
                ambient = Hex("#1E263B"),
                fog = Hex("#0D121F"),
                fogDensity = 0.014f,
                syncCameraBackground = true
            },
            // Row 4: Level 4 - Glacier (cold subterranean ice cavern)
            new LevelLook
            {
                mood = "glacier",
                sun = Hex("#B8EBFF"),
                intensity = 0.56f,
                sunEulerAngles = new Vector3(65f, -20f, 0f),
                ambient = Hex("#365570"),
                fog = Hex("#132E42"),
                fogDensity = 0.022f,
                syncCameraBackground = true
            },
            // Row 5: Level 5 - Tempest (heavy storm, thickest fog 0.030 -> 90% at 51 m)
            new LevelLook
            {
                mood = "tempest",
                sun = Hex("#C2CCDB"),
                intensity = 0.48f,
                sunEulerAngles = new Vector3(30f, 45f, 0f),
                ambient = Hex("#4B5563"),
                fog = Hex("#343B44"),
                fogDensity = 0.030f,
                syncCameraBackground = true
            }
        };
    }
}
