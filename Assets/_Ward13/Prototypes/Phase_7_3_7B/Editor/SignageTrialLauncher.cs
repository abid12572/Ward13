using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public sealed class SignageTrialLauncher : EditorWindow
{
    public const string Trial = "Assets/_Ward13/Prototypes/Phase_7_3_7B/Scenes/Hospital_V2_Signage_Trial.unity";
    private const string Production = "Assets/_Ward13/Scenes/VerticalSlice/Hospital_V2.unity";
    private const string Key = "Ward13.SignageTrial.";
    private static readonly string[] Characters = { "Abid", "Areeba", "Haider" };
    private static bool launchRequested;
    private int selected;

    static SignageTrialLauncher()
    {
        EditorApplication.playModeStateChanged += OnPlayState;
        SceneManager.activeSceneChanged += OnActiveSceneChanged;
    }

    [MenuItem("Ward13/Testing/Hospital V2 Signage Trial")]
    private static void ShowLauncher() => GetWindow<SignageTrialLauncher>("Signage Trial");

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Active scene", SceneManager.GetActiveScene().name);
        selected = EditorGUILayout.Popup("Character", selected, Characters);
        var issue = ReadinessIssue();
        EditorGUILayout.HelpBox(issue ?? "Ready to open the isolated signage trial.",
            issue == null ? MessageType.Info : MessageType.Warning);
        using (new EditorGUI.DisabledScope(issue != null))
        {
            if (GUILayout.Button("Launch isolated trial"))
                Launch(Characters[selected]);
            if (GUILayout.Button("Open production Hospital_V2 in Edit Mode"))
                EditorSceneManager.OpenScene(Production);
        }
        using (new EditorGUI.DisabledScope(!EditorApplication.isPlaying ||
                   SceneManager.GetActiveScene().path != Trial))
            if (GUILayout.Button("Exit trial Play Mode"))
                EditorApplication.isPlaying = false;
    }

    private static string ReadinessIssue()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling ||
            EditorApplication.isUpdating)
            return "Wait for a stable Edit Mode session.";
        if (SessionState.GetBool(Key + "armed", false))
            ClearSession();
        if (SceneManager.sceneCount != 1 || SceneManager.GetActiveScene().isDirty)
            return "Resolve unsaved changes and close additive scenes first.";
        if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(Trial))
            return "The isolated trial scene is missing.";
        return null;
    }

    public static void Launch(string character)
    {
        if (!Characters.Contains(character))
            throw new System.ArgumentException("Unknown trial character.", nameof(character));
        var issue = ReadinessIssue();
        if (issue != null)
            throw new System.InvalidOperationException(issue);

        var scene = SceneManager.GetActiveScene();
        if (scene.path != Trial)
            scene = EditorSceneManager.OpenScene(Trial);
        var spawners = SceneObjects<PlayerSpawner>(scene);
        var cameras = ActiveCameras(scene);
        if (scene.path != Trial || spawners.Length != 1 || spawners[0].enabled || cameras.Length != 1 ||
            !cameras[0].CompareTag("MainCamera") || !cameras[0].GetComponent<ThirdPersonCamera>() ||
            !spawners[0].spawnPoint || !spawners[0].abidPrefab ||
            !spawners[0].areebaPrefab || !spawners[0].haiderPrefab || ResolveSpawn() == null)
            throw new System.InvalidOperationException("Trial spawner, camera or character references are invalid.");

        SessionState.SetString(Key + "previous", CharacterSelectionManager.SelectedCharacter ?? "");
        SessionState.SetString(Key + "character", character);
        SessionState.SetBool(Key + "armed", true);
        launchRequested = true;
        EditorApplication.isPlaying = true;
    }

    private static T[] SceneObjects<T>(Scene scene) where T : Component =>
        scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>()).ToArray();

    private static Camera[] ActiveCameras(Scene scene) =>
        SceneObjects<Camera>(scene).Where(camera => camera.isActiveAndEnabled).ToArray();

    private static MethodInfo ResolveSpawn()
    {
        var method = typeof(PlayerSpawner).GetMethod("SpawnSelectedCharacter",
            BindingFlags.Instance | BindingFlags.NonPublic, null, System.Type.EmptyTypes, null);
        return method?.ReturnType == typeof(void) ? method : null;
    }

    private static void OnActiveSceneChanged(Scene previous, Scene next)
    {
        if (EditorApplication.isPlaying && previous.path == Trial &&
            SessionState.GetBool(Key + "launched", false) &&
            next.path != Trial)
            StopFailedTrial("Unexpected active scene: " + next.path);
    }

    private static void StopFailedTrial(string message)
    {
        Debug.LogError("Signage trial stopped. " + message);
        EditorApplication.isPlaying = false;
    }

    private static void SpawnTrialPlayer()
    {
        var scene = SceneManager.GetActiveScene();
        if (!SessionState.GetBool(Key + "armed", false))
            return;

        if (SessionState.GetBool(Key + "launched", false))
            return;

        var character = SessionState.GetString(Key + "character", "");
        if (scene.path != Trial || !Characters.Contains(character))
        {
            StopFailedTrial("Invalid trial scene or selection.");
            return;
        }

        var spawners = SceneObjects<PlayerSpawner>(scene);
        var spawn = ResolveSpawn();
        if (spawners.Length != 1 || spawners[0].enabled || spawn == null ||
            SceneObjects<ThirdPersonMovement>(scene).Length != 0)
        {
            StopFailedTrial("The isolated spawn prerequisites changed.");
            return;
        }

        SessionState.SetBool(Key + "launched", true);
        CharacterSelectionManager.SelectedCharacter = character;
        try
        {
            spawn.Invoke(spawners[0], null);
            var cameras = ActiveCameras(scene);
            var players = SceneObjects<ThirdPersonMovement>(scene);
            var orbit = cameras.Length == 1 && cameras[0].CompareTag("MainCamera")
                ? cameras[0].GetComponent<ThirdPersonCamera>() : null;
            if (players.Length != 1 || !orbit || !orbit.target ||
                orbit.target.GetComponentInParent<ThirdPersonMovement>() != players[0])
                StopFailedTrial("The spawned player or camera binding is invalid.");
        }
        catch (System.Exception error)
        {
            StopFailedTrial((error.InnerException ?? error).ToString());
        }
    }

    private static void OnPlayState(PlayModeStateChange change)
    {
        if (change == PlayModeStateChange.ExitingEditMode)
        {
            // SessionState survives reloads, so require a fresh request from this Edit Mode.
            if (!launchRequested)
                ClearSession();
            launchRequested = false;
        }
        if (change == PlayModeStateChange.EnteredPlayMode)
            SpawnTrialPlayer();
        if (change == PlayModeStateChange.EnteredEditMode)
            RestoreSelection();
    }

    private static void RestoreSelection()
    {
        if (!SessionState.GetBool(Key + "armed", false))
            return;
        CharacterSelectionManager.SelectedCharacter = SessionState.GetString(Key + "previous", "");
        ClearSession();
    }

    private static void ClearSession()
    {
        SessionState.EraseBool(Key + "armed");
        SessionState.EraseBool(Key + "launched");
        SessionState.EraseString(Key + "previous");
        SessionState.EraseString(Key + "character");
    }
}
