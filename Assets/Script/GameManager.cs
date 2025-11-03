using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int Score, SpecifiedScore;
    public bool isFire;
    public int FireDam;
    public GameObject FTxt;
    private void Awake()
    {
        PlayerPrefs.SetInt("T", 0);
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }

        else
            Destroy(gameObject);
    }

    private void Update()
    {
        if (FTxt == null)
            FTxt = GameObject.Find("Bullet").transform.GetChild(2).gameObject;
        FTxt.SetActive(isFire);

    }

}
