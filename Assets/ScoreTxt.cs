using UnityEngine;
using UnityEngine.UI;

public class ScoreTxt : MonoBehaviour
{
    public Text Txt;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Txt.text = GameManager.Instance.Score+"";
    }
}
