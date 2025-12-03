using UnityEngine;
using TMPro;
using System.Text;
using Unity.VisualScripting;

/// <summary>
/// Utility + optional MonoBehaviour wrapper to generate text-based progress bars.
/// Provides a reusable static method `GenerateTextBar(...)` and an instance
/// `UpdateTextBar(...)` that writes the generated string to a serialized
/// `TextMeshProUGUI` target.
/// </summary>
public class B_UI_TextBasedBar : MonoBehaviour
{
    [Header("Target (optional)")]
    [Tooltip("Optional TextMeshProUGUI to update when calling UpdateTextBar")]
    [SerializeField] protected TextMeshProUGUI targetTMP;

    [Header("Default Bar Settings")]
    [SerializeField] protected int barLength = 100;
    [SerializeField] protected string filledCharacter = "█";
    [SerializeField] protected string emptyCharacter = "░";
    [SerializeField] protected string prefix = "[";
    [SerializeField] protected string suffix = "] ";
    [SerializeField] protected bool showPercentage = true;

    [Header("Values")]
    [Tooltip("Current value used to generate the bar (editable in inspector)")]
    [SerializeField] protected float currentValue = 0f;
    [Tooltip("Maximum value corresponding to 100% (editable in inspector)")]
    [SerializeField] protected float maxValue = 100f;

    /// <summary>
    /// Generate a text-based bar string given generic numeric values.
    /// Parameters are intentionally generic: currentValue, maxValue, barLength, filled/empty chars, and optional prefix/suffix.
    /// Returns a string like: "[█████░░░░] 50%"
    /// </summary>
    /// <param name="currentValue">Current (progress) value.</param>
    /// <param name="maxValue">Maximum value corresponding to 100%.</param>
    /// <param name="barLength">Number of characters in the bar portion.</param>
    /// <param name="filledChar">Character used for the filled portion.</param>
    /// <param name="emptyChar">Character used for the empty portion.</param>
    /// <param name="prefix">String placed before the bar (can be null).</param>
    /// <param name="suffix">String placed after the bar (can be null).</param>
    /// <param name="showPercentage">Whether to append the numeric percentage text.</param>
    
    protected virtual void OnEnable()
    {
        
    }

    protected virtual void OnDisable()
    {
        
    }

    protected virtual void Start()
    {
        // Ensure we have a TextMeshProUGUI target; try to auto-find one if not assigned.
        EnsureTargetTMP();
    }

    /// <summary>
    /// If `targetTMP` is null, try to find a `TextMeshProUGUI` on this GameObject
    /// or its children. If still not found, log a warning so the user can assign one.
    /// </summary>
    protected void EnsureTargetTMP()
    {
        if (targetTMP != null)
            return;

        // Try on this GameObject first, then in children.
        targetTMP = this.gameObject.GetComponent<TextMeshProUGUI>();

        if (targetTMP == null)
            targetTMP = GetComponentInChildren<TextMeshProUGUI>(includeInactive: true);

        if (targetTMP == null)
        {
            Debug.LogWarning($"{nameof(B_UI_TextBasedBar)} on '{{gameObject.name}}' has no `targetTMP` assigned and none was found via GetComponent(s). Assign a TextMeshProUGUI to avoid missing UI updates.", this);
        }
    }

    protected virtual void Update()
    {
        UpdateTextBar(currentValue, maxValue);
    }

    protected virtual string GenerateTextBar(float currentValue, float maxValue, int barLength = 100, char filledChar = '█', char emptyChar = '░', string prefix = "[", string suffix = "] ", bool showPercentage = true)
    {
        float percent = (maxValue > 0f) ? Mathf.Clamp01(currentValue / maxValue) : 0f;
        int filled = Mathf.RoundToInt(percent * barLength);
        int empty = Mathf.Max(0, barLength - filled);

        var sb = new StringBuilder();
        if (!string.IsNullOrEmpty(prefix)) sb.Append(prefix);

        for (int i = 0; i < filled; i++) sb.Append(filledChar);
        for (int i = 0; i < empty; i++) sb.Append(emptyChar);

        if (!string.IsNullOrEmpty(suffix)) sb.Append(suffix);

        if (showPercentage)
        {
            int percentInt = Mathf.RoundToInt(percent * 100f);
            sb.Append(percentInt);
            sb.Append('%');
        }

        return sb.ToString();
    }

    /// <summary>
    /// Update the serialized `targetTMP` with a generated bar string using the component's settings.
    /// Safe to call at runtime; does nothing if `targetTMP` is null.
    /// </summary>
    /// <param name="currentValue">Current value (e.g., health, progress).</param>
    /// <param name="maxValue">Maximum value corresponding to 100%.</param>
    protected virtual void UpdateTextBar(float currentValue, float maxValue)
    {
        // if (targetTMP == null)
        //     return;

        // char f = (!string.IsNullOrEmpty(filledCharacter)) ? filledCharacter[0] : '#';
        // char e = (!string.IsNullOrEmpty(emptyCharacter)) ? emptyCharacter[0] : '-';

        // targetTMP.text = GenerateTextBar(currentValue, maxValue, barLength, f, e, prefix, suffix, showPercentage);

        if (targetTMP != null)
        {
            int barLength = 10;
            float percent = (maxValue > 0f) ? Mathf.Clamp01(currentValue / maxValue) : 0f;
            int filled = (percent > 0f) ? Mathf.CeilToInt(percent * barLength) : 0;
            filled = Mathf.Clamp(filled, 0, barLength);
            int empty = barLength - filled;
            string bar = "[" + new string('█', filled) + new string('░', empty) + "] ";
            int percentInt = Mathf.RoundToInt(percent * 100f);
            targetTMP.text = bar + percentInt.ToString() + "%";
        }
    }

    /// <summary>
    /// Convenience overload: generate the bar string without needing a component instance.
    /// </summary>
    protected virtual string GetBarString(float currentValue, float maxValue)
    {
        char f = (!string.IsNullOrEmpty(filledCharacter)) ? filledCharacter[0] : '#';
        char e = (!string.IsNullOrEmpty(emptyCharacter)) ? emptyCharacter[0] : '-';
        return GenerateTextBar(currentValue, maxValue, barLength, f, e, prefix, suffix, showPercentage);
    }

    /// <summary>
    /// Public: set the current value and refresh the displayed bar immediately.
    /// </summary>
    public void SetCurrentValue(float value)
    {
        currentValue = value;
        if (targetTMP != null)
            UpdateTextBar(currentValue, maxValue);
    }

    /// <summary>
    /// Public: set the maximum value and refresh the displayed bar immediately.
    /// </summary>
    public void SetMaxValue(float value)
    {
        maxValue = value;
        if (targetTMP != null)
            UpdateTextBar(currentValue, maxValue);
    }

    /// <summary>
    /// Public: refresh the displayed bar using the serialized `currentValue` and `maxValue`.
    /// </summary>
    public void RefreshBar()
    {
        if (targetTMP == null)
            return;

        UpdateTextBar(currentValue, maxValue);
    }
}
