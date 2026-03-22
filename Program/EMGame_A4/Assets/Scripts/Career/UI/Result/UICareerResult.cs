using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class UICareerResult : MonoBehaviour
{
    public UICareerResultRelation _relation;
    public UICareerResultAbility _ability;
    public UICareerResultValue _value;

    void HideAll()
    {
        for(int i=0;i<this.transform.childCount;i++)
        {
            Utility.SetActive(this.transform.GetChild(i).gameObject, false);
        }
    }

    public void ShowRelationEffect(uint npcID,float value, Action callback)
    {
        HideAll();
        Utility.SetActive(this.gameObject, true);
        _relation.Show(npcID,value, callback);
    }

    public void ShowAbility(EMCareerCharacter c,float value, Action callback)
    {
        HideAll();
        Utility.SetActive(this.gameObject, true);
        _ability.Show(c,value, callback);
    }

    public void ShowValue(string title, string value, Action callback)
    {
        HideAll();
        Utility.SetActive(this.gameObject, true);
        _value.Show(title, value, callback);
    }
}
