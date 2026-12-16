using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public List<GameObject> hearts = new();

    public static UIManager Instance;

    public GameObject vignette;

    public TextMeshProUGUI victoryPanel, gamePanel,mainMenuPrev,mainMenuCur,mainMenuNex;

    

    void Start()
    {
        Instance = this;
        gamePanel.text = "Level " + GameManager.Instance.LevelNumber;
        victoryPanel.text = "Level " + (GameManager.Instance.LevelNumber + 1);
        mainMenuPrev.text = $"{GameManager.Instance.LevelNumber - 1}";
        mainMenuCur.text = $"{GameManager.Instance.LevelNumber}";
        mainMenuNex.text = $"{GameManager.Instance.LevelNumber + 1}";
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void RemoveHeart()
    {
        if (hearts.Count > 0)
        {
            hearts[0].GetComponent<HeartMove>().enabled = true;
            hearts.RemoveAt(0);
        }
    }


}
