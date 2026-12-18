using UnityEngine;

public class DamageSource : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private int damage;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();

        if (player != null)
        {
            gameManager.PlayerHurt(damage);
        }
    }
}
