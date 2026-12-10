using System;
using UnityEngine;
using TMPro;

public class energyManager : MonoBehaviour
{
    [SerializeField] private int maxEnergy = 6;
    [SerializeField] private TMP_Text energyText;   

    public int currentEnergy { get; private set; }
    public int MaxEnergy => maxEnergy;

    public event Action<int, int> onEnergyChanged;

    void Start()
    {
        refill();
    }

    public bool canAfford(int cost)
    {
        return currentEnergy >= cost;
    }

    public bool spend(int cost)
    {
        if (!canAfford(cost)) return false;
        currentEnergy -= cost;
        notifyChanged();
        return true;
    }

    public void refill()
    {
        currentEnergy = maxEnergy;
        notifyChanged();
    }

    private void notifyChanged()
    {
        if (energyText != null) energyText.text = $"{currentEnergy}/{maxEnergy}";
        onEnergyChanged?.Invoke(currentEnergy, maxEnergy);
    }
    
    public void gain(int amount)
    {
        currentEnergy = Mathf.Min(currentEnergy + amount, maxEnergy);
        notifyChanged();
    }
}