using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerMain : UIBase
{
    public Button _btnExit,_btnEsc;
    public Text _gameDate, _time, _weekday,_location, _league, _ladder, _stamina, _SNSTitle, _SNSLevel, _matchDays, _matchDate, _matchTeam, _locationParent;
    public Image _icon, _matchTeamIcon;

    public RectTransform _timeParent, _matchParent;

    public List<UICareerMainNpcItem> _items;
    public List<UICareerMainNpcItem> _npcs;
    public UICareerMainMap _map;

    protected override void Awake()
    {
        base.Awake();

        _btnExit.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Scene_Exit, OnExit);
        _btnEsc.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnEsc);

        EMCareerGame.OnEnterScene = OnEnterScene;
        EMCareerGame.CurrentDateChangeDelegte = (Action)Delegate.Remove(EMCareerGame.CurrentDateChangeDelegte, new Action(this.OnDateChanged));
        EMCareerGame.CurrentDateChangeDelegte = (Action)Delegate.Combine(EMCareerGame.CurrentDateChangeDelegte, new Action(this.OnDateChanged));
        EMCareerPlayer.OnFansChange = OnFansChange;
        EMCareerPlayer.OnStaminaChange = OnStaminaChange;
    }

    void OnStaminaChange()
    {
        _stamina.text = GameManager.Instance._careerGame._player._staminaCurrent + "/" + GameManager.Instance._careerGame._player._staminaLimit;
    }

    void OnFansChange()
    {
        _SNSLevel.text = GameManager.Instance._careerGame._player.SNSLevel.ToString();
        _SNSTitle.text = GameManager.Instance._careerGame._player.SNSTitle;
    }

    void OnEnterScene(CfgCareerScene scene)
    {
        if (scene != null)
            _location.text = LanguageManager.Instance.GetText(scene._name);
        else _location.text = "";

        if(scene._parentSceneID!=0)
        {
            CfgCareerScene sceneParent = GameManager.Instance._careerGame._sceneManager.GetScene(scene._parentSceneID);
            if(sceneParent!=null)
                _locationParent.text = LanguageManager.Instance.GetText(sceneParent._name);
        }
        else
        {
            _locationParent.text = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.MAP.BIGMAP");
        }
    }

    void OnDateChanged()
    {
        _gameDate.text = GameManager.Instance._careerGame.CurrentDate.ToString("MM/dd");
        _weekday.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CALENDAR." + GameManager.Instance._careerGame.CurrentDate.DayOfWeek.ToString().ToUpper());
        _time.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.COMMON.TIME" + GameManager.Instance._careerGame.DayScheduleIndex);

        if (GameManager.Instance._careerGame.CurrentScene != null)
            OnEnterScene(GameManager.Instance._careerGame.CurrentScene);

        if (GameManager.Instance._careerGame.DayScheduleIndex == 0)
        {
            _icon.sprite = ResourceManager.FindSprite("UI/CareerUI2", "icon_sun");
        }
        else if (GameManager.Instance._careerGame.DayScheduleIndex == 1)
        {
            _icon.sprite = ResourceManager.FindSprite("UI/CareerUI2", "icon_training");
        }
        else if (GameManager.Instance._careerGame.DayScheduleIndex == 2)
        {
            _icon.sprite = ResourceManager.FindSprite("UI/CareerUI2", "icon_moon");
        }

        _league.text = XL.Game.Language.Language.Instance.GetText(GameManager.Instance._careerGame._playerTeamTitle);
        _ladder.text = string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.PRACTICE.LADDER_S_SCORE"), GameManager.Instance._careerGame._player._ladderScore.ToString());

        //Match
        bool matchExits = false;
        DateTime time = GameManager.Instance._careerGame.CurrentDate;
        int days = 0;
        while (true)
        {
            days++;
            time = time.AddDays(1);
            if (time > GameManager.Instance._careerGame._scheduleManager.EndDay)
                break;

            CfgCareerScheduleDay cfg = GameManager.Instance._careerGame._scheduleManager.GetScheduleOfTheDay(time);
            if (null != cfg)
            {
                foreach (var item in cfg._schedules)
                {
                    if (null != item && item._type == EMCareerScheduleType.Event)
                    {
                        foreach (var e in item._events)
                        {
                            if (e._type == CareerActionType.PlayMatch)
                            {
                                matchExits = true;

                                _matchDate.text = GameConst.CurrentTimeFormatCareer(time);
                                _matchDays.text = days.ToString();

                                _matchParent.gameObject.name = e._team.ID.ToString();
                                CfgCareerTeam cfgTeam = GameManager.Instance._careerGame._teamManager.GetTeam(e._team.ID);
                                if(null != cfgTeam)
                                {
                                    _matchTeamIcon.sprite = cfgTeam._imageIcon;
                                    _matchTeam.text = XL.Game.Language.Language.Instance.GetText(cfgTeam._name);
                                }

                                break;
                            }
                        }
                    }
                }

                if (matchExits)
                    break;
            }
        }
    }

    void OnExit()
    {
        if(_map.gameObject.activeSelf && _map._curretnScene == 0)
        {
            if (GameManager.Instance._careerGame.CurrentScene != null)
                OnEnterScene(GameManager.Instance._careerGame.CurrentScene);
            _map.Init();
            Utility.SetActive(_map.gameObject,false);
            EMCareerGameRender.Instance.Refresh();
            return;
        }

        CfgCareerScene cfg = GameManager.Instance._careerGame._sceneManager.GetScene(_map._curretnScene);
        if (cfg == null)
            cfg = GameManager.Instance._careerGame.CurrentScene;

        HideItem();
        _map.Show(cfg._parentSceneID);

        if(cfg._parentSceneID!=0)
        {
            CfgCareerScene sceneParent = GameManager.Instance._careerGame._sceneManager.GetScene(cfg._parentSceneID);
            if (sceneParent._parentSceneID != 0)
            {
                CfgCareerScene sceneParentParent = GameManager.Instance._careerGame._sceneManager.GetScene(sceneParent._parentSceneID);
                if (sceneParentParent != null)
                    _locationParent.text = LanguageManager.Instance.GetText(sceneParentParent._name);
            }
            else
            {
                _locationParent.text = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.MAP.BIGMAP");
            }
        }
        else
        {
            _locationParent.text = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.MAP.EXIT");
        }
     
    }

    void OnEsc()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerNavigationBar, UIManager.CanvasType.top);
    }

    protected override void Update()
    {
        if (GameManager.Instance._careerGame.DayIndex <= 1)
        {
            return;
        }

        if (UIManager.Instance._UIListTop.Count > 0)
        {
            if (UIManager.Instance._UIListTop[UIManager.Instance._UIListTop.Count - 1] != this)
            {
                return;
            }
        }

        if (Input.GetKeyDown(KeyCode.Q) && _btnExit.gameObject.activeSelf)
        {
            OnExit();
        }
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);
        OnDateChanged();
        HideItem();
        EMCareerGameRender.Instance.OnRefreshNpcs = OnRefreshNpcs;
        EMCareerGameRender.Instance.Refresh();

        Utility.SetActive(_timeParent.gameObject, false);
        Utility.SetActive(_timeParent.gameObject, true);

        Utility.SetActive(_btnExit.gameObject, false);
        Utility.SetActive(_btnExit.gameObject, true);

        Utility.SetActive(_map.gameObject, false);
        _map.Init();

        //引导功能 第一天关闭部分功能
        if (GameManager.Instance._careerGame.DayIndex <= 1)
        {
            Utility.SetActive(_timeParent.gameObject, false);
            Utility.SetActive(_btnExit.gameObject, false);
            Utility.SetActive(_matchParent.gameObject, false);
        }
        else
        {
            Utility.SetActive(_timeParent.gameObject, true);
            Utility.SetActive(_btnExit.gameObject, true);
            Utility.SetActive(_matchParent.gameObject, true);
        }

        OnStaminaChange();
        OnFansChange();
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);
    }

    void HideItem()
    {
        foreach (var item in _npcs)
        {
            Utility.SetActive(item.gameObject, false);
        }

        foreach (var item in _items)
        {
            Utility.SetActive(item.gameObject, false);
        }
    }

    void OnRefreshNpcs(List<EMCareerNPCRender> npsRender)
    {
        foreach(var item in _npcs)
        {
            Utility.SetActive(item.gameObject, false);
        }
        foreach (var item in _items)
        {
            Utility.SetActive(item.gameObject, false);
        }

        List<EMCareerNPCRender> npcs = new List<EMCareerNPCRender>();
        List<EMCareerNPCRender> items = new List<EMCareerNPCRender>();
        foreach (var item in npsRender)
        {
            CfgCareerNPC cfgNPC = GameManager.Instance._careerGame._npcManager.GetNpc(item.Id);
            if (null != cfgNPC && !cfgNPC._hideInScene)
            {
                npcs.Add(item);
            }
            else
            {
                SceneElement sceneElement = item.gameObject.GetComponent<SceneElement>();
                if (null != sceneElement)
                {
                    if (sceneElement._isItem)
                        items.Add(item);
                    else npcs.Add(item);
                }
            }
        }

        for (int i=0;i< npcs.Count;i++)
        {
            if(i>= _npcs.Count)
            {
                UICareerMainNpcItem item = GameObject.Instantiate(_npcs[0]);
                item.transform.SetParent(_npcs[0].transform.parent);
                item.transform.localScale = Vector3.one;
                _npcs.Add(item);
            }
            float w = _npcs[i].GetComponent<RectTransform>().sizeDelta.x;
            _npcs[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(10 + w * i, 0);
            _npcs[i].Show(i, npcs[i]);
            _npcs[i].DoTweening_DOAnchorPosY(-300, 0, 1F);
        }

        for (int i = 0; i < items.Count; i++)
        {
            if (i >= _items.Count)
            {
                UICareerMainNpcItem item = GameObject.Instantiate(_items[0]);
                item.transform.SetParent(_items[0].transform.parent);
                item.transform.localScale = Vector3.one;
                _items.Add(item);
            }

            float h = _items[i].GetComponent<RectTransform>().sizeDelta.y;
            _items[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(0, h * 2 * i);
            _items[i].Show(i, items[i]);
            _items[i].DoTweening_DOAnchorPosX(300, 0, 1F);
        }
    }

    public void OpenStatus()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Click, false, 0);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerNavigationBar, UIManager.CanvasType.top, UICareerNavigationBar.ButtonType.Status);
    }

    public void OpenSNS()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Click, false, 0);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerSNSPhone, UIManager.CanvasType.normal);
    }

    public void OpenOpTeam()
    {
        uint team = 0;
        if(uint.TryParse(_matchParent.gameObject.name, out team))
        {
            CfgCareerTeam cfgTeam = GameManager.Instance._careerGame._teamManager.GetTeam(team);
            if (null != cfgTeam)
            {
                List<int> members = new List<int>();
                for (int i = 0; i < cfgTeam._members.Length; i++)
                {
                    members.Add(-(int)cfgTeam._members[i].ID);
                }
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerTeamMember, UIManager.CanvasType.top, members[0], members, null, false, null);
            }
        }
    }
}
