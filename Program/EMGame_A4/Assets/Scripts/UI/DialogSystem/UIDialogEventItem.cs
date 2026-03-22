using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

 
public class UIDialogEventItem : MonoBehaviour {

    public UITeamMemberHead _head;
    public Text _title;
    public Text _description;

    private Button _btnItem;
    private EMDialogEvent _event;

    void Awake()
    {
        _btnItem = GetComponent<Button>();
        _btnItem.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickItem);
    }


    void OnClickItem()
    {
        if(_event!=null)
            UIManager.Instance.Command(UIOperation.Show, UIModelName.DialogSystem, UIManager.CanvasType.top, _event);
    }


    public void Show(EMDialogEvent eventData)
    {
        _event = eventData;
        EMTeamMember member = GameManager.Instance._game.GetTeamMember(_event.senderID);
        _head.Show(member);
        _title.text = member._data.nickName;
        _description.text = Language.Instance.GetText(eventData.title)+" , " + Language.Instance.GetText(eventData.description);
    }


}
