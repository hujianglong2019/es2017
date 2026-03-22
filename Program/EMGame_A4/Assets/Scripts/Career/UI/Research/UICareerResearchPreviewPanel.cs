using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerResearchPreviewPanel : MonoBehaviour
{
    public UIHeroSkillItem _skill;

    public Text _name, _desc;
    public Text _effect, _effectDesc;

    protected UICareerResearch _research;

    public void Show(UICareerResearch research)
    {
        _research = research;

        EMTeamMember.MemberSkill skill;

        int hero = 0;
        if (int.TryParse(research._currentHero, out hero))
            skill = new EMTeamMember.MemberSkill(EMMobaSkillType.Common, research._level, 0, hero, EMCharacter.Assassin);
        else
            skill = new EMTeamMember.MemberSkill(EMMobaSkillType.Common, research._level, 0, 0, (EMCharacter)Enum.Parse(typeof(EMCharacter), research._currentHero));

        skill.attack = research._type;
        skill.effect = research._effect;

        _skill.Show(skill);

        string name = "";
        string desc = "";

        CfgCareerTalent cfg;
        if (GameManager.Instance._careerGame._talentSkillManager._valuesDic.TryGetValue(skill.attack, out cfg))
        {
            name = XL.Game.Language.Language.Instance.GetText(cfg._name);
            desc = EMCareerUtility.GetTalentDescription(cfg);
        }

        CfgCareerTalentSkillEffect cfgEffect = GameManager.Instance._careerGame._talentSkillEffectManager.GetSkillEffect(skill.effect);
        if (null != cfgEffect)
        {
            _effect.text = XL.Game.Language.Language.Instance.GetText(cfgEffect._name);

            if (!string.IsNullOrEmpty(name))
                name += "·";
            name += _effect.text;

            _effectDesc.text = EMCareerUtility.GetTalentEffectDescription(cfgEffect);
        }

        _name.text = name;
        _desc.text = desc;

        Utility.SetActive(gameObject, true);
    }

    public void Hide()
    {
        Utility.SetActive(gameObject, false);
    }
}
