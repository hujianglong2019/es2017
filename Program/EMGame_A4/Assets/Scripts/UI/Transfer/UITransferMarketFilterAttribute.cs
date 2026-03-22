using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using XL.Game.Language;
using System.Collections.Generic;
using System.Linq;

public class UITransferMarketFilterAttribute : UIBase
{
    protected override void Awake()
    {
        base.Awake();
        //GameObject bg = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UIBlack") as GameObject);
        //bg.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        //bg.GetComponent<RectTransform>().SetAsFirstSibling();
        //bg.GetComponent<RectTransform>().localPosition = Vector3.zero;
    }
}
