using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;
using LuaInterface;

public class UITeamMemberItemBaseinfo : MonoBehaviour
{
    public UITeamMemberHead _head;

    public Text _nickname;
    public Text _name;
    public bool _nationAndRegion;
    public Text _nationName;
    public Image _nationFlag;
    public Text _region;
    public Text _age;
    public Text _birth;
    public bool _fansText;
    public Text _fans;
    public Text _value;
    public Button _investigateBtn;
    public UIOverallStar _overall;
    public UIOverallStar _potential;
    public Text _lineupType;
    public UIHintCustom _lineUpTypeHint;

    public Text _mobaPosition;
    public UIMultilayerTag _position;
    public UIMultilayerTag _style;
    public Image _gameType;
    public Text _cpName;
    public TMPro.TMP_Text _cpNameText;

    public Image _mental;
    public Text _mentalName;
    public Text _mentalAdvise;

    public Image _physical;
    public Text _physicalName;
    public Text _physicalAdvise;
    public UIMultilayerTag _mentalTag;
    public UIMultilayerTag _physicalTag;

    public UIStatusProgress _status;

    public UIClubIcon _clubIcon;
    public Text _clubName;

    public Text _knownledge;
    public Image _emotion;
    public UITeamMemberStatus _endurance;
    public Image _morale;

    public UIEmotionHint _emotionHint;
    public UIMoraleHint _moraleHint;

    public UITeamMemberEdit _edit;
    public Button _editBtn;

    private EMTeamMember _member;

    private RectTransform _overallUnknown, _potentialUnknown;

    [HideInInspector]
    public Image _moraleHintImage;

    public void Show(EMTeamMember member)
    {
        _member = member;
        if (_member == null)
            return;

        if(member._data.game == EMGameType.MOBA && _mobaPosition!=null && member._data.position !=null)
        {
            _mobaPosition.text = Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + member._data.position[0]);
        }

        ShowBaseInfo();
        ShowStatus();
        ShowEdit();
    }

    void ShowBaseInfo()
    {
        if (_head != null)
        {
            _head.Show(_member);
        }

        if (_name != null)
            _name.text = _member._data.name;

        if (_nickname != null)
            _nickname.text = _member._data.nickName;

        if (_age != null)
            _age.text = _member.Age.ToString();

        if (_birth != null)
            _birth.text = _member._data.birth;

        if(_lineupType!=null)
        {
            if( _member.GetTeam()!=null)
            {
                TeamLineupType type = _member.GetLineupType();
                _lineupType.ShowText("STRINGS.UI.MOBA_BP." + type.ToString().ToUpper());
                _lineupType.transform.parent.gameObject.SetActive(true);

                if(null != _lineUpTypeHint)
                {
                    _lineUpTypeHint._content = string.Format(Language.Instance.GetText("STRINGS.CONFIG.EMOTION.REQUESTAPPEARANCERATE"), (_member.ExpectAppearanceRate * 100 + " % "));
                    _lineUpTypeHint._content += "\n" + string.Format(Language.Instance.GetText("STRINGS.CONFIG.EMOTION.CURRENTAPPEARANCERATE"), (((int)(_member.CurrentMonthAppearanceRate * 100)).ToString() + "%"));
                    _lineUpTypeHint._content += "\n" + string.Format(Language.Instance.GetText("STRINGS.CONFIG.EMOTION.LASTAPPEARANCERATE"), (((int)(_member.LastMonthAppearanceRate * 100)).ToString() + "%"));
                }
            }
            else
            {
                _lineupType.transform.parent.gameObject.SetActive(false);
            }
        }

        if (_fans != null)
        {
            if(_fansText)
            {
                _fans.text = _member.Followers.ToString("N0") + " " + Language.Instance.GetText("STRINGS.UI.TEAM.FOLLOWERS");
            }
               
            else
                _fans.text = _member.Followers.ToString("N0");
        }


        if (_value != null)
        {
            if (_member.Knowledge == 1)
            {
                _value.text = Utility.GetMoneyWithSymbol(_member.PlayerValue, GameConst.CurrencyType(), false);
                if (null != _investigateBtn)
                    _investigateBtn.gameObject.SetActive(false);
            }
            else
            {
                if (null == _investigateBtn)
                    _value.text = Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.UNKNOWN");
                else
                {
                    _value.text = "";
                    _investigateBtn.gameObject.SetActive(true);
                    _investigateBtn.interactable = !(GameManager.Instance._game._staffManager.MemberIsInvestigating(_member._data.id));
                }
            }
        }

        if (_nationName != null)
        {
            if(_nationAndRegion)
                _nationName.text = LuaManager.Instance.GetNationData(_member._data.nation).name + ","+ _member._data.region;
            else _nationName.text = LuaManager.Instance.GetNationData(_member._data.nation).name;
        }
           

        if (_nationFlag != null)
        {
            _nationFlag.sprite = ResourceManager.FindSprite("UI/nation", _member._data.nation.ToString().ToLower());
        }

        if (_region != null)
            _region.text = _member._data.region;

        if (_overall != null)
        {
            if (null == _overallUnknown)
                _overallUnknown = UIManager.Instance.GenerateTextUnknown(_overall.GetComponent<RectTransform>());
            if (_member.Knowledge == 0)
            {
                _overallUnknown.gameObject.SetActive(true);
                _overall.gameObject.SetActive(false);
            }
            else
            {
                _overallUnknown.gameObject.SetActive(false);
                _overall.gameObject.SetActive(true);
                _overall.Show(_member.Potential / 100, _member.Overall / 100);   
            }
        }

        if (_potential != null)
        {
            if(null == _potentialUnknown)
                _potentialUnknown = UIManager.Instance.GenerateTextUnknown(_potential.GetComponent<RectTransform>());
            if (_member.Knowledge == 0)
            {
                _potentialUnknown.gameObject.SetActive(true);
                _potential.gameObject.SetActive(false);
            }
            else
            {
                _potentialUnknown.gameObject.SetActive(false);
                _potential.gameObject.SetActive(true);
                _potential.Show(_member.Potential / 100, _member.Overall / 100);
            }
        }

        if (_position != null)
        {
            string gameType = "STRINGS.CONFIG.POSITION_" + _member._data.game.ToString() + ".";
            string[] ps = new string[_member._data.position.Length];
            for (int i = 0; i < _member._data.position.Length; i++)
            {
                ps[i] = (gameType + _member._data.position[i]).ToUpper();
            }
            _position.text = ps;
            

            string[] hint = new string[_member._data.position.Length];
            for (int i = 0; i < _member._data.position.Length; i++)
            {
                hint[i] = (gameType + _member._data.position[i]).ToUpper() + "DES";
            }

            _position._bShowHint = true;
            _position.hint = hint;
        }

        //if (_style != null)
        //{
        //    _style.text = _member._data.style;
        //    string[] hint  = new string[_member._data.style.Length];
        //    for(int i=0;i<_member._data.style.Length;i++)
        //    {
        //         hint[i] = _member.GetStyleHint(_member._data.style[i]);
        //    }
        //    _style._bShowHint = true;
        //    _style.hint = hint;
        //}

        if(_cpName!=null)
        {
            if(_member.GetCompetition() != null)
                _cpName.ShowText(_member.GetCompetition().Const.name);
            else _cpName.ShowText("");
        }

        if(null != _cpNameText)
        {
            if (_member.GetCompetition() != null)
            {
                _cpNameText.text = "<link=\"league:" + _member.GetCompetition().GetCurrentSeason().EMSeasonId.ToString() + "\">" + Language.Instance.GetText(_member.GetCompetition().Const.name) + "</link>";
            }
            else
                _cpNameText.text = "";
        }

        if(_clubIcon!=null)
        {
            _clubIcon.gameObject.SetActive(true);
            EMTeam team =  _member.GetTeam();
            if (team != null)
                _clubIcon.ShowIcon(team.GetClub());
            else _clubIcon.gameObject.SetActive(false);
        }

        if(_clubName!=null)
        {
            _clubName.gameObject.SetActive(true);
            EMTeam team = _member.GetTeam();
            if (team != null)
                _clubName.text = team.GetClub()._data.name;
            else _clubName.gameObject.SetActive(false);
        }

        if(_gameType!=null)
            _gameType.sprite = ResourceManager.FindSprite("UI/common", _member._data.game.ToString());
     

        if(null != _emotion)
        {
            if (null == _emotionHint)
                _emotionHint = _emotion.gameObject.AddComponent<UIEmotionHint>();

            string emotionText = EMTeamMember.GetMemberEmotionIconAndName(_member, _emotion);

            _emotionHint.Init(_member, _emotionHint.GetComponent<RectTransform>(), _emotion.sprite, emotionText);

            if (_emotion.GetComponent<Button>() == null)
                _emotion.gameObject.AddComponent<Button>();

            _emotion.GetComponent<Button>().onClick.RemoveAllListeners();
            _emotion.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickEmotion);
        }

        if(null != _endurance)
        {
            _endurance.Show(_member);
        }

        if(null!= _knownledge)
        {
            _knownledge.text = ((int)(_member.Knowledge * 100)).ToString() + "%";
        }

        if(null != _morale)
        {
            if (null == _moraleHint)
            {
                _moraleHint = _morale.gameObject.AddComponent<UIMoraleHint>();
                RectTransform _moraleHintTarget = Instantiate(_morale.gameObject).GetComponent<RectTransform>();
                _moraleHintTarget.SetParent(_morale.transform.parent);
                _moraleHintTarget.localScale = Vector3.one;
                _moraleHintTarget.localPosition = _morale.transform.localPosition;
                _moraleHintTarget.localRotation = Quaternion.identity;
                _moraleHintImage = _moraleHintTarget.GetComponent<Image>();
                _moraleHintImage.raycastTarget = false;
                _morale.color = Color.clear;
            }

            _moraleHint.Init(_member, _morale.GetComponent<RectTransform>());

            //显示对应士气图标
            _moraleHintImage.sprite = ResourceManager.FindSprite("UI/common", "morale");
            switch(_member.moraleState)
            {
                case MoraleState.High:
                    _moraleHintImage.color = new Color(0 ,1, 0, 1);
                    _moraleHintImage.transform.localEulerAngles = new Vector3(0, 0, 0);
                    break;
                case MoraleState.Good:
                    _moraleHintImage.color = new Color(0.5f, 1, 0, 1);
                    _moraleHintImage.transform.localEulerAngles = new Vector3(0, 0, -45);
                    break;
                case MoraleState.Normal:
                    _moraleHintImage.color = new Color(1, 1, 0, 1);
                    _moraleHintImage.transform.localEulerAngles = new Vector3(0, 0, -90);
                    break;
                case MoraleState.Bad:
                    _moraleHintImage.color = new Color(1, 0.5f, 0, 1);
                    _moraleHintImage.transform.localEulerAngles = new Vector3(0, 0, -135);
                    break;
                case MoraleState.Poor:
                    _moraleHintImage.color = new Color(1, 0, 0, 1);
                    _moraleHintImage.transform.localEulerAngles = new Vector3(0, 0, -180);
                    break;
            }
        }
    }

    void OnClickEmotion()
    {
        if(_member!=null)
            UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.TeamRelationManager, UIManager.CanvasType.normal, _member.GetTeam()._data.id, _member);
    }

    void ShowStatus()
    {
        if (_mental != null)
        {
            LuaManager.CfgMentalPhysical mentalData = LuaManager.Instance.GetMentalCfg(_member.MentalFitness);
            _mental.color = mentalData.GetColor();

            if (_mentalName != null)
            {
                _mentalName.ShowText(mentalData.name);
            }

            if (_mentalAdvise != null)
            {
                _mentalAdvise.ShowText(mentalData.GetAdvise(_member._data.id));
                _mentalTag.hint[0] = _mentalAdvise.text;
            }
        }

        if (_physical != null)
        {
            LuaManager.CfgMentalPhysical physicalData = LuaManager.Instance.GetMentalCfg(_member.BodyFitness);
            _physical.color = physicalData.GetColor();

            if (_physicalName != null)
            {
                _physicalName.ShowText(physicalData.name);
            }

            if (_physicalAdvise != null)
            {
                _physicalAdvise.ShowText(physicalData.GetAdvise(_member._data.id));
                _physicalTag.hint[0] = _physicalAdvise.text;
            }
        }

        if (_status != null)
        {
            _status.Show(_member);
        }
    }

    void ShowEdit()
    {
        /*if(null != _edit)
        {
            _edit.Hide();
        }*/
        if(null != _editBtn)
        {
            _editBtn.onClick.RemoveAllListeners();
            _editBtn.onClick.AddListener(ShowEditPanel);
        }
    }

    void ShowEditPanel()
    {
        /*if(null != _edit)
        {
            if (!_edit.gameObject.activeSelf)
                _edit.Show(_member);
            else
                _edit.Hide();
        }*/

        UIManager.Instance.Command(UIOperation.Show, UIModelName.UITeamMemberEdit, UIManager.CanvasType.top, _member._data.id);
    }

    public void Investigate()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.ObserverTaskPanel, UIManager.CanvasType.normal, UIObserverTaskPanel.TaskType.Investigate, _member._data.id);
    }
}
