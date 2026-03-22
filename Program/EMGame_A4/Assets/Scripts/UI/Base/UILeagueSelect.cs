using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UILeagueSelect : UIBase
{
    public UIScrollView2 _leagues;
    public UICompetitionIcon _detail;
    public List<UIClubIcon> _teams;
    public float _height = 128;
    public RectTransform _total;
    public RectTransform[] _average;

    public GameObject _heroInfo;

    private bool _init;
    private List<int> _allLeagues;
    private EMGameType _game;
    private EMDivision _division;

    void Init()
    {
        if(!_init)
        {
            _leagues.Init(new UIScrollView2.ItemUpdateDeleget(OnLeagueUpdate));
            _init = true;
        }
    }

    bool OnLeagueUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _allLeagues.Count)
            return false;

        item.name = index.ToString();
        item.GetComponent<UICompetitionIcon>().Show(_allLeagues[index]);

        CfgCompetition com = LuaManager.Instance._cfgEMSeason[_allLeagues[index]];

        Transform tip = item.transform.Find("tip");
        if(tip!=null && tip.GetComponent<TextScript>()!=null)
        {
            if(com.level == 2)
            {
                tip.GetComponent<TextScript>().ShowText("STRINGS.UI.LEAGUESELECT.TIP_SIMPLE");
            }
            else if (com.level == 3)
            {
                tip.GetComponent<TextScript>().ShowText("STRINGS.UI.LEAGUESELECT.TIP_NORMAL");
            }
            else if (com.level == 4)
            {
                tip.GetComponent<TextScript>().ShowText("STRINGS.UI.LEAGUESELECT.TIP_HARD");
            }
        }

        Transform level =  item.transform.Find("level");
        if (level != null && level.GetComponent<TextScript>() != null)
        {
            if (com.level == 2)
            {
                level.GetComponent<TextScript>().ShowText("STRINGS.UI.LEAGUESELECT.LEVEL_SIMPLE");
            }
            else if (com.level == 3)
            {
                level.GetComponent<TextScript>().ShowText("STRINGS.UI.LEAGUESELECT.LEVEL_NORMAL");
            }
            else if (com.level == 4)
            {
                level.GetComponent<TextScript>().ShowText("STRINGS.UI.LEAGUESELECT.LEVEL_HARD");
            }
        }

        return true;
    }

    void ShowLeague(int index)
    {
        _detail.Show(_allLeagues[index]);

        List<EMTeam> teams = new List<EMTeam>();
        foreach (var t in LuaManager.Instance._cfgEMSeason[_allLeagues[index]].fixedClubs)
        {
            teams.Add(GameManager.Instance._game.GetClub(t).mainTeam);
        }

        if (_game == EMGameType.MOBA)
        {
            for (int i = 0; i < 5; i++)
            {
                float value = 0;
                foreach (var team in teams)
                {
                    if (team._data.members.Count > i)
                        value += GameManager.Instance._game.GetTeamMember(team._data.members[i]).MemberSkillCost;
                }
                _average[i].sizeDelta = new Vector2(_height * value / 100 / teams.Count, _average[i].sizeDelta.y);
            }

            float averageHeight = 0;
            foreach (var item in _average)
            {
                averageHeight += item.sizeDelta.x;
            }
            _total.sizeDelta = new Vector2(averageHeight / _average.Length, _total.sizeDelta.y);

            Utility.SetActive(_heroInfo, true);
        }
        else
        {
            Utility.SetActive(_heroInfo, false);
        }

        for (int i = 0; i < _teams.Count; i++)
        {
            if(i < 11)
                _teams[i].ShowIcon(teams[i].GetClub());
        }
    }

    public override void Open(params object[] argument)
    {
        Init();
        base.Open(argument);

        _game = GameManager.Instance._game.gameType;
        _division = GameManager.Instance._game._newData.division;

        _allLeagues = new List<int>();
        for(int i = 2; i <= 4; i ++)
            _allLeagues.Add(LuaManager.Instance.GetCompetition(i, _game, _division).id);

        int select = _leagues.SelectedIndex;

        _leagues.Reload(_allLeagues.Count);
        _leagues.SelectedIndex = select >= 0 ? select : 0;
        ShowLeague(_leagues.SelectedIndex);
    }

    public void SelectLeague(GameObject item)
    {
        int index = int.Parse(item.name);
        _leagues.SelectedIndex = index;
        ShowLeague(index);
    }

    public void Back()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "STRINGS.UI.LEAGUESELECT.EXITTOMENU", UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(ExitToMenuCallback));
    }

    void ExitToMenuCallback(UIDialogBtnStat stat)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            UIManager.Instance.ClearAllUI();
            UIManager.Instance.Command(UIOperation.Show, UIModelName.Login, UIManager.CanvasType.normal);
        }
    }

    public void Confirm()
    {
        int level = _leagues.SelectedIndex + 2;
        //LuaManager.CfgPlayerMemberRandom _memberRandom = LuaManager.Instance.GetCfgPlayerMemberRandom(_game, _division, level);
        //LuaManager.CfgPlayerStaffRandom _staffRandom = LuaManager.Instance.GetCfgPlayerStaffRandom(_game, _division, level);

        GameManager.Instance._game.InitPlayerCompetitionData(_division, level);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.GameSetting, UIManager.CanvasType.top);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamInit, UIManager.CanvasType.normal, level, _game, _division);
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.LeagueSelect, UIManager.CanvasType.normal);
    }
}
