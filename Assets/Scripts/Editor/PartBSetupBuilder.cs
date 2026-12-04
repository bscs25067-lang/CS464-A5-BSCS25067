#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class PartBSetupBuilder
{
    private const string AnimFolder = "Assets/Animations";
    private const string OpenClipPath = "Assets/Animations/Door_Open.anim";
    private const string CloseClipPath = "Assets/Animations/Door_Close.anim";
    private const string ControllerPath = "Assets/Animations/Door.controller";
    private const string DoorPrefabPath = "Assets/Prefabs/Door.prefab";

    [MenuItem("Tools/CS464 A5/Build Door Prefab & Animations (Part B)")]
    public static void BuildDoorAssets()
    {
        if (!AssetDatabase.IsValidFolder(AnimFolder))
        {
            AssetDatabase.CreateFolder("Assets", "Animations");
        }

        AnimationClip openClip = CreateOrUpdateOpenClip();
        AnimationClip closeClip = CreateOrUpdateCloseClip();
        AnimatorController controller = CreateDoorController(openClip, closeClip);
        CreateDoorPrefab(controller);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("CS464 A5 Part B: Created Door_Open.anim, Door_Close.anim, Door.controller, and Assets/Prefabs/Door.prefab.");
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(DoorPrefabPath);
        EditorGUIUtility.PingObject(Selection.activeObject);
    }

    [MenuItem("Tools/CS464 A5/Stagger Selected Coins Phase (+1.1 rad)")]
    public static void StaggerSelectedCoins()
    {
        GameObject[] selected = Selection.gameObjects;
        if (selected == null || selected.Length == 0)
        {
            Debug.LogWarning("Select 2 or more Coin objects in the Hierarchy first, then run this command.");
            return;
        }

        // Sort left-to-right (by X, then Z) so a visual row gets ordered phases 0, 1.1, 2.2...
        System.Array.Sort(selected, (a, b) =>
        {
            int cmpX = a.transform.position.x.CompareTo(b.transform.position.x);
            return cmpX != 0 ? cmpX : a.transform.position.z.CompareTo(b.transform.position.z);
        });

        int count = 0;
        for (int i = 0; i < selected.Length; i++)
        {
            Coin coin = selected[i].GetComponent<Coin>();
            if (coin == null) continue;

            SerializedObject so = new SerializedObject(coin);
            SerializedProperty phaseProp = so.FindProperty("bobPhase");
            if (phaseProp != null)
            {
                phaseProp.floatValue = Mathf.Round(i * 1.1f * 100f) / 100f;
                so.ApplyModifiedProperties();
                count++;
            }
        }

        if (count > 0 && selected[0].scene.IsValid())
        {
            EditorSceneManager.MarkSceneDirty(selected[0].scene);
        }

        Debug.Log($"CS464 A5 Part B: Staggered bobPhase (0, 1.1, 2.2...) across {count} selected Coin(s).");
    }

    private static AnimationClip CreateOrUpdateOpenClip()
    {
        AnimationClip clip = LoadOrCreateClip(OpenClipPath);
        clip.frameRate = 60f;

        AnimationCurve zeroCurve = AnimationCurve.Constant(0f, 0.60f, 0f);

        // Front-loaded ease with 4.9 deg overshoot:
        // 0.00 s -> 0.0 deg
        // 0.15 s -> 68.7 deg
        // 0.30 s -> 94.3 deg
        // 0.38 s -> 96.9 deg (peak overshoot)
        // 0.60 s -> 92.0 deg (settled open)
        AnimationCurve yCurve = new AnimationCurve(
            new Keyframe(0.00f, 0.0f, 0f, 620f),
            new Keyframe(0.15f, 68.7f, 310f, 310f),
            new Keyframe(0.30f, 94.3f, 60f, 60f),
            new Keyframe(0.38f, 96.9f, 0f, 0f),
            new Keyframe(0.60f, 92.0f, 0f, 0f)
        );

        ApplyHingeEulerCurves(clip, zeroCurve, yCurve, zeroCurve);
        SetNonLooping(clip);

        AnimationUtility.SetAnimationEvents(clip, new[]
        {
            new AnimationEvent
            {
                time = 0.02f,
                functionName = "PlayDoorSound",
                stringParameter = "door-open"
            }
        });

        EditorUtility.SetDirty(clip);
        return clip;
    }

    private static AnimationClip CreateOrUpdateCloseClip()
    {
        AnimationClip clip = LoadOrCreateClip(CloseClipPath);
        clip.frameRate = 60f;

        AnimationCurve zeroCurve = AnimationCurve.Constant(0f, 0.60f, 0f);

        // Exact time-reversed keys of Door_Open: y_close(t) = y_open(0.60 - t)
        AnimationCurve yCurve = new AnimationCurve(
            new Keyframe(0.00f, 92.0f, 0f, 0f),
            new Keyframe(0.22f, 96.9f, 0f, 0f),
            new Keyframe(0.30f, 94.3f, -60f, -60f),
            new Keyframe(0.45f, 68.7f, -310f, -310f),
            new Keyframe(0.60f, 0.0f, -620f, 0f)
        );

        ApplyHingeEulerCurves(clip, zeroCurve, yCurve, zeroCurve);
        SetNonLooping(clip);

        AnimationUtility.SetAnimationEvents(clip, new[]
        {
            new AnimationEvent
            {
                time = 0.58f,
                functionName = "PlayDoorSound",
                stringParameter = "door-shut"
            }
        });

        EditorUtility.SetDirty(clip);
        return clip;
    }

    private static AnimationClip LoadOrCreateClip(string path)
    {
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null)
        {
            clip = new AnimationClip();
            AssetDatabase.CreateAsset(clip, path);
        }
        else
        {
            clip.ClearCurves();
        }
        return clip;
    }

    private static void ApplyHingeEulerCurves(AnimationClip clip, AnimationCurve x, AnimationCurve y, AnimationCurve z)
    {
        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("Hinge", typeof(Transform), "localEulerAnglesRaw.x"), x);
        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("Hinge", typeof(Transform), "localEulerAnglesRaw.y"), y);
        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("Hinge", typeof(Transform), "localEulerAnglesRaw.z"), z);
    }

    private static void SetNonLooping(AnimationClip clip)
    {
        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = false;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
    }

    private static AnimatorController CreateDoorController(AnimationClip openClip, AnimationClip closeClip)
    {
        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath) != null)
        {
            AssetDatabase.DeleteAsset(ControllerPath);
        }

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        controller.AddParameter("Open", AnimatorControllerParameterType.Bool);

        AnimatorStateMachine sm = controller.layers[0].stateMachine;

        AnimatorState closed = sm.AddState("Closed", new Vector3(260f, 40f, 0f));
        AnimatorState opening = sm.AddState("Opening", new Vector3(540f, 40f, 0f));
        AnimatorState open = sm.AddState("Open", new Vector3(540f, 180f, 0f));
        AnimatorState closing = sm.AddState("Closing", new Vector3(260f, 180f, 0f));

        sm.defaultState = closed;

        // Frozen start poses hold 0 deg in Closed and 92 deg in Open using only the 2 clips (events at 0.02s/0.58s never fire at t=0, speed=0)
        closed.motion = openClip;
        closed.speed = 0f;

        opening.motion = openClip;
        opening.speed = 1f;

        open.motion = closeClip;
        open.speed = 0f;

        closing.motion = closeClip;
        closing.speed = 1f;

        // 1. Closed -> Opening (immediate on Open == true, 0.08 s blend)
        AnimatorStateTransition toOpening = closed.AddTransition(opening);
        toOpening.hasExitTime = false;
        toOpening.hasFixedDuration = true;
        toOpening.duration = 0.08f;
        toOpening.AddCondition(AnimatorConditionMode.If, 0f, "Open");

        // 2. Opening -> Open (Has Exit Time at clip's end only, 0.08 s blend)
        AnimatorStateTransition toOpen = opening.AddTransition(open);
        toOpen.hasExitTime = true;
        toOpen.exitTime = 1.0f;
        toOpen.hasFixedDuration = true;
        toOpen.duration = 0.08f;

        // 3. Open -> Closing (immediate on Open == false, 0.08 s blend)
        AnimatorStateTransition toClosing = open.AddTransition(closing);
        toClosing.hasExitTime = false;
        toClosing.hasFixedDuration = true;
        toClosing.duration = 0.08f;
        toClosing.AddCondition(AnimatorConditionMode.IfNot, 0f, "Open");

        // 4. Closing -> Closed (Has Exit Time at clip's end only, 0.08 s blend)
        AnimatorStateTransition toClosed = closing.AddTransition(closed);
        toClosed.hasExitTime = true;
        toClosed.exitTime = 1.0f;
        toClosed.hasFixedDuration = true;
        toClosed.duration = 0.08f;

        EditorUtility.SetDirty(controller);
        return controller;
    }

    private static void CreateDoorPrefab(AnimatorController controller)
    {
        Material frameMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Material/Wall.mat");
        Material panelMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Material/Dirt.mat");
        Material handleMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Material/Active.mat");

        AudioClip sfxOpen = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/open_001.ogg");
        AudioClip sfxClose = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/close_001.ogg");

        GameObject root = new GameObject("Door");
        Animator animator = root.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;

        DoorController doorCtrl = root.AddComponent<DoorController>();
        SerializedObject so = new SerializedObject(doorCtrl);
        so.FindProperty("animator").objectReferenceValue = animator;
        so.FindProperty("range").floatValue = 3f;
        so.FindProperty("closeDelay").floatValue = 1.5f;
        so.FindProperty("openClip").objectReferenceValue = sfxOpen;
        so.FindProperty("closeClip").objectReferenceValue = sfxClose;
        so.ApplyModifiedPropertiesWithoutUndo();

        // Doorframe posts & lintel (2.2 m clear opening width, 2.7 m clear height)
        CreateBoxPart("Left Post", root.transform, new Vector3(-1.25f, 1.45f, 0f), new Vector3(0.3f, 2.9f, 0.35f), frameMat, true);
        CreateBoxPart("Right Post", root.transform, new Vector3(1.25f, 1.45f, 0f), new Vector3(0.3f, 2.9f, 0.35f), frameMat, true);
        CreateBoxPart("Top Lintel", root.transform, new Vector3(0f, 2.85f, 0f), new Vector3(2.8f, 0.25f, 0.35f), frameMat, true);

        // Hinge child at left inner edge — clips rotate Hinge, never the root!
        GameObject hinge = new GameObject("Hinge");
        hinge.transform.SetParent(root.transform, false);
        hinge.transform.localPosition = new Vector3(-1.1f, 0f, 0f);
        hinge.transform.localRotation = Quaternion.identity;

        // Swinging door leaf offset +1.1 m from Hinge so its left edge sits strictly on the pivot
        CreateBoxPart("Door Panel", hinge.transform, new Vector3(1.1f, 1.35f, 0f), new Vector3(2.2f, 2.7f, 0.16f), panelMat != null ? panelMat : frameMat, true);
        CreateBoxPart("Latch Handle", hinge.transform, new Vector3(1.95f, 1.25f, 0f), new Vector3(0.14f, 0.35f, 0.28f), handleMat != null ? handleMat : frameMat, false);

        PrefabUtility.SaveAsPrefabAsset(root, DoorPrefabPath);
        Object.DestroyImmediate(root);
    }

    private static GameObject CreateBoxPart(string partName, Transform parent, Vector3 localPos, Vector3 localScale, Material mat, bool keepCollider)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = partName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPos;
        part.transform.localScale = localScale;

        if (!keepCollider)
        {
            Collider col = part.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);
        }

        if (mat != null)
        {
            MeshRenderer mr = part.GetComponent<MeshRenderer>();
            if (mr != null) mr.sharedMaterial = mat;
        }

        return part;
    }
}
#endif
