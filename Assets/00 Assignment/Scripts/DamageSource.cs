using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private int damage;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();

        if (player != null)
        {
            Debug.Log("player takes damage");
            gameManager.PlayerHurt(damage);
        }
    }
}
