using UnityEngine;
using TMPro;

public class HealthAttribute : MonoBehaviour
{

    [Range(1, 10)]
    [SerializeField] private int Health = 3;

    // temporary debug display
    public TMP_Text healthTextDisplay;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        healthTextDisplay.text =  Health.ToString();

    }
}
