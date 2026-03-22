using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentClubLevelUp : UIEmailContentItem
{
    public Text _descripeton;
    public Image _clubBuild;

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);
 
        _descripeton.text = _data.content;
        Sprite sp = ResourceManager.FindSprite("Build/Icon/icon_facility" + ((int)_data.data).ToString(), "icon_facility" + ((int)_data.data).ToString());
        _clubBuild.sprite = sp;
        _clubBuild.GetComponent<Image>().SetNativeSize();
    }

}


