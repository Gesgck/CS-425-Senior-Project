using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using cardScripts;

public class testCombatant : combatant
{
    public int actCount;

    protected override IEnumerator act()
    {
        actCount++;
        yield return null;
    }
}

public class combatSystemTests
{
    private readonly List<GameObject> created = new List<GameObject>();

    [TearDown]
    public void teardown()
    {
        foreach (GameObject obj in created)
        {
            if (obj != null) Object.DestroyImmediate(obj);
        }
        created.Clear();
    }

    private T make<T>(string name = "unit", int hp = 20, int speed = 5, int attack = 4)
        where T : combatant
    {
        GameObject go = new GameObject(name);
        go.SetActive(false); // Awake waits until the private fields are set
        created.Add(go);

        T c = go.AddComponent<T>();
        setField(typeof(combatant), c, "maxHealth", hp);
        if (c is enemyCombatant) setField(typeof(enemyCombatant), c, "actDelay", 0f);

        c.displayName = name;
        c.speed = speed;
        c.attack = attack;

        go.SetActive(true);
        return c;
    }

    private turnManager makeTurnManager()
    {
        GameObject go = new GameObject("turns");
        created.Add(go);
        turnManager tm = go.AddComponent<turnManager>();
        setField(typeof(turnManager), tm, "loadSceneOnEnd", false);
        return tm;
    }

    private static void setField(System.Type type, object obj, string fieldName, object value)
    {
        FieldInfo field = type.GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
        if (field == null) throw new System.Exception($"Field {fieldName} not found in {type}");
        field.SetValue(obj, value);
    }

    // test time

    [Test]
    public void startingHealthIsMax()
    {
        var player = make<playerCombatant>("player", 30);
        var enemy = make<enemyCombatant>("enemy", 15);

        Assert.AreEqual(30, player.health);
        Assert.AreEqual(15, enemy.health);
    }

    [Test]
    public void takeDamageReducesHealth()
    {
        var player = make<playerCombatant>("player", 30);
        player.takeDamage(10);
        Assert.AreEqual(20, player.health);
    }

    [Test]
    public void takeDamageIgnoresNonPositiveIntegersAndZero() {
        var player = make<playerCombatant>("player", 30);
        player.takeDamage(0);
        Assert.AreEqual(30, player.health);
        player.takeDamage(-5);
        Assert.AreEqual(30, player.health);
    }

    [Test]
    public void healRestoresUpToMaxHealth()
    {
        var player = make<playerCombatant>("player", 30);
        player.takeDamage(10);
        player.heal(5);
        Assert.AreEqual(25, player.health);

        player.heal(10);
        Assert.AreEqual(30, player.health);
    }

    [Test]
    public void healIgnoresNonPositiveIntegersAndZero() {
        var player = make<playerCombatant>("player", 30);
        player.takeDamage(10);
        player.heal(0);
        Assert.AreEqual(20, player.health);
        player.heal(-5);
        Assert.AreEqual(20, player.health);
    }

    [Test]
    public void healDoesNotReviveDeadCombatant()
    {
        var player = make<playerCombatant>("player", 30);
        player.takeDamage(30);
        Assert.IsTrue(player.isDead);

        player.heal(10);
        Assert.AreEqual(0, player.health);
    }

    [Test]
    public void takeDamageKillsCombatant()
    {
        var player = make<playerCombatant>("player", 30);
        player.takeDamage(30);
        Assert.IsTrue(player.isDead);
    }

    // modifiers and DOT effects
    [Test]
    public void shockIncreasesDamageTaken()
    {
        var player = make<playerCombatant>("player", 30);
        player.addStatus(Card.DamageType.Shock, 1);
        player.takeDamage(10);
        Assert.AreEqual(15, player.health); // 10 * 1.5 = 15
    }

    [Test]
    public void slowHalvesOutgoingDamage()
    {
        var player = make<playerCombatant>("player", 30);
        player.addStatus(Card.DamageType.Slow, 1);
        int damage = player.outgoingDamage(10);
        Assert.AreEqual(5, damage);
    }

    [Test]
    public void slowDoesNotReduceDamageBelowOne()
    {
        var player = make<playerCombatant>("player", 30);
        player.addStatus(Card.DamageType.Slow, 1);
        int damage = player.outgoingDamage(1);
        Assert.AreEqual(1, damage);
    }

