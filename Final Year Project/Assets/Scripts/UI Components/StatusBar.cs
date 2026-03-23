using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class StatusBar : MonoBehaviour
{
    public Slider slider;
    public Gradient gradient;
    public Image fill;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start(){}

    // Update is called once per frame
    //void Update({}

    public void SetStatus(int status){
    slider.value = status;
    fill.color = gradient.Evaluate(slider.normalizedValue);
    }

    public void SetMaxStatus(int status){
    slider.maxValue = status;
    slider.value = status;
    fill.color = gradient.Evaluate(1f);
    }

}
