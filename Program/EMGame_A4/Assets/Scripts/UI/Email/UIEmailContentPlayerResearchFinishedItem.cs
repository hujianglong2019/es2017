using UnityEngine;
using System.Collections;

public class UIEmailContentPlayerResearchFinishedItem : MonoBehaviour
{
    public UIHeroPoolItem _heroPre, _heroNow;

    public void Show(int hero, int level, int newLevel)
    {
        _heroPre.Show(new EMTeamMember.MemberSkillData(hero, level));
        _heroNow.Show(new EMTeamMember.MemberSkillData(hero, newLevel, true));
    }
}
