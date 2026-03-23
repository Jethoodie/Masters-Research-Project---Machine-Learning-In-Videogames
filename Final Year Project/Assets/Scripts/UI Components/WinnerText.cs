using UnityEngine;
using TMPro;
public class WinnerText : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        updateText(MainManager.Instance.winnerNum);
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Awake()
    {
        updateText(MainManager.Instance.winnerNum);
    }

    void updateText(int winNum)
    {

        //Debug.Log("Passed num is" + winNum);

        if (winNum == 0) gameObject.GetComponent<TextMeshProUGUI>().text = "Player 1 Wins!";

        else if (winNum == 1) gameObject.GetComponent<TextMeshProUGUI>().text = "Player 2 Wins!";
        
        else if (winNum == 2) gameObject.GetComponent<TextMeshProUGUI>().text = "You Win!";

        else if (winNum == 3) gameObject.GetComponent<TextMeshProUGUI>().text = "Enemy Bot Wins!";

        else gameObject.GetComponent<TextMeshProUGUI>().text = "Error!";
        
    }
}
