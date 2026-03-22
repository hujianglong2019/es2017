using UnityEngine;
using UnityEngine.Events;
using System;
using UnityEngine.UI;
using XL.Game.Language;
using TMPro;
using System.Collections.Generic;
public class UIEmaiJoinGameItem : MonoBehaviour
{
    public Toggle MemberToggle;
    public Button BTN;
    public TextMeshProUGUI _name;

    public UnityAction<int,bool> OnSelectedChange;

    private int _index;
 
    void Start()
    {
        //MemberToggle.onValueChanged.AddListener(ValueChanged);
    }

    public void Show(int index,int memberId,bool state)
    {
        _index = index;
        EMTeamMember member = GameManager.Instance._game.GetTeamMember(memberId);
        _name.text = "<link=\"ai_teammember:" + memberId.ToString() + "\">" + member._data.nickName + "</link>";
        MemberToggle.isOn = state;
    }

    void ValueChanged(bool value)
    {
        OnSelectedChange(_index, value);
    }
}
