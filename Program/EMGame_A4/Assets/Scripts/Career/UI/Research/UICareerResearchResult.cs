using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerResearchResult : UICareerBase
{
    public UICareerChampionItem _hero;
    public UIHeroSkillItem _skill;
    public RectTransform _scrollContent, _levelUpContent;
    public GameObject _levelUpEmpty;
    public UIScrollViewLayoutGroup _levelUps;
    public UIEmailContentPlayerResearchFinishedItem _levelUp;

    protected int _level;
    protected List<int> _heroes, _levels;

    private Action _callback;

    protected override void Update()
    {
        base.Update();

        _scrollContent.sizeDelta = new Vector2(_scrollContent.sizeDelta.x, 514 + _levelUpContent.sizeDelta.y);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        EMTeamMember.MemberSkill skill = (EMTeamMember.MemberSkill)argument[0];
        _heroes = (List<int>)argument[1];
        _levels = (List<int>)argument[2];
        _level = skill.star;

        if (skill.hero == 0)
            _hero.Show(skill.character.ToString(), skill.star);
        else
            _hero.Show((uint)skill.hero, skill.star);

        _skill.Show(skill);

        if (_heroes.Count > 1)
        {
            Utility.SetActive(_levelUps.gameObject, true);
            Utility.SetActive(_levelUp.gameObject, false);
            Utility.SetActive(_levelUpEmpty, false);

            _levelUps.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnLevelUpItemUpdate), _heroes.Count);
        }
        else if(_heroes.Count == 1)
        {
            Utility.SetActive(_levelUps.gameObject, false);
            Utility.SetActive(_levelUp.gameObject, true);
            Utility.SetActive(_levelUpEmpty, false);

            _levelUp.Show(_heroes[0], _levels[0], _level);
        }
        else
        {
            Utility.SetActive(_levelUps.gameObject, false);
            Utility.SetActive(_levelUp.gameObject, false);
            Utility.SetActive(_levelUpEmpty, true);
        }

        _scrollContent.anchoredPosition = Vector2.zero;

        if (argument.Length > 3 && argument[3]!=null)
            _callback = argument[3] as Action;

        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Show, false, 0);
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);

        if (_callback != null)
            _callback();
    }

    bool OnLevelUpItemUpdate(int index, GameObject item)
    {
        if (index >= _heroes.Count)
            return false;

        item.GetComponent<UIEmailContentPlayerResearchFinishedItem>().Show(_heroes[index], _levels[index], _level);
        return true;
    }

    public void OnManageClick()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerSkillManage, UIManager.CanvasType.top, UICareerSkillManage.ManageType.Forget, _callback);
        _callback = null;
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerResearchResult, UIManager.CanvasType.top);
    }

    public void OnContinueClick()
    {
        _callback = null;
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerResearchResult, UIManager.CanvasType.top);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerResearch, UIManager.CanvasType.top);
    }

    public void Back()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerResearchResult, UIManager.CanvasType.top);
    }

    protected override bool UpdateHotKey()
    {
        if (!base.UpdateHotKey())
            return false;

        if(Input.GetKeyDown(KeyCode.Space))
        {
            OnManageClick();
        }

        else if (Input.GetKeyDown(KeyCode.A))
        {
            OnContinueClick();
        }

        return true;
    }

    protected override void ShowBottomBar()
    {
        
    }

    protected override void HideBottomBar()
    {
         
    }
}
