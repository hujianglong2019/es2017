using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class UIClubGameEndSkillItem : MonoBehaviour
{
    public TextMeshProUGUI _name;
    public GameObject _none;
    public List<UIHeroUnderstandItem> _skillItems;
    public float _gap = 5;
    public int _perLineCount = 4;

    public float height;
    
    public void Show(EMTeamMember member, List<EMTeamMember.MemberSkillItem> items)
    {
        if (_name != null)
        {
            _name.text = "<link=\"ai_teammember:" + member._data.id.ToString() + "\">" + member._data.nickName + "</link>";
        }

        Utility.SetActive(_none, null == items || items.Count == 0);

        List<EMTeamMember.MemberSkillItem> skillItems = new List<EMTeamMember.MemberSkillItem>();
        List<int> skillItemsNum = new List<int>();
        for (int i = 0; i < items.Count; i++)
        {
            bool exist = false;
            for(int j = 0; j < skillItems.Count; j ++)
            {
                if(skillItems[j].type == items[i].type && skillItems[j].param == items[i].param && skillItems[j].level == items[i].level)
                {
                    exist = true;
                    skillItemsNum[j]++;
                    break;
                }
            }
            if(!exist)
            {
                skillItems.Add(items[i]);
                skillItemsNum.Add(1);
            }
        }

        for (int i = 0; i < skillItems.Count; i++)
        {
            if(i >= _skillItems.Count)
            {
                UIHeroUnderstandItem item = Instantiate(_skillItems[0]);
                RectTransform template = _skillItems[0].GetComponent<RectTransform>();
                item.transform.SetParent(template.parent);
                item.transform.localScale = Vector3.one;
                item.transform.localPosition = Vector3.zero;
                item.GetComponent<RectTransform>().anchoredPosition = new Vector2(template.anchoredPosition.x - (template.sizeDelta.x + _gap) * _skillItems.Count, template.anchoredPosition.y);
                _skillItems.Add(item);
            }

            Utility.SetActive(_skillItems[i].gameObject, true);
            _skillItems[i].Show(skillItems[i]);
            _skillItems[i].transform.Find("Num").GetComponent<Text>().text = "x" + skillItemsNum[i];
        }

        for (int i = items.Count; i < _skillItems.Count; i++)
        {
            Utility.SetActive(_skillItems[i].gameObject, false);
        }

        Utility.SetActive(gameObject, true);
    } 

    public void Show(EMTeamMember member, Dictionary<string, int> understands)
    {
        height = 60;

        if (_name != null)
        {
            _name.text = "<link=\"ai_teammember:" + member._data.id.ToString() + "\">" + member._data.nickName + "</link>";
        }

        if (null == understands)
        {
            Utility.SetActive(_none, true);
            for (int i = 0; i < _skillItems.Count; i++)
            {
                Utility.SetActive(_skillItems[i].gameObject, false);
            }
        }
        else
        {
            Utility.SetActive(_none, understands.Count == 0);

            List<EMTeamMember.MemberSkillItem> skillItems = new List<EMTeamMember.MemberSkillItem>();
            List<int> skillItemsNum = new List<int>();
            foreach (var item in understands)
            {
                skillItemsNum.Add(item.Value);
                int hero = 0;
                if (int.TryParse(item.Key, out hero))
                {
                    skillItems.Add(new EMTeamMember.MemberSkillItem(EMMobaUnderstandType.HeroSpecified, 1, item.Key));
                }
                else
                {
                    skillItems.Add(new EMTeamMember.MemberSkillItem(EMMobaUnderstandType.HeroCharacter, 1, item.Key));
                }
            }

            for (int i = 0; i < skillItems.Count; i++)
            {
                if (i >= _skillItems.Count)
                {
                    UIHeroUnderstandItem item = Instantiate(_skillItems[0]);
                    RectTransform template = _skillItems[0].GetComponent<RectTransform>();
                    item.transform.SetParent(template.parent);
                    item.transform.localScale = Vector3.one;
                    item.transform.localPosition = Vector3.zero;
                    if(i < _perLineCount)
                        item.GetComponent<RectTransform>().anchoredPosition = new Vector2(template.anchoredPosition.x - (template.sizeDelta.x + _gap) * _skillItems.Count, 0);
                    else
                        item.GetComponent<RectTransform>().anchoredPosition = new Vector2(template.anchoredPosition.x - (template.sizeDelta.x + _gap) * (_skillItems.Count - _perLineCount), - template.sizeDelta.y);
                    _skillItems.Add(item);
                }

                RectTransform itemRect = _skillItems[i].GetComponent<RectTransform>();
                if (skillItems.Count <= _perLineCount)
                    itemRect.anchoredPosition = new Vector2(itemRect.anchoredPosition.x, 0);
                else
                {
                    if (i < _perLineCount)
                        itemRect.anchoredPosition = new Vector2(itemRect.anchoredPosition.x, 31);
                    else
                        itemRect.anchoredPosition = new Vector2(itemRect.anchoredPosition.x, -31);
                }

                Utility.SetActive(_skillItems[i].gameObject, true);
                _skillItems[i].Show(skillItems[i]);
                _skillItems[i].transform.Find("Number").GetComponent<Text>().text = "x" + skillItemsNum[i].ToString();
            }

            for (int i = skillItems.Count; i < _skillItems.Count; i++)
            {
                Utility.SetActive(_skillItems[i].gameObject, false);
            }

            if (skillItems.Count > _perLineCount)
            {
                height = 120;
            }
        }

        RectTransform rect = gameObject.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(rect.sizeDelta.x, height);

        Utility.SetActive(gameObject, true);
    }
}
