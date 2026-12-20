using System.Collections.Generic;
using UnityEngine;

public class GameRoot : MonoBehaviour
{
    public PlayerProfile Profile { get; private set; }

    public TalentSystem Talents { get; private set; }

    [SerializeField] private List<TalentConfig> talentConfigs;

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
        Talents = new TalentSystem(Profile, talentConfigs);

        DontDestroyOnLoad(gameObject);
    }
}