    [Test]
    public void addStatusIncreasesStacks()
    {
        var player = make<playerCombatant>("player", 30);
        player.addStatus(Card.DamageType.Burning, 2);
        Assert.AreEqual(2, player.getStacks(Card.DamageType.Burning));

        player.addStatus(Card.DamageType.Burning, 3);
        Assert.AreEqual(5, player.getStacks(Card.DamageType.Burning));
    }

    [Test]
    public void addStatusDoesNotAffectNonStatusTypes()
    {
        var player = make<playerCombatant>("player", 30);
        player.addStatus(Card.DamageType.Heal, 2);
        Assert.AreEqual(0, player.getStacks(Card.DamageType.Heal));
    }

    [Test]
    public void addStatusDoesNotAffectDeadCombatants()
    {
        var player = make<playerCombatant>("player", 30);
        player.takeDamage(30);
        Assert.IsTrue(player.isDead);

        player.addStatus(Card.DamageType.Burning, 2);
        Assert.AreEqual(0, player.getStacks(Card.DamageType.Burning));
    }

    [Test]
    public void decayReducesStacks()
    {
        var player = make<playerCombatant>("player", 30);
        player.addStatus(Card.DamageType.Burning, 3);
        Assert.AreEqual(3, player.getStacks(Card.DamageType.Burning));

        // decay is private, so we use reflection to call it
        MethodInfo decayMethod = typeof(combatant).GetMethod("decay", BindingFlags.NonPublic | BindingFlags.Instance);
        decayMethod.Invoke(player, new object[] { Card.DamageType.Burning });
        Assert.AreEqual(2, player.getStacks(Card.DamageType.Burning));

        decayMethod.Invoke(player, new object[] { Card.DamageType.Burning });
        Assert.AreEqual(1, player.getStacks(Card.DamageType.Burning));

        decayMethod.Invoke(player, new object[] { Card.DamageType.Burning });
        Assert.AreEqual(0, player.getStacks(Card.DamageType.Burning));
    }


    // DOT effects during turns

    [UnityTest]
    public IEnumerator burningDealsDamageAndDecays()
    {
        var c = make<testCombatant>();
        c.addStatus(Card.DamageType.Burning, 2);

        yield return c.StartCoroutine(c.runTurn());
        Assert.AreEqual(18, c.health);
        Assert.AreEqual(1, c.getStacks(Card.DamageType.Burning));

        yield return c.StartCoroutine(c.runTurn());
        Assert.AreEqual(17, c.health);
        Assert.AreEqual(0, c.getStacks(Card.DamageType.Burning));

        yield return c.StartCoroutine(c.runTurn());
        Assert.AreEqual(17, c.health);
    }

    [UnityTest]
    public IEnumerator poisonDealsDamageAndDecays()
    {
        var c = make<testCombatant>();
        c.addStatus(Card.DamageType.Poison, 3);

        yield return c.StartCoroutine(c.runTurn());
        Assert.AreEqual(17, c.health);
        Assert.AreEqual(2, c.getStacks(Card.DamageType.Poison));

        yield return c.StartCoroutine(c.runTurn());
        Assert.AreEqual(15, c.health);
        Assert.AreEqual(1, c.getStacks(Card.DamageType.Poison));

        yield return c.StartCoroutine(c.runTurn());
        Assert.AreEqual(14, c.health);
        Assert.AreEqual(0, c.getStacks(Card.DamageType.Poison));

        yield return c.StartCoroutine(c.runTurn());
        Assert.AreEqual(14, c.health);
    }

    [UnityTest]
    public IEnumerator freezePreventsActingForOneTurn()
    {
        var c = make<testCombatant>();
        c.addStatus(Card.DamageType.Freeze, 1);

        yield return c.StartCoroutine(c.runTurn());
        Assert.AreEqual(0, c.actCount);
        Assert.AreEqual(0, c.getStacks(Card.DamageType.Freeze));

        yield return c.StartCoroutine(c.runTurn());
        Assert.AreEqual(1, c.actCount);
    }

    [UnityTest]
    public IEnumerator statusEffectDamageThatKillsSkipsTurn()
    {
        var c = make<testCombatant>();
        c.addStatus(Card.DamageType.Burning, 20);

        yield return c.StartCoroutine(c.runTurn());
        Assert.IsTrue(c.isDead);
        Assert.AreEqual(0, c.actCount);
    }

