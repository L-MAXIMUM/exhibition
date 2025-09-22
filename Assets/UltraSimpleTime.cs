using UnityEngine;
using TMPro;

public class UltraSimpleTime : MonoBehaviour
{
    public TextMeshProUGUI timeText;
    private DayNightCycle timer;
    
    void Start()
    {
        // Try to find the text automatically if not assigned
        if (timeText == null)
        {
            // Look for any TextMeshPro object in the scene
            timeText = FindObjectOfType<TextMeshProUGUI>();
            
            if (timeText != null)
            {
                Debug.Log("Auto-found text: " + timeText.gameObject.name);
            }
            else
            {
                Debug.LogError("No TextMeshPro found in scene! Please assign timeText.");
            }
        }
        
        timer = FindObjectOfType<DayNightCycle>();
        
        if (timer == null) 
        {
            Debug.LogError("No DayNightCycle timer found!");
            
            // Show error on UI if text is available
            if (timeText != null)
            {
                timeText.text = "NO TIMER FOUND";
                timeText.color = Color.red;
            }
        }
        else
        {
            Debug.Log("Timer found: " + timer.gameObject.name);
            
            // Show initial text to confirm connection
            if (timeText != null)
            {
                timeText.text = "00:00";
                timeText.color = Color.white;
            }
        }
    }
    
    void Update()
    {
        if (timer != null && timeText != null)
        {
            float progress = timer.GetCycleProgress();
            bool isDay = timer.IsDaytime();
            
            float totalMinutes = isDay ? 
                progress * (timer.dayDuration / 60f) : 
                progress * (timer.nightDuration / 60f);
            
            int hours = (int)(totalMinutes / 60f);
            int minutes = (int)(totalMinutes % 60f);
            
            timeText.text = string.Format("{0:00}:{1:00}", hours, minutes);
            
            // Optional: Change color based on day/night
            timeText.color = isDay ? Color.black : Color.white;
        }
    }
    
    // Public method to manually assign text reference (can be called from inspector)
    public void AssignTextReference(TextMeshProUGUI textRef)
    {
        timeText = textRef;
        if (timeText != null)
        {
            Debug.Log("Text reference assigned: " + timeText.gameObject.name);
        }
    }
}