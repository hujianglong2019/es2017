using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIWorkshopModsItemGroup : MonoBehaviour
{
    public UIWorkshopModsItem[] _items;

    public void Show(List<ModSteam> mod,int index,Action<int> OnSelected,int selectedIndex, UIWorkshopMods owner)
    {
        foreach(var it in _items)
        {
            Utility.SetActive(it.gameObject, false);
        }

        for(int i=0;i< mod.Count;i++)
        {
            if(i< _items.Length)
            {
                _items[i].Show(mod[i], index+i, OnSelected, selectedIndex, owner);
            }
        }
    }
}
