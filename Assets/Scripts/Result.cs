using UnityEngine;
using UnityEngine.UI;

public class Result : MonoBehaviour
{
    public Text resultText;
    void Start()
    {
        if (GameManager.isClear)
        {
            resultText.text = "Clear";
            resultText.color = Color.yellow;
        }
        else
        {
            resultText.text = "Game Over";
            resultText.color = Color.red;
        }
    }
}
