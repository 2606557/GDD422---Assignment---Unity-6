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
        Debug.Log("Taking " + amount + "HP");

        Health -= amount;

        gameManager.DrawHealthUI();

        Debug.Log(this.Health);
    }

    public void AddHealth(int amount)
    {
        Debug.Log("Adding " + amount + "HP");

        Health += amount;

        gameManager.DrawHealthUI();

        Debug.Log(this.Health);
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
