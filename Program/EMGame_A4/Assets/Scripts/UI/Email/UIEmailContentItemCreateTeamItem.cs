using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections;
using XL.Game.Language;

public class UIEmailContentItemCreateTeamItem : UIScrollView2Item
{
    public RectTransform _selectedBg;
    public Text _title;
    public UITeamMemberHead[] _members;

    public void Show(int teamId)
    {
        EMTeam team = GameManager.Instance._game.GetTeam(teamId);
        _title.text = team._data.game.ToString();
        for(int i=0;i<5;i++)
        {
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(team._data.members[i]);
            EventTriggerListener.Get(_members[i].gameObject).onClick = ClickPerson;
            _members[i].Show(member);
            _members[i].name = member._data.id.ToString();
        }
    }

    void ClickPerson(GameObject btn)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        int id = Int32.Parse(btn.name);
        for (int i = 0; i < 5; i++)
        {
            _members[i].GetComponent<UITeamMemberHead>().Selected(false);
            _members[i].GetComponent<UITeamMemberHead>()._bSelected = false;
        }
        btn.transform.GetComponent<UITeamMemberHead>().Selected(true);
        btn.transform.GetComponent<UITeamMemberHead>()._bSelected = true;
        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, id);
    }

    public override void Selected(bool selected)
    {
        if (selected)
        {
            _selectedBg.gameObject.SetActive(true);
        }
        else
        {
            _selectedBg.gameObject.SetActive(false);
        }
    }
}
