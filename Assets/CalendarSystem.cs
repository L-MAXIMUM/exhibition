using System;
using UnityEngine;

[System.Serializable]
public class Date
{
    public int day;
    public int month;
    public int year;
    
    public Date(int day, int month, int year)
    {
        this.day = day;
        this.month = month;
        this.year = year;
    }
    
    public override string ToString()
    {
        return string.Format("Day {0}, Month {1}, Year {2}", day, month, year);
    }
}

public class CalendarSystem : MonoBehaviour
{
    [Header("Calendar Settings")]
    public Date currentDate = new Date(1, 1, 1);
    public int daysPerMonth = 30;
    
    // Events - Removed Header attribute since it can't be used on static events
    public static event Action<Date> OnDayChanged;
    public static event Action<Date> OnMonthChanged;
    public static event Action<Date> OnYearChanged;
    
    void Start()
    {
        // Initialize if needed
    }
    
    public void IncrementDay()
    {
        currentDate.day++;
        
        // Check if month needs to increment
        if (currentDate.day > daysPerMonth)
        {
            currentDate.day = 1;
            IncrementMonth();
        }
        else
        {
            // Notify subscribers that day has changed
            OnDayChanged?.Invoke(currentDate);
        }
    }
    
    void IncrementMonth()
    {
        currentDate.month++;
        
        // Check if year needs to increment
        if (currentDate.month > 12)
        {
            currentDate.month = 1;
            IncrementYear();
        }
        else
        {
            // Notify subscribers that month has changed
            OnMonthChanged?.Invoke(currentDate);
        }
        
        // Also notify about day change (since we reset day to 1)
        OnDayChanged?.Invoke(currentDate);
    }
    
    void IncrementYear()
    {
        currentDate.year++;
        
        // Notify subscribers that year has changed
        OnYearChanged?.Invoke(currentDate);
    }
    
    public string GetDateString()
    {
        return currentDate.ToString();
    }
    
    // For debugging or UI display
    public void PrintDate()
    {
        Debug.Log("Current date: " + GetDateString());
    }
}