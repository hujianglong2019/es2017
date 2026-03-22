using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentItemExtraPotential : UIEmailContentItem
{
    public TMPro.TextMeshProUGUI _content;
    protected Button _cancel;
    List<EmailData.PlayerExtraPotential> _extraPotentials;

    public RectTransform _itemsParent;
    protected List<UIEmailContentItemExtraPotentialItem> _items;

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent, data);


        _extraPotentials = data.data as List<EmailData.PlayerExtraPotential>;

        _confirm = baseContent.GetButton(0);
        _confirm.onClick.RemoveAllListeners();
        _confirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnConfirm);
        _confirm.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.EMAIL.PLAYER_EXTRA_POTENTIAL.CONFIRM");

        _cancel = _baseContent.GetButton(1);
        _cancel.onClick.RemoveAllListeners();
        _cancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnCancel);
        _cancel.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.EMAIL.PLAYER_EXTRA_POTENTIAL.CANCEL");

        _confirm.interactable = !_data.Responed;
        _cancel.interactable = !_data.Responed;
        _baseContent._sender.Show(_data.GetTitle(), _data.sender);

        _content.GetComponent<TextScript_TextMeshProUGUI>().ShowText(_data.content);


        _items = new List<UIEmailContentItemExtraPotentialItem>();
        for (int i=0;i< _itemsParent.transform.childCount;i++)
        {
            UIEmailContentItemExtraPotentialItem it = _itemsParent.transform.GetChild(i).GetComponent<UIEmailContentItemExtraPotentialItem>();
            _items.Add(it);
        }

        while(_items.Count< _extraPotentials.Count)
        {
            UIEmailContentItemExtraPotentialItem it = _itemsParent.transform.GetChild(0).GetComponent<UIEmailContentItemExtraPotentialItem>();
            UIEmailContentItemExtraPotentialItem newIt = GameObject.Instantiate(it);
            newIt.transform.SetParent(it.transform.parent);
            newIt.transform.localScale = it.transform.localScale;
            _items.Add(newIt);
        }

        foreach(var it in _items)
        {
            Utility.SetActive(it.gameObject, false);
        }

        for(int i=0;i< _extraPotentials.Count;i++)
        {
            _items[i].name = i.ToString();
            Utility.SetActive(_items[i].gameObject, true);
            _items[i].Show(_extraPotentials[i]);
            _items[i].Select(_extraPotentials[i].seleted);
            _items[i]._btnSelect.onClick.RemoveAllListeners();

            if (!_data.Responed)
            {
                int index = i;
                _items[i]._btnSelect.onClick.AddListener(delegate () { OnSelect(index); });
            }
                
        }

        if(!_data.Responed)
        {
            _items[0].Select(true);
        }
    }

    void OnSelect(int index)
    {
        foreach (var it in _items)
        {
            it.Select(false);
        }
 
        _items[index].Select(true);
    }

    void OnConfirm()
    {
        _data.Responed = true;
        _confirm.interactable = false;
        _cancel.interactable = false;

        for (int i = 0; i < _extraPotentials.Count; i++)
        {
            if (_items[i]._bSelect)
            {
                _extraPotentials[i].seleted = true;
                if(_extraPotentials[i].addPotential!=0)
                {
                    EMTeamMember member = GameManager.Instance._game.GetTeamMember(_extraPotentials[i].memberID);
                    member._data.potential +=(int) _extraPotentials[i].addPotential * member._data.abilityNew.Length;
                }
                else if(_extraPotentials[i].morale!=0)
                {
                    EMTeamMember member = GameManager.Instance._game.GetTeamMember(_extraPotentials[i].memberID);
                    member.AddBaseMorale(_extraPotentials[i].morale, "STRINGS.EMAIL.PLAYER_EXTRA_POTENTIAL.REWORD_MORALE");
                }
            }

            _items[i]._btnSelect.onClick.RemoveAllListeners();
        }

        UIManager.Instance.RefreshActiveUI();
    }

    void OnCancel()
    {
        _data.Responed = true;
        _confirm.interactable = false;
        _cancel.interactable = false;
    }
}

