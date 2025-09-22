using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Time Settings")]
    public float dayDuration = 600f; // 10 minutes in seconds
    public float nightDuration = 300f; // 5 minutes in seconds
    public float currentTime = 0f; // Current time in seconds
    
    [Header("Light Settings")]
    public Light directionalLight;
    public Gradient lightColor;
    public AnimationCurve lightIntensity;
    
    [Header("References")]
    public CalendarSystem calendar;
    
    private bool isDay = true;
    private float cycleProgress = 0f;
    private bool calendarWarningShown = false; // Track if warning was already shown
    
    void Start()
    {
        // If no directional light is assigned, try to find one
        if (directionalLight == null)
        {
            directionalLight = FindAnyObjectByType<Light>();
            if (directionalLight == null)
            {
                Debug.LogError("No directional light found in scene!");
                enabled = false;
                return;
            }
            
            if (directionalLight.type != LightType.Directional)
            {
                Debug.LogError("Found light is not directional! Please assign a directional light.");
                directionalLight = null;
                enabled = false;
                return;
            }
        }
        
        // Try to find calendar if not assigned
        if (calendar == null)
        {
            calendar = FindAnyObjectByType<CalendarSystem>();
            if (calendar == null)
            {
                Debug.LogWarning("CalendarSystem not found in scene. Day counter will not update.");
                calendarWarningShown = true;
            }
            else
            {
                Debug.Log("CalendarSystem found and assigned automatically.");
            }
        }
        
        // Initialize with default values if not set
        if (lightColor == null || lightColor.alphaKeys.Length == 0)
        {
            SetupDefaultGradient();
        }
        
        if (lightIntensity == null || lightIntensity.length == 0)
        {
            SetupDefaultIntensityCurve();
        }
        
        // Validate durations to prevent division by zero
        if (dayDuration <= 0f || nightDuration <= 0f)
        {
            Debug.LogError("Day and night durations must be greater than zero!");
            dayDuration = Mathf.Max(0.1f, dayDuration);
            nightDuration = Mathf.Max(0.1f, nightDuration);
        }
    }
    
    void Update()
    {
        // Update time
        float cycleDuration = isDay ? dayDuration : nightDuration;
        currentTime += Time.deltaTime;
        
        cycleProgress = Mathf.Clamp01(currentTime / Mathf.Max(cycleDuration, Mathf.Epsilon));
        
        // Check if cycle should change
        if (currentTime >= cycleDuration)
        {
            currentTime = 0f;
            isDay = !isDay;
            
            // If we're transitioning to a new day, update the calendar
            if (isDay)
            {
                if (calendar != null)
                {
                    calendar.IncrementDay();
                }
                else if (!calendarWarningShown)
                {
                    Debug.LogWarning("Calendar reference is missing! Day counter won't update.");
                    calendarWarningShown = true; // Only show warning once
                }
            }
        }
        
        // Update lighting
        UpdateLighting();
    }
    
    void UpdateLighting()
    {
        if (directionalLight == null) return;
        
        // Calculate angle based on time of day
        float angle;
        if (isDay)
        {
            // Day: 0° to 180° (sunrise to sunset)
            angle = Mathf.Lerp(0, 180, cycleProgress);
        }
        else
        {
            // Night: 180° to 360° (sunset to sunrise)
            angle = Mathf.Lerp(180, 360, cycleProgress);
        }
        
        // Apply rotation to directional light
        directionalLight.transform.rotation = Quaternion.Euler(angle, -30f, 0f);
        
        // Update light color and intensity
        if (lightColor != null)
        {
            directionalLight.color = lightColor.Evaluate(cycleProgress);
        }
        
        if (lightIntensity != null)
        {
            directionalLight.intensity = lightIntensity.Evaluate(cycleProgress);
        }
    }
    
    void SetupDefaultGradient()
    {
        // Create a default gradient for day/night cycle
        lightColor = new Gradient();
        
        GradientColorKey[] colorKeys = new GradientColorKey[5];
        colorKeys[0] = new GradientColorKey(new Color(0.5f, 0.5f, 0.6f), 0.0f); // Night
        colorKeys[1] = new GradientColorKey(new Color(1.0f, 0.6f, 0.4f), 0.25f); // Sunrise
        colorKeys[2] = new GradientColorKey(Color.white, 0.5f); // Noon
        colorKeys[3] = new GradientColorKey(new Color(1.0f, 0.6f, 0.4f), 0.75f); // Sunset
        colorKeys[4] = new GradientColorKey(new Color(0.5f, 0.5f, 0.6f), 1.0f); // Night
        
        GradientAlphaKey[] alphaKeys = new GradientAlphaKey[2];
        alphaKeys[0] = new GradientAlphaKey(1f, 0f);
        alphaKeys[1] = new GradientAlphaKey(1f, 1f);
        
        lightColor.SetKeys(colorKeys, alphaKeys);
    }
    
    void SetupDefaultIntensityCurve()
    {
        // Setup default intensity curve
        lightIntensity = new AnimationCurve();
        lightIntensity.AddKey(new Keyframe(0.0f, 0.1f));   // Night
        lightIntensity.AddKey(new Keyframe(0.25f, 0.5f));  // Sunrise
        lightIntensity.AddKey(new Keyframe(0.5f, 1.0f));   // Noon
        lightIntensity.AddKey(new Keyframe(0.75f, 0.5f));  // Sunset
        lightIntensity.AddKey(new Keyframe(1.0f, 0.1f));   // Night
        
        // Smooth the curve for better transitions
        for (int i = 0; i < lightIntensity.length; i++)
        {
            lightIntensity.SmoothTangents(i, 0f);
        }
    }
    
    // Public methods to get current time information
    public string GetTimeOfDay()
    {
        return isDay ? "Day" : "Night";
    }
    
    public float GetCycleProgress()
    {
        return cycleProgress;
    }
    
    public bool IsDaytime()
    {
        return isDay;
    }
    
    // Added utility method to get current cycle duration
    public float GetCurrentCycleDuration()
    {
        return isDay ? dayDuration : nightDuration;
    }
    
    // Added method to get time remaining in current cycle
    public float GetTimeRemaining()
    {
        float cycleDuration = GetCurrentCycleDuration();
        return Mathf.Max(0f, cycleDuration - currentTime);
    }
}