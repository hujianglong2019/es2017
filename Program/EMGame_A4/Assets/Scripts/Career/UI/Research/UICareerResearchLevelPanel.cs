using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XL.Game.Language;
using DG.Tweening;

public class UICareerResearchLevelPanel : MonoBehaviour
{
    public UIScrollViewLayoutGroup _items;
    public Text _understand;

    protected UICareerResearch _research;
    protected int[] _levels;
    protected EMCharacter _character;
    protected int _hero;

    public int _level
    {
        private set;
        get;
    }

    public void Show(int level, UICareerResearch research)
    {
        _level = level;
        _research = research;

        _understand.text = GameManager.Instance._careerGame._player.GetHeroUnderstand(research._currentHero).ToString();

        _hero = 0;
        if (int.TryParse(research._currentHero, out _hero))
            _levels = new int[5] { 1, 2, 3, 4, 5 };
        else
        {
            _character = (EMCharacter)Enum.Parse(typeof(EMCharacter), research._currentHero);
            _levels = new int[3] { 1, 2, 3 };
        }

        _items.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnLevelItemUpdate), _levels.Length);

        RefreshSelect();

        Utility.SetActive(gameObject, true);
    }

    public void Hide()
    {
        Utility.SetActive(gameObject, false);
    }

    public void OnLevelSelect(GameObject item)
    {
        OnLevelSelect(int.Parse(item.name));
    }

    public void OnLevelSelect(int level)
    {
        _level = level;
        RefreshSelect();
    }

    public void OnItemUp(RectTransform rect)
    {
        rect.DOAnchorPos(new Vector2(rect.anchoredPosition.x, 20),0.2F);
        //rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, 20);
    }

    public void OnItemDown(RectTransform rect)
    {
        rect.DOAnchorPos(new Vector2(rect.anchoredPosition.x, 0), 0.2F);
        //rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, 0);
    }

    void RefreshSelect()
    {
        int index = -1;
        for (int i = 0; i < _levels.Length; i++)
        {
            if(_level == _levels[i])
            {
                index = i;
                break;
            }
        }

        _items.SelectedIndex = index;
    }

    bool OnLevelItemUpdate(int index, GameObject item)
    {
        if (index >= _levels.Length)
            return false;

        item.name = _levels[index].ToString();

        item.transform.Find("Content").GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

        UICareerChampionItem hero = item.GetComponent<UICareerChampionItem>();
        hero.Show(_research._currentHero, _levels[index]);
        int cosume = EMCareerRole.SKILL_COST[_levels[index] - 1];
        hero._exp.text = cosume.ToString();

        Text textLock = item.transform.Find("Warning").GetComponent<Text>();
        textLock.text = "";

        if (GameManager.Instance._careerGame._player.GetHeroUnderstand(_research._currentHero) < cosume)
        {
            hero._exp.color = new Color(241f / 255, 67f / 255, 67f / 255);
            textLock.text += Language.Instance.GetText("STRINGS.UI.CAREERUI.RESEARCH.UNDERSTAND_NOTENOUGH") + "\n";
        }
        else
        {
            hero._exp.color = new Color(127f / 255, 241f / 255, 15f / 255);
        }

        if(GameManager.Instance._careerGame._player.IsSkillAvaliable(_levels[index]))
        {
            Utility.SetActive(item.transform.Find("Lock").gameObject, false);
        }
        else
        {
            textLock.text += string.Format(Language.Instance.GetText("STRINGS.UI.CAREERUI.RESEARCH.LEVEL_REQUIRE"), "Lv " + EMCareerRole.SKILL_LEVEL_REQUIRE[index]) + "\n";
            Utility.SetActive(item.transform.Find("Lock").gameObject, true);
        }

        bool levelAbaliable = false;
        if (_hero > 0)
        {
            if (null != GameManager.Instance._careerGame._skillLevelSpecific)
            {
                CfgChampionNew cfgHero = GameManager.Instance._careerGame._championManager.GetChampion((uint)_hero);
                foreach (var role in cfgHero._role)
                {
                    List<int> levels;
                    if (GameManager.Instance._careerGame._skillLevelSpecific.TryGetValue(role._role, out levels) && levels.Contains(_levels[index]))
                    {
                        levelAbaliable = true;
                        break;
                    }
                }
            }
        }
        else
        {
            if(null != GameManager.Instance._careerGame._skillLevelCommon)
            {
                List<int> levels;
                if (GameManager.Instance._careerGame._skillLevelCommon.TryGetValue(_character, out levels) && levels.Contains(_levels[index]))
                {
                    levelAbaliable = true;
                }
            }
        }

        if(!levelAbaliable)
        {
            textLock.text += Language.Instance.GetText("STRINGS.UI.CAREERUI.RESEARCH.SKILLLEVEL_LOCKED");
            Utility.SetActive(item.transform.Find("Lock").gameObject, true);
        }

        if(string.IsNullOrEmpty(textLock.text))
        {
            Utility.SetActive(textLock.gameObject, false);
        }
        else
        {
            Utility.SetActive(textLock.gameObject, true);
        }

        return true;
    }
}
