using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using cardScripts;

public abstract class combatant : MonoBehaviour
{
    public string displayName = "Combatant";
    [SerializeField] private int maxHealth = 20;

    [Header("Attributes")]
    public int attack = 4;   
    public int speed = 5;

    public int health { get; private set; }
    public int maxHP => maxHealth;
    public bool isDead => health <= 0;

    public event Action<int, int> onHealthChanged;
    public event Action onStatusChanged;
    public event Action<combatant> onDeath;

    private readonly Dictionary<Card.DamageType, int> statuses = new Dictionary<Card.DamageType, int>();

    protected virtual void Awake()
    {
        health = maxHealth;
    }


    // health
    public void takeDamage(int amount)
    {
        Debug.Log($"{displayName} takeDamage({amount}), health before = {health}");

        if (isDead || amount <= 0) return;
        if (getStacks(Card.DamageType.Shock) > 0) amount = Mathf.CeilToInt(amount * 1.5f); 
        setHealth(health - amount);
    }

    public void heal(int amount)
    {
        if (isDead || amount <= 0) return;
        setHealth(health + amount);
    }

    private void setHealth(int value)
    {
        health = Mathf.Clamp(value, 0, maxHealth);
        onHealthChanged?.Invoke(health, maxHealth);
        if (health <= 0) onDeath?.Invoke(this);
    }

    public int outgoingDamage(int baseDamage)
    {
        if (baseDamage > 0 && getStacks(Card.DamageType.Slow) > 0)
            baseDamage = Mathf.Max(1, baseDamage / 2);
        return baseDamage;
    }

    // status effects
    public static bool isStatus(Card.DamageType t)
    {
        return t == Card.DamageType.Burning || t == Card.DamageType.Poison ||
               t == Card.DamageType.Freeze || t == Card.DamageType.Slow || t == Card.DamageType.Shock;
    }

    public int getStacks(Card.DamageType t)
    {
        return statuses.TryGetValue(t, out int s) ? s : 0;
    }

    public void addStatus(Card.DamageType t, int stacks)
    {
        if (isDead || !isStatus(t) || stacks <= 0) return;
        statuses[t] = getStacks(t) + stacks;
        onStatusChanged?.Invoke();
    }

    private void decay(Card.DamageType t)
    {
        int s = getStacks(t) - 1;
        if (s <= 0) statuses.Remove(t);
        else statuses[t] = s;
        onStatusChanged?.Invoke();
    }

    public string describeStatuses()
    {
        StringBuilder sb = new StringBuilder();
        foreach (var kv in statuses) sb.Append($"{kv.Key} {kv.Value}  ");
        return sb.ToString().TrimEnd();
    }

    // turn management
    public IEnumerator runTurn()
    {
        bool canAct = beginTurn();

        if (!isDead)
        {
            if (canAct) yield return act();
            else yield return new WaitForSeconds(0.6f); // this works if frozen
        }

        endTurn();
    }

    private bool beginTurn()
    {
        // Damage-over-time: deal damage equal to stacks, then lose a stack
        foreach (Card.DamageType t in new[] { Card.DamageType.Burning, Card.DamageType.Poison })
        {
            int s = getStacks(t);
            if (s > 0)
            {
                takeDamage(s);
                decay(t);
            }
        }

        bool frozen = getStacks(Card.DamageType.Freeze) > 0;
        if (frozen) decay(Card.DamageType.Freeze);

        return !isDead && !frozen;
    }

    private void endTurn()
    {
        if (getStacks(Card.DamageType.Slow) > 0) decay(Card.DamageType.Slow);
        if (getStacks(Card.DamageType.Shock) > 0) decay(Card.DamageType.Shock);
    }

    protected abstract IEnumerator act();
}
