using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Card", menuName = "Card/Create new Card")]
public class CardBase : ScriptableObject
{
    [SerializeField] string cardName;
    [SerializeField] Sprite mainSprite;

    [SerializeField] CardType type;
    [SerializeField] int attack;
    [SerializeField] int selfAttack;

    public string CardName {get {return cardName;}}
    public Sprite MainSprite {get {return mainSprite;}}
    public int Attack {get {return attack;}}
    public int SelfAttack {get {return selfAttack;}}
    public CardType Type {get {return type;}}
}

public enum CardType
{
    Emotion,
    Suppression
}