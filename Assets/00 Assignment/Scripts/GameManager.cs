using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private GameObject Heart;
    [SerializeField] private Canvas GUICanvas;
    [SerializeField] private Canvas Canvas;

    [SerializeField] private PlayerController player;

    private void Awake()
    {
        Instance = this;

        GenerateHealthUI();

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

    private void GenerateHealthUI()
    {
        for (int i = 1; i < player.Health + 1; i++)
        {
            Instantiate(Heart, new Vector3(650 - (i * 48), 350, 0), Quaternion.identity, GUICanvas.transform);
        }
    }

    public void PlayerHurt(int amount)
    {
        Debug.Log("GameManager calls PlayerHurt");
        player.RemoveHealth(amount);
    }


}
