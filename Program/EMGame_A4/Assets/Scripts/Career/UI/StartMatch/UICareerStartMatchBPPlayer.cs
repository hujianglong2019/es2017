using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerStartMatchBPPlayer :MonoBehaviour
{
    public UICareerStartMatchBP _bp;

    public UICareerPreMatchPlayerItem _player;
    public UICareerChampionItem _hero;
    public GameObject _emptyHero;
    public GameObject _select;
    public UIHeroSkillItem _skill;
    public Button _exchange;
    public GameObject _changeSkill;

    public void Show(UICareerStartMatchBP.BPData data, int memberIndex, bool isBlue)
    {
        _player.Show(data.member);
        if(data.hero == 0)
        {
            Utility.SetActive(_hero.gameObject, false);
            Utility.SetActive(_emptyHero, true);
        }
        else
        {
            _hero.Show((uint)data.hero, data.member._role.GetHeroSkillLevel(data.hero));
            Utility.SetActive(_hero.gameObject, true);
            Utility.SetActive(_emptyHero, false);
        }

        if(data.skill == 0)
        {
            Utility.SetActive(_skill.gameObject, false);
        }
        else
        {
            _skill.Show(data.member.GetSkill(data.skill));
            Utility.SetActive(_skill.gameObject, true);
        }

        if(null != _select)
            Utility.SetActive(_select, _bp.state == UICareerStartMatchBP.BPState.Pick && _bp.currentMemberIndex == memberIndex && _bp.currentMemberIsBlue == isBlue);

        if (null != _changeSkill)
        {
            if (_bp._ready || _bp.state != UICareerStartMatchBP.BPState.Finish)
            {
                _exchange.gameObject.SetActive(false);
                Utility.SetActive(_changeSkill, false);
                _skill.transform.SetParent(transform);
            }
            else
            {
                _exchange.gameObject.SetActive(true);
                Utility.SetActive(_changeSkill, true);
                _skill.transform.SetParent(_changeSkill.transform);
            }
        }
    }

}
