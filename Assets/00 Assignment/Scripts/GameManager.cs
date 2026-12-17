using System.Collections;
using System.Collections.Generic;
using UnityEditor.Animations;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private GameObject Heart;
    [SerializeField] private Canvas GUICanvas;
    [SerializeField] private Canvas Canvas;

    [SerializeField] private PlayerController player;

    [Header("Heart Lists")]
    [SerializeField] private List<GameObject> activeHearts = new List<GameObject>();
    [SerializeField] private List<GameObject> hiddenHearts = new List<GameObject>();

    private void Awake()
    {
        Instance = this;

        DrawHealthUI();

        Debug.Log("GameManager Awake");


        StartCoroutine(HideCoroutine());

    }

    IEnumerator HideCoroutine()
    {
        Debug.Log("started coroutine");

        yield return new WaitForSeconds(5);
        Canvas.gameObject.SetActive(false);

        Debug.Log("finished coroutine");
    }

    public void DrawHealthUI()
    {
        Debug.Log("DrawHealthUI() has been called");
        foreach (Transform child in GUICanvas.transform)
        {
            GameObject.Destroy(child.gameObject);
        }
        for (int i = 1; i < player.Health + 1; i++)
        {
            Instantiate(Heart, new Vector3(0, 0, 0), Quaternion.identity, GUICanvas.transform);
            Debug.Log("Heart " + i + " has been drawn");

            activeHearts.Add(Heart);

        }
        
        // this was for nothing, unity has a system for a horizontal layout group in a canvas
        // for (int i = 1; i < player.Health + 1; i++)
        // {
        //     Instantiate(Heart, new Vector3(400 - (i * 48), 0, 0), Quaternion.identity, GUICanvas.transform);
        // }
    }

    public void PlayerHurt(int amount)
    {
        Debug.Log("GameManager calls PlayerHurt");
        player.RemoveHealth(amount);

        if (activeHearts.Remove(Heart))
        {
            hiddenHearts.Add(Heart);
            Heart.SetActive(false);
        }

    }


}
