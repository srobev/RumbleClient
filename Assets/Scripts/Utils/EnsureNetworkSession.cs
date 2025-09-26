using UnityEngine;

public class EnsureNetworkSession : MonoBehaviour
{
    void Awake()
    {
        if (NetworkSession.I == null)
        {
            var go = new GameObject("NetworkSession", typeof(NetworkSession));
            DontDestroyOnLoad(go);
        }
    }
}
