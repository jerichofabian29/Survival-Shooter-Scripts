using UnityEngine;

public class GameInitializer : MonoBehaviour
{
    private void Awake()
    {
        GameState.instance.Reset();
        PlayerStats.instance.Reset();
    }
}

