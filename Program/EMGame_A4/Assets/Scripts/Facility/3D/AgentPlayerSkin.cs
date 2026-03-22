using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;

public class AgentPlayerSkin : MonoBehaviour
{
    public enum ElementType
    {
        Glass,
        Goatee,
        Hair,
        Count
    }

    public Dictionary<ElementType, List<GameObject>> _element;

    void Awake()
    {
        _element = new Dictionary<ElementType, List<GameObject>>();

        for (int i = 0; i < (int)ElementType.Count; i++)
        {
            _element.Add((ElementType)i, new List<GameObject>());
        }

        for (int i = 0; i < this.transform.childCount; i++)
        {
            GameObject child = this.transform.GetChild(i).transform.gameObject;

            for (int j = 0; j < (int)ElementType.Count; j++)
            {
                ElementType type = (ElementType)j;
                if (child.name.Contains(type.ToString()))
                {
                    _element[type].Add(child);
                }
            }
        }
    }

    public void ShowHead(string str)
    {
        string[] figure = str.Split('_');
        for (int i = 0; i < figure.Length; i++)
        {
            int index = 0;
            ElementType type = ElementType.Count;

            if (figure[i].Contains("hair"))
            {
                index = int.Parse(figure[i].Substring(4));
                type = ElementType.Hair;
            }
            else if (figure[i].Contains("bread"))
            {
                index = int.Parse(figure[i].Substring(5));
                type = ElementType.Goatee;
            }
            else if (figure[i].Contains("glass"))
            {
                index = int.Parse(figure[i].Substring(5));
                type = ElementType.Glass;
            }

            if (_element.ContainsKey(type))
            {
                for (int j = 0; j < _element[type].Count; j++)
                {
                    _element[type][j].SetActive(false);
                }

                if(index - 1>=0)
                    _element[type][index-1].SetActive(true);
            }
        }
    }

}