using UnityEngine;
using TMPro;
using System.Collections;

public class ShowTime : MonoBehaviour
{
    [Header("Day/Night Cycle Settings")]
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private float dayDuration = 300f; // 5 minutes in seconds by default
    [SerializeField] private float nightDuration = 180f; // 3 minutes in seconds by default
    [SerializeField] private bool startWithDay = true;
    
    [Header("Date System Settings")]
    [SerializeField] private int daysPerMonth = 30;
    [SerializeField] private string[] monthNames = new string[12]
    {
        "January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"
    };
    [SerializeField] private bool useNumericFormat = true;
    
    private bool textAssigned = false;
    private float elapsedTime = 0f;
    private bool isDayTime = true;
    private bool isCycleActive = true;
    
    // Date variables
    private int currentDay = 11;
    private int currentMonth = 9;
    private int currentYear = 2001;
    private int daysPassed = 0;
    
    void Start()
    {
        Debug.Log("Day/Night Cycle with Date System started");
        
        isDayTime = startWithDay;
        elapsedTime = 0f;
        
        TryAssignTextComponent();
        
        if (!textAssigned)
        {
            Debug.LogWarning("Text component not found. Starting coroutine to search for text...");
            StartCoroutine(FindTextComponentDelayed());
        }
        
        UpdateDisplay();
    }
    
    void TryAssignTextComponent()
    {
        if (timeText != null)
        {
            textAssigned = true;
            Debug.Log("Text component assigned via Inspector: " + timeText.gameObject.name);
            return;
        }
        
        timeText = GetComponent<TextMeshProUGUI>();
        if (timeText != null)
        {
            textAssigned = true;
            Debug.Log("Text component found on same GameObject: " + gameObject.name);
            return;
        }
        
        timeText = GetComponentInChildren<TextMeshProUGUI>(true);
        if (timeText != null)
        {
            textAssigned = true;
            Debug.Log("Text component found in children: " + timeText.gameObject.name);
            return;
        }
        
        string[] commonNames = { "TimeText", "Text", "UIText", "DisplayText", "TimeDisplay", "CycleText" };
        foreach (string name in commonNames)
        {
            GameObject textObj = GameObject.Find(name);
            if (textObj != null)
            {
                timeText = textObj.GetComponent<TextMeshProUGUI>();
                if (timeText != null)
                {
                    textAssigned = true;
                    Debug.Log("Text component found by name: " + name);
                    return;
                }
            }
        }
        
        TextMeshProUGUI[] allTexts = FindObjectsOfType<TextMeshProUGUI>(true);
        if (allTexts.Length > 0)
        {
            timeText = allTexts[0];
            textAssigned = true;
            Debug.Log("Using first found TextMeshPro component: " + timeText.gameObject.name);
            return;
        }
        
        Debug.LogError("No TextMeshPro components found in scene!");
    }
    
    IEnumerator FindTextComponentDelayed()
    {
        yield return new WaitForSeconds(0.5f);
        
        if (!textAssigned)
        {
            TryAssignTextComponent();
            
            if (textAssigned)
            {
                UpdateDisplay();
                Debug.Log("Text component found after delay!");
            }
            else
            {
                Debug.LogError("Failed to find TextMeshPro component after delay.");
                CreateFallbackText();
            }
        }
    }
    
    void CreateFallbackText()
    {
        Debug.Log("Creating fallback text object...");
        
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("FallbackCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
            canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        }
        
        GameObject textObj = new GameObject("CycleTimeText");
        textObj.transform.SetParent(canvas.transform);
        
        timeText = textObj.AddComponent<TextMeshProUGUI>();
        timeText.text = "DAY: 4:00 | Date: 1/1/1";
        timeText.color = Color.yellow;
        timeText.fontSize = 20;
        timeText.alignment = TextAlignmentOptions.Center;
        
        RectTransform rt = textObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(400, 50);
        rt.anchoredPosition = Vector2.zero;
        
        textAssigned = true;
        Debug.Log("Fallback text object created successfully!");
    }
    
