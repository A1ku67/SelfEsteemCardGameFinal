using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Deck : MonoBehaviour
{
    [SerializeField] Sprite[] cards;
    //[SerializeField] Sprite card1;
    //[SerializeField] Sprite card2;
    //[SerializeField] Sprite card3;
    //[SerializeField] Sprite card4;
    //[SerializeField] Sprite card5;

    [SerializeField] Image slot1;
    [SerializeField] Image slot2;
    [SerializeField] Image slot3;
    [SerializeField] Image slot4;
    [SerializeField] Image slot5;

    // Start is called before the first frame update
    void Start()
    {
        slot1.GetComponent<Image>().sprite = randomSprite;
        slot2.GetComponent<Image>().sprite = randomSprite;
        slot3.GetComponent<Image>().sprite = randomSprite;
        slot4.GetComponent<Image>().sprite = randomSprite;
        slot5.GetComponent<Image>().sprite = randomSprite;
    }

    public Sprite randomSprite()
    {
        int x = Random.Range(1, 5);
        switch (x)
        {
            case 1:
                return card1;
                break;
            case 2:
                return card2;
                break;
            case 3:
                return card3;
                break;
            case 4:
                return card4;
                break;
            default:
                return card5;
                break;
        }
    }
}