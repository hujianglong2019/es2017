using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

public class UITeamTacticsDevelopKnowlegdeIcon : MonoBehaviour
{
    public Image _icon;
    public Text _level;
    public Text _name;
    public UICustomProgressBarSplit _levelBar;
    public GameObject _select;
    public GameObject _confict;
    public Text _needCount;
    public Image _needCountBg;

    public Text _count;

    public void Show(EMTeamMember.FpsKnowlegde item)
    {
        Utility.SetActive(gameObject, true);

        if (null != _select)
            Utility.SetActive(_select, false);

        if (_icon != null)
        {
            _icon.sprite = item.GetIcon();
        }

        if (null != _level)
        {
            _level.ShowText("Lv " + item.level.ToString());
        }

        if(_name!=null)
        {
            _name.ShowText(item.GetName());
        }

        if(_levelBar!=null)
        {
            _levelBar.Show((float)item.level / 5f);
        }

        if(_count!=null)
        {
            _count.text = "X" + item.count.ToString();
        }
    }

    public void ShowNeedCount(int current,int need)
    {
        _needCount.text = current.ToString() + "/" + need.ToString();

        if(_needCountBg!=null)
        {
            if (current < need)
            {
                Utility.SetActive(_needCountBg.gameObject, true);
            }
            else
            {
                Utility.SetActive(_needCountBg.gameObject, false);
            }
        }
       
    }

    public void Select(bool select)
    {
        if(null != _select)
            Utility.SetActive(_select, select);
    }

    public void Confict(bool value)
    {
        if (null != _confict)
            Utility.SetActive(_confict, value);
    }

}
