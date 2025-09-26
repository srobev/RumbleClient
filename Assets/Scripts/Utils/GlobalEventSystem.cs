using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-2000)]
public class GlobalEventSystem : MonoBehaviour
{
    void Awake() {
        DontDestroyOnLoad(gameObject);
        EnsureOne(); SceneManager.sceneLoaded += (_, __) => EnsureOne();
    }
    static void EnsureOne() {
        var all = Object.FindObjectsOfType<EventSystem>(true);
        if (all.Length == 0) {
            var go = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            Object.DontDestroyOnLoad(go); return;
        }
        // Keep first, disable rest
        for (int i = 1; i < all.Length; i++) all[i].gameObject.SetActive(false);
        Object.DontDestroyOnLoad(all[0].gameObject);
    }
}
