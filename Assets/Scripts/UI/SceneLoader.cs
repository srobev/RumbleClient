using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public static class SceneLoader
{
    public static void Load(string sceneName)
    {
        Debug.Log($"[SceneLoader] Loading scene '{sceneName}'...");
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"[SceneLoader] Scene '{sceneName}' is NOT in Build Settings.");
            return;
        }
        CoroutineRunner.Run(LoadAsync(sceneName));
    }

    private static IEnumerator LoadAsync(string sceneName)
    {
        var op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
        op.allowSceneActivation = true;
        while (!op.isDone) yield return null;
        Debug.Log($"[SceneLoader] Scene '{sceneName}' loaded.");
        var scene = SceneManager.GetSceneByName(sceneName);
        foreach (var go in scene.GetRootGameObjects())
            Debug.Log($"[SceneLoader] Root: {go.name} (active={go.activeSelf})");
    }

    // Tiny helper MonoBehaviour so we can run coroutines from a static class
    private class CoroutineRunnerMB : MonoBehaviour { }
    private static CoroutineRunnerMB _runner;
    private static CoroutineRunnerMB Runner
    {
        get {
            if (_runner == null) {
                var go = new GameObject("~SceneLoader");
                Object.DontDestroyOnLoad(go);
                _runner = go.AddComponent<CoroutineRunnerMB>();
            }
            return _runner;
        }
    }
    private static class CoroutineRunner
    {
        public static void Run(IEnumerator e) => Runner.StartCoroutine(e);
    }
}
