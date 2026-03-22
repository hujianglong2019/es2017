using UnityEngine;
using System;
using System.Collections;
using XL.Game.Language;

public class UIWorkshopModsItemDetail : MonoBehaviour
{
    public UIWorkshopModsItem _modsItemInfo;

    public void Show(ModSteam mod,int index)
    {
        _modsItemInfo.Show(mod, index,null,0,null);
    }
}
