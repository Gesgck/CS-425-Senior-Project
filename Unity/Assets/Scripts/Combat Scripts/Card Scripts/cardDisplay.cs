using System.Collections.Generic;
using UnityEngine;
using cardScripts;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public struct CardTypeSprite
{
    public Card.CardType cardType;
    public Sprite sprite;
}

[System.Serializable]
public struct DamageTypeIcon
{
    public Card.DamageType damageType;
    public GameObject icon;
}

public class cardDisplay : MonoBehaviour
{
    public Card cardData;

    public Image cardImage;  
    public TMP_Text cardName;
    public TMP_Text cost;
    public TMP_Text damage;
    public Image type;   

    [Header("Sprites")]
    public List<CardTypeSprite> cardTypeSprites = new List<CardTypeSprite>();
    public List<DamageTypeIcon> damageTypeIcons = new List<DamageTypeIcon>();

    private Dictionary<Card.CardType, Sprite> cardTypeLookup;
    private Dictionary<Card.DamageType, Sprite> damageTypeLookup;

    void Awake()
    {
        cardTypeLookup = new Dictionary<Card.CardType, Sprite>();
        foreach (CardTypeSprite entry in cardTypeSprites)
            cardTypeLookup[entry.cardType] = entry.sprite;
    }

    void Start()
    {
        updateCardDisplay();
    }

    void updateCardDisplay()
    {
        cardName.text = cardData.cardName;
        cost.text = cardData.cardCost.ToString();
        damage.text = cardData.cardDmg.ToString();

        if (cardImage != null && cardTypeLookup.TryGetValue(cardData.cardType, out Sprite frame) && frame != null)
            cardImage.sprite = frame;

        foreach (DamageTypeIcon entry in damageTypeIcons)
        {
            if (entry.icon != null)
                entry.icon.SetActive(entry.damageType == cardData.damageType);
        }
    }
}