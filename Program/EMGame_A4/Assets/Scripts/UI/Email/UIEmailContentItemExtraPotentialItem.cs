using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentItemExtraPotentialItem : MonoBehaviour
{
    public UITeamMemberItemBaseinfo _member;
    public TMPro.TextMeshProUGUI _reword;
    public RectTransform _select;
    public Button _btnSelect;
    public bool _bSelect;

    public void Show(EmailData.PlayerExtraPotential data)
    {
        EMTeamMember member = GameManager.Instance._game.GetTeamMember(data.memberID);
        _member.Show(member);

        if(data.addPotential!=0)
        {
            string t = Language.Instance.GetText("STRINGS.EMAIL.PLAYER_EXTRA_POTENTIAL.ADD_POTENTIAL");
            t = string.Format(t, (data.addPotential * member._data.abilityNew.Length / 100).ToString("F2"));
            _reword.text = t;
        }
        else
        {
            string t = Language.Instance.GetText("STRINGS.EMAIL.PLAYER_EXTRA_POTENTIAL.ADD_MORALE");
            t = string.Format(t, ((int)data.morale).ToString());
            _reword.text = t;
        }
    }

    public void Select(bool value)
    {
        _bSelect = value;

        if (value)
            Utility.SetActive(_select.gameObject, true);
        else Utility.SetActive(_select.gameObject, false);
    }
}

