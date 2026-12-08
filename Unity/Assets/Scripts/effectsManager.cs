using UnityEngine;
using cardScripts;

public class cardEffects : MonoBehaviour
{
    [SerializeField] private int statusStacks = 2;

    private handManager hand;
    private energyManager energy;
    private playerCombatant player;

    void Start()
    {
        hand = FindAnyObjectByType<handManager>();
        energy = FindAnyObjectByType<energyManager>();
        player = FindAnyObjectByType<playerCombatant>();
        hand.onCardPlayed += resolve;
    }

    void OnDestroy()
    {
        if (hand != null) hand.onCardPlayed -= resolve;
    }

    private void resolve(Card card)
    {
        Debug.Log($"resolve {card.cardName}: type={card.cardType}, dmg={card.cardDmg}");
        switch (card.cardType)
        {
            case Card.CardType.Attack:
                enemyCombatant target = pickTarget();
                if (target == null) return;

                target.takeDamage(player.outgoingDamage(card.cardDmg + player.attack));
                target.addStatus(card.damageType, statusStacks);

                break;

            case Card.CardType.Support:
                switch (card.damageType)
                {
                    case Card.DamageType.Heal:
                        player.heal(card.cardHealth);
                        break;

                    case Card.DamageType.EnergyUp:
                        if (energy != null) energy.gain(card.cardHealth);
                        break;
                }
                break;

            case Card.CardType.Buff:
                player.attack += card.cardDmg; 
                break;
        }
    }
    private enemyCombatant pickTarget()
    {
        foreach (enemyCombatant e in FindObjectsByType<enemyCombatant>(FindObjectsSortMode.None))
            if (!e.isDead) return e;
        return null;
    }
}