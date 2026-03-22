using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UIHeroBanPickSelect : MonoBehaviour
{
    public List<UIHeroBanPickSelectHero> _heroes;
    public List<UIHeroBanPickSelectSkill> _skills;

    public float _horizontalGapHero, _verticalGapHero;
    public float _verticalGapSkill;

    public GameObject _hero, _skill;

    private UIHeroBanPick.BPData _bpData;
    private List<EMTeamMember.MemberSkillData> _heroData;
    private List<EMTeamMember.MemberSkill> _skillData;

    private bool _init;

    void Init()
    {
        if(!_init)
        {
            //3排 每排两个
            RectTransform heroTemplate = _heroes[0].GetComponent<RectTransform>();
            RectTransform skillTemplate = _skills[0].GetComponent<RectTransform>();
            heroTemplate.gameObject.name = "0";
            skillTemplate.gameObject.name = "0";
            for (int i = 1; i < 6; i++)
            {
                UIHeroBanPickSelectHero hero = Instantiate(_heroes[0]);
                hero.transform.SetParent(_heroes[0].transform.parent);
                hero.transform.localScale = Vector3.one;
                hero.transform.localPosition = Vector3.zero;
                hero.GetComponent<RectTransform>().anchoredPosition = new Vector2(heroTemplate.anchoredPosition.x + i % 2 * (_horizontalGapHero + heroTemplate.sizeDelta.x), heroTemplate.anchoredPosition.y - i / 2 * (_verticalGapHero + heroTemplate.sizeDelta.y));
                hero.gameObject.name = i.ToString();
                _heroes.Add(hero);
            }
            //6排 每排一个
            for (int i = 1; i < 6; i++)
            {
                UIHeroBanPickSelectSkill skill = Instantiate(_skills[0]);
                skill.transform.SetParent(_skills[0].transform.parent);
                skill.transform.localScale = Vector3.one;
                skill.transform.localPosition = Vector3.zero;
                skill.GetComponent<RectTransform>().anchoredPosition = new Vector2(skillTemplate.anchoredPosition.x, skillTemplate.anchoredPosition.y - i * (_verticalGapSkill + skillTemplate.sizeDelta.y));
                skill.gameObject.name = i.ToString();
                _skills.Add(skill);
            }
            _init = true;
        }
    }

    public void Show(UIHeroBanPick.BPData bpData, EMTeamMember member, bool showHero)
    {
        Init();

        Utility.SetActive(gameObject, true);
        Utility.SetActive(_hero, showHero);
        Utility.SetActive(_skill, !showHero);

        _bpData = bpData;
        _heroData = member.HeroPool();

        _heroData.Sort((y, x) => { return x.level.CompareTo(y.level); });

        if(UIHeroBanPick.BPManagerInstance.state == UIHeroBanPick.BPState.Pick)
        {
            for (int i = _heroData.Count - 1; i >= 0 ; i--)
            {
                if (UIHeroBanPick.BPManagerInstance.isHeroPicked(_heroData[i].id))
                    _heroData.RemoveAt(i);
            }
        }

        for(int i = 0; i < _heroes.Count; i ++)
        {
            if(i < _heroData.Count)
            {
                _heroes[i].Show(_heroData[i]);
            }
            else
            {
                _heroes[i].Hide();
            }
        }

        _skillData = new List<EMTeamMember.MemberSkill>();

        if(bpData.hero > 0)
        {
            _skillData = member.GetHeroSkill(bpData.hero);
        }
        else
        {
            _skillData = Utility.Clone(member.skills);
        }

        _skillData.Sort((y, x) => { return x.star.CompareTo(y.star); });

        for (int i = 0; i < _skills.Count; i++)
        {
            if (i < _skillData.Count)
            {
                _skills[i].Show(_skillData[i]);
            }
            else
            {
                _skills[i].Hide();
            }
        }
    }

    public void Hide()
    {
        Utility.SetActive(gameObject, false);
    }

    public void OpenHeroPool()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.MemberHeroPool, UIManager.CanvasType.top, _bpData.member._data.id, UIHeroBanPick.BPManagerInstance);
    }

    public void ShowMemberHero(GameObject go)
    {
        int index = int.Parse(go.name);
        UIHeroBanPick.BPManagerInstance.ShowMemberHeroDetail(UIHeroBanPick.BPManagerInstance.isMemberBlueTeam(_bpData), _bpData.member, _heroData[index].id);
    }

    public void BanMemberHero(GameObject go)
    {
        int index = int.Parse(go.name);
        UIHeroBanPick.BPManagerInstance.BanMemberHero(_heroData[index].id);
    }

    public void PickMemberHero(GameObject go)
    {
        int index = int.Parse(go.name);
        UIHeroBanPick.BPManagerInstance.PickMemberHero(_heroData[index].id);
    }

    public void SelectSkill(GameObject go)
    {
        int index = int.Parse(go.name);
        UIHeroBanPick.BPManagerInstance.SelectMemberHeroSkill(_bpData, _skillData[index].index);
    }
}
