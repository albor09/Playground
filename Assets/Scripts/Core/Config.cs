using UnityEngine;

class Config : MonoBehaviour
{
    public static Config Instance => _instance;
    private static Config _instance;

    [SerializeField] private GhostConfig theme;
    [SerializeField] private BeltConfig beltConfig;
    public GhostConfig Ghost => theme;
    public BeltConfig Belt => beltConfig;

    void Awake()
    {
        if (_instance != null)
        {
            Destroy(_instance);
        }
        _instance = this;
    }
}