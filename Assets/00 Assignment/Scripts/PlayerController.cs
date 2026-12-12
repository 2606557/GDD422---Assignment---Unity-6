using UnityEngine;
using TMPro;

public class PlayerController : MonoBehaviour
{

    [Range(1, 10)]
    [SerializeField] public int Health = 3;

    // temporary debug display
    public TMP_Text healthTextDisplay;



    void Start()
    {
        
    }

    void Update()
    {
    }
}
