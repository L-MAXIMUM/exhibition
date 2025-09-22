using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DayNightUI : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI dateText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI cycleText;
    public Image dayNightIndicator;
    public Slider timeProgressSlider;
    
    [Header("Visual Settings")]
    public Color dayColor = new Color(1f, 0.8f, 0.3f);
    public Color nightColor = new Color(0.3f, 0.4f, 0.8f);
    public Sprite sunIcon;
    public Sprite moonIcon;
    
    [Header("References")]
    public DayNightCycle dayNightCycle;
    public CalendarSystem calendar;
    
    [Header("Time Format")]
    public bool use12HourFormat = true;
    public bool showSeconds = false;
    
    private void Start()
    {
        // Auto-find references if not assigned
        if (dayNightCycle == null)
            dayNightCycle = FindAnyObjectByType<DayNightCycle>();
            
        if (calendar == null)
            calendar = FindAnyObjectByType<CalendarSystem>();
        
        // Subscribe to calendar events
        if (calendar != null)
        {
            CalendarSystem.OnDayChanged += UpdateDateDisplay;
            CalendarSystem.OnMonthChanged += UpdateDateDisplay;
            CalendarSystem.OnYearChanged += UpdateDateDisplay;
        }
        else
        {
            Debug.LogWarning("CalendarSystem not found for UI updates");
        }
        
        // Initial update - call the method that exists
        UpdateDateDisplay();
        
        // Hide UI elements if references are missing
        if (dateText != null) dateText.gameObject.SetActive(calendar != null);
        if (timeText != null) timeText.gameObject.SetActive(dayNightCycle != null);
    }
    
    private void Update()
    {
        if (dayNightCycle != null)
        {
            UpdateTimeDisplay();
            UpdateCycleDisplay();
        }
    }
    
    private void UpdateTimeDisplay()
    {
        if (timeText == null) return;
        
        // Calculate in-game time
        float totalMinutes = dayNightCycle.IsDaytime() ? 
            dayNightCycle.GetCycleProgress() * (dayNightCycle.dayDuration / 60f) :
            dayNightCycle.GetCycleProgress() * (dayNightCycle.nightDuration / 60f);
        
        // Convert to hours, minutes, seconds
        int totalSeconds = Mathf.FloorToInt(totalMinutes * 60f);
        int hours = totalSeconds / 3600;
        int minutes = (totalSeconds % 3600) / 60;
        int seconds = totalSeconds % 60;
        
        // Format time string
        string timeString;
        if (use12HourFormat)
        {
            string period = hours >= 12 ? "PM" : "AM";
            int displayHours = hours % 12;
            if (displayHours == 0) displayHours = 12;
            
            if (showSeconds)
                timeString = string.Format("{0:00}:{1:00}:{2:00} {3}", displayHours, minutes, seconds, period);
            else
                timeString = string.Format("{0:00}:{1:00} {2}", displayHours, minutes, period);
        }
        else
        {
            if (showSeconds)
                timeString = string.Format("{0:00}:{1:00}:{2:00}", hours, minutes, seconds);
            else
                timeString = string.Format("{0:00}:{1:00}", hours, minutes);
        }
        
        timeText.text = timeString;
        
        // Update progress slider
        if (timeProgressSlider != null)
        {
            timeProgressSlider.value = dayNightCycle.GetCycleProgress();
        }
    }
    
    private void UpdateCycleDisplay()
    {
        if (cycleText != null)
        {
            string cycleStatus = dayNightCycle.IsDaytime() ? 
                $"Daytime ({Mathf.FloorToInt(dayNightCycle.GetTimeRemaining() / 60f)}m remaining)" :
                $"Nighttime ({Mathf.FloorToInt(dayNightCycle.GetTimeRemaining() / 60f)}m remaining)";
            
            cycleText.text = cycleStatus;
        }
        
        // Update day/night indicator
        if (dayNightIndicator != null)
        {
            dayNightIndicator.color = dayNightCycle.IsDaytime() ? dayColor : nightColor;
            
            // Optional: Change icon based on time
            if (sunIcon != null && moonIcon != null)
            {
                dayNightIndicator.sprite = dayNightCycle.IsDaytime() ? sunIcon : moonIcon;
            }
        }
    }
    
    private void UpdateDateDisplay(Date date = null)
    {
        if (dateText != null && calendar != null)
        {
            dateText.text = calendar.GetDateString();
        }
    }
    
    private void OnDestroy()
    {
        // Unsubscribe from events
        if (calendar != null)
        {
            CalendarSystem.OnDayChanged -= UpdateDateDisplay;
            CalendarSystem.OnMonthChanged -= UpdateDateDisplay;
            CalendarSystem.OnYearChanged -= UpdateDateDisplay;
        }
    }
    
    // Public method to toggle time format
    public void ToggleTimeFormat()
    {
        use12HourFormat = !use12HourFormat;
    }
    
    // Public method to toggle seconds display
    public void ToggleSecondsDisplay()
    {
        showSeconds = !showSeconds;
    }
}