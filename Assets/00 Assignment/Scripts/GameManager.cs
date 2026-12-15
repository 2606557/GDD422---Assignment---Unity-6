using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private PlayerController player;

    private void Awake()
    {
        Instance = this;

    }

    public void PlayerHurt(int amount)
    {
        Debug.Log("GameManager calls PlayerHurt");
        player.RemoveHealth(amount);
    }


}
