using UnityEngine;

public class GameRoot : MonoBehaviour
{
    public PlayerProfile Profile { get; private set; }

    private void Awake()
    {
        GameRoot[] roots = FindObjectsByType<GameRoot>(
            FindObjectsSortMode.None
        );

        foreach (GameRoot root in roots)
        {
            if (root != this)
            {
                Destroy(gameObject);
                return;
            }
        }

        Profile = new PlayerProfile();

        DontDestroyOnLoad(gameObject);
    }
}
