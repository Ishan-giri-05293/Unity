using UnityEngine;

public class RNGManager : MonoBehaviour
{
    public static RNGManager Instance;

    void Awake()
    {
        Instance = this;
    }

    public int GetRandomSymbol(int max)
    {
        return Random.Range(0, max);
    }
}