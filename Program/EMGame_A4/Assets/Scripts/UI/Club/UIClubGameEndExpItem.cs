using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class UIClubGameEndExpItem : MonoBehaviour
{
    public TMPro.TextMeshProUGUI _textMeshName;
    public UIExpBar _exp;
    public Text _tip;

    public void Show(EMTeamMember member,float addExp,string noAddReseaon)
    {
        if (_textMeshName != null)
        {
            _textMeshName.text = "<link=\"ai_teammember:" + member._data.id.ToString() + "\">" + member._data.nickName + "</link>";
        }
        gameObject.SetActive(true);
        _exp.gameObject.SetActive(true);
        _exp.ShowCostBar(member.experienceCurrent, member._data.experienceMax, addExp);
        

        if (_tip != null)
        {
            if(addExp==0)
            {
                _tip.ShowText(noAddReseaon);
                _tip.gameObject.SetActive(true);
                _exp.gameObject.SetActive(false);
            }
            else
            {
                _tip.ShowText(noAddReseaon);
                _tip.gameObject.SetActive(false);
            }
        }
           
    }
}