    [UnityTest]
    public IEnumerator statusEffectDamageThatKillsSkipsTurnEvenIfFrozen()
    {
        var c = make<testCombatant>();
        c.addStatus(Card.DamageType.Burning, 20);
        c.addStatus(Card.DamageType.Freeze, 1);

        yield return c.StartCoroutine(c.runTurn());
        Assert.IsTrue(c.isDead);
        Assert.AreEqual(0, c.actCount);
    }

    [UnityTest]
    public IEnumerator deadCombatantDoesNotTakeTurns()
    {
        var c = make<testCombatant>();
        c.takeDamage(20);
        Assert.IsTrue(c.isDead);

        yield return c.StartCoroutine(c.runTurn());
        Assert.AreEqual(0, c.actCount);
    }

    [UnityTest]
    public IEnumerator deadCombatantDoesNotTakeTurnsEvenIfFrozen()
    {
        var c = make<testCombatant>();
        c.takeDamage(20);
        Assert.IsTrue(c.isDead);
        c.addStatus(Card.DamageType.Freeze, 1);

        yield return c.StartCoroutine(c.runTurn());
        Assert.AreEqual(0, c.actCount);
    }

    // turn order

    [UnityTest, Timeout(10000)] 
    public IEnumerator fasterCombatantActsBeforeSlowerCombatant()
    {
        turnManager tm = makeTurnManager();
        var slow = make<enemyCombatant>("slowEnemy", speed: 3);
        var player = make<playerCombatant>("player", speed: 10);
        var fast = make<enemyCombatant>("fastEnemy", speed: 7);

        yield return new WaitUntil(() => tm.turnOrder.Count == 3);

        CollectionAssert.AreEqual(new combatant[] { player, fast, slow }, tm.turnOrder);
    }

    [UnityTest, Timeout(10000)]
    public IEnumerator deadCombatantIsSkipped_roundContinues()
    {
        turnManager tm = makeTurnManager();
        var slow = make<enemyCombatant>("slowEnemy", speed: 3);
        var fast = make<enemyCombatant>("fastEnemy", speed: 7);
        var player = make<playerCombatant>("player", speed: 10);

        yield return new WaitUntil(() => player.isActing);

        fast.takeDamage(20);
        Assert.IsTrue(fast.isDead);
        Assert.IsFalse(tm.roundOver);
        Assert.AreEqual(3, tm.turnOrder.Count);

        player.requestEndTurn();
        yield return new WaitUntil(() => tm.current == slow);

        Assert.AreEqual(2, tm.turnNumber);
    }

    [UnityTest, Timeout(10000)]
    public IEnumerator fastestCombatantTakesTheFirstTurn()
    {
        turnManager tm = makeTurnManager();
        var slow = make<enemyCombatant>("slowEnemy", speed: 3);
        var player = make<playerCombatant>("player", speed: 10);
        var fast = make<enemyCombatant>("fastEnemy", speed: 7);

        yield return new WaitUntil(() => tm.turnOrder.Count == 3);

        Assert.AreEqual(player, tm.current);
    }

    [UnityTest, Timeout(10000)]
    public IEnumerator turnsAlternateAndEnemyAttacksOnItsTurn()
    {
        turnManager tm = makeTurnManager();
        var enemy = make<enemyCombatant>("enemy", speed: 5, attack: 4);
        var player = make<playerCombatant>("player", speed: 10);

        yield return new WaitUntil(() => player.isActing);
        Assert.AreSame(player, tm.current);

        player.requestEndTurn(); 

        yield return new WaitUntil(() => tm.turnNumber == 3 && player.isActing);

        Assert.AreEqual(16, player.health);
        Assert.IsFalse(tm.roundOver);
    }

    [UnityTest, Timeout(10000)]
    public IEnumerator roundEndsWhenAllEnemiesAreDead()
    {
        turnManager tm = makeTurnManager();
        var enemy1 = make<enemyCombatant>("enemy1", speed: 5);
        var enemy2 = make<enemyCombatant>("enemy2", speed: 5);
        var player = make<playerCombatant>("player", speed: 10);

        yield return new WaitUntil(() => player.isActing);
        Assert.IsFalse(tm.roundOver);

        enemy1.takeDamage(20);
        Assert.IsTrue(enemy1.isDead);
        Assert.IsFalse(tm.roundOver);

        enemy2.takeDamage(20);
        Assert.IsTrue(tm.roundOver);
    }
}