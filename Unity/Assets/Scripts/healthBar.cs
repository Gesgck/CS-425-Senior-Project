using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class healthBar : MonoBehaviour
{
    [SerializeField] private combatant target;
    [SerializeField] private Image fill;          // Image Type must be "Filled"
    [SerializeField] private TMP_Text valueText;  // optional, "12/20"
    [SerializeField] private TMP_Text statusText; // optional, "Burning 2  Slow 1"
    [SerializeField] private float smoothing = 8f;

    private float goal = 1f;

    void Start()
    {
        if (target == null) target = GetComponentInParent<combatant>();
        if (target == null) return;

        target.onHealthChanged += onHealth;
        target.onStatusChanged += refreshStatus;

        onHealth(target.health, target.maxHP);
        fill.fillAmount = goal; // start at the right value instead of animating from 1
        refreshStatus();
    }

    void OnDestroy()
    {
        if (target == null) return;
        target.onHealthChanged -= onHealth;
        target.onStatusChanged -= refreshStatus;
    }

    void Update()
    {
        if (fill == null) return;
        fill.fillAmount = Mathf.Lerp(fill.fillAmount, goal, 1f - Mathf.Exp(-smoothing * Time.deltaTime));
    }

    private void onHealth(int current, int max)
    {
        goal = max > 0 ? (float)current / max : 0f;
        if (valueText != null) valueText.text = $"{current}/{max}";
    }

    private void refreshStatus()
    {
        if (statusText != null) statusText.text = target.describeStatuses();
    }
}