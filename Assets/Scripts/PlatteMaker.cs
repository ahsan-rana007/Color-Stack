using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class PlatteMaker : MonoBehaviour
{
    public float X, Y, Z;
    public List<Color> TintLine;
    public List<GameObject> CardsInLine;
    public bool clear1;
    public float Xshow, Yshow, Zshow;
    void Start()
    {
        Selecter.Instance.CardsCount++;
        ShowPos();
        for (int i = 0; i < transform.childCount; i++)
        {
            CardsInLine.Add(transform.GetChild(i).gameObject);
        }
    }
    public void ShowPos()
    {
        GameObject FirstChild = transform.GetChild(0).gameObject;
        float ZPos = FirstChild.transform.localPosition.z;
        float YPos = FirstChild.transform.localPosition.y;
        float XPos = FirstChild.transform.localPosition.x;
        for (int i = 0; i < transform.childCount; i++)
        {
            GameObject temp = transform.GetChild(i).gameObject;
            temp.transform.DOLocalMove(new Vector3(XPos, YPos, ZPos), 0.25f);
            ZPos -= Z;
            YPos -= Y;
            XPos += X;
        }
    }
    public IEnumerator CardsinLineShift()
    {
        yield return new WaitForSeconds(0.25f);
        for (int i = 1; i < CardsInLine.Count; i++)
        {
            for (int j = 1; j < CardsInLine.Count; j++)
            {
                float tmp1 = Vector3.Distance(CardsInLine[0].transform.position, CardsInLine[i].transform.position);
                float tmp2 = Vector3.Distance(CardsInLine[0].transform.position, CardsInLine[j].transform.position);
                if (tmp1 < tmp2)
                {
                    GameObject fu = CardsInLine[i];
                    CardsInLine[i] = CardsInLine[j];
                    CardsInLine[j] = fu;
                }
            }
        }
        for (int i = 0; i < transform.childCount; i++)
        {
            CardsInLine[i].gameObject.transform.SetSiblingIndex(i);
        }
        bool clear = false;
        for (int i = 0; i < CardsInLine.Count; i++)
        {
            if (CardsInLine[i].GetComponent<MeshRenderer>().material.color == TintLine[i])
            {
                clear = true;
            }
            else
            {
                clear = false;
                break;
            }
        }
        yield return new WaitForSeconds(0.15f);
        ShowPos();
        yield return new WaitForSeconds(0.15f);
        if (clear)
        {
            for (int i = 0; i < CardsInLine.Count; i++)
            {
                CardsInLine[i].transform.tag = "Untagged";
                if(AudioManager.instance)
                {
                    AudioManager.instance.Play("Clean");
                }
                CardsInLine[i].transform.DOLocalMove(new Vector3(0, 0, CardsInLine[i].transform.localPosition.z), 0.5f);
            }
            if (!clear1)
            {
                clear1 = true;
                Selecter.Instance.CardsCount--;

            }
            if (Selecter.Instance.CardsCount == 0)
            {
                StartCoroutine(UiManager.Instance.WinDeclare());
                Debug.Log("pi pi pi");

            }
        }

        Selecter.Instance.FirstPickedCard = null;
        Selecter.Instance.SecondPickedCard = null;
    }


    public void forwardthiscard(int index)
    {
        GameObject temp1 = transform.GetChild(index).gameObject;
        temp1.transform.DOLocalMoveZ(temp1.transform.localPosition.z - 0.5f, 0.25f);
        if (index + 1 < transform.childCount)
        {
            for (int i = index + 1; i < transform.childCount; i++)
            {
                GameObject temp = transform.GetChild(i).gameObject;
                temp.transform.DOLocalMove(new Vector3(temp.transform.localPosition.x - Xshow,
                                           temp.transform.localPosition.y - Yshow,
                                           temp.transform.localPosition.z - Zshow),
                                           0.25f);
            }
        }
    }
}
