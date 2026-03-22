using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.Collections;
using XL.Game.Language;
using TMPro;

public class UIEmailContentCupOfficialStart: UIEmailContentItem
{
    public Button _detailBtn;
    public Text _infoText1;
    public Text _infoText2;
    public UIEmailCupMeidaItem _mediaItem;

    private EMCup cup;
    private int tick;
    private int mediaCount = 0;

    protected override void Init()
    {
        base.Init();

        _detailBtn.onClick.AddListener(ShowDetail);
    }

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);
 
        object[] ob = _data.data as object[];
        tick = Convert.ToInt32(ob[0]);
        cup = ob[1] as EMCup;

        LuaManager.CfgCup cfgCup = cup.Const;
        string sender = Language.Instance.GetText("STRINGS.UI.EMAIL.CUPSTART.SENDEROFFICIAL");
        sender = string.Format(sender, Language.Instance.GetText(cfgCup.name));
            _baseContent._sender.Show(_data.GetTitle(), sender, ResourceManager.FindSprite("UI/cuplogo/" + cfgCup.icon, cfgCup.icon));
        System.Random r = new System.Random(tick);//随机种子
          
        DateTime date = new DateTime(GameManager.Instance._game.CurrentDate.Year, 1, 1);
        string start = Utility.FormatDateTime2(date.AddDays(cup.day-1));
        string end = Utility.FormatDateTime2(date.AddDays(cup.day + cup.time-1));
        int TeamCount = LuaManager.Instance.GetCupTotalTeamCount(cup.cupID);

        List<string> c1 = LuaManager.Instance.GetEmailMediaContent(EmailType.CupOfficialBegin, 1, cup);
        int index1 = Utility.Random(r, 0, c1.Count);
        string content1 = Language.Instance.GetText(c1[index1]);
        //参数：今年年份，杯赛名称，杯赛开始日，杯赛结束日，参加队伍数，杯赛举办间�?
        try
        {
            content1 = string.Format(content1, GameManager.Instance._game.CurrentDate.Year.ToString(), Language.Instance.GetText(cfgCup.name), start, end, TeamCount.ToString(), cup.Const.cycle[1].ToString());
            _infoText1.ShowText(content1);

        }
        catch (Exception ex)
        {
            Utility.LogError(content1 + ex.Message);
        }

        List<string> c2 = LuaManager.Instance.GetEmailMediaContent(EmailType.CupOfficialBegin, 2, cup);
        int index2 = Utility.Random(r, 0, c2.Count);
        string content2 = Language.Instance.GetText(c2[index2]);
        try
        {
            content2 = string.Format(content2, GameManager.Instance._game.CurrentDate.Year.ToString(), cup.Const.name, start, end, TeamCount.ToString(), cup.Const.cycle[1].ToString());
            _infoText2.ShowText(content2);
        }
        catch (Exception ex)
        {
            Utility.LogError(content1 + ex.Message);
        }


        mediaCount = LuaManager.Instance.GetScoreMedia(cfgCup.type).mediacount;


        List<int> indexList = new List<int>();
        while (indexList.Count < mediaCount)
        {
            int IDindex = Utility.Random(r, 1, LuaManager.Instance._mediaPublicity.Count+1);
            if (!indexList.Contains(IDindex))
                indexList.Add(IDindex);
        }

        for (int i = 0; i < _mediaItem.transform.parent.childCount; i++)
        {
            Utility.SetActive(_mediaItem.transform.parent.GetChild(i).gameObject, false);
        }
        List<string> Dialog = LuaManager.Instance.GetEmailMediaSpeak(EmailType.CupOfficialBegin, mediaCount, r);
        for (int i = 0; i < mediaCount; i++)
        {
            while (i >= _mediaItem.transform.parent.childCount)
            {
                RectTransform child = Instantiate(_mediaItem.GetComponent<RectTransform>(), Vector3.zero, Quaternion.identity) as RectTransform;
                child.SetParent(_mediaItem.transform.parent);
                child.localScale = Vector3.one;
                child.localPosition = Vector3.zero;
            }

            GameObject go =  _mediaItem.transform.parent.GetChild(i).gameObject;
            Utility.SetActive(go, true);

            int mediaID = LuaManager.Instance._mediaPublicity[indexList[i]].id;
            int like = Utility.Random(r, LuaManager.Instance.GetScoreMedia(cfgCup.type).likearray[0], LuaManager.Instance.GetScoreMedia(cfgCup.type).likearray[1]);
            int hate = Utility.Random(r, LuaManager.Instance.GetScoreMedia(cfgCup.type).hatearray[0], LuaManager.Instance.GetScoreMedia(cfgCup.type).hatearray[1]);
            go.GetComponent<UIEmailCupMeidaItem>().ShowMediaSpeak(mediaID, cup, like, hate, EmailType.CupOfficialBegin, Dialog[i], r);
        }
    }

    void ShowDetail()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Cup, UIManager.CanvasType.normal,cup.cupID);
    }
}
