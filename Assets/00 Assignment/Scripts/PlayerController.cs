using UnityEngine;
using TMPro;

public class PlayerController : MonoBehaviour
{

    public static PlayerController Instance;

    [Range(1, 10)]
    [SerializeField] public int Health = 3;
    [SerializeField] private GameManager gameManager;



    // temporary debug display
    public TMP_Text healthTextDisplay;

    public void RemoveHealth(int amount)
    {
        if (Health <= 0)
        {
            return;
        }
        Debug.Log("Taking " + amount + "HP");

        Health -= amount;

        Debug.Log(Health);

        if (Health <= 0)
        {
            Debug.Log("Player should be dead");
        }
    }

    public void AddHealth(int amount)
    {
        Debug.Log("Adding " + amount + "HP");

        Health += amount;

        Debug.Log(Health);
    }



    private void Awake()
    {
        Instance = this;      
    }


    void Update()
    {
        // this is temp
        //healthTextDisplay.text = Health.ToString();
    }
}
