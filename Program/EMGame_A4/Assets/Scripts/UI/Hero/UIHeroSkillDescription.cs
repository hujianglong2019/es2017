using UnityEngine;
using System;
using System.Collections.Generic;
using TMPro;
using XL.Game.Language;

public class UIHeroSkillDescription : MonoBehaviour
{
    public UIHeroPoolItem _hero1_1, _hero1_2;
    public UIHeroSkillItem _skill1_1, _skill1_2;
    public UIHeroSkillItem _skill2_1, _skill2_2;
    public UITeamTacticsDevelopHereIcon _skillItem2_1, _skillItem2_2;
    public UIHeroPoolItem _hero3_1, _hero3_2;
    public UITeamTacticsDevelopHereIcon _skillItem3_1, _skillItem3_2, _skillItem3_3, _skillItem3_4;

    public TextMeshProUGUI _content1, _content2, _content3, _condition3_1, _condition3_2;

    void Start()
    {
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

        _hero3_1.Show(new EMTeamMember.MemberSkillData(heroes[0].id, 2));
        _skillItem3_1.Show(new EMTeamMember.MemberSkillItem(EMMobaUnderstandType.HeroSpecified, 2, heroes[0].id.ToString()));
        _skillItem3_2.Show(new EMTeamMember.MemberSkillItem(EMMobaUnderstandType.HeroSpecified, 3, heroes[0].id.ToString()));
        _hero3_2.Show(new EMTeamMember.MemberSkillData(heroes[1].id, 3));
        _skillItem3_3.Show(new EMTeamMember.MemberSkillItem(EMMobaUnderstandType.HeroSpecified, 3, heroes[1].id.ToString()));
        _skillItem3_4.Show(new EMTeamMember.MemberSkillItem(EMMobaUnderstandType.HeroSpecified, 4, heroes[1].id.ToString()));

        _content1.text = Language.Instance.GetText("word.heroproficiencyandskillrestraintcontent");
        _content2.text = Language.Instance.GetText("word.heroskilldevelopcontent");
        _content3.text = Language.Instance.GetText("word.herounderstandinggetcontent");
        _condition3_1.text = Language.Instance.GetText("word.herounderstandinggetcondition");
        _condition3_2.text = Language.Instance.GetText("word.herounderstandinggetcondition");
    }
}
