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
        foreach (Transform child in GUICanvas.transform)
        {
            GameObject.Destroy(child.gameObject);
        }
        for (int i = 1; i < player.Health + 1; i++)
        {
            Instantiate(Heart, new Vector3(910 - (i * 48), 460, 0), Quaternion.identity, GUICanvas.transform);
        }
    }

    public void PlayerHurt(int amount)
    {
        Debug.Log("GameManager calls PlayerHurt");
        player.RemoveHealth(amount);
    }


}
