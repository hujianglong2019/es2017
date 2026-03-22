using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UICompetitionSchedule : MonoBehaviour {

    protected EMSeason _season;
    protected EMSeason _higherSeason;
    protected List<EMMatch> _matches;

    public UIScrollView2 _scheduleView;
    public Dropdown _schedulePhase;
    public Dropdown _scheduleRound;

    protected Dictionary<int, CompetitionPhase> _dropIndexToPhase = new Dictionary<int, CompetitionPhase>();

    void Awake()
    {
        _schedulePhase.onValueChanged.AddListener(this.OnPhaseChange);
        _scheduleRound.onValueChanged.AddListener(this.OnRoundChange);
    }

    bool OnScheduleItem(bool init, int index, GameObject item)
    {
        if (_matches ==null || _matches.Count <= index)
            return false;

        if (!init)
        {
            UICompetitionScheduleItem matchItem = item.GetComponent<UICompetitionScheduleItem>();
            matchItem.ShowMatch(_season, _matches[index]);
        }

        return true;
    }

    void OnPhaseChange(int value)
    {
        CompetitionPhase phase =  _dropIndexToPhase[value];

        List<Dropdown.OptionData> rounds = new List<Dropdown.OptionData>();
 
        if(phase == CompetitionPhase.Regular)
        {
            for (int i = 0; i < _season._regularRoundDayOfYear.Count; i++)
            {
                Dropdown.OptionData data = new Dropdown.OptionData();
                string round = Language.Instance.GetText("STRINGS.UI.LEAGUE_DETAIL.ROUND_0D");
                string roundtext = string.Format(round, i + 1);
                data.text = roundtext;
                rounds.Add(data);
            }
        }
        else if(phase == CompetitionPhase.Relegation)
        {
            for (int i = 0; i < _season._relegationRoundDayOfYear.Count; i++)
            {
                Dropdown.OptionData data = new Dropdown.OptionData();
                string round = Language.Instance.GetText("STRINGS.UI.LEAGUE_DETAIL.ROUND_0D");
                string roundtext = string.Format(round, i + 1);
                data.text = roundtext;
                rounds.Add(data);
            }
        }
        else if (phase == CompetitionPhase.Promotion)
        {
            _higherSeason = _season.GetHighLevelCompetitionSeason();
            for (int i = 0; i < _higherSeason._relegationRoundDayOfYear.Count; i++)
            {
                Dropdown.OptionData data = new Dropdown.OptionData();
                string round = Language.Instance.GetText("STRINGS.UI.LEAGUE_DETAIL.ROUND_0D");
                string roundtext = string.Format(round, i + 1);
                data.text = roundtext;
                rounds.Add(data);
            }
        }

        _scheduleRound.ClearOptions();
        _scheduleRound.AddOptions(rounds);
        _scheduleRound.value = 0;
        OnRoundChange(_scheduleRound.value);
    }

    void OnRoundChange(int value)
    {
        _matches = new List<EMMatch>();

        CompetitionPhase phase = _dropIndexToPhase[_schedulePhase.value];
        if (phase == CompetitionPhase.Regular)
        {
            _matches = _season.GetMatchs(phase, value);
        }
        else if(phase == CompetitionPhase.Relegation)
        {
            _matches = _season.GetMatchs(phase, value);
        }
        else if (phase == CompetitionPhase.Promotion)
        {
            _matches = _higherSeason.GetMatchs(CompetitionPhase.Relegation, value);
        }

        _scheduleView.Reload(_matches.Count);
    }

    public void Show(EMSeason season)
    {
        _season = season;
        _higherSeason = _season.GetHighLevelCompetitionSeason();

        _scheduleView.Init(new UIScrollView2.ItemUpdateDeleget(this.OnScheduleItem));

        _dropIndexToPhase.Clear();

        List<Dropdown.OptionData> phase = new List<Dropdown.OptionData>();

        Dropdown.OptionData data = new Dropdown.OptionData();
        data.text = Language.Instance.GetText("STRINGS.UI.LEAGUE_DETAIL.STAGE_" + CompetitionPhase.Regular.ToString().ToUpper());
        phase.Add(data);
        _dropIndexToPhase.Add(phase.Count - 1, CompetitionPhase.Regular);

        //晋级赛
        if (_season.GetCompetitionConst().promotionGame == 1)
        {
            data = new Dropdown.OptionData();
            data.text = Language.Instance.GetText("STRINGS.UI.LEAGUE_DETAIL.STAGE_" + CompetitionPhase.Promotion.ToString().ToUpper());
            phase.Add(data);
            _dropIndexToPhase.Add(phase.Count - 1, CompetitionPhase.Promotion);
        }

        //降级赛
        if (_season.GetCompetitionConst().relegationGame == 1)
        {
            data = new Dropdown.OptionData();
            data.text = Language.Instance.GetText("STRINGS.UI.LEAGUE_DETAIL.STAGE_" + CompetitionPhase.Relegation.ToString().ToUpper());
            phase.Add(data);
            _dropIndexToPhase.Add(phase.Count - 1, CompetitionPhase.Relegation);
        }

        _schedulePhase.ClearOptions();
        _schedulePhase.AddOptions(phase);
        _schedulePhase.value = 0;
        OnPhaseChange(_schedulePhase.value);
    }
}
