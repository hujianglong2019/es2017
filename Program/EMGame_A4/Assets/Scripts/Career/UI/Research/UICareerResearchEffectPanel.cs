using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XL.Game.Language;

public class UICareerResearchEffectPanel : MonoBehaviour
{
    public UIScrollViewLayoutGroup _items;

    public GameObject _effectDetail;

    public Text _effectName, _effectDesc;

    public uint _effect
    {
        private set;
        get;
    }

    protected UICareerResearch _research;

    [HideInInspector]
    public List<CfgCareerTalentSkillEffect> _effects;

    public void Show(uint effect, UICareerResearch research)
    {
        _effect = effect;
        _research = research;

        _effects = new List<CfgCareerTalentSkillEffect>();
        CfgCareerTalentSkill skill = _research._typePanel.CurrentSkill;
        foreach (var effectID in GameManager.Instance._careerGame._player._activedSkillEffect)
        {
           CfgCareerTalentSkillEffect item =  GameManager.Instance._careerGame._talentSkillEffectManager.GetSkillEffect(effectID);
           _effects.Add(item);
        }

        _effects.Sort((y, x) =>
        {
            bool emptyX = x._skillTypeRequired == null || x._skillTypeRequired.Count == 0;
            bool emptyY = y._skillTypeRequired == null || y._skillTypeRequired.Count == 0;
            bool satisfyX = x._skillTypeRequired != null && x._skillTypeRequired.Contains(skill._type);
            bool satisfyY = y._skillTypeRequired != null && y._skillTypeRequired.Contains(skill._type);

            if (satisfyX && satisfyY)
            {
                return x.ID.CompareTo(y.ID);
            }
            else if (satisfyX && !satisfyY)
            {
                return 1;
            }
            else if (!satisfyX && satisfyY)
            {
                return -1;
            }
            else if(emptyX && emptyY)
            {
                return x.ID.CompareTo(y.ID);
            }
            else if (emptyX && !emptyY)
            {
                return 1;
            }
            else if (!emptyX && emptyY)
            {
                return -1;
            }

            return x.ID.CompareTo(y.ID);
        });

        _items.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnEffectItemUpdate), _effects.Count);
        RefreshSelect();

        Utility.SetActive(gameObject, true);
        HideDetail();
    }

    public void Hide()
    {
        Utility.SetActive(gameObject, false);
    }

    public void ShowDetail(GameObject item)
    {
        int index = int.Parse(item.name);

        CfgCareerTalentSkillEffect cfgEffect = _effects[index];

        _effectName.text = XL.Game.Language.Language.Instance.GetText(cfgEffect._name);

        string desc = EMCareerUtility.GetTalentEffectDescription(cfgEffect);

        if(cfgEffect._skillTypeRequired.Count > 0)
        {
            string require = "";
            foreach (var rq in cfgEffect._skillTypeRequired)
            {
                if(rq == _research._typePanel.CurrentSkill._type)
                    require += "<color=#73D617>[" + Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.SKILLTYPE." + rq) + "]</color>";
                else
                    require += "<color=#FF3333>[" + Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.SKILLTYPE." + rq) + "]</color>";
            }

            desc += "\n" + string.Format(Language.Instance.GetText("STRINGS.UI.CAREERUI.RESEARCH.EFFECT_SKILLTYPE_REQUIRE"), require);
        }

        _effectDesc.text = desc;

        _effectDetail.transform.SetParent(item.transform);
        _effectDetail.GetComponent<RectTransform>().anchoredPosition = new Vector2(item.GetComponent<RectTransform>().sizeDelta.x / 2 - 20, item.GetComponent<RectTransform>().sizeDelta.y / 2);
        _effectDetail.transform.SetParent(transform);
        _effectDetail.SetActive(true);
    }

    public void HideDetail()
    {
        _effectDetail.SetActive(false);
    }

    void RefreshSelect()
    {
        _items.SelectedIndex = -1;
        for (int i = 0; i < _effects.Count; i++)
        {
            if (_effect == _effects[i].ID)
            {
                _items.SelectedIndex = i;
                break;
            }
        }
    }

    bool OnEffectItemUpdate(int index, GameObject item)
    {
        if (index >= _effects.Count)
            return false;

        CfgCareerTalentSkillEffect e = _effects[index];
        CfgCareerTalentSkill skill = _research._typePanel.CurrentSkill;

        item.GetComponent<Button>().onClick.RemoveAllListeners();
        item.GetComponent<Button>().interactable = false;
        item.transform.Find("Disable").gameObject.SetActive(true);
        if (null != skill &&( e._skillTypeRequired.Contains(skill._type)|| e._skillTypeRequired==null || e._skillTypeRequired.Count==0))
        {
            item.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, delegate { OnItemSelect(item); });
            item.GetComponent<Button>().interactable = true;
            item.transform.Find("Disable").gameObject.SetActive(false);
        }

        item.name = index.ToString();
        item.transform.Find("Text").GetComponent<Text>().text = XL.Game.Language.Language.Instance.GetText(_effects[index]._name);

        return true;
    }

    void OnItemSelect(GameObject item)
    {
        OnItemSelect(int.Parse(item.name));
    }

    public void OnItemSelect(int index)
    {
        _effect = _effects[index].ID;
        RefreshSelect();
    }
}
