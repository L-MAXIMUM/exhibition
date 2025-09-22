using UnityEngine;
using UnityEngine.UI;

public class SimpleDayNightCircle : MonoBehaviour
{
    public Image progressCircle;
    public DayNightCycle dayNightCycle;
    
    void Update()
    {
        if (progressCircle != null && dayNightCycle != null)
        {
            progressCircle.fillAmount = dayNightCycle.GetCycleProgress();
            progressCircle.color = dayNightCycle.IsDaytime() ? 
                Color.yellow : Color.blue;
        }
    }
}