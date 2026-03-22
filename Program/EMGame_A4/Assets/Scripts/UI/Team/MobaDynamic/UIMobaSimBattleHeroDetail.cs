using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System;

public class UIMobaSimBattleHeroDetail : UIAnchoredPanel
{
    public UIHeroMember _hero;
    public UIHeroPoolItem _heroIcon;
    public Text _heroLevel, _heroECO;
    public UIHeroSkillItem _heroSkill;
    public UITeamMemberItemBaseinfo _member;
    public UITeamMemberItemAttribute _memberAbility;
    public GameObject _moraleDebuff;
    
    public void Show(UIMobaSimBattleHero data)
    {
        _hero.ShowHero(data._player._mobaPlayerChampion._champion.id);

        int star = 0;
        if (null != data._player._teamMember.GetSkill(data._player._mobaPlayerChampion._skillIndex))
            star = data._player._teamMember.GetSkill(data._player._mobaPlayerChampion._skillIndex).star;

        _heroIcon.Show(new EMTeamMember.MemberSkillData(data._player._mobaPlayerChampion._champion.id, star));
        //_heroPosition.text = data._player._playerPositionStr;
        _heroLevel.text = "LV  " + data._player.GetLevel();
        string role = "";
        foreach (var r in data._player._mobaPlayerChampion._champion.role)
        {
            role += XL.Game.Language.Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.CHAMPION_CHARACTER_" + r.ToUpper()) + " ";
        }
        _heroECO.text = role;
        _heroSkill.Show(data._player._teamMember.GetSkill(data._player._mobaPlayerChampion._skillIndex));

        _member.Show(data._player._teamMember);
        _memberAbility.Show(data._player._teamMember);

        _moraleDebuff.SetActive((int)data._player._teamMember.moraleState < 0);

        _target = data.GetComponent<RectTransform>();

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
