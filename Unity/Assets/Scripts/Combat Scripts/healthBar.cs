using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class healthBar : MonoBehaviour
{
    [SerializeField] private combatant target;
    [SerializeField] private Image fill;          
    [SerializeField] private TMP_Text valueText;  
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private float smoothing = 8f;

    private float goal = 1f;

    void Start()
    {
        if (target == null) target = GetComponentInParent<combatant>();
        if (target == null) return;

        target.onHealthChanged += onHealth;
        target.onStatusChanged += refreshStatus;

        onHealth(target.health, target.maxHP);
        fill.fillAmount = goal; 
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