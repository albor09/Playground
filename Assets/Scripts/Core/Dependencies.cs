using UnityEngine;

class Dependencies : MonoBehaviour
{
    public static Dependencies Instance => _instance;
    private static Dependencies _instance;

    [SerializeField] private Theme theme;
    public Theme Theme => theme;

    void Awake()
    {
        if (_instance != null)
        {
            Destroy(_instance);
        }
        _instance = this;
    }
}