using UnityEngine;
using System;
using System.Collections.Generic;
using TMPro;
using XL.Game.Language;

public class UITutorialStep_MobaSkill : MonoBehaviour
{
    public UIHeroPoolItem _hero;
    public UIHeroSkillItem _skill;

    void Start()
    {
        List<LuaManager.CfgChampions> heroes = new List<LuaManager.CfgChampions>();
        foreach (var item in LuaManager.Instance._champions)
        {
            heroes.Add(item.Value);
            if (heroes.Count >= 2)
                break;
        }

        _hero.Show(new EMTeamMember.MemberSkillData(heroes[0].id, 2));
        EMMobaSkillType skillType1 = LuaManager.Instance.GetMobaMobaSkillTypeByHeroCharacter(heroes[0].role[0])[0];
        _skill.Show(new EMTeamMember.MemberSkill(skillType1, 2, LuaManager.Instance.GetAvaliableSkillEffectBySkillType(skillType1)[0], heroes[0].id, (EMCharacter)Enum.Parse(typeof(EMCharacter), heroes[0].role[0])));
    }
}
