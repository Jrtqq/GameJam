using UnityEngine;

public class Ded : MonoBehaviour
{
    public static Ded Instance;

    public Transform Transform { get; private set; }

    public void Init()
    {
        if (Instance != null)
        {
            Destroy(Instance.gameObject);
            Debug.LogWarning("Singleton instance destroyed");
        }

        Instance = this;

        Transform = transform;
    }
}
