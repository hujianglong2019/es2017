using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;

public class UIEmailContentItemText : UIEmailContentItem
{
    public Text _describe;

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);
        ShowContentCustom();
    }

    public virtual void ShowContentCustom()
    {
        _describe.text = Language.Instance.GetText(_data.content);
    }
}
