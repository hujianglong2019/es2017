using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections;
using XL.Game.Language;

public class UISaveGamesItem : UIScrollView2Item
{
    public Text _filename;
    public TextScript _typeName;

    public void Show(SaveFileInfo saveFile)
    {
        _filename.text = saveFile.GetDisplayName();
        switch(saveFile._saveInfo.type)
        {
            case SaveType.Normal:
                _typeName.ShowText("");
                break;
            case SaveType.Quick:
                _typeName.ShowText("STRINGS.UI.SAVELOAD.QUICKSAVE");
                break;
            case SaveType.Auto:
                _typeName.ShowText("STRINGS.UI.SAVELOAD.AUTOSAVE");
                break;
        }
    }
}
