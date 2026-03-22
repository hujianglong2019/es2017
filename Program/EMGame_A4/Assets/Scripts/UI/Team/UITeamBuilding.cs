using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UITeamBuilding : UIBase
{
    [HideInInspector]
    public List<int> _selectedFirst;
    [HideInInspector]
    public List<int> _selected;

    public RectTransform _content, _activityContent, _playerContent;

    public UINavigation _navigation;
    public List<UITeamRelationActivity> _activities;

    public Button _btnLeft, _btnRight, _btnConfirm;

    public UIScalePanel _playerScalePanel;
    public GameObject _warning1, _warning2, _warningWaitAndSee, _row2Locked;
    public GameObject[] _row;
    public List<List<UITeamBuildingPlayer>> _players;

    public Text _summaryText;

    public RectTransform _scrollContent;

    private EMTeam _myTeam;
    public EMTeam myTeam { get { return _myTeam; } }

    [HideInInspector]
    public LuaManager.CfgTeamBuilding currentCfgTeamBuilding;

    private int _index;
    private List<int> _currentActivities;
    private List<int> _avaliableActivities;

    private bool _init;

    protected override void Update()
    {
        base.Update();

        if(null != currentCfgTeamBuilding && (_selectedFirst.Count + _selected.Count) >= currentCfgTeamBuilding.memberCount[0])
        {
            _btnConfirm.interactable = true;
        }
        else
        {
            _btnConfirm.interactable = false;
        }

        _row2Locked.SetActive(null != currentCfgTeamBuilding && _selectedFirst.Count == 0);
    }

    void Init()
    {
        if(!_init)
        {
            _players = new List<List<UITeamBuildingPlayer>>();
            List<UITeamBuildingPlayer> _palyerRow1 = new List<UITeamBuildingPlayer>();
            _palyerRow1.AddRange(_row[0].GetComponentsInChildren<UITeamBuildingPlayer>());
            List<UITeamBuildingPlayer> _palyerRow2 = new List<UITeamBuildingPlayer>();
            _palyerRow2.AddRange(_row[1].GetComponentsInChildren<UITeamBuildingPlayer>());
            _players.Add(_palyerRow1);
            _players.Add(_palyerRow2);

            _btnLeft.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnBtnLeftClick);
            _btnRight.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnBtnRightClick);

            _init = true;
        }
    }

    void Reset()
    {
        //currentCfgTeamBuilding = null;
        _selectedFirst = new List<int>();
        _selected = new List<int>();
        _summaryText.text = "";
        _warningWaitAndSee.SetActive(false);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _scrollContent.anchoredPosition = Vector2.zero;

        Init();

        _myTeam = GameManager.Instance._game.GetPlayerTeam();

        _avaliableActivities = GameManager.Instance._game._staffManager._teamBuildingAvaliable;

        _index = 0;
        currentCfgTeamBuilding = null;

        _navigation.Show(_avaliableActivities.Count % _activities.Count == 0 ? _avaliableActivities.Count / _activities.Count : (_avaliableActivities.Count / _activities.Count + 1));

        Reset();

        RefreshActivity(true);

        ShowPlayerWarning();
    }

    public override void Reopen()
    {
        base.Reopen();
        Open();
    }

    public void OnBtnConfirmClick()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        List<int> members = new List<int>();
        members.AddRange(_selectedFirst);
        members.AddRange(_selected);

        if(members.Count > currentCfgTeamBuilding.memberCount[1] || members.Count < currentCfgTeamBuilding.memberCount[0])
        {
            Utility.LogError("Wronge Team Building Member Count !!!");
            return;
        }

        GameManager.Instance._game._staffManager.StartTeamBuildingPlan(currentCfgTeamBuilding.id, members, currentCfgTeamBuilding.time);

        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.TeamBuilding, UIManager.CanvasType.normal);

        UIManager.Instance.RefreshActiveUI();
    }

    public void OnBtnCancelClick()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.TeamBuilding, UIManager.CanvasType.normal);
    }

    public void OnActivityClick(int index)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        for (int i = 0; i < _activities.Count; i++)
        {
            _activities[i]._select.SetActive(i == index);
        }

        Reset();

        currentCfgTeamBuilding = LuaManager.Instance.GetCfgTeamBuilding(_avaliableActivities[_index + index]);

        ShowPlayer();
    }

    public void OnPlayerClick()
    {
        if(null == currentCfgTeamBuilding || _selectedFirst.Count <= 0)
        {
            _summaryText.text = "";
            return;
        }

        string content = "";
        switch(currentCfgTeamBuilding.type)
        {
            case EMTeamBuildingType.Emotion:
                if(_selected.Count <= 0)
                {
                    _summaryText.text = "";
                    return;
                }
                content += string.Format(Language.Instance.GetText("STRINGS.UI.TEAMRELATION.EMOTIONEFFECT"), GameManager.Instance._game.GetTeamMember(_selected[0])._data.nickName);
                break;
            case EMTeamBuildingType.Morale:
                string players = GameManager.Instance._game.GetTeamMember(_selectedFirst[0])._data.nickName;
                for (int i = 0; i < _selected.Count; i++)
                {
                    players += " , " + GameManager.Instance._game.GetTeamMember(_selected[i])._data.nickName;
                }
                content += string.Format(Language.Instance.GetText("STRINGS.UI.TEAMRELATION.MORALEEFFECT"), players);
                break;
            case EMTeamBuildingType.Normal:
                if (_selected.Count <= 0)
                {
                    _summaryText.text = "";
                    return;
                }
                string allPlayers = GameManager.Instance._game.GetTeamMember(_selectedFirst[0])._data.nickName;
                for (int i = 0; i < _selected.Count; i++)
                {
                    allPlayers += " , " + GameManager.Instance._game.GetTeamMember(_selected[i])._data.nickName;
                }
                content += string.Format(Language.Instance.GetText("STRINGS.UI.TEAMRELATION.PERSONALITYEFFECT"), allPlayers);
                //for (int i = 0; i < _selected.Count; i++)
                //{
                //    content += " , " + string.Format(Language.Instance.GetText("teambuilding.personalityeffectother{0:S}"), GameManager.Instance._game.GetTeamMember(_selected[i])._data.nickName);
                //}
                content += ".";
                break;
        }

        _summaryText.text = content;
    }

    private void RefreshActivity(bool resetSelect = false)
    {
        for (int i = _index; i < _index + _activities.Count; i++)
        {
            if(_index < _avaliableActivities.Count && i < _avaliableActivities.Count)
            {
                _activities[i - _index].Show(_avaliableActivities[i], resetSelect);
                _activities[i - _index].gameObject.SetActive(true);
            }
            else
            {
                _activities[i - _index].gameObject.SetActive(false);
            }
        }

        _btnLeft.interactable = _index > 0;
        _btnRight.interactable = _index < _avaliableActivities.Count - _activities.Count;
    }

    private void OnBtnLeftClick()
    {
        _index -= _activities.Count;
        _navigation.ChangeToIndex(((_index + 1) % _activities.Count == 0 ? ((_index + 1) / _activities.Count - 1) : (_index + 1) / _activities.Count) + 1);
        RefreshActivity();

        for (int i = 0; i < _activities.Count; i++)
        {
            _activities[i]._select.SetActive(_activities[i]._teamBuilding != null &&_activities[i]._teamBuilding == currentCfgTeamBuilding);
        }
    }

    private void OnBtnRightClick()
    {
        _index += _activities.Count;
        _navigation.ChangeToIndex(((_index + 1) % _activities.Count == 0 ? ((_index + 1) / _activities.Count - 1) : (_index + 1) / _activities.Count) + 1);
        RefreshActivity();

        for (int i = 0; i < _activities.Count; i++)
        {
            _activities[i]._select.SetActive(_activities[i]._teamBuilding != null && _activities[i]._teamBuilding == currentCfgTeamBuilding);
        }
    }

    public void OnNevigationClick(GameObject button)
    {
        int index = (int.Parse(button.name) - 1) * _activities.Count;

        if (index < _index)
        {
            while (index < _index)
            {
                OnBtnLeftClick();
            }
        }
        else if(index > _index)
        {
            while (index > _index)
            {
                OnBtnRightClick();
            }
        }
    }

    private void ShowPlayerWarning()
    {
        _warning1.SetActive(true);
        _warning2.SetActive(true);
        _row[1].SetActive(false);
        _row[0].SetActive(false);
    }

    private void ShowPlayer()
    {
        _warning1.SetActive(false);
        _warning2.SetActive(false);
        _row[1].SetActive(true);
        _row[0].SetActive(true);

        bool needWaitAndSee = currentCfgTeamBuilding.type == EMTeamBuildingType.Emotion ? true : false;

        for (int i = 0; i < _players.Count; i++)
        {
            for (int j = 0; j < _players[i].Count; j ++)
            {
                if (j < _myTeam._data.members.Count)
                {
                    EMTeamMember member = GameManager.Instance._game.GetTeamMember(_myTeam._data.members[j]);
                    if (null != member)
                    {
                        _players[i][j].Show(member);
                        _players[i][j].gameObject.SetActive(true);

                        if(j == 1 && needWaitAndSee)
                        {
                            if(member.HaveWaitAndSee())
                            {
                                needWaitAndSee = false;
                            }
                        }
                    }
                }
                else
                {
                    _players[i][j].gameObject.SetActive(false);
                }
            }
        }

        if (needWaitAndSee)
            _warningWaitAndSee.SetActive(true);
    }
}
