using UnityEngine;
using TMPro;

[System.Serializable]
public class GameDate
{
    public int day = 1;
    public int month = 1;
    public int year = 1;
    
    public GameDate(int day, int month, int year)
    {
        this.day = day;
        this.month = month;
        this.year = year;
    }
    
    public override string ToString()
    {
        return $"{month}/{day}/{year}";
    }
    
    public string ToFormattedString(string[] monthNames = null)
    {
        if (monthNames != null && month >= 1 && month <= monthNames.Length)
        {
            return $"{monthNames[month - 1]} {day}, {year}";
        }
        return ToString();
    }
    
    // New method for different format styles
    public string ToString(string format = "short")
    {
        switch (format.ToLower())
        {
            case "short":
            case "numeric":
                return $"{month}/{day}/{year}";
            case "long":
                return $"{month}/{day}/{year}";
            case "us":
                return $"{month}/{day}/{year}";
            case "european":
                return $"{day}/{month}/{year}";
            case "iso":
                return $"{year}-{month:00}-{day:00}";
            default:
                return $"{month}/{day}/{year}";
        }
    }
}

public class GameDateSystem : MonoBehaviour
{
    [Header("Date Settings")]
    public GameDate currentDate = new GameDate(1, 1, 1);
    public int daysPerMonth = 30;
    public string[] monthNames = new string[12]
    {
        "January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"
    };
    
    [Header("Display Settings")]
    public bool useNumericFormat = true;
    public string dateFormat = "short"; // short, long, us, european, iso
    
    [Header("UI Reference")]
    public TextMeshProUGUI dateText;
    
    [Header("Events")]
    public System.Action<GameDate> OnDateChanged;
    
    void Start()
    {
        UpdateDateDisplay();
    }
    
    // Call this when a day passes in your game
    public void IncrementDay()
    {
        currentDate.day++;
        
        if (currentDate.day > daysPerMonth)
        {
            currentDate.day = 1;
            IncrementMonth();
        }
        else
        {
            DateChanged();
        }
    }
    
    void IncrementMonth()
    {
        currentDate.month++;
        
        if (currentDate.month > 12)
        {
            currentDate.month = 1;
            IncrementYear();
        }
        else
        {
            DateChanged();
        }
    }
    
    void IncrementYear()
    {
        currentDate.year++;
        DateChanged();
    }
    
    void DateChanged()
    {
        UpdateDateDisplay();
        OnDateChanged?.Invoke(currentDate);
    }
    
    void UpdateDateDisplay()
    {
        if (dateText != null)
        {
            if (useNumericFormat)
            {
                dateText.text = currentDate.ToString(dateFormat);
            }
            else
            {
                dateText.text = currentDate.ToFormattedString(monthNames);
            }
        }
    }
    
    // Public method to set date manually
    public void SetDate(int day, int month, int year)
    {
        currentDate.day = Mathf.Clamp(day, 1, daysPerMonth);
        currentDate.month = Mathf.Clamp(month, 1, 12);
        currentDate.year = Mathf.Max(1, year);
        
        DateChanged();
    }
    
    // Quick set methods
    public void SetDay(int day)
    {
        SetDate(day, currentDate.month, currentDate.year);
    }
    
    public void SetMonth(int month)
    {
        SetDate(currentDate.day, month, currentDate.year);
    }
    
    public void SetYear(int year)
    {
        SetDate(currentDate.day, currentDate.month, year);
    }
    
    // Format control methods
    public void SetNumericFormat(bool useNumeric)
    {
        useNumericFormat = useNumeric;
        UpdateDateDisplay();
    }
    
    public void SetDateFormat(string format)
    {
        dateFormat = format;
        UpdateDateDisplay();
    }
    
    // Get current date in different formats
    public string GetCurrentDateNumeric()
    {
        return currentDate.ToString("short");
    }
    
    public string GetCurrentDateLong()
    {
        return currentDate.ToFormattedString(monthNames);
    }
    
    // Editor button for testing
    [ContextMenu("Test Increment Day")]
    void TestIncrementDay()
    {
        IncrementDay();
    }
    
    [ContextMenu("Print Current Date")]
    void PrintDate()
    {
        Debug.Log("Current date (numeric): " + currentDate.ToString("short"));
        Debug.Log("Current date (long): " + currentDate.ToFormattedString(monthNames));
    }
    
    [ContextMenu("Test Date Formats")]
    void TestFormats()
    {
        Debug.Log("Short: " + currentDate.ToString("short"));
        Debug.Log("US: " + currentDate.ToString("us"));
        Debug.Log("European: " + currentDate.ToString("european"));
        Debug.Log("ISO: " + currentDate.ToString("iso"));
        Debug.Log("Long: " + currentDate.ToFormattedString(monthNames));
    }
}