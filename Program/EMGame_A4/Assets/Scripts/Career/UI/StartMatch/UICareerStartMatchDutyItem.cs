using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerStartMatchDutyItem : MonoBehaviour
{
    public UICareerStartMatchDuty _duty;

    public UICareerPreMatchPlayerItem _player;
    public UIHeroPoolItem _hero;
    public UIDropdownImage _dropDown;

    protected int _index;

    void Awake()
    {
        Dropdown.OptionDataList dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();

        dropData.options.Add(new Dropdown.OptionData(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.STARTMATCH.RAIDSBACK")));
        dropData.options.Add(new Dropdown.OptionData(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.STARTMATCH.DISTURB")));
        dropData.options.Add(new Dropdown.OptionData(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.STARTMATCH.FRONTROW")));
        dropData.options.Add(new Dropdown.OptionData(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.STARTMATCH.BACKROW")));
        dropData.options.Add(new Dropdown.OptionData(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.STARTMATCH.SUPPORT")));

        _dropDown.ClearOptions();
        _dropDown.AddOptions(dropData.options);

        _dropDown._onShown += OnDropDownShown;
        _dropDown.onValueChanged.AddListener(OnDropDownChanged);
    }

    void OnDropDownShown(RectTransform rect)
    {
        _dropDown.transform.Find("Dropdown List").Find("Viewport").Find("Content").GetChild(1).GetComponent<Toggle>().interactable = _duty.GetDutyMemberCount(0) < 2;
    }

    void OnDropDownChanged(int index)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Click, false, 0);
        uint id = GameManager.Instance._careerGame._playerTeamMembers[_index];
        EMTeamMember member = GameManager.Instance.GetTeamMember((int)id);
        member.mobaWarchessPosition = index;

        _duty.ShowDuty();
        _duty.ShowDutyAnim();
    }

    public void Show(int index)
    {
        _index = index;

        uint id = GameManager.Instance._careerGame._playerTeamMembers[index];
        EMCareerRole role;
        if (id == 0)
            role = GameManager.Instance._careerGame._player;
        else
            role = GameManager.Instance._careerGame.GetNPC(id);

        EMTeamMember member = GameManager.Instance.GetTeamMember((int)id);

        _player.Show(member);

        int hero = member.mobaGameUseHero;
        _hero.Show(new EMTeamMember.MemberSkillData(hero, role.GetHeroSkillLevel(hero)));

        _dropDown.value = member.mobaWarchessPosition;
    }
	
}
