
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public GameObject gameOverMenu;
    public UnityEvent onGameOver;
    public GameObject gameWin;
    public UnityEvent onGameWin;

    private void Awake()
    {
        instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {
        gameOverMenu.SetActive(false);
        gameWin.SetActive(false);

    }
    public void ButtonClick()
    {
        Destroy(GameObject.Find("GameOverMenu"));
    }

    public void GameOver()
    {
        onGameOver.Invoke();
    }
    public void GameWin()
    {
        onGameWin.Invoke();
    }


}