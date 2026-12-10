using System.Collections;
using UnityEngine;

public class enemyCombatant : combatant
{
    [SerializeField] private float actDelay = 0.6f;
    private playerCombatant target;

    void Start()
    {
        target = FindAnyObjectByType<playerCombatant>();
        onDeath += _ => gameObject.SetActive(false);
    }

    protected override IEnumerator act()
    {
        yield return new WaitForSeconds(actDelay);

        if (target != null && !target.isDead)
            target.takeDamage(outgoingDamage(attack));

        yield return new WaitForSeconds(actDelay);
    }
}