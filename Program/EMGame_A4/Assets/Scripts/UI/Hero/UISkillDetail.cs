using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class UISkillDetail : UIAnchoredPanel
{
    public UIHeroSkillItem _skill;

    public List<UIHeroSkillItem> _kezhi, _beike;

    public GameObject _noKezhi, _noBeike;

    private List<EMMobaSkillType> _kezhiTypes, _beikeTypes;

    public void Show(EMTeamMember.MemberSkill skill, RectTransform target)
    {
        if (null == _self)
            _self = GetComponent<RectTransform>();

        _target = target;

        _skill.Show(skill);

        GenerateRestraintSkillType(skill.type);

        for (int i = 0; i < _kezhiTypes.Count; i++)
        {
            _kezhi[i].Show(new EMTeamMember.MemberSkill(_kezhiTypes[i], 0, skill.skill, 0, EMCharacter.Assassin));
        }
        for(int i = _kezhiTypes.Count; i < _kezhi.Count; i ++)
        {
            Utility.SetActive(_kezhi[i].gameObject, false);
        }
        Utility.SetActive(_noKezhi, _kezhiTypes.Count == 0);

        for (int i = 0; i < _beikeTypes.Count; i++)
        {
            _beike[i].Show(new EMTeamMember.MemberSkill(_beikeTypes[i], 0, skill.skill, 0, EMCharacter.Assassin));
        }
        for (int i = _beikeTypes.Count; i < _beike.Count; i++)
        {
            Utility.SetActive(_beike[i].gameObject, false);
        }
        Utility.SetActive(_noBeike, _beikeTypes.Count == 0);
    }

    void GenerateRestraintSkillType(EMMobaSkillType type)
    {
        _kezhiTypes = new List<EMMobaSkillType>();
        _beikeTypes = new List<EMMobaSkillType>();

        switch (type)
        {
            case EMMobaSkillType.Common:
                _beikeTypes.Add(EMMobaSkillType.Dart);
                _beikeTypes.Add(EMMobaSkillType.MeleeAttack);
                _beikeTypes.Add(EMMobaSkillType.RemotePoke);
                _beikeTypes.Add(EMMobaSkillType.Protect);
                break;
            case EMMobaSkillType.Dart:
                _beikeTypes.Add(EMMobaSkillType.MeleeAttack);

                _kezhiTypes.Add(EMMobaSkillType.RemotePoke);
                _kezhiTypes.Add(EMMobaSkillType.Protect);
                _kezhiTypes.Add(EMMobaSkillType.Common);
                break;
            case EMMobaSkillType.MeleeAttack:
                _beikeTypes.Add(EMMobaSkillType.RemotePoke);

                _kezhiTypes.Add(EMMobaSkillType.Dart);
                _kezhiTypes.Add(EMMobaSkillType.Protect);
                _kezhiTypes.Add(EMMobaSkillType.Common);
                break;
            case EMMobaSkillType.RemotePoke:
                _beikeTypes.Add(EMMobaSkillType.Dart);

                _kezhiTypes.Add(EMMobaSkillType.MeleeAttack);
                _kezhiTypes.Add(EMMobaSkillType.Protect);
                _kezhiTypes.Add(EMMobaSkillType.Common);
                break;
            case EMMobaSkillType.Protect:
                _beikeTypes.Add(EMMobaSkillType.Dart);
                _beikeTypes.Add(EMMobaSkillType.MeleeAttack);
                _beikeTypes.Add(EMMobaSkillType.RemotePoke);

                _kezhiTypes.Add(EMMobaSkillType.Common);
                break;
        }
    }
}
