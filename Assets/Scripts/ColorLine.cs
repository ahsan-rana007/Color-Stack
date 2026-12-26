using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class ColorLine : MonoBehaviour
{
    public List<GameObject> cards;
    public List<colortints> colorTintss;
    public List<Color> Colortoshift;
    public static ColorLine Instance;

    private void Awake()
    {
        if (!Instance)
        {
            Instance = this;
        }
    }

    void Start()
    {
        for (int i = 0; i < colorTintss.Count; i++)
        {
            for (int j = 1; j < colorTintss[i].Shade.Count; j++)
            {
                Colortoshift.Add(colorTintss[i].Shade[j]);
            }
        }
        for (int i = 0; i < colorTintss.Count; i++)
        {
            cards[i].GetComponent<PlatteMaker>().TintLine = colorTintss[i].Shade;
        }
    }
}
