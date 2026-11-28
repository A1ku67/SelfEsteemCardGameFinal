using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardSlots : MonoBehaviour
{
    [SerializeField] List<Sprite> cards = new List<Card>();

    [SerializeField] Image slot1;
    [SerializeField] Image slot2;
    [SerializeField] Image slot3;
    [SerializeField] Image slot4;
    [SerializeField] Image slot5;

    // Start is called before the first frame update
    void Start()
    {
        slot1.GetComponent<Image>().sprite = cards[Random.Range(0, cards.Count)];
        slot2.GetComponent<Image>().sprite = cards[Random.Range(0, cards.Count)];
        slot3.GetComponent<Image>().sprite = cards[Random.Range(0, cards.Count)];
        slot4.GetComponent<Image>().sprite = cards[Random.Range(0, cards.Count)];
        slot5.GetComponent<Image>().sprite = cards[Random.Range(0, cards.Count)];
    }
}