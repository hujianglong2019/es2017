using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerNavigationBar : UICareerBase
{
    public enum ButtonType
    {
        Status,
        //Map,
        Team,
        HeroPool,
        Relation,
        Bag,
        Setting
    }

    public UICareerNavigationBarButton[] _buttons;
    //public Button _btnStatus, _btnMap, _btnTeam, _btnRelation, _btnSetting;
    public RectTransform _select;

    protected int _buttonIndex;
    protected UICareerNavStatus _status;
    //protected UICareerNavMap _map;
    protected UICareerNavTeam _team;
    protected UICareerNavHero _hero;
    protected UICareerNavRelation _relation;
    protected UICareerBagPanel _bag;
    protected UICareerNavSetting _setting;

    public delegate void OnUIClosed();
    protected Action _callback;

    protected override void Awake()
    {
        base.Awake();

        _buttons[(int)ButtonType.Status]._button.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnButtonStatusClick);
        //_buttons[(int)ButtonType.Map]._button.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnButtonMapClick);
        _buttons[(int)ButtonType.Team]._button.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnButtonTeamClick);
        _buttons[(int)ButtonType.HeroPool]._button.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnButtonHeroPoolClick);
        _buttons[(int)ButtonType.Relation]._button.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnButtonRelationClick);
        _buttons[(int)ButtonType.Bag]._button.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnButtonBagClick);
        _buttons[(int)ButtonType.Setting]._button.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnButtonSettingClick);

        //_status = Instantiate(Resources.Load<UICareerNavStatus>("UIPrefabs/Career/Navigation/UICareerStatusPanel"));
        //_map = Instantiate(Resources.Load<UICareerNavMap>("UIPrefabs/Career/Navigation/UICareerMapPanel"));
        //_team = Instantiate(Resources.Load<UICareerNavTeam>("UIPrefabs/Career/Navigation/UICareerTeamPanel"));
        //Utility.SetParent(_status.transform, transform);
        //Utility.SetParent(_map.transform, transform);
        //Utility.SetParent(_team.transform, transform);

        //_btnStatus.interactable = _btnMap.interactable = _btnTeam.interactable = _btnSetting.interactable = true;
        _buttonIndex = -1;
    }

    public void OnButtonStatusClick()
    {
        int index = (int)ButtonType.Status;

        if (index == _buttonIndex)
            return;

        _buttonIndex = index;
        RefreshButtons();

        if(null == _status)
        {
            _status = Instantiate(Resources.Load<UICareerNavStatus>("UIPrefabs/Career/Navigation/UICareerStatusPanel"));
            Utility.SetParent(_status.transform, transform);
        }
        _status.Show();

        //if(null != _map)
        //    _map.Hide();
        if(null != _team)
            _team.Hide();
        if (null != _hero)
            _hero.Hide();
        if (null != _relation)
            _relation.Hide();
        if (null != _setting)
            _setting.Hide();
        if (null != _bag)
            _bag.Hide();
    }

    //public void OnButtonMapClick()
    //{
    //    int index = (int)ButtonType.Map;

    //    if (index == _buttonIndex)
    //        return;

    //    _buttonIndex = index;
    //    RefreshButtons();

    //    if(null == _map)
    //    {
    //        _map = Instantiate(Resources.Load<UICareerNavMap>("UIPrefabs/Career/Navigation/UICareerMapPanel"));
    //        Utility.SetParent(_map.transform, transform);
    //    }
    //    _map.Show();

    //    if(null != _status)
    //        _status.Hide();
    //    if(null != _team)
    //        _team.Hide();
    //    if (null != _hero)
    //        _hero.Hide();
    //    if (null != _relation)
    //        _relation.Hide();
    //    if (null != _setting)
    //        _setting.Hide();
    //    if (null != _bag)
    //        _bag.Hide();
    //}

    public void OnButtonTeamClick()
    {
        int index = (int)ButtonType.Team;

        if (index == _buttonIndex)
            return;

        _buttonIndex = index;
        RefreshButtons();

        if(null == _team)
        {
            _team = Instantiate(Resources.Load<UICareerNavTeam>("UIPrefabs/Career/Navigation/UICareerTeamPanel"));
            Utility.SetParent(_team.transform, transform);
        }
        _team.ShowPlayerTeam();

        if(null != _status)
            _status.Hide();
        //if(null != _map)
        //    _map.Hide();
        if (null != _hero)
            _hero.Hide();
        if (null != _relation)
            _relation.Hide();
        if (null != _setting)
            _setting.Hide();
        if (null != _bag)
            _bag.Hide();
    }

    public void OnButtonHeroPoolClick()
    {
        int index = (int)ButtonType.HeroPool;

        if (index == _buttonIndex)
            return;

        _buttonIndex = index;
        RefreshButtons();

        if (null == _hero)
        {
            _hero = Instantiate(Resources.Load<UICareerNavHero>("UIPrefabs/Career/Navigation/UICareerHeroPoolPanel"));
            Utility.SetParent(_hero.transform, transform);
        }
        _hero.Show();

        if (null != _status)
            _status.Hide();
        //if (null != _map)
        //    _map.Hide();
        if (null != _team)
            _team.Hide();
        if (null != _relation)
            _relation.Hide();
        if (null != _setting)
            _setting.Hide();
        if (null != _bag)
            _bag.Hide();
    }

    public void OnButtonRelationClick()
    {
        int index = (int)ButtonType.Relation;

        if (index == _buttonIndex)
            return;

        _buttonIndex = index;
        RefreshButtons();

        if (null == _relation)
        {
            _relation = Instantiate(Resources.Load<UICareerNavRelation>("UIPrefabs/Career/Navigation/UICareerRelationPanel"));
            Utility.SetParent(_relation.transform, transform);
        }
        _relation.Show();

        if (null != _status)
            _status.Hide();
        //if(null != _map)
        //    _map.Hide();
        if(null != _team)
            _team.Hide();
        if (null != _hero)
            _hero.Hide();
        if (null != _setting)
            _setting.Hide();
        if (null != _bag)
            _bag.Hide();
    }

    public void OnButtonSettingClick()
    {
        int index = (int)ButtonType.Setting;

        if (index == _buttonIndex)
            return;

        _buttonIndex = index;
        RefreshButtons();

        if (null == _setting)
        {
            _setting = Instantiate(Resources.Load<UICareerNavSetting>("UIPrefabs/Career/Navigation/UICareerSettingPanel"));
            Utility.SetParent(_setting.transform, transform);
        }
        _setting.Show();

        if (null != _status)
            _status.Hide();
        //if (null != _map)
        //    _map.Hide();
        if (null != _team)
            _team.Hide();
        if (null != _hero)
            _hero.Hide();
        if (null != _relation)
            _relation.Hide();
        if (null != _bag)
            _bag.Hide();
    }

    public void OnButtonBagClick()
    {
        int index = (int)ButtonType.Bag;

        if (index == _buttonIndex)
            return;

        _buttonIndex = index;
        RefreshButtons();

        if (null == _bag)
        {
            _bag = Instantiate(Resources.Load<UICareerBagPanel>("UIPrefabs/Career/StoreBag/UICareerBagPanel"));
            Utility.SetParent(_bag.transform, transform);
            _bag.GetComponent<RectTransform>().SetAsLastSibling();
        }
        _bag.Show();

        if (null != _status)
            _status.Hide();
        //if (null != _map)
        //    _map.Hide();
        if (null != _team)
            _team.Hide();
        if (null != _hero)
            _hero.Hide();
        if (null != _relation)
            _relation.Hide();
        if (null != _setting)
            _setting.Hide();
    }

    protected override bool UpdateHotKey()
    {
        if (!base.UpdateHotKey())
        {
            return false;
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            OnButtonLeftClick();
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            OnButtonRightClick();
        }

        return true;
    }

    public void OnButtonLeftClick()
    {
        if (_buttonIndex > 0)
        {
            DoButton((ButtonType)(_buttonIndex - 1));
        }
    }

    public void OnButtonRightClick()
    {
        if (_buttonIndex < _buttons.Length - 1)
        {
            DoButton((ButtonType)(_buttonIndex + 1));
        }
    }

    public void OpenTargetReltaion(uint npc)
    {
        _relation.ShowByID(npc);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        this.GetComponent<CanvasGroup>().alpha = 0F;
        this.GetComponent<CanvasGroup>().DOFade(1, 0.2F);

        if (argument.Length > 0)
        {
            ButtonType type = (ButtonType)argument[0];
            DoButton(type);
        }
        else
        {
            OnButtonStatusClick();
        }

        if (argument.Length > 1)
        {
            if (null != argument[1])
                _callback =argument[1] as Action;
        }
    }

    public override void Reopen()
    {
        base.Reopen();
        this.GetComponent<CanvasGroup>().alpha = 1F;
    }

    public override void Hide()
    {
        this.GetComponent<CanvasGroup>().alpha = 0F;
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);

        _buttonIndex = -1;

        if (_callback != null)
            _callback();
    }

    void RefreshButtons()
    {
        for (int i = 0; i < _buttons.Length; i++)
        {
            _buttons[i].SetActive(i == _buttonIndex);
        }

        _select.anchoredPosition = new Vector2(_buttons[_buttonIndex]._rect.anchoredPosition.x, _select.anchoredPosition.y);
    }

    void DoButton(ButtonType type)
    {
        switch (type)
        {
            case ButtonType.Status:
                OnButtonStatusClick();
                break;
            //case ButtonType.Map:
            //    OnButtonMapClick();
            //    break;
            case ButtonType.Team:
                OnButtonTeamClick();
                break;
            case ButtonType.HeroPool:
                OnButtonHeroPoolClick();
                break;
            case ButtonType.Setting:
                OnButtonSettingClick();
                break;
            case ButtonType.Bag:
                OnButtonBagClick();
                break;
            case ButtonType.Relation:
                OnButtonRelationClick();
                break;
        }
    }
}
