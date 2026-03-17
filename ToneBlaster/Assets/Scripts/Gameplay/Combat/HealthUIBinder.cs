using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;


public class HealthUIBinder : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private Slider healthSlider;
    [SerializeField] private TMP_Text healthText;

    private void OnEnable()
    {
        if (health != null)
        {
            health.HealthChanged += HandleHealthChanged;
        }

        RefreshUI();
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.HealthChanged -= HandleHealthChanged;
        }
    }

    private void HandleHealthChanged(float current, float max)
    {
        UpdateUI(current, max);
    }

    private void RefreshUI()
    {
        if (health == null)
        {
            return;
        }

        UpdateUI(health.CurrentHealth, health.MaxHealth);
    }

    private void UpdateUI(float current, float max)
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = max;
            healthSlider.value = current;
        }

        if (healthText != null)
        {
            healthText.text = current.ToString("F0") + " / " + max.ToString("F0");
        }
    }
}