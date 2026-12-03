using System;
using UnityEngine;
using TMPro;

public class energyManager : MonoBehaviour
{
    [SerializeField] private int maxEnergy = 6;
    [SerializeField] private TMP_Text energyText;   // optional on-screen display

    public int currentEnergy { get; private set; }
    public int MaxEnergy => maxEnergy;

    // (current, max): UI or card visuals can subscribe to this later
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

    // Hook this to an End Turn button (or your turn system later)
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