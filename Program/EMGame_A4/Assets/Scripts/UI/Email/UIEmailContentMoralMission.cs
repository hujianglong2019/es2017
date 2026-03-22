using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentMoralMission : UIEmailContentItem
{
    public Text _dialog;
    public Text _activityName;
    public Image _activityIcon;
    public UIEmailContentMoralItem _builder;
    public UIEmailContentMoralItem _joiner;

    protected LuaManager.CfgTeamBuilding Building;
    protected List<UIEmailContentMoralItem> _joiners;

    void Awake()
    {
        _joiners = new List<UIEmailContentMoralItem>();
        _joiners.Add(_joiner);
    }


    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);

        EmailData.ComprehensiveMoral character = _data.data as EmailData.ComprehensiveMoral;
        Building = LuaManager.Instance.GetCfgTeamBuilding(character.plan.id);
            _baseContent._sender.Show(_data.GetTitle(), _data.sender);
        string winText = "";
        if (character._isSucceed)
        {
            winText = Language.Instance.GetText("STRINGS.UI.EMAIL.TEAMBUILDING.MORALEMISSIONSUCCESS");
        }
        else
        {
            winText = Language.Instance.GetText("STRINGS.UI.EMAIL.TEAMBUILDING.MORALEMISSIONFAILED");
        }
        winText = string.Format(winText, Language.Instance.GetText(Building.name));

        if(character._isSucceed)
        {
            if (character._decay != null && character._decay.Count > 0)
            {
                string extro = "";
                for (int i = 0; i < character._decay.Count; i++)
                {
                    extro += GameManager.Instance._game.GetTeamMember(character._decay[i])._data.nickName + ",";
                }
                extro = extro.Substring(0, extro.Length - 1);
                extro = string.Format(Language.Instance.GetText("STRINGS.UI.EMAIL.TEAMBUILDING.MORALEMISSIONSUCCESSDECAY"), extro);
                winText += extro;
            }
        }

        _dialog.text = winText;

        _activityIcon.sprite = ResourceManager.FindSprite("UI", Building.icon);
        _activityName.ShowText(Building.name);
        EMTeamMember guide = GameManager.Instance._game.GetTeamMember(character.plan.members[0]);
        _builder.ShowItem(guide, character._before[0], character._after[0]);

        for (int i = 1; i < character.plan.members.Count; i++)
        {
            if (i - 1 >= _joiners.Count)
            {
                UIEmailContentMoralItem child = Instantiate(_joiner, Vector3.zero, Quaternion.identity) as UIEmailContentMoralItem;
                child.GetComponent<RectTransform>().SetParent(_joiner.transform.parent);
                child.GetComponent<RectTransform>().localScale = Vector3.one;
                child.GetComponent<RectTransform>().localPosition = Vector3.zero;
                child.name = i.ToString();
                child.gameObject.SetActive(true);
                _joiners.Add(child.gameObject.GetComponent<UIEmailContentMoralItem>());
            }
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(character.plan.members[i]);
            _joiners[i-1].ShowItem(member, character._before[i], character._after[i]);
        }
 
    }
 
}