    void Update()
    {
        if (!isCycleActive || !textAssigned || timeText == null) return;
        
        elapsedTime += Time.deltaTime;
        float currentDuration = isDayTime ? dayDuration : nightDuration;
        
        if (elapsedTime >= currentDuration)
        {
            SwitchCycle();
        }
        
        UpdateDisplay();
    }
    
    void UpdateDisplay()
    {
        if (timeText == null) return;
        
        float timeRemaining = GetCurrentTimeRemaining();
        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);
        
        string cycleName = isDayTime ? "DAY" : "NIGHT";
        string dateString = GetFormattedDate();
        
        // Combine cycle time and date in one display
        timeText.text = $"{cycleName}: {minutes}:{seconds:00} | Date: {dateString}";
        
        // Color coding
        if (timeRemaining <= 0f)
        {
            timeText.color = Color.red;
        }
        else if (timeRemaining <= 30f)
        {
            timeText.color = Color.red;
        }
        else if (timeRemaining <= 60f)
        {
            timeText.color = Color.yellow;
        }
        else
        {
            timeText.color = isDayTime ? Color.green : Color.blue;
        }
    }
    
    string GetFormattedDate()
    {
        if (useNumericFormat)
        {
            // Day first format: DD/MM/YYYY
            return $"{currentDay}/{currentMonth}/{currentYear}";
        }
        else
        {
            // Written format: "Day 15 of March, Year 2023"
            if (monthNames != null && currentMonth >= 1 && currentMonth <= monthNames.Length)
            {
                return $"Day {currentDay} of {monthNames[currentMonth - 1]}, Year {currentYear}";
            }
            return $"Day {currentDay}, Month {currentMonth}, Year {currentYear}";
        }
    }
    
    void SwitchCycle()
    {
        elapsedTime = 0f;
        isDayTime = !isDayTime;
        
        // When switching from night to day, increment the date
        if (!isDayTime) // If we're switching TO night (meaning day just ended)
        {
            IncrementDate();
        }
        
        Debug.Log($"Switched to {(isDayTime ? "DAY" : "NIGHT")} cycle | Date: {GetFormattedDate()}");
        
        // Trigger cycle change events
        OnCycleChanged(isDayTime);
    }
    
    void IncrementDate()
    {
        currentDay++;
        daysPassed++;
        
        if (currentDay > daysPerMonth)
        {
            currentDay = 1;
            currentMonth++;
            
            if (currentMonth > 12)
            {
                currentMonth = 1;
                currentYear++;
                Debug.Log($"Happy New Year! Year {currentYear} begins!");
            }
            else
            {
                Debug.Log($"New month! {monthNames[currentMonth - 1]} begins!");
            }
        }
        
        Debug.Log($"New day! Date: {GetFormattedDate()}");
        
        // Trigger date change events
        OnDateChanged();
    }
    
    void OnCycleChanged(bool isNowDayTime)
    {
        // Add your game logic here for cycle changes
        if (isNowDayTime)
        {
            // Day began
        }
        else
        {
            // Night began
        }
    }
    
    void OnDateChanged()
    {
        // Add your game logic here for date changes
    }
    
    float GetCurrentTimeRemaining()
    {
        float currentDuration = isDayTime ? dayDuration : nightDuration;
        return Mathf.Max(0f, currentDuration - elapsedTime);
    }
    
    // ================== PUBLIC METHODS TO SET DATE ==================
    
    /// <summary>
    /// Set the current date (day first, then month, then year)
    /// </summary>
    public void SetDate(int day, int month, int year)
    {
        currentDay = Mathf.Clamp(day, 1, daysPerMonth);
        currentMonth = Mathf.Clamp(month, 1, 12);
        currentYear = Mathf.Max(1, year);
        
        Debug.Log($"Date set to: {GetFormattedDate()}");
        UpdateDisplay();
    }
    
    /// <summary>
    /// Set only the day (1-daysPerMonth)
    /// </summary>
    public void SetDay(int day)
    {
        currentDay = Mathf.Clamp(day, 1, daysPerMonth);
        Debug.Log($"Day set to: {currentDay} | Date: {GetFormattedDate()}");
        UpdateDisplay();
    }
    
    /// <summary>
    /// Set only the month (1-12)
    /// </summary>
    public void SetMonth(int month)
    {
        currentMonth = Mathf.Clamp(month, 1, 12);
        Debug.Log($"Month set to: {currentMonth} | Date: {GetFormattedDate()}");
        UpdateDisplay();
    }
    
    /// <summary>
    /// Set only the year (1+)
    /// </summary>
    public void SetYear(int year)
    {
        currentYear = Mathf.Max(1, year);
        Debug.Log($"Year set to: {currentYear} | Date: {GetFormattedDate()}");
        UpdateDisplay();
    }
    
    /// <summary>
    /// Toggle between numeric (DD/MM/YYYY) and written date formats
    /// </summary>
    public void SetNumericFormat(bool useNumeric)
    {
        useNumericFormat = useNumeric;
        UpdateDisplay();
    }
    
    /// <summary>
    /// Manually advance to the next day
    /// </summary>
    public void AdvanceToNextDay()
    {
        IncrementDate();
        UpdateDisplay();
    }
    
    /// <summary>
    /// Get current date in numeric format (DD/MM/YYYY)
    /// </summary>
    public string GetCurrentDateNumeric()
    {
        return $"{currentDay}/{currentMonth}/{currentYear}";
    }
    
    /// <summary>
    /// Get current date in written format
    /// </summary>
    public string GetCurrentDateWritten()
    {
        if (monthNames != null && currentMonth >= 1 && currentMonth <= monthNames.Length)
        {
            return $"Day {currentDay} of {monthNames[currentMonth - 1]}, Year {currentYear}";
        }
        return $"Day {currentDay}, Month {currentMonth}, Year {currentYear}";
    }
    
    // ================== GETTER METHODS ==================
    
    public int GetCurrentDay() => currentDay;
    public int GetCurrentMonth() => currentMonth;
    public int GetCurrentYear() => currentYear;
    public string GetCurrentDate() => GetFormattedDate();
    public bool IsDayTime() => isDayTime;
    public float GetTimeRemaining() => GetCurrentTimeRemaining();
    
    // ================== CYCLE CONTROL METHODS ==================
    
    public void ResetCycle(bool startWithDay = true)
    {
        elapsedTime = 0f;
        isDayTime = startWithDay;
        Debug.Log($"Cycle reset to: {(startWithDay ? "DAY" : "NIGHT")}");
    }
    
    public void SetDurations(float newDayDuration, float newNightDuration)
    {
        dayDuration = Mathf.Max(1f, newDayDuration);
        nightDuration = Mathf.Max(1f, newNightDuration);
    }
    
    public void PauseCycle() => isCycleActive = false;
    public void ResumeCycle() => isCycleActive = true;
    
    // ================== EDITOR TESTING COMMANDS ==================
    
    [ContextMenu("Set Date to 15/3/2023")]
    void SetTestDate()
    {
        SetDate(15, 3, 2023);
    }
    
    [ContextMenu("Advance to Next Day")]
    void TestAdvanceDay()
    {
        AdvanceToNextDay();
    }
    
    [ContextMenu("Print Current Status")]
    void PrintStatus()
    {
        Debug.Log($"Cycle: {(isDayTime ? "DAY" : "NIGHT")} | Date: {GetFormattedDate()} | Time Remaining: {GetTimeRemaining():F1}s");
    }
    
    [ContextMenu("Toggle Date Format")]
    void ToggleDateFormat()
    {
        useNumericFormat = !useNumericFormat;
        UpdateDisplay();
        Debug.Log($"Date format changed to: {(useNumericFormat ? "Numeric" : "Written")}");
    }
}