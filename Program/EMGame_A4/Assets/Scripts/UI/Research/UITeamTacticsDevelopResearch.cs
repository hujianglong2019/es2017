using UnityEngine;
using System.Collections.Generic;

public class UITeamTacticsDevelopResearch : MonoBehaviour
{
    public List<UITeamTacticsDevelopResearchItem> _items;
    public float _itemGap;
	
    public void Show()
    {
        foreach (var item in _items)
        {
            Utility.SetActive(item.gameObject, false);
        }

        foreach (var item in GameManager.Instance._game._researchManager.researchesNew)
        {
            GetItem().Show(item);
        }

        GetItem().Show(null); //New Add
    }

    public void OpenResearch()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.HeroSkillResearch, UIManager.CanvasType.normal);
    }

    public void OpenUnderstanding()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.HeroUnderstandResearch, UIManager.CanvasType.normal);
    }

    UITeamTacticsDevelopResearchItem GetItem()
    {
        foreach (var item in _items)
        {
            if (!item.gameObject.activeSelf)
                return item;
        }

        RectTransform template = _items[0].GetComponent<RectTransform>();
        UITeamTacticsDevelopResearchItem newItem = Instantiate(_items[0]);
        newItem.transform.SetParent(template.parent);
        newItem.transform.localScale = Vector3.one;
        newItem.transform.localPosition = Vector3.zero;
        newItem.GetComponent<RectTransform>().anchoredPosition = template.anchoredPosition - new Vector2(0, (template.sizeDelta.y + _itemGap) * _items.Count);
        _items.Add(newItem);
        return newItem;
    }
}
