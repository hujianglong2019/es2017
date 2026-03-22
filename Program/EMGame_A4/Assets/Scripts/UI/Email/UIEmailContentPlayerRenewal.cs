using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentPlayerRenewal : UIEmailContentItem
{
    public Text _text;
    public UIScrollViewLayoutGroup _scroll;
    private List<int> _result;

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);
        _result = _data.data as List<int>;
        _scroll.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnScrollUpdate),_result.Count);
        _text.text = Language.Instance.GetText(_data.content);
    }

    bool OnScrollUpdate(int index, GameObject item)
    {
        if (index >= _result.Count)
            return false;

        item.GetComponent<UIEmailContentPlayerRenewalItem>().Show(_result[index]);
        return true;
    }
}
