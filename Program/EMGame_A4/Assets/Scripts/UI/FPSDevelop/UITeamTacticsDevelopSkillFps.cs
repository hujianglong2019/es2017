using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UITeamTacticsDevelopSkillFps : MonoBehaviour
{
    public UIExpBar _current;
    public Dropdown _mapDropdowm;
    public UIScrollView3 _skillScroll;

    private EMTeamMember _member;
    private List<EMTeamMember.FpsSkill> _fpsSkills;
    private UIFpsMapEditorSelect.CfgFpsMap _mapCfg;
    private bool _init;

    void Init()
    {
        if (!_init)
        {
            List<Dropdown.OptionData> options = new List<Dropdown.OptionData>();
            options.Add(new Dropdown.OptionData(Language.Instance.GetText("word.all")));
            for (int i=0;i< GameManager.Instance._game.FpsMapDatasList.Count;i++)
            {
                options.Add(new Dropdown.OptionData(Language.Instance.GetText(GameManager.Instance._game.FpsMapDatasList[i].mapName)));
            }

            _mapDropdowm.ClearOptions();
            _mapDropdowm.AddOptions(options);
            _mapDropdowm.onValueChanged.AddListener(OnMapChanged);
            _mapDropdowm.value = 0;

            _skillScroll.Init(new UIScrollView3.ItemUpdateDeleget(OnSkillItemUpdate));
            _init = true;

        }
    }

    bool OnSkillItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _fpsSkills.Count)
            return false;

        item.GetComponent<UIMapSkillFpsItem>().Show(_fpsSkills[index]);

        return true;
    }

    void OnMapChanged(int index)
    {
        if (index > 0 && index <= GameManager.Instance._game.FpsMapDatasList.Count)
        {
            _mapCfg = GameManager.Instance._game.FpsMapDatasList[index - 1];
        }
        else
        {
            _mapCfg = null;
        }

        ResetSkill();
    } 

    void ResetSkill()
    {
        _fpsSkills = new List<EMTeamMember.FpsSkill>();

        if(_mapCfg!=null)
        {
            foreach(var skill in _member.fpsSkills)
            {
                if (skill.mapID == _mapCfg.mapID)
                    _fpsSkills.Add(skill);
            }
        }
        else
        {
            _fpsSkills = _member.fpsSkills;
        }

        _skillScroll.Reload(_fpsSkills.Count);
    }

    public void OnClick(UITeamMemberHead head)
    {
        OnClick(head.member);
    }

    public void OnClick(EMTeamMember member)
    {
        Init();

        _member = member;
        _current.ShowBar(member.FpsSkillCost / 100 * 10, member._data.skillLimit / 100f * 10);
        _current.SetHint(((int)member.FpsSkillCost).ToString() + " / " + member._data.skillLimit);
        _mapDropdowm.value = 0;
        OnMapChanged(_mapDropdowm.value);
    }
}
