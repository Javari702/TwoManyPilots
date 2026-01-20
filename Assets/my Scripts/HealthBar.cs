using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Slider healthslider;
    public Gradient gradient;
    public Image fill;

    public void setHealth(int health)
    {
        healthslider.value = health;

        fill.color = gradient.Evaluate(healthslider.normalizedValue);   
    }

    public void setMaxHealth(int health)
    {
        healthslider.maxValue = health;
        healthslider.value = health;

        fill.color = gradient.Evaluate(1f);
    }
}
