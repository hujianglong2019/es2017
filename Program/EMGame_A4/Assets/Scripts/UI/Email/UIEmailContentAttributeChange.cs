using UnityEngine;
using System;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;
using System.Collections.Generic;

public class UIEmailContentAttributeChange : UIEmailContentItem
{
    public UIScrollViewLayoutGroup _contractItem;
    public Button _lastBTN;
    public Button _nextBTN;
    public Text _description;
    public Text _player;
    public Transform _attributes;
 
    private int _pageNumber;
    private int _pageMax;

    private List<EmailData.AttributeData> useMemberList;
    public int _pageShowNum = 6;

    protected Button _planBTN;

    void Awake()
    {
        _lastBTN.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, LastPage);
        _nextBTN.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, NextPage);
    }

    bool OnContractItem(int index, GameObject item)
    {
        if (index >= useMemberList.Count)
            return false;

        item.gameObject.name = index.ToString();

        item.GetComponent<UIEmailContentAttributeItem>().Show(useMemberList[index],_pageNumber);

        return true;
    }

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);

        useMemberList = _data.data as List<EmailData.AttributeData>;
        _pageNumber = 0;
        ShowPage();
        _contractItem.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnContractItem),useMemberList.Count);
        _description.text = Language.Instance.GetText(_data.content);
        _description.gameObject.SetActive(true);
        _player.text = Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.PLAYER");

        _planBTN = _baseContent.GetButton(1);
        _planBTN.transform.GetChild(0).GetComponent<Text>().ShowText(Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.TRAININGPLAN"));
        _planBTN.onClick.RemoveAllListeners();
        _planBTN.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, ShowTraining);
    }

     
    void ShowTraining()
    {
        OnClickConfirm();
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Training, UIManager.CanvasType.normal);
    }

    void LastPage()
    {
        if (_pageNumber > 0)
        {
            _pageNumber--;
            ShowPage();
            _contractItem.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnContractItem), useMemberList.Count);
        }

    }

    void NextPage()
    {
        if (_pageNumber < _pageMax - 1)
        {
            _pageNumber++;
            ShowPage();
            _contractItem.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnContractItem), useMemberList.Count);
        }
    }

    void ShowPage()
    {
        if (useMemberList.Count == 0)
        {
            for (int i = 0; i < _attributes.childCount; i++)
            {
                _attributes.GetChild(i).gameObject.SetActive(false);
            }
            return;
        }
        
        _pageMax = 5 / _pageShowNum;
        if (5 % _pageShowNum > 0)
            _pageMax += 1;
        if (_pageNumber == 0)
        {
            _lastBTN.interactable = false;
        }
        else
        {
            _lastBTN.interactable = true;
        }

        if (_pageNumber < _pageMax - 1)
        {
            _nextBTN.interactable = true;
        }
        else
        {
            _nextBTN.interactable = false;
        }
        EMTeamMember _member = GameManager.Instance._game.GetPlayerTeam().GetAllTeamMember()[0];
        if (_member != null)
        {
            if (_member._data.game == EMGameType.FPS)
            {
                int i = 0;
                foreach (EMGameAblilityFps ablility in Enum.GetValues(typeof(EMGameAblilityFps)))
                {
                    if (ablility != EMGameAblilityFps.NONE && ablility != EMGameAblilityFps.other)
                    {
                        if (i < _pageShowNum)
                        {
                            if (i < _member._data.abilityNew.Length)
                            {
                                _attributes.GetChild(i).GetComponent<Text>().text = Language.Instance.GetText("STRINGS.CONFIG.FPS_ABILITY." + ablility.ToString());
                                _attributes.GetChild(i).gameObject.SetActive(true);
                            }
                            else
                            {
                                _attributes.GetChild(i).gameObject.SetActive(false);
                            }
                        }
                        
                        else if (_pageNumber == _pageMax - 1)
                        {
                            if (i < 5)
                            {
                                _attributes.GetChild(i - _pageShowNum).GetComponent<Text>().text = Language.Instance.GetText("STRINGS.CONFIG.FPS_ABILITY." + ablility.ToString());
                                //_attributes.GetChild(_pageShowNum * _pageMax - i - 1).gameObject.SetActive(false);
                            }
                            else
                            {
                                _attributes.GetChild(i - _pageShowNum).GetComponent<Text>().text = "";
                            }
                        }
                        i++;
                    }
                }

                for (int j = 5; j < _pageShowNum; j++)
                {
                    _attributes.GetChild(i).gameObject.SetActive(false);
                }
            }
            else if (_member._data.game == EMGameType.MOBA)
            {
                int i = 0;
                foreach (EMGameAblilityMoba ablility in Enum.GetValues(typeof(EMGameAblilityMoba)))
                {
                    if (ablility != EMGameAblilityMoba.NONE && ablility != EMGameAblilityMoba.other)
                    {
                        if (i < _pageShowNum)
                        {
                            if (i < _member._data.abilityNew.Length)
                            {
                                _attributes.GetChild(i).GetComponent<Text>().text = Language.Instance.GetText("STRINGS.CONFIG.MOBA_ABILITY." + ablility.ToString());
                                _attributes.GetChild(i).gameObject.SetActive(true);
                            }
                            else
                            {
                                _attributes.GetChild(i).gameObject.SetActive(false);
                            }
                        }

                        else if (_pageNumber == _pageMax - 1)
                        {
                            if (i < 5)
                            {
                                _attributes.GetChild(i - _pageShowNum).GetComponent<Text>().text = Language.Instance.GetText("STRINGS.CONFIG.MOBA_ABILITY." + ablility.ToString());
                                //_attributes.GetChild(_pageShowNum * _pageMax - i - 1).gameObject.SetActive(false);
                            }
                            else
                            {
                                _attributes.GetChild(i - _pageShowNum).GetComponent<Text>().text = "";
                            }
                        }
                        i++;
                    }
                }

                for (int j = 5; j < _pageShowNum; j++)
                {
                    _attributes.GetChild(i).gameObject.SetActive(false);
                }
            }
        }
    }

}
