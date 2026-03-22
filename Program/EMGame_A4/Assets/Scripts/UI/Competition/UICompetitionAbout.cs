using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;
using System;

public class UICompetitionAbout : MonoBehaviour {

    private EMCompetition _cp;

    public Text _introduction;
    public UICompetitionIcon _competitionIcon;
    public Image _gameType;
    public Text _rule;

    public UIScrollView2 _histroys;
    public UIScrollView2 _awards;
    List<PastWinner> _pastWinner;
    List<PastAward> _pastAwards;


    public class PastWinner
    {
        public string date;
        public int teamId; 
    }

    public class PastAward
    {
        public string date;
        public Dictionary<string, string> awards;
    }

    public void Show(EMCompetition cp)
    {
        _cp = cp;
        _competitionIcon.Show(cp);

        string name = _cp.Const.game.ToString();
        _gameType.sprite = ResourceManager.FindSprite("UI/common", name);

        string description = Language.Instance.GetText(_cp.Const.description);
        string bouns1 = Utility.GetMoneyWithSymbol(Convert.ToInt64(_cp.Const.bonus * _cp.Const.bonusRate[0]), GameConst.CurrencyType(), false);
        string bouns2 = Utility.GetMoneyWithSymbol(Convert.ToInt64(_cp.Const.bonus * _cp.Const.bonusRate[1]), GameConst.CurrencyType(), false);
        string bouns3 = Utility.GetMoneyWithSymbol(Convert.ToInt64(_cp.Const.bonus * _cp.Const.bonusRate[2]), GameConst.CurrencyType(), false);
        description = string.Format(description, bouns1, bouns2, bouns3);
        _introduction.text = description;
        
        string s = Language.Instance.GetText(_cp.Const.descriptionRule);
        _rule.text = s;
        
        _histroys.Init(OnPastWinnerItem);
        _awards.Init(OnPastAwardsItem);

        _pastWinner = new List<PastWinner>();
        _pastAwards = new List<PastAward>();
        foreach (var cpdate in cp.season)
        {
           /* if(cpdate.Value.IsEnd())
            {
                PastWinner win = new PastWinner();
                win.date = cpdate.Value.Season;
                win.teamId = cpdate.Value.RankData[0].teamId;
                _pastWinner.Add(win);

               /* PastAward  award= new PastAward();
                award.date = cpdate.Value._season;
                award.awards = cpdate.Value._awards;
                _pastAwards.Add(award);
            }

            PastAward award = new PastAward();
            award.date = cpdate.Value.Season;
            award.awards = cpdate.Value._awards;
            _pastAwards.Add(award);*/
        }

        _histroys.Reload(_pastWinner.Count);
        _awards.Reload(_pastAwards.Count);
    }
    void Update()
    {
        /*if(_rule.transform.parent.GetComponent<RectTransform>().sizeDelta.y != _rule.transform.GetComponent<RectTransform>().sizeDelta.y)
            _rule.transform.parent.GetComponent<RectTransform>().sizeDelta = new Vector2(_rule.transform.parent.transform.GetComponent<RectTransform>().sizeDelta.x, _rule.transform.GetComponent<RectTransform>().sizeDelta.y);
        if(_introduction.transform.parent.GetComponent<RectTransform>().sizeDelta.y != _introduction.transform.GetComponent<RectTransform>().sizeDelta.y)
            _introduction.transform.parent.GetComponent<RectTransform>().sizeDelta = new Vector2(_introduction.transform.parent.transform.GetComponent<RectTransform>().sizeDelta.x, _introduction.transform.GetComponent<RectTransform>().sizeDelta.y);*/
    }

    bool OnPastWinnerItem(bool init, int index, GameObject item)
    {
        if(_pastWinner == null || index >= _pastWinner.Count)
            return false;

        UICompetitionPastWinnerItem p = item.GetComponent<UICompetitionPastWinnerItem>();
        p.Show(index,_pastWinner[index]);
        return true;
    }

    bool OnPastAwardsItem(bool init,int index,GameObject item)
    {
        if (_pastAwards == null || index >= _pastAwards.Count)
            return false;

        UICompetitionPastAwardsGroupItem p = item.GetComponent<UICompetitionPastAwardsGroupItem>();
        p.Show(index, _pastAwards[index]);
        return true;
    }
}
