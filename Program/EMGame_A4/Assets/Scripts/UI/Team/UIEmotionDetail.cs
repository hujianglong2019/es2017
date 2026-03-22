using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UIEmotionDetail : UIAnchoredPanel
{
    public Image _emotionIcon;
    public Text _emotionText;
    public List<UITeamMemberEmotionItem> _emotionItems;

    public void Show(EMTeamMember member, RectTransform target, Sprite icon, string text)
    {
        if (null == _self)
            _self = GetComponent<RectTransform>();

        _target = target;

        _emotionIcon.sprite = icon;
        _emotionText.ShowText(text);

        foreach (var item in _emotionItems)
        {
            item.gameObject.SetActive(false);
        }

        int count = member._eventEmotion.Count;
        int discountNum = 0;
        foreach (var item in member._eventEmotion)
        {
            if (item.state == EventEmotionState.Angry || (item.state == EventEmotionState.Discontent && !item.waitAndSee))
                discountNum++;
        }
       
        count += member.AllEmotions.Count;

        if (_emotionItems.Count < count)
        {
            for (int i = _emotionItems.Count; i < count; i++)
            {
                UITeamMemberEmotionItem item = Instantiate(_emotionItems[0]);
                RectTransform rect = item.GetComponent<RectTransform>();
                rect.SetParent(_emotionItems[0].transform.parent);
                rect.transform.localScale = Vector3.one;
                rect.transform.localPosition = Vector3.zero;
                _emotionItems.Add(item);
            }
        }

        for (int i = 0; i < count; i++)
        {
            _emotionItems[i].Show(member, i, discountNum > 0);
        }
    }
}
