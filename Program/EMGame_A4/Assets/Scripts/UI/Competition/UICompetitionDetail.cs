using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UICompetitionDetail : UIBase
{
    protected EMCompetition _competition;
    protected EMSeason _season;
 
    public UICompetitionHome _home;
    public UICompetitionSchedule _schedule;
    public UICompetitionStatAll _stat;
    public UICompetitionAbout _about;
    public Dropdown _competitionSelect;
    private List<EMCompetition> _competitions;

    protected UICenter _center;

    private bool _init = false;

    protected override void Awake()
    {
        base.Awake();

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;
        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _center._title.ShowText("STRINGS.UI.LEAGUE_DETAIL.COMPETITION");

        _center._tabsName = new string[4];
        _center._tabsName[0] = "STRINGS.UI.LEAGUE_DETAIL.HOME";
        _center._tabsName[1] = "STRINGS.UI.LEAGUE_DETAIL.SCHEDULE";
        _center._tabsName[2] = "STRINGS.UI.LEAGUE_DETAIL.STAT";
        _center._tabsName[3] = "STRINGS.UI.LEAGUE_DETAIL.ABOUT";

        _center._tabsView = new RectTransform[4];
        _center._tabsView[0] = _home.GetComponent<RectTransform>();
        _center._tabsView[1] = _schedule.GetComponent<RectTransform>();
        _center._tabsView[2] = _stat.GetComponent<RectTransform>();
        _center._tabsView[3] = _about.GetComponent<RectTransform>();
        _center.ShowTime(false);

        _center._tabs[0].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Home);
        _center._tabs[1].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Schdule);
        _center._tabs[2].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Stat);
        _center._tabs[3].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, About);

        _competitionSelect.onValueChanged.AddListener(OnSeledctCompetition);
    }

    void OnSeledctCompetition(int index)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        ShowCompetitionDetail(_competitions[index].GetCurrentSeason().EMSeasonId);
    }

    void ShowCompetitionDetail(int competitionDataId)
    {
        _season = GameManager.Instance._game.GetSeason(competitionDataId);
        _competition = _season.GetCompetition();

        if (_competition.Const.abbreviation != "")
            _center._title.ShowText(_competition.Const.abbreviation);
        else _center._title.ShowText("STRINGS.UI.LEAGUE_DETAIL.COMPETITION");

        _center.ShowView(0);
        Home();
    }

    public void Home()
    {
        _home.Show(_season);
    }

    public void Schdule()
    {
        _schedule.Show(_season);
    }

    public void Stat()
    {
        _stat.Show(_season);
    }

    public void About()
    {
        _about.Show(_competition);
    }

    void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.CompetitionDetail, UIManager.CanvasType.normal);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        int competitionID = 0, index = -1, count = -1;
        if (!_init)
        {
            try
            {
                competitionID = GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().GetCurrentSeason().EMSeasonId;
                ShowCompetitionDetail(competitionID);
            }
            catch
            {
                Utility.LogError("Invalid Competition!");
            }
        }

        List<Dropdown.OptionData> options = new List<Dropdown.OptionData>();
        _competitions = new List<EMCompetition>();
        foreach (var cp in GameManager.Instance._game._competition)
        {
            count++;
            _competitions.Add(cp.Value);
            options.Add(new Dropdown.OptionData(Language.Instance.GetText(cp.Value.Const.name)));
            if(cp.Value.competitionId == competitionID % 1000)
            {
                index = count;
            }
        }

        _competitionSelect.gameObject.SetActive(false);
        if (GameManager.Instance._debugMode)
        {
            _competitionSelect.gameObject.SetActive(true);
            _competitionSelect.ClearOptions();
            _competitionSelect.AddOptions(options);

            if (!_init)
            {
                if (index >= 0)
                    _competitionSelect.value = index;
                else
                    _competitionSelect.value = _competitions.Count - 1;
                _init = true;
            }

            if (argument.Length <= 0)
            {
                OnSeledctCompetition(_competitionSelect.value);
                return;
            }
        }

        int competitionDataId;
        if(int.TryParse(argument[0].ToString(),out competitionDataId))
        {
            ShowCompetitionDetail(competitionDataId);
        }
    }

}
