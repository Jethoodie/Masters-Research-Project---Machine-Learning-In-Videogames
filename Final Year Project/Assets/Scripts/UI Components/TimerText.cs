using UnityEngine;
using TMPro;
using System;

public class TimerText : MonoBehaviour
{
    float timeElapsed = 0;
    float startTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startTime = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        timeElapsed = Time.time - startTime;
        //gameObject.GetComponent<TextMeshProUGUI>().text = Math.Round(timeElapsed,1).ToString();
        gameObject.GetComponent<TextMeshProUGUI>().text = string.Format("{0:0.0}", timeElapsed);
    }
}
