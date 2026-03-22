using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentCupSecretaryStart : UIEmailContentItem
{
 
    public UICupIcon _cupIcon;
    public Text _infoText;

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);
 
        object[] ob = _data.data as object[];
        int tick = Convert.ToInt32(ob[0]);
        EMCup cup = ob[1] as EMCup;

        LuaManager.CfgCup cfgCup = cup.Const;

        System.Random r = new System.Random(tick);//随机种子

        List<string> c1 = LuaManager.Instance.GetEmailMediaContent(EmailType.CupSecretaryBegin, 1, cup);
        int index = Utility.Random(r, 0, null == c1 ? 0 : c1.Count);
        string content1 = "";
        if(c1 != null && c1.Count > index) content1 = Language.Instance.GetText(c1[index]);
        DateTime date = new DateTime(GameManager.Instance._game.CurrentDate.Year, 1, 1);
        string start = Utility.FormatDateTime(date.AddDays(cup.day));
        string end = Utility.FormatDateTime(date.AddDays(cup.day + cup.time));
        List<int> TeamRanks = cup.GetCupTeamRanks();
        content1 = string.Format(content1, Language.Instance.GetText(cfgCup.name));
        List<string> c2 = LuaManager.Instance.GetEmailMediaContent(EmailType.CupSecretaryBegin, 2, cup);
        if(null != c2)
            index = Utility.Random(r, 0, c2.Count);
        string content2 = "";
        if(c2 != null && c2.Count > index) content2 = Language.Instance.GetText(c2[index]);
        content2 = string.Format(content2,cup.Const.name);
        _infoText.ShowText(content1 + content2);

        _cupIcon.Show(cup.cupID);
 
    }
}
