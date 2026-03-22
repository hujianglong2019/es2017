using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerHeroPool : UICareerBase
{
    public Image _roleHead;
    public UICareerChampionItem _targetHero;
    public GameObject _targetHeroTitleCommon, _targetHeroTitleSpecific;
    public List<UIHeroSkillItem> _targetHeroSkills;
    public UICareerChampionScroll _heroes;
    public Button _btnDetail;
    public Button _btnManager;

    protected EMCareerRole _role;

    protected override void Awake()
    {
        base.Awake();

        _heroes._onHeroClick = OnHeroClick;
        _heroes._onHeroSelect = OnHeroSelect;
    }

    void OnHeroClick(string hero)
    {
        if(hero == _heroes.CurrentHero)
        {
            OnHeroDetailClick();
        }
    }

    void OnHeroSelect(string curHero)
    {
        int hero;
        List<EMTeamMember.MemberSkill> skills;
        if (int.TryParse(curHero, out hero))
        {
            _targetHero.Show(curHero, _role.GetHeroSkillLevel(hero), _role);
            skills = _role.GetHeroSkill(hero);

            //Utility.SetActive(_btnDetail.gameObject, true);
        }
        else
        {
            _targetHero.Show(curHero, 0, _role);
            skills = _role.GetHeroSkill(curHero);

            //Utility.SetActive(_btnDetail.gameObject, false);
        }

        skills.Sort((x, y) => (y.star.CompareTo(x.star)));
        List<EMTeamMember.MemberSkill> common = new List<EMTeamMember.MemberSkill>();
        List<EMTeamMember.MemberSkill> specific = new List<EMTeamMember.MemberSkill>();

        foreach (var skill in skills)
        {
            if (skill.hero == 0)
                common.Add(skill);
            else
                specific.Add(skill);
        }

        _targetHeroTitleSpecific.SetActive(false);
        _targetHeroTitleCommon.SetActive(false);
        foreach (var item in _targetHeroSkills)
        {
            Utility.SetActive(item.gameObject, false);
        }

        int index = 0;
        if (specific.Count > 0)
        {
            _targetHeroTitleSpecific.SetActive(true);
            _targetHeroTitleSpecific.transform.SetSiblingIndex(index);
            index++;

            foreach (var skill in specific)
            {
                UIHeroSkillItem item = GetTargetHeroSkill();
                item.Show(skill);
                item.transform.SetSiblingIndex(index);
                index++;
            }
        }

        if (common.Count > 0)
        {
            _targetHeroTitleCommon.SetActive(true);
            _targetHeroTitleCommon.transform.SetSiblingIndex(index);
            index++;

            foreach (var skill in common)
            {
                UIHeroSkillItem item = GetTargetHeroSkill();
                item.Show(skill);
                item.transform.SetSiblingIndex(index);
                index++;
            }
        }
    }

    void Show(EMCareerRole role, string hero = "Fighters")
    {
        _role = role;
        _roleHead.sprite = role.GetRoleHeadImage();

        _heroes.Show(_role, true);
        _heroes.RefreshSelectIndex(hero);

        OnHeroSelect(hero);

        if(_role.GetGameID() == 0)
        {
            Utility.SetActive(_btnManager.gameObject, true);
        }
        else
        {
            Utility.SetActive(_btnManager.gameObject, false);
        }
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        if (argument.Length > 0)
        {
            if(argument.Length > 1)
                Show((EMCareerRole)argument[0], argument[1].ToString());
            else
                Show((EMCareerRole)argument[0]);
        }

        this.GetComponent<CanvasGroup>().alpha = 0F;
        this.GetComponent<CanvasGroup>().DOFade(1, 0.5F);

        Utility.SetActive(_btnDetail.gameObject, false);
    }

    public override void Reopen()
    {
        base.Reopen();

        Show(_role);

        this.GetComponent<CanvasGroup>().alpha = 1F;
    }

    public override void Hide()
    {
        this.GetComponent<CanvasGroup>().alpha = 0F;
    }

    public void OnHeroDetailClick()
    {
        uint id;
        if (uint.TryParse(_heroes.CurrentHero, out id))
            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerChampion, UIManager.CanvasType.top, id);
    }

    public void OnSkillManageClick()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerSkillManage, UIManager.CanvasType.top, UICareerSkillManage.ManageType.Forget);
    }

    UIHeroSkillItem GetTargetHeroSkill()
    {
        foreach (var item in _targetHeroSkills)
        {
            if (!item.gameObject.activeSelf)
                return item;
        }

        UIHeroSkillItem newItem = Instantiate(_targetHeroSkills[0]);
        Utility.SetParent(newItem.transform, _targetHeroSkills[0].transform.parent);
        _targetHeroSkills.Add(newItem);
        return newItem;
    }

    protected override bool UpdateHotKey()
    {
        ChampionDetailCheck();

        if (!base.UpdateHotKey())
        {
            return false;
        }

        if (Input.GetKeyDown(KeyCode.Return))
        {
            if (_btnManager.gameObject.activeSelf)
            {
                OnSkillManageClick();
            }
        }
        else if(Input.GetMouseButtonDown(1))
        {
            if(_btnDetail.gameObject.activeSelf)
            {
                OnHeroDetailClick();
            }
        }

        return true;
    }

    void ChampionDetailCheck()
    {
        Utility.SetActive(_btnDetail.gameObject, _heroes.PointerIndex >= _heroes._characterData.Count && _heroes._currentHeroData.Count > 0 && _heroes._currentHeroData[_heroes.PointerIndex - _heroes._characterData.Count].id > 0);

        if (UIManager.Instance._UIListTop.Count > 0)
        {
            if (!(UIManager.Instance._UIListTop[UIManager.Instance._UIListTop.Count - 1] is UICareerChampion))
            {
                return;
            }
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            uint hero = (UIManager.Instance._UIListTop[UIManager.Instance._UIListTop.Count - 1] as UICareerChampion)._cfg.ID;
            int index = -1;
            for (int i = 0; i < _heroes._currentHeroData.Count; i++)
            {
                if (_heroes._currentHeroData[i].id == hero)
                {
                    index = i;
                    break;
                }
            }

            if (index > 0)
            {
                index--;
                uint id = (uint)_heroes._currentHeroData[index].id;
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerChampion, UIManager.CanvasType.top, id);
            }
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            uint hero = (UIManager.Instance._UIListTop[UIManager.Instance._UIListTop.Count - 1] as UICareerChampion)._cfg.ID;
            int index = -1;
            for (int i = 0; i < _heroes._currentHeroData.Count; i++)
            {
                if (_heroes._currentHeroData[i].id == hero)
                {
                    index = i;
                    break;
                }
            }

            if (index < _heroes._currentHeroData.Count - 1)
            {
                index++;
                uint id = (uint)_heroes._currentHeroData[index].id;
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerChampion, UIManager.CanvasType.top, id);
            }
        }
    }
}
