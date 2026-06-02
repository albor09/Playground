using UnityEngine;

public class LayerSwitcher : MonoBehaviour
{
    public LayerMask layerToSwitch;

    private LayerMask _originalLayer;

    void Awake()
    {
        _originalLayer = gameObject.layer;
    }


    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (gameObject.layer == layerToSwitch)
            {
                gameObject.layer = _originalLayer;
            }
            else
            {
                gameObject.layer = layerToSwitch;
            }
        }
    }
}
