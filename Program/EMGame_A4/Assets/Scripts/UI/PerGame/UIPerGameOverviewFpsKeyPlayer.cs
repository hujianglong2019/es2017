using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using XL.Game.Language;

public class UIPerGameOverviewFpsKeyPlayer : MonoBehaviour
{
    public Text _title;
    public TMPro.TextMeshProUGUI _textMeshName;
    public UITeamMemberHead _head;
    public Text _description;


    public void Show(EMTeam team)
    {
        string description = "";
        EMTeamMember keyPlayer = team.GetKeyPlayer(out description);
        _head.Show(keyPlayer);
        _textMeshName.text = "<link=\"ai_teammember:" + keyPlayer._data.id.ToString() + "\">" + keyPlayer._data.nickName + "</link>";

        string des = Language.Instance.GetText(description);
        string t = string.Format(des, keyPlayer._data.nickName);
        _description.text = t;
    }
}
