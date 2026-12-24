using UnityEditor;
using UnityEngine;

/// <summary>게임 씬과 분리한 미리보기에서 교체 발도와 납도를 이어 본다.</summary>
[CustomEditor(typeof(KatanaSwapMotion))]
public sealed class KatanaSwapMotionEditor : Editor
{
    private PreviewRenderUtility preview;
    private GameObject model;
    private AnimationClip previewClip;
    private GameObject source;
    private bool playing;
    private bool sideView = true;
    private bool showClips;
    private float elapsed;
    private double startTime;

    private void OnDisable() => ClearPreview();

    private void ClearPreview()
    {
        playing = false;
        preview?.Cleanup();
        preview = null;
        model = null;
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        var dash = serializedObject.FindProperty("dashSlash");
        EditorGUILayout.PropertyField(serializedObject.FindProperty("finishHoldSeconds"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("sheatheSpeed"));
        showClips = EditorGUILayout.Foldout(showClips, "클립과 미리보기 이동", true);
        if (showClips)
        {
            EditorGUILayout.PropertyField(dash);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("sheathe"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("previewTravel"));
        }
        serializedObject.ApplyModifiedProperties();

        var motion = (KatanaSwapMotion)target;
        var clip = dash.objectReferenceValue as AnimationClip;
        if (!motion.IsReady)
        {
            ClearPreview();
            EditorGUILayout.HelpBox("대시 발도와 납도 클립을 모두 지정하세요.", MessageType.Info);
            return;
        }
        if (clip != previewClip || !source)
        {
            ClearPreview();
            previewClip = clip;
            source = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GetAssetPath(clip));
        }
        if (!source)
        {
            EditorGUILayout.HelpBox("모델이 들어 있는 발도 FBX와 납도 클립을 지정하세요.", MessageType.Info);
            return;
        }

        if (playing)
            elapsed = (float)(EditorApplication.timeSinceStartup - startTime);
        if (elapsed >= motion.Duration)
        {
            elapsed = motion.Duration;
            playing = false;
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("납도 소요 시간", $"{motion.SheatheDuration:0.00}초");
        EditorGUILayout.LabelField($"발도 종료 {motion.DashEnd:0.00}초    납도 시작 {motion.SheatheStart:0.00}초");
        var rect = GUILayoutUtility.GetAspectRect(1.9f);
        if (Event.current.type == EventType.Repaint)
        {
            var frame = RenderFrame(rect, source, motion);
            GUI.DrawTexture(rect, frame, ScaleMode.ScaleToFit, false);
        }

        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button(playing ? "일시정지" : elapsed >= motion.Duration ? "다시 재생" : "재생"))
            {
                if (elapsed >= motion.Duration) elapsed = 0f;
                playing = !playing;
                startTime = EditorApplication.timeSinceStartup - elapsed;
            }
            if (GUILayout.Button("마무리 자세"))
            {
                playing = false;
                elapsed = motion.DashEnd;
            }
            if (GUILayout.Button(sideView ? "쿼터뷰로" : "측면으로")) sideView = !sideView;
        }

        EditorGUI.BeginChangeCheck();
        elapsed = GUILayout.HorizontalSlider(elapsed, 0f, motion.Duration);
        if (EditorGUI.EndChangeCheck()) playing = false;
        string phase = elapsed < motion.DashEnd ? "대시 발도" :
            elapsed < motion.SheatheStart ? "마무리 유지" : "납도";
        if (playing) Repaint();
        EditorGUILayout.LabelField(phase, $"{elapsed:0.00} / {motion.Duration:0.00}초");
    }

    private Texture RenderFrame(Rect rect, GameObject prefab, KatanaSwapMotion motion)
    {
        if (!model)
        {
            preview?.Cleanup();
            preview = new PreviewRenderUtility();
            model = preview.InstantiatePrefabInScene(prefab);
            foreach (var skin in model.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                skin.updateWhenOffscreen = true;
                skin.forceMatrixRecalculationPerRender = true;
            }
            preview.ambientColor = new Color(0.8f, 0.83f, 0.88f);
            preview.lights[0].intensity = 2.4f;
            preview.lights[0].transform.rotation = Quaternion.Euler(42f, 35f, 0f);
            preview.lights[1].intensity = 1.6f;
            preview.lights[1].transform.rotation = Quaternion.Euler(28f, -145f, 0f);
        }

        var clip = motion.GetSample(elapsed, out float localTime);
        clip.SampleAnimation(model, localTime);
        // 이 FBX의 전방은 -Z다. 클립의 루트는 제자리에 둔다.
        model.transform.position = Vector3.back * motion.PreviewDistance(elapsed);
        float distance = motion.PreviewDistance(motion.DashEnd);
        // 측면에서는 이동 거리를, 쿼터뷰에서는 캐릭터를 중심으로 본다.
        var center = sideView
            ? Vector3.up * 1.1f + Vector3.back * (distance * 0.5f)
            : model.transform.position + new Vector3(0f, 1.18f, -0.2f);
        var camera = preview.camera;
        camera.orthographic = true;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 30f;
        camera.orthographicSize = sideView
            ? Mathf.Max(1.5f, (distance * 0.5f + 1.65f) * rect.height / rect.width)
            : 1.8f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.4f, 0.46f, 0.54f);
        camera.transform.rotation = sideView ? Quaternion.Euler(4f, 90f, 0f) : Quaternion.Euler(50f, -135f, 0f);
        camera.transform.position = center - camera.transform.forward * 10f;
        preview.BeginPreview(rect, GUIStyle.none);
        preview.Render(true);
        return preview.EndPreview();
    }
}
