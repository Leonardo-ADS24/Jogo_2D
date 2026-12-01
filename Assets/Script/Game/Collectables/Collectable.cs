using UnityEngine;

public class Collectable : MonoBehaviour
{
    [SerializeField]
    private AudioClip _pickupSound;

    private ICollectableBehaviour _collectableBehaviour;

    private void Awake()
    {
        _collectableBehaviour = GetComponent<ICollectableBehaviour>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        var player = collision.GetComponent<PlayerMovement>();

        if(player != null)
        {
            _collectableBehaviour.OnCollected(player.gameObject);
            if (_pickupSound != null && AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySfx(_pickupSound, 0.9f);
            }
            Destroy(gameObject);
        }

    }
}
