using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class turnManager : MonoBehaviour
{
    [SerializeField] private TMP_Text turnText;
    public List<combatant> turnOrder = new List<combatant>(); 

    public combatant current { get; private set; }
    public int turnNumber { get; private set; } 
    public bool roundOver { get; private set; }

    public event Action<combatant> onTurnStarted;
    public event Action<combatant> onTurnEnded;
    public event Action<bool> onRoundEnded;
    [SerializeField] private float endDelay = 3f;
    [SerializeField] private bool loadSceneOnEnd = true;

    IEnumerator Start()
    {
        yield return null;

        turnOrder = FindObjectsByType<combatant>(FindObjectsSortMode.InstanceID)
            .OrderByDescending(c => c.speed)
            .ToList();

        foreach (combatant c in turnOrder) c.onDeath += _ => checkRoundOver();

        yield return roundLoop();
    }

    private IEnumerator roundLoop()
    {
        turnNumber = 0;

        while (!roundOver)
        {
            foreach (combatant c in turnOrder.ToList())
            {
                if (roundOver) yield break;
                if (c == null || c.isDead) continue;

                turnNumber++;
                current = c;
                setText($"Turn {turnNumber}: {c.displayName}");
                onTurnStarted?.Invoke(c);

                yield return c.runTurn();

                onTurnEnded?.Invoke(c);
                if (roundOver) yield break;
            }

            yield return null;
        }
    }

    private void checkRoundOver()
    {
        if (roundOver) return;

        bool playerDead = turnOrder.OfType<playerCombatant>().All(p => p.isDead);
        bool enemiesDead = turnOrder.OfType<enemyCombatant>().All(e => e.isDead);
        if (!playerDead && !enemiesDead) return;

        roundOver = true;
        bool won = !playerDead;
        setText(won ? "Victory!" : "Defeat");
        onRoundEnded?.Invoke(won);
<<<<<<< Updated upstream:Unity/Assets/Scripts/turnManager.cs
        StartCoroutine(WaitAndRun());
        if (won) SceneManager.LoadScene(GameManager.Instance.previousSceneName);
        else SceneManager.LoadScene("MapScene");
        
=======

        if (loadSceneOnEnd) StartCoroutine(endRound(won));
    }

    private IEnumerator endRound(bool won)
    {
        yield return new WaitForSeconds(endDelay);

        if (won && GameManager.Instance != null)
            SceneManager.LoadScene(GameManager.Instance.previousSceneName);
        else
            SceneManager.LoadScene("Menu");
>>>>>>> Stashed changes:Unity/Assets/Scripts/Combat Scripts/turnManager.cs
    }

    private void setText(string s)
    {
        if (turnText != null) turnText.text = s;
    }
}