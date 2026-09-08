using UnityEngine;

public class SoundFXManager : MonoBehaviour
{
    public static SoundFXManager Instance;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
}
