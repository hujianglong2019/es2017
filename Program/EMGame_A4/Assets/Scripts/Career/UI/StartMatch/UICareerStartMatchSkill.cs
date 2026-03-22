using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerStartMatchSkill : MonoBehaviour
{
    public UIScrollViewLayoutGroup _players;
    public UIScrollViewLayoutGroup _points;
    public UIScrollViewLayoutGroup _slots;
    public RectTransform _slotBottom;
    public UIScrollViewLayoutGroup _skills;
    public GameObject _rightPanel;

    protected bool _inited;
    protected List<List<uint>> _selectedSkills;
    protected EMTeamMember _currentMember;
    protected CfgChampionNew _currentHero;

    public void Reset()
    {
        _inited = false;
    }

    void Init()
    {
        _inited = true;
        int index = 0;

        _selectedSkills = new List<List<uint>>();

        for (int i = 0; i < 5; i++)
        {
            int memberID = (int)GameManager.Instance._careerGame._playerTeamMembers[i];
            EMTeamMember member = GameManager.Instance.GetTeamMember(memberID);
            if (memberID == 0) index = i;

            int count = EMCareerRole.HERO_TALENT_LIMIT[member.GetHeroSkillLevel(member.mobaGameUseHero)];
            List<uint> skills = new List<uint>();
            for (int j = 0; j < count; j++)
            {
                skills.Add(0);
            }

            //AI队友自动选技能
            //Debug.Log("TODO 需要AI的自动选择天赋逻辑");
            if (GameManager.Instance._gameMode == GameMode.Career)
            {
                //if (memberID > 0)
                {
                    List<uint> talents = new List<uint>(member._role._talents);
                    CfgChampionNew cfgHero = GameManager.Instance._careerGame._championManager.GetChampion((uint)member.mobaGameUseHero);
                    for (int j = talents.Count - 1; j >= 0; j--)
                    {
                        CfgCareerTalent cfgTalent = GameManager.Instance._careerGame._talentManager.GetTalent(talents[j]);
                        if (!cfgTalent.HeroRequireCheck(cfgHero))
                            talents.RemoveAt(j);
                    }

                    for (int j = 0; j < count; j++)
                    {
                        if (talents.Count > 0)
                        {
                            uint talent = talents[Utility.Random(GameManager.Instance._random, 0, talents.Count)];
                            skills[j] = talent;
                            talents.Remove(talent);
                        }
                    }
                }
            }

            _selectedSkills.Add(skills);
        }

        _players.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnPlayerUpdate), 5);

        _players.SelectedIndex = index;
        ShowPlayerSkills();
    }

    public void Show()
    {
        if(!_inited)
        {
            Init();
        }

        Utility.SetActive(gameObject, true);

        this.GetComponent<CanvasGroup>().alpha = 0F;
        this.GetComponent<CanvasGroup>().DOFade(1, 0.5F);
    }

    public void Hide()
    {
        Utility.SetActive(gameObject, false);
    }

    public void ApplySkills()
    {
        for (int i = 0; i < 5; i++)
        {
            int memberID = (int)GameManager.Instance._careerGame._playerTeamMembers[i];
            EMTeamMember member = GameManager.Instance.GetTeamMember(memberID);
            member._activedTalents = new List<uint>();
            foreach (var item in _selectedSkills[i])
            {
                if (item > 0)
                    member._activedTalents.Add(item);
            }
        }

        //对方AI
        EMTeam op = GameManager.Instance.GetCurrentMatch().Team2;
        for (int i = 0; i < 5; i++)
        {
            int memberID = op._data.members[i];
            EMTeamMember member = GameManager.Instance.GetTeamMember(memberID);
            CfgCareerRole opRole = GameManager.Instance._careerGame._roleManager.GetRole((uint)(-memberID));
            List<uint> talents = new List<uint>();
            CfgChampionNew cfgHero = GameManager.Instance._careerGame._championManager.GetChampion((uint)member.mobaGameUseHero);
            foreach (var t in opRole._talents)
            {
                if (t.HeroRequireCheck(cfgHero))
                    talents.Add(t.ID);
            }

            List<uint> activedTalent = new List<uint>();
            int count = EMCareerRole.HERO_TALENT_LIMIT[member.GetHeroSkillLevel(member.mobaGameUseHero)];
            for (int j = 0; j < count; j++)
            {
                if (talents.Count > 0)
                {
                    uint talent = talents[Utility.Random(GameManager.Instance._random, 0, talents.Count)];
                    activedTalent.Add(talent);
                    talents.Remove(talent);
                }
            }

            member._activedTalents = new List<uint>(activedTalent);
        }
    }

    public void OnRoleClick(GameObject item)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Click, false, 0);
        int index = int.Parse(item.name);

        _players.SelectedIndex = index;
        ShowPlayerSkills();
    }

    public void OnRemoveSkillClick(GameObject item)
    {
        //生涯模式只能改玩家的
        if (GameManager.Instance._gameMode == GameMode.Career && _currentMember._data.id != 0)
            return;

        int skillIndex = 0;
        if (int.TryParse(item.name, out skillIndex) && skillIndex < _selectedSkills[_players.SelectedIndex].Count)
        {
            _selectedSkills[_players.SelectedIndex][skillIndex] = 0;

            _slots.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnSlotUpdate), _selectedSkills[_players.SelectedIndex].Count);
            _skills.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnSkillUpdate), _currentMember._role._talents.Count);
        }
    }

    public void OnSkillClick(GameObject item)
    {
        //生涯模式只能改玩家的
        if (GameManager.Instance._gameMode == GameMode.Career && _currentMember._data.id != 0)
            return;

        if (_selectedSkills[_players.SelectedIndex].Count == 0)
            return;

        uint skill = uint.Parse(item.name);
        int index = _players.SelectedIndex;

        if (!GameManager.Instance._careerGame._talentManager.GetTalent(skill).HeroRequireCheck(_currentHero))
            return;

        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        if (!_selectedSkills[_players.SelectedIndex].Contains(skill))
        {
            //if(_selectedSkills[_players.SelectedIndex][_selectedSkills[_players.SelectedIndex].Count - 1] != 0)
            //{
            //    return;
            //}

            //for (int i = 0; i < _selectedSkills[_players.SelectedIndex].Count; i++)
            //{
            //    if(_selectedSkills[_players.SelectedIndex][i] == 0)
            //    {
            //        _selectedSkills[_players.SelectedIndex][i] = skill;
            //        item.transform.Find("Selected").gameObject.SetActive(true);
            //        break;
            //    }
            //}

            _selectedSkills[_players.SelectedIndex][0] = skill;
        }
        else
        {
            _selectedSkills[_players.SelectedIndex].Remove(skill);
            _selectedSkills[_players.SelectedIndex].Add(0);

            item.transform.Find("Selected").gameObject.SetActive(false);
        }

        _slots.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnSlotUpdate), _selectedSkills[index].Count);
        _skills.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnSkillUpdate), _currentMember._role._talents.Count);
    }

    void ShowPlayerSkills()
    {
        int index = _players.SelectedIndex;

        Utility.SetActive(_rightPanel, GameManager.Instance._careerGame._playerTeamMembers[index] == 0);

        _currentMember = GameManager.Instance.GetTeamMember((int)GameManager.Instance._careerGame._playerTeamMembers[index]);
        _currentHero = GameManager.Instance._careerGame._championManager.GetChampion((uint)_currentMember.mobaGameUseHero);

        _points.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnPointUpdate), _selectedSkills[index].Count);
        _slots.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnSlotUpdate), _selectedSkills[index].Count);
        _skills.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnSkillUpdate), _currentMember._role._talents.Count);

        _slotBottom.SetAsLastSibling();
    }

    bool OnPlayerUpdate(int index, GameObject item)
    {
        if (index >= 5)
            return false;

        EMTeamMember member = GameManager.Instance.GetTeamMember((int)GameManager.Instance._careerGame._playerTeamMembers[index]);

        item.name = index.ToString();
        item.GetComponentInChildren<UICareerPreMatchPlayerItem>().Show(member);
        item.GetComponentInChildren<UIHeroPoolItem>().Show(new EMTeamMember.MemberSkillData(member.mobaGameUseHero, member._role.GetHeroSkillLevel(member.mobaGameUseHero)));

        return true;
    }

    bool OnPointUpdate(int index, GameObject item)
    {
        if (index >= _selectedSkills[_players.SelectedIndex].Count)
            return false;

        Utility.SetActive(item.transform.GetChild(0).gameObject, _selectedSkills[_players.SelectedIndex][index] != 0);

        return true;
    }

    bool OnSlotUpdate(int index, GameObject item)
    {
        if (index >= _selectedSkills[_players.SelectedIndex].Count)
            return false;

        uint skill = _selectedSkills[_players.SelectedIndex][index];

        item.name = index.ToString();

        Utility.SetActive(item.transform.Find("Skill").gameObject, skill != 0);
        Utility.SetActive(item.transform.Find("Empty").gameObject, skill == 0);

        if (skill != 0)
        {
            item.GetComponentInChildren<UICareerSkillItem>().Show(skill);
        }

        return true;
    }

    bool OnSkillUpdate(int index, GameObject item)
    {
        if (index >= _currentMember._role._talents.Count)
            return false;

        uint skill = _currentMember._role._talents[index];

        item.name = skill.ToString();

        item.GetComponentInChildren<UICareerSkillItem>().Show(skill);

        Utility.SetActive(item.transform.Find("Selected").gameObject, _selectedSkills[_players.SelectedIndex].Contains(skill));
        Utility.SetActive(item.transform.Find("Disabled").gameObject, !GameManager.Instance._careerGame._talentManager.GetTalent(skill).HeroRequireCheck(_currentHero));

        return true;
    }
}
