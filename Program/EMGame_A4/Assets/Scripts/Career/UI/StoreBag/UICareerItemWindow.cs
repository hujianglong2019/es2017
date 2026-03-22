using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XL.Game.Language;

public class UICareerItemWindow : UIAnchoredPanel
{
    //public Text _name;

    public Text _desc;

    public void Show(CfgCareerItem item, RectTransform target, UIManager.CanvasType canvas)
    {
        if (null == _self)
            _self = GetComponent<RectTransform>();

        _target = target;

        if (_canvas != canvas)
        {
            _canvasTrans = null;
            _canvas = canvas;
        }

        if (item._type == CareerItemType.TrainPlan)
        {
            _desc.text = EMCareerActionManager.GetActionDetailDesc(new CfgCareerAction() { _type = CareerActionType.GetItem, _item = item });
        }
        else if(item._type == CareerItemType.Buff)
        {
            _desc.text = EMCareerActionManager.GetActionDetailDesc(new CfgCareerAction() { _type = CareerActionType.GetItem, _item = item });
        }
        else
            _desc.text = EMCareerActionManager.GetItemActionDesc(item);
    }
}
