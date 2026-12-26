using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[ExecuteInEditMode]
public class colortoplatte : MonoBehaviour
{
    public List<Color> shades;
    public List<GameObject> cardsHolder;
    public List<GameObject> cardsforper;
    void Update()
    {
        for (int i = 0; i < shades.Count; i++)
        {
            int a = Random.Range(0, shades.Count);
            int b = Random.Range(0, shades.Count);
            Color p = shades[a];
            shades[a] = shades[b];
            shades[b] = p;
        }
        for (int i = 0; i < cardsHolder.Count; i++)
        {
            cardsHolder[i].transform.GetChild(0).transform.GetComponent<MeshRenderer>().material.color = ColorLine.Instance.colorTintss[i].Shade[0];
            cardsHolder[i].transform.GetChild(0).transform.tag = "Untagged";
        }
        cardsforper.Clear();
        for (int i = 0; i < cardsHolder.Count; i++)
        {
            for (int j = 1; j < cardsHolder[i].gameObject.transform.childCount; j++)
            {
                cardsforper.Add(cardsHolder[i].gameObject.transform.GetChild(j).gameObject);
            }
        }
        for (int i = 0; i < cardsforper.Count; i++)
        {
            cardsforper[i].GetComponent<MeshRenderer>().material.color = shades[i];
        }
        GetComponent<colortoplatte>().enabled = false;

    }
}
