using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using TMPro;
using XL.Game.Language;

public class UIEmailContentItemTutorialSkill : UIEmailContentItem
{
    public TextMeshProUGUI[] _content;
    public UIHeroPoolItem _hero1_1, _hero1_2;
    public UIHeroSkillItem _skill1_1, _skill1_2;
    public UIHeroSkillItem _skill2_1, _skill2_2;
    public UITeamTacticsDevelopHereIcon _skillItem2_1, _skillItem2_2;

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent, data);

        for (int i = 0; i < _content.Length; i++)
            _content[i].text = Language.Instance.GetText(Language.Instance.GetText("email.tutorial_skill_content" + (i + 1).ToString()));

        List<LuaManager.CfgChampions> heroes = new List<LuaManager.CfgChampions>();
        foreach (var item in LuaManager.Instance._champions)
        {
            heroes.Add(item.Value);
            if (heroes.Count >= 2)
                break;
        }

        _hero1_1.Show(new EMTeamMember.MemberSkillData(heroes[0].id, 2));
        EMMobaSkillType skillType1 = LuaManager.Instance.GetMobaMobaSkillTypeByHeroCharacter(heroes[0].role[0])[0];
        _skill1_1.Show(new EMTeamMember.MemberSkill(skillType1, 2, LuaManager.Instance.GetAvaliableSkillEffectBySkillType(skillType1)[0], heroes[0].id, (EMCharacter)Enum.Parse(typeof(EMCharacter), heroes[0].role[0])));
        _hero1_2.Show(new EMTeamMember.MemberSkillData(heroes[1].id, 3));
        EMMobaSkillType skillType2 = LuaManager.Instance.GetMobaMobaSkillTypeByHeroCharacter(heroes[1].role[0])[0];
        _skill1_2.Show(new EMTeamMember.MemberSkill(skillType2, 3, LuaManager.Instance.GetAvaliableSkillEffectBySkillType(skillType2)[0], heroes[1].id, (EMCharacter)Enum.Parse(typeof(EMCharacter), heroes[1].role[0])));


        _skill2_1.Show(new EMTeamMember.MemberSkill(skillType1, 2, LuaManager.Instance.GetAvaliableSkillEffectBySkillType(skillType1)[0], heroes[0].id, (EMCharacter)Enum.Parse(typeof(EMCharacter), heroes[0].role[0])));
        _skillItem2_1.Show(new EMTeamMember.MemberSkillItem(EMMobaUnderstandType.HeroSpecified, 2, heroes[0].id.ToString()));
        _skill2_2.Show(new EMTeamMember.MemberSkill(EMMobaSkillType.MeleeAttack, 3, LuaManager.Instance.GetAvaliableSkillEffectBySkillType(EMMobaSkillType.MeleeAttack)[0], 0, EMCharacter.Fighters));
        _skillItem2_2.Show(new EMTeamMember.MemberSkillItem(EMMobaUnderstandType.HeroCharacter, 3, EMCharacter.Fighters.ToString()));

        //Button btnTutorial = baseContent.GetButton(1);
        //btnTutorial.transform.GetChild(0).GetComponent<Text>().ShowText(Language.Instance.GetText("word.morespecifictutorial"));
        //btnTutorial.onClick.RemoveAllListeners();
        //btnTutorial.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, DoTutorial);

        //btnTutorial.interactable = GameManager.Instance._game._tutorialManager.TutorialConditionCheck(TutorialType.Tutorial_Skill);
    }

    void DoTutorial()
    {
        TutorialManager.Instance.StartTutorial(TutorialType.Tutorial_Skill.ToString());
    }
}
