using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using XL.Game.Language;

public class UIEmailContentJoinLeagueGame : UIEmailContentItem
{
    private int[] PickMember;
    public bool[] _selected;
    protected EMTeam _team;
    public UIScrollView2 _players;
    public Transform _content;
    public Text _competitionDialog;
    public TextMeshProUGUI _competitionDetail;
    public UICompetitionIcon _logo;
    public Text _haveSelectedNum;
    public Text _totleTeamNum;
    public Button _autoPickBtn;
    public Button _confirmBtn;
    public Text _teamsNum;
    public Text _prizePool;
    public Text _tips;
    public GameObject _ShineBG;

    private int SelectedNum;
    private int MaxSelectedNum = 10000;
    private EMGameType _type;

    private void Awake()
    {
        _team = GameManager.Instance._game.GetPlayerTeam();
        _players.Init(new UIScrollView2.ItemUpdateDeleget(OnPlayerItemUpdate));
        _totleTeamNum.transform.parent.GetComponent<Text>().text = Language.Instance.GetText("word.playerselection");
        _teamsNum.transform.parent.GetComponent<Text>().text = Language.Instance.GetText("word.teamscount");
        _autoPickBtn.transform.GetChild(0).GetComponent<Text>().text = Language.Instance.GetText("word.autopick");
        _autoPickBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Autopick);
        _confirmBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Confirm);
    }

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);

        _team = GameManager.Instance._game.GetPlayerTeam();
        int season = (int)_data.data;

        for (int i = 0; i < GameManager.Instance._game.GetPlayerTeams().Count; i++)
        {
            EMTeam _playerTeam = GameManager.Instance._game.GetTeam(GameManager.Instance._game.GetPlayerTeams()[i]);
            if(_playerTeam.GetCurrentLeague().GetCurrentSeason().EMSeasonId == season)
            {
                _team = _playerTeam;
                _type = _team._data.game;
                break;
            }
        }
        if (!_data.Responed)
        {
            _selected = new bool[_team._data.members.Count];
            SelectedNum = 0;
            _haveSelectedNum.text = "" + SelectedNum;
            PickMember = new int[_team._data.members.Count];
        }
            
        _players.Reload(_team._data.members.Count);
        _competitionDialog.text = _data.content;
        _totleTeamNum.text = "/" + 5;
            
        _teamsNum.text = ""+_team.GetCurrentLeague().Const.teamCount;

        _prizePool.text = Utility.GetMoneyWithSymbol(Convert.ToInt64(_team.GetCurrentLeague().Const.bonus),GameConst.CurrencyType());
        _logo.Show(_team.GetCurrentLeague().GetCurrentSeason().GetCompetition());
        _competitionDetail.text = "<link=\"league:" + _team.GetCurrentLeague().GetCurrentSeason().EMSeasonId.ToString() + "\">" + Language.Instance.GetText("word.leaguedetail") + "</link>";

        if (!_data.Responed)
        {
            _autoPickBtn.interactable = true;
        }
        else
        {
            _autoPickBtn.interactable = false;
        }
    }

    bool OnPlayerItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;
        
        if (_team == null || index >= _team._data.members.Count)
            return false;
        UIEmaiJoinGameItem joinItme = item.GetComponent<UIEmaiJoinGameItem>();

        if (!_data.Responed)
        {
            joinItme.MemberToggle.GetComponent<Toggle>().interactable = true;
            EventTriggerListener.Get(joinItme.BTN.gameObject).onClick = BtnClick;
        }
        else
        {
            joinItme.MemberToggle.GetComponent<Toggle>().interactable = false;
            joinItme.BTN.GetComponent<EventTriggerListener>().enabled = false;
        }
        
        if (_selected[index])
            joinItme.MemberToggle.GetComponent<Toggle>().isOn = true;
        else
            joinItme.MemberToggle.GetComponent<Toggle>().isOn = false;

        joinItme.Show(index, _team._data.members[index], _selected[index]);
        //joinItme.OnSelectedChange = HandleSelectedChange;
        return true;
    }

    void BtnClick(GameObject btn)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        int index = Convert.ToInt32(btn.transform.parent.name);
        if (btn.transform.parent.Find("Toggle").GetComponent<Toggle>().isOn)
        {
            _selected[index] = false;
            btn.transform.parent.Find("Toggle").GetComponent<Toggle>().isOn = false;
            SelectedNum--;
            PickMember[index] = 0;
        }
        else
        {
            _selected[index] = true;
            btn.transform.parent.Find("Toggle").GetComponent<Toggle>().isOn = true;
            SelectedNum++;
            PickMember[index] = _team._data.members[index];
        }
        if (SelectedNum < 0)
            SelectedNum = 0;
        _haveSelectedNum.text = "" + SelectedNum;
        _tips.gameObject.SetActive(false);
    }

    //void HandleSelectedChange(int index,bool value)
    //{
    //    _selected[index] = value;
    //    if (value)
    //    {
    //        SelectedNum++;
    //        PickMember[index] = _team._data.members[index];
    //    }
    //    else
    //    {
    //        SelectedNum--;
    //        PickMember[index] = 0;
    //    }
    //    if (SelectedNum < 0)
    //        SelectedNum = 0;
    //    _haveSelectedNum.text = "" + SelectedNum;
    //    _tips.gameObject.SetActive(false);
    //}

    void Autopick()
    {
        if (_team._data.members.Count <= MaxSelectedNum)
        {
            PickMember = new int[_team._data.members.Count];
            for (int i = 0; i < _team.GetAllTeamMember().Count; i++)
            {
                _selected[i] = true;
                PickMember[i] = _team._data.members[i];
            }
            SelectedNum = _team.GetAllTeamMember().Count;
            _haveSelectedNum.text = "" + _team.GetAllTeamMember().Count;
        }
        else
        {
            PickMember = new int[MaxSelectedNum];
            for (int i = 0; i < MaxSelectedNum; i++)
            {
                _selected[i] = true;
                PickMember[i] = _team._data.members[i];
            }
            _haveSelectedNum.text = "" + MaxSelectedNum;
        }
        _tips.gameObject.SetActive(false);
        _players.Refresh();
    }

    void Confirm()
    {
        base.OnClickConfirm();

        if (SelectedNum < MaxSelectedNum)
        {
            string str = "";
            if (SelectedNum < 5)
            {
                _tips.gameObject.SetActive(true);
                //您选择注册的选手小于5人次，请重新选择
                str = Language.Instance.GetText("word.lowthanfive");
                _tips.text = str;
                return;
            }
            //else
            //{
            //    //您选择注册的选手人次未达上限，是否只注册已选择人员
            //    str = Language.Instance.GetText("word.unuptomax");
            //    _tips.text = str;
            //}
        }

        //if(null == GameManager.Instance._game._registerMembers)
        //{
        //    GameManager.Instance._game._registerMembers = new List<List<int>>();
        //    GameManager.Instance._game._registerMembers.Add(new List<int>());
        //    GameManager.Instance._game._registerMembers.Add(new List<int>());
        //}

        //GameManager.Instance._game._registerMembers[(int)_type] = GetPickMembers();
        _autoPickBtn.interactable = false;
        _tips.gameObject.SetActive(false);
        _players.Refresh();
    }

    List<int> GetPickMembers()
    {
        List<int> pickMembers = new List<int>();

        for (int i = 0; i < PickMember.Length; i++)
        {
            pickMembers.Add(PickMember[i]);
        }

        return pickMembers;
    }
}
