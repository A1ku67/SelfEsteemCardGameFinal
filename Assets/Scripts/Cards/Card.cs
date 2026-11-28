using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{
    [SerializeField] CardBase _base;

    public GameObject obj_Card;
    [SerializeField] bool isPlayerCard;
    [SerializeField] Text attackText;
    [SerializeField] Text selfAttackText;

    public CardBase Base {get {return _base;}}
}
