using UnityEngine;
using UnityEngine.UI;

public class HealthBarController : MonoBehaviour
{
    [SerializeField] private SpriteRenderer healthBarSprite;

    [SerializeField] private float emptyBarX;
    [SerializeField] private float fullBarX;

    private float _health = 1;

    public float Health
    {
        get => _health;
        set
        {
            _health = Mathf.Clamp01(value);
            healthBarSprite.transform.localPosition =
             new Vector3(Mathf.Lerp(emptyBarX, fullBarX, _health), healthBarSprite.transform.localPosition.y, healthBarSprite.transform.localPosition.z);
            if (_health == 1)
            {
                gameObject.SetActive(false);
            }
            else
            {
                gameObject.SetActive(true);
            }
        }
    }
}
