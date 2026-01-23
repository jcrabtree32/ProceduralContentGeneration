using UnityEngine;

public class RandomSeedManager : MonoBehaviour
{
    [Header("Global Random Seed")]
    public int seed = 0;

    void Awake()
    {
        if (seed == 0)
        {
            seed = System.Environment.TickCount;
        }

        Random.InitState(seed);
        Debug.Log($"[RandomSeedManager] Using seed: {seed}");
    }
}