using UnityEngine;
using System.Collections.Generic;

public class UITeamTacticsDevelopResearchFps : MonoBehaviour
{
    public UIContentResize _content;
    public List<UITeamTacticsDevelopResearchFpsItem> _items;
    public float _itemGap;
	
    public void Show()
    {
        _content.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

        foreach (var item in _items)
        {
            Utility.SetActive(item.gameObject, false);
        }

        foreach (var item in GameManager.Instance._game._researchManager.researches)
        {
            GetItem().Show(item);
        }

        GetItem().Show(null); //New Add

        _content.Init();
    }

    public void OpenResearch()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.FPSMapSkillResearch, UIManager.CanvasType.normal);
    }

    public void OpenResearchMapKnowledge()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.FPSMapKnowledgeResearch, UIManager.CanvasType.normal);
    }

    UITeamTacticsDevelopResearchFpsItem GetItem()
    {
        foreach (var item in _items)
        {
            if (!item.gameObject.activeSelf)
                return item;
        }

        RectTransform template = _items[0].GetComponent<RectTransform>();
        UITeamTacticsDevelopResearchFpsItem newItem = Instantiate(_items[0]);
        newItem.transform.SetParent(template.parent);
        newItem.transform.localScale = Vector3.one;
        newItem.transform.localPosition = Vector3.zero;
        newItem.GetComponent<RectTransform>().anchoredPosition = template.anchoredPosition - new Vector2(0, (template.sizeDelta.y + _itemGap) * _items.Count);
        _items.Add(newItem);
        return newItem;
    }
}
