using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using XL.Game.Language;

public class UIEmailContentItemWelcome : UIEmailContentItem
{
    public Text _text;

    public Text _date1;
    public UIClubIcon _club1;
    public UIClubIcon _club2;

    public Text _date2;
    public UIClubIcon _club21;
    public UIClubIcon _club22;

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);

        _baseContent._sender.Show(_data.GetTitle(), _data.sender, ResourceManager.FindSprite("UI/StartLoading","icon"));

        _text.ShowText(_data.content);

        int teamId = GameManager.Instance._game.GetPlayerClub()._data.teams[0];
        EMTeam team = GameManager.Instance._game.GetTeam(teamId);

        EMMatch match1 = GameManager.Instance._game._friendlyMatch[team._data.game][0];
        EMMatch match2 = GameManager.Instance._game._friendlyMatch[team._data.game][1];

        _club1.ShowIcon(match1.Team1.GetClub());
        _club2.ShowIcon(match1.Team2.GetClub());
        _date1.text = Utility.FormatDateTime(match1._date);

        _club21.ShowIcon(match2.Team1.GetClub());
        _club22.ShowIcon(match2.Team2.GetClub());
        _date2.text = Utility.FormatDateTime(match2._date);
    }
}
