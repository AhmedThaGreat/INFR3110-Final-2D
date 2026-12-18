using UnityEngine;

// SINGLETON template: only one instance, and every script can reach it.
// Used by: GameManager and WaveManager.
// Reused from my Coin Collector project (INFR 3110 lab).
public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T instance;

    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindAnyObjectByType<T>();
            }
            return instance;
        }
    }

    protected virtual void Awake()
    {
        if (instance == null)
        {
            instance = this as T;
        }
        else if (instance != this)
        {
            Destroy(gameObject);    // a second copy exists by mistake
        }
    }
}
