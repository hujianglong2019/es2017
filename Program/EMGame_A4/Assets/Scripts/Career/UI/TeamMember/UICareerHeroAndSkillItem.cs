using System;
using System.Collections.Generic;
using UnityEngine;

public class UICareerHeroAndSkillItem : MonoBehaviour
{
    public UIHeroPoolItem _hero;
    public UIHeroSkillItem _skill;

    protected EMCareerRole _role;
    protected uint _heroID;

    public void Show(UICareerTeamMember.HeroAndSkillItem item, EMCareerRole role)
    {
        _role = role;
        _heroID = item._hero;

        _hero.Show(new EMTeamMember.MemberSkillData((int)item._hero, item._skill.star));
        _skill.Show(item._skill);
    }

    public void OpenHeroPool()
    {
        if (MobaGame.Exists)
            return;

        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerHeroPool, UIManager.CanvasType.top, _role, _heroID.ToString());
    }
}
