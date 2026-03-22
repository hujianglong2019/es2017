using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;
using System.Linq;

public class UIPerGameOverviewMoba : MonoBehaviour
{
    protected EMMatch _matchData;
    protected EMTeam _team1;
    protected EMTeam _team2;

    public Text _noMatch;
    public UICompetitionScheduleItem _matchItem;

    public Text _titlePlayer1;
    public Text _titlePlayer2;
    public UIScrollView2 _playerList1;
    public UIScrollView2 _playerList2;
    public UIPerGameOverviewMobaMap _mobaMap;


    public UIScrollView2 _mediaPredication;
    protected List<EMMediaPredictionData> _mediaPreditionDatas;
    public UIScrollView2 _pastRecord;
    protected List<EMMatch> _pastRecordMatches;

    public Button _btnAdjust;

    void Awake()
    {
        _playerList1.Init(new UIScrollView2.ItemUpdateDeleget(this.OnPlayer1ItemUpdate));
        _playerList2.Init(new UIScrollView2.ItemUpdateDeleget(this.OnPlayer2ItemUpdate));
        _mediaPredication.Init(new UIScrollView2.ItemUpdateDeleget(this.OnMediaPredicationItemUpdate));
        _pastRecord.Init(new UIScrollView2.ItemUpdateDeleget(this.OnPastRecordItemUpdate));
        _btnAdjust.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickAdjust);
    }

    void OnClickAdjust()
    {
        //goto tactic panel
        UIManager.Instance.GetUI(UIModelName.PerGame, UIManager.CanvasType.normal).GetComponent<UIPerGame>().ShowView(1);
    }

    bool OnPlayer1ItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >=5 || index >= _team1.GetAllTeamMember().Count)
            return false;

        item.GetComponent<UITeamMemberItem>().Show(_team1.GetAllTeamMember()[index]);


        string gameType = "STRINGS.CONFIG.POSITION_" + EMGameType.MOBA.ToString().ToUpper() + ".";
        if (item.GetComponent<UITeamMemberItem>()._mobaPosition != null)
            item.GetComponent<UITeamMemberItem>()._mobaPosition.ShowText(gameType + ((EMGamePositionMoba)index).ToString().ToUpper());

        return true;
    }

    bool OnPlayer2ItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= 5 || index >= _team2.GetAllTeamMember().Count)
            return false;

        item.GetComponent<UITeamMemberItem>().Show(_team2.GetAllTeamMember()[index]);

        string gameType = "STRINGS.CONFIG.POSITION_" + EMGameType.MOBA.ToString().ToUpper() + ".";
        if (item.GetComponent<UITeamMemberItem>()._mobaPosition != null)
            item.GetComponent<UITeamMemberItem>()._mobaPosition.ShowText(gameType + ((EMGamePositionMoba)index).ToString().ToUpper());

        return true;
    }

    bool OnMediaPredicationItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if ( index >= _mediaPreditionDatas.Count)
            return false;

        item.GetComponent<UIMediaPredictionItem>().Show(_mediaPreditionDatas[index]);

        return true;
    }

    bool OnPastRecordItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _pastRecordMatches.Count)
            return false;

        item.GetComponent<UICompetitionScheduleItem>().ShowMatch(null, _pastRecordMatches[_pastRecordMatches.Count - 1 - index]);

        return true;
    }

    public void Show(EMMatch matchData)
    {
        if(matchData==null || matchData.Team1 == null || matchData.Team2 == null)
        {
            for(int i=0;i<this.transform.childCount;i++)
            {
                this.transform.GetChild(i).gameObject.SetActive(false);
            }
            _noMatch.gameObject.SetActive(true);
            return;
        }
        else
        {
            for (int i = 0; i < this.transform.childCount; i++)
            {
                this.transform.GetChild(i).gameObject.SetActive(true);
            }
            _noMatch.gameObject.SetActive(false);
        }

        _matchData = matchData;
        _matchItem.ShowMatch(null, matchData);

        if(_matchData.Team1.IsPlayerTeam())
        {
            _team1 = _matchData.Team1;
            _team2 = _matchData.Team2;
        }
        else
        {
            _team2 = _matchData.Team1;
            _team1 = _matchData.Team2;
        }

        _playerList1.Reload(_team1.GetAllTeamMember().Count);
        _playerList2.Reload(_team2.GetAllTeamMember().Count);

        string playerTitle1 = _team1.GetName();
        _titlePlayer1.text = playerTitle1;
        string playerTitle2 = _team2.GetName();
        _titlePlayer2.text = playerTitle2;

        _mobaMap.Show(_team1, _team2);

        _mediaPreditionDatas = EMMediaPrediction.Instance.GetMediaPrediction(matchData);
        _mediaPredication.Reload(_mediaPreditionDatas.Count);

        _pastRecordMatches = _team1.GetPastRecordMatch();
        _pastRecordMatches = _pastRecordMatches.Where(n => n.Team2Id == _matchData.Team2Id).ToList();
        _pastRecord.Reload(_pastRecordMatches.Count);
    }
}
