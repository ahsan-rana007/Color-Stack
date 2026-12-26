using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Selecter : MonoBehaviour
{
    RaycastHit Hitpoint;
    public GameObject FirstPickedCard;
    public GameObject SecondPickedCard;
    public List<GameObject> allcards;
    public int CardsCount;
    public static Selecter Instance;
    private void Awake()
    {
        if (!Instance)
        {
            Instance = this;
        }
    }
    public void Start()
    {

    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out Hitpoint, Mathf.Infinity))
            {
                if (Hitpoint.collider != null)
                {
                    if (Hitpoint.collider.tag == "palette")
                    {
                        if (FirstPickedCard == null)
                        {
                            FirstPickedCard = Hitpoint.collider.gameObject;
                            FirstPickedCard.transform.parent.GetComponent<PlatteMaker>().forwardthiscard(FirstPickedCard.transform.GetSiblingIndex());
                            if (AudioManager.instance)
                            {
                                AudioManager.instance.Play("Tap");
                            }
                        }
                        else
                        {
                            if (FirstPickedCard != Hitpoint.collider.gameObject)
                            {
                                shift();
                            }
                        }
                    }
                }
            }
        }
    }

    public void shift()
    {
        SecondPickedCard = Hitpoint.collider.gameObject;
        GameObject p1 = FirstPickedCard.transform.parent.gameObject;
        GameObject p2 = SecondPickedCard.transform.parent.gameObject;
        FirstPickedCard.GetComponentInParent<PlatteMaker>().CardsInLine.Remove(FirstPickedCard);
        SecondPickedCard.GetComponentInParent<PlatteMaker>().CardsInLine.Remove(SecondPickedCard);
        SecondPickedCard.transform.parent = p1.transform;
        FirstPickedCard.transform.parent = p2.transform;
        FirstPickedCard.GetComponentInParent<PlatteMaker>().CardsInLine.Add(FirstPickedCard);
        SecondPickedCard.GetComponentInParent<PlatteMaker>().CardsInLine.Add(SecondPickedCard);
        FirstPickedCard.transform.DOMove(SecondPickedCard.transform.position, 0.25f);
        SecondPickedCard.transform.DOMove(FirstPickedCard.transform.position, 0.25f);
        StartCoroutine(FirstPickedCard.GetComponentInParent<PlatteMaker>().CardsinLineShift());
        StartCoroutine(SecondPickedCard.GetComponentInParent<PlatteMaker>().CardsinLineShift());
        if(AudioManager.instance)
        {
            AudioManager.instance.Play("Swift");
        }

    }
}
