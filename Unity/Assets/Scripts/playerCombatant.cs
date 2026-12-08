using System.Collections;
using UnityEngine;
using cardScripts;

public class playerCombatant : combatant
{
    [Header("Turn settings")]
    [SerializeField] private int handSize = 5;
    [SerializeField] private handManager hand;
    [SerializeField] private deckManager deck;
    [SerializeField] private energyManager energy;
    [SerializeField] private bool endTurnOnPlay = true;

    [Header("Turn rules")]
    [SerializeField] private int cardsPerTurn = 1;
    [SerializeField] private int maxHandSize = 7;
    [SerializeField] private bool refillEnergyEachTurn = false;
    [SerializeField] private int energyPerTurn = 1;      // used when not refilling
    [SerializeField] private bool discardHandAtEnd = false;
    private turnManager turns;

    protected override void Awake()
    {
        base.Awake();
        if (hand == null) hand = FindAnyObjectByType<handManager>();
        if (deck == null) deck = FindAnyObjectByType<deckManager>();
        if (energy == null) energy = FindAnyObjectByType<energyManager>();
        turns = FindAnyObjectByType<turnManager>();
    }

    void Start()
    {
        if (hand != null) hand.onCardPlayed += handleCardPlayed;
    }

    void OnDestroy()
    {
        if (hand != null) hand.onCardPlayed -= handleCardPlayed;
    }

    private void handleCardPlayed(Card playedCard)
    {
        if (endTurnOnPlay) requestEndTurn();
    }
    public bool isActing { get; private set; }
    private bool endRequested;

    protected override IEnumerator act()
    {
        if (energy != null)
        {
            if (refillEnergyEachTurn) energy.refill();
            else energy.gain(energyPerTurn);
        }

        // No draw here: cards are drawn when one is played (see deckManager)

        // Nothing to play: skip the turn
        if (hand != null && hand.hand.Count == 0) yield break;

        endRequested = false;
        isActing = true;

        while (!endRequested && !isDead && !(turns != null && turns.roundOver))
            yield return null;

        isActing = false;
        if (discardHandAtEnd && hand != null) hand.discardHand();
    }

    public void requestEndTurn()
    {
        if (isActing) endRequested = true;
    }
}