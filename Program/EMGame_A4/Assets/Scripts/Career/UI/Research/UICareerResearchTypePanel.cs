using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerResearchTypePanel : MonoBehaviour
{
    public UIScrollViewLayoutGroup _items;
    public GameObject _effectDetail;
    public Text _effectName, _effectDesc;

    public uint _type
    {
        private set;
        get;
    }

    protected UICareerResearch _research;
    protected List<CfgCareerTalentSkill> _types;

    public CfgCareerTalentSkill CurrentSkill
    {
        get
        {
            if (null != _types && _types.Count > _items.SelectedIndex)
            {
                return _types[_items.SelectedIndex];
            }
            return null;
        }
    }

    public void Show(uint type, UICareerResearch research)
    {
        _type = type;
        _research = research;

        List<EMMobaSkillType> skills = new List<EMMobaSkillType>();
        _types = new List<CfgCareerTalentSkill>();
        uint hero;
        if (uint.TryParse(research._currentHero, out hero))
        {
            CfgChampionNew cfgHero = GameManager.Instance._careerGame._championManager.GetChampion(hero);
            foreach (var role in cfgHero._role)
            {
                foreach (var skill in LuaManager.Instance.GetMobaMobaSkillTypeByHeroCharacter(role._role.ToString()))
                {
                    if (!skills.Contains(skill))
                        skills.Add(skill);
                }
            }

            foreach (var skill in GameManager.Instance._careerGame._talentSkillManager._values)
            {
                if (skill._talnet != null && skills.Contains(skill._type) && cfgHero._tag == skill._talnet._tag)
                {
                    _types.Add(skill);
                }
            }
        }
        else
        {
            skills.AddRange(LuaManager.Instance.GetMobaMobaSkillTypeByHeroCharacter(research._currentHero));

            foreach (var skill in GameManager.Instance._careerGame._talentSkillManager._values)
            {
                if (skill._talnet != null && skills.Contains(skill._type))
                {
                    _types.Add(skill);
                }
            }
        }

        _items.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnTypeItemUpdate), _types.Count);
        RefreshSelect();

        Utility.SetActive(gameObject, true);
        Utility.SetActive(_effectDetail, false);
    }

    public void Hide()
    {
        Utility.SetActive(gameObject, false);
    }

    public void ShowDetail(GameObject item)
    {
        int index = int.Parse(item.name);

        CfgCareerTalentSkill skill = _types[index];

        _effectName.text = XL.Game.Language.Language.Instance.GetText(skill._talnet._name);
        _effectDesc.text = EMCareerUtility.GetTalentDescription(skill._talnet);

        _effectDetail.transform.SetParent(item.transform);
        _effectDetail.GetComponent<RectTransform>().anchoredPosition = new Vector2(item.GetComponent<RectTransform>().sizeDelta.x / 2, item.GetComponent<RectTransform>().sizeDelta.y / 2 + 16);
        _effectDetail.transform.SetParent(transform);
        _effectDetail.SetActive(true);
    }

    public void HideDetail()
    {
        _effectDetail.SetActive(false);
    }

    public void OnLevelSelect(GameObject item)
    {
        OnLevelSelect(int.Parse(item.name));
    }

    public void OnLevelSelect(int index)
    {
        _type = _types[index]._talnet.ID;
        RefreshSelect();
    }

    void RefreshSelect()
    {
        int index = -1;
        for (int i = 0; i < _types.Count; i++)
        {
            if (_type == _types[i]._talnet.ID)
            {
                index = i;
                break;
            }
        }

        _items.SelectedIndex = index;
    }

    bool OnTypeItemUpdate(int index, GameObject item)
    {
        if (index >= _types.Count)
            return false;

        item.name = index.ToString();

        RectTransform content = item.transform.Find("Content").GetComponent<RectTransform>();
        content.anchoredPosition = Vector2.zero;

        content.Find("Icon").GetComponent<Image>().sprite = _types[index]._talnet._imageIcon;
        content.Find("Name").GetComponent<Text>().text = XL.Game.Language.Language.Instance.GetText(_types[index]._talnet._name);

        return true;
    }
}
