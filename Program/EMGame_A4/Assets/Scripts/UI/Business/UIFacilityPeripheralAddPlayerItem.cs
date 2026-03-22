using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;
using System;

public class UIFacilityPeripheralAddPlayerItem : MonoBehaviour {

    public UITeamMemberHead _head;
    public GameObject _select;
    public Action<int> OnSelect;
    public Button _btnSelcet;

    private int _index;
    private bool _bSelected;
    private EMTeamMember _member;

    private void Awake()
    {
        _btnSelcet.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClick);
    }

    void OnClick()
    {
        _bSelected = !_bSelected;
        Select(_bSelected);

        if(_member!=null)
        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, _member._data.id);

        if (OnSelect != null  && _bSelected)
            OnSelect(_index);
    }

    public void Show(EMTeamMember member,int index)
    {
        _member = member;
        _index = index;
        _head.Show(member);
        Select(false);
    }

    public void Select(bool bSelected)
    {
        _bSelected = bSelected;
        Utility.SetActive(_select, bSelected);
    }
 
}