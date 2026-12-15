// This is used in the Canvas prefab

using UnityEngine;
using TMPro;

public class GUI : MonoBehaviour
{
    public GUIHelp details;


    private PlayerController player;

    public TMP_Text healthDisplay;

    void Start()
    {
        healthDisplay.text = details.healthValue.ToString();
    }

}
