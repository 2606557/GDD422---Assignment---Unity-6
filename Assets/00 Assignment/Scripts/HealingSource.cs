using UnityEngine;

public class HealingSource : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private int healingAmount;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();

        if (player != null)
        {
            gameManager.PlayerHeal(healingAmount);
        }
    }
}
