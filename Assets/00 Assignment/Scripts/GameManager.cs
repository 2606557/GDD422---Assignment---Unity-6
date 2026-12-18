using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Animations;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private GameObject Heart;
    [SerializeField] private GameObject EmptyHeart;
    [SerializeField] private Canvas GUICanvas;
    [SerializeField] private Canvas UnderGUI;
    [SerializeField] private Canvas Canvas;

    [SerializeField] private PlayerController player;

    private void Awake()
    {
        Instance = this;

        DrawHealthUI();

        StartCoroutine(HideCoroutine());

        for (int i = 1; i < player.Health + 1; i++)
        {
             Instantiate(EmptyHeart, new Vector3(400 - (i * 48), 0, 0), Quaternion.identity, UnderGUI.transform);
        }

    }

    IEnumerator HideCoroutine()
    {
        yield return new WaitForSeconds(5);
        Canvas.gameObject.SetActive(false);
    }

    public void DrawHealthUI()
    {
        foreach (Transform child in GUICanvas.transform)
        {
            GameObject.Destroy(child.gameObject);
        }
        
        for (int i = 1; i < player.Health + 1; i++)
        {
             Instantiate(Heart, new Vector3(400 - (i * 48), 0, 0), Quaternion.identity, GUICanvas.transform);
        }
    }

    public void PlayerHurt(int amount)
    {
        player.RemoveHealth(amount);
        DrawHealthUI();
    }

    public void PlayerHeal(int amount)
    {
        player.AddHealth(amount);
        DrawHealthUI();
    }


}
