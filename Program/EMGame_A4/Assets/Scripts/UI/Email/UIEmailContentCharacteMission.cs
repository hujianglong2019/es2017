using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentCharacteMission : UIEmailContentItem
{
    public Text _dialog;
    public Text _changeText;
    public Image _changeColor;
    public UIExpBar _sizeBar;
    public Text _activityName;
    public Image _activityIcon;
    public UITeamMemberHead _builder;
    public UITeamMemberHead _joiners;
    protected List<UITeamMemberHead> _joinersList;


    private LuaManager.CfgTeamBuilding Building = new LuaManager.CfgTeamBuilding();
    private Color red = new Color(253 / 255f, 110 / 255f, 110 / 255f, 0.5f);
    private Color green = new Color(166 / 255f, 240 / 255f, 101 / 255f, 0.5f);
    private Color gray = new Color(143 / 255f, 143 / 255f, 143 / 255f, 0.5f);

    void Awake()
    {
        _joinersList = new List<UITeamMemberHead>();
        _joinersList.Add(_joiners);
    }

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);

        EmailData.ComprehensiveCharacter character = _data.data as EmailData.ComprehensiveCharacter;
        Building = LuaManager.Instance.GetCfgTeamBuilding(character.plan.id);
            _baseContent._sender.Show(_data.GetTitle(), _data.sender);
        string winText = "";
        if (character.isSuccess)
        {
            winText = Language.Instance.GetText("STRINGS.UI.EMAIL.TEAMBUILDING.MISSIONSUCCESS");
            winText = string.Format(winText, Language.Instance.GetText(Building.name));
        }
        else
        {
            winText = Language.Instance.GetText("STRINGS.UI.EMAIL.TEAMBUILDING.MISSIONFAILED");
            winText = string.Format(winText, Language.Instance.GetText(Building.name));
        }
        _dialog.text = winText;

        if (character.random < 0)
        {
            _changeText.ShowText("STRINGS.UI.EMAIL.TEAMBUILDING.GOOD");
            _changeColor.GetComponent<Image>().color = green;
        }
        else if (character.random == 0)
        {
            _changeText.ShowText("STRINGS.UI.EMAIL.TEAMBUILDING.NOCHANGE");
            _changeColor.GetComponent<Image>().color = gray;
        }
        else if (character.random > 0)
        {
            _changeText.ShowText("STRINGS.UI.EMAIL.TEAMBUILDING.BAD");
            _changeColor.GetComponent<Image>().color = red;
        }
        _sizeBar.ShowBar( Mathf.Abs(character.random)* 25 / 150,25);

        _activityIcon.sprite = ResourceManager.FindSprite("UI", Building.icon);
        _activityName.ShowText(Building.name);
        EMTeamMember guide = GameManager.Instance._game.GetTeamMember(character.plan.members[0]);
        _builder.Show(guide);

        for (int i = 1; i < character.plan.members.Count; i++)
        {
            if (i - 1 >= _joinersList.Count)
            {
                UITeamMemberHead child = Instantiate(_joiners, Vector3.zero, Quaternion.identity) as UITeamMemberHead;
                child.GetComponent<RectTransform>().SetParent(_joiners.transform.parent);
                child.GetComponent<RectTransform>().localScale = Vector3.one;
                child.GetComponent<RectTransform>().localPosition = Vector3.zero;
                child.name = i.ToString();
                child.gameObject.SetActive(true);
                _joinersList.Add(child);
            }
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(character.plan.members[i]);
            _joinersList[i - 1].Show(member);
        }
 
    }
}
