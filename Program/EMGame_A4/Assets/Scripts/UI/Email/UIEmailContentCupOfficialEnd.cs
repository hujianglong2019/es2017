using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.Collections;
using XL.Game.Language;
using TMPro;

public class UIEmailContentCupOfficialEnd : UIEmailContentItem
{
    public Text _infoText;
    public GameObject[] _cupItem;
    public Text _fiveBestText;
    public UITeamMemberHead[] _players;
    public Text _mediaInfomation;
    public UIEmailCupMeidaItem _mediaItem;
 
    private List<int> teamsID = new List<int>();
    private EMCup cup;
    private int tick;
    private int mediaCount = 0;
 

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);
 
        object[] ob = _data.data as object[];
        tick = Convert.ToInt32(ob[0]);
        cup = ob[1] as EMCup;

        List<int> best5 = null;
        if (ob.Length > 2)
            best5 = ob[2] as List<int>;

        teamsID = new List<int>();
        for (int i = 0; i < 3; i++)
        {
            teamsID.Add(cup.GetFinalPhaseTeams()[i]);
        }
        LuaManager.CfgCup cfgCup = cup.Const;

        string sender = Language.Instance.GetText("STRINGS.UI.EMAIL.CUPSTART.SENDEROFFICIAL");
        sender = string.Format(sender, Language.Instance.GetText(cfgCup.name));
            _baseContent._sender.Show(_data.GetTitle(), sender, ResourceManager.FindSprite("UI/cuplogo/" + cfgCup.icon, cfgCup.icon));
        System.Random r = new System.Random(tick);

        DateTime date = new DateTime(GameManager.Instance._game.CurrentDate.Year, 1, 1);
        string start = Utility.FormatDateTime2(date.AddDays(cup.day-1));
        string end = Utility.FormatDateTime2(date.AddDays(cup.day + cup.time-1));
        List<int> TeamRanks = cup.GetCupTeamRanks();

        List<string> c1 = LuaManager.Instance.GetEmailMediaContent(EmailType.CupOfficialEnd, 1, cup);
        int index1 = Utility.Random(r, 0, c1.Count);
        string content1 = Language.Instance.GetText(c1[index1]);
        //参数：今年年份，杯赛名称，杯赛开始日，杯赛结束日，参加队伍数，杯赛举办间隔，第一名战队、第二名战队
        content1 = string.Format(content1, GameManager.Instance._game.CurrentDate.Year.ToString(), Language.Instance.GetText(cfgCup.name), start, end, TeamRanks.Count.ToString(), cup.Const.cycle[1].ToString(),
            GameManager.Instance._game.GetTeam(TeamRanks[0]).GetClub()._data.name, GameManager.Instance._game.GetTeam(TeamRanks[1]).GetClub()._data.name);
        _infoText.ShowText(content1);

        List<string> c2 = LuaManager.Instance.GetEmailMediaContent(EmailType.CupOfficialEnd, 2, cup);
        int index2 = Utility.Random(r, 0, c2.Count);
        string content2 = Language.Instance.GetText(c2[index2]);
        content2 = string.Format(content2, GameManager.Instance._game.CurrentDate.Year.ToString(), Language.Instance.GetText(cfgCup.name), start, end, TeamRanks.Count.ToString(), cup.Const.cycle[1].ToString(),
            GameManager.Instance._game.GetTeam(TeamRanks[0]).GetClub()._data.name, GameManager.Instance._game.GetTeam(TeamRanks[1]).GetClub()._data.name);
        _fiveBestText.ShowText(content2);

        List<string> c3 = LuaManager.Instance.GetEmailMediaContent(EmailType.CupOfficialEnd, 3, cup);
        int index3 = Utility.Random(r, 0, c3.Count);
        string content3 = Language.Instance.GetText(c3[index3]);
        content3 = string.Format(content3, GameManager.Instance._game.CurrentDate.Year.ToString(), Language.Instance.GetText(cfgCup.name), start, end, TeamRanks.Count.ToString(), cup.Const.cycle[1].ToString(),
            GameManager.Instance._game.GetTeam(TeamRanks[0]).GetClub()._data.name, GameManager.Instance._game.GetTeam(TeamRanks[1]).GetClub()._data.name);
        _mediaInfomation.ShowText(content3);

        for (int i = 0; i < 3; i++)
        {
            EMTeam team = GameManager.Instance._game.GetTeam(teamsID[i]);
            _cupItem[i].transform.Find("clubicon").GetComponent<UIClubIcon>().ShowIcon(team.GetClub());
        }

        for (int i = 0; i < _players.Length; i++)
        {
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(best5 == null ? cup.GetCupFinalBestFive()[i] : best5[i]);
            _players[i].Show(member);
        }

        mediaCount = LuaManager.Instance.GetScoreMedia(cfgCup.type).mediacount;

        List<int> indexList = new List<int>();
        while (indexList.Count < mediaCount)
        {
            int IDindex = Utility.Random(r, 1, LuaManager.Instance._mediaPublicity.Count+1);
            if (!indexList.Contains(IDindex))
                indexList.Add(IDindex);
        }

        for(int i=0;i< _mediaItem.transform.parent.childCount;i++)
        {
            Utility.SetActive(_mediaItem.transform.parent.GetChild(i).gameObject,false);
        }
        List<string> Dialog = LuaManager.Instance.GetEmailMediaSpeak(EmailType.CupOfficialEnd, mediaCount, r);
        for (int i = 0; i < mediaCount; i++)
        {
            while(i >= _mediaItem.transform.parent.childCount)
            {
                RectTransform child = Instantiate(_mediaItem.GetComponent<RectTransform>(), Vector3.zero, Quaternion.identity) as RectTransform;
                child.SetParent(_mediaItem.transform.parent);
                child.localScale = Vector3.one;
                child.localPosition = Vector3.zero;
            }

            GameObject go = _mediaItem.transform.parent.GetChild(i).gameObject;
            Utility.SetActive(go, true);

            int mediaID = LuaManager.Instance._mediaPublicity[indexList[i]].id;
            int like = Utility.Random(r, LuaManager.Instance.GetScoreMedia(cfgCup.type).likearray[0], LuaManager.Instance.GetScoreMedia(cfgCup.type).likearray[1]);
            int hate = Utility.Random(r, LuaManager.Instance.GetScoreMedia(cfgCup.type).hatearray[0], LuaManager.Instance.GetScoreMedia(cfgCup.type).hatearray[1]);
            go.GetComponent<UIEmailCupMeidaItem>().ShowMediaSpeak(mediaID, cup, like, hate,EmailType.CupOfficialEnd,Dialog[i],r);
        }
 
    }

}
