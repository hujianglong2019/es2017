using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using XL.Game.Language;
 

public static class TextExtends
{
    public static void ShowText(this Text uiText,string str)
    {
        TextScript at = uiText.GetComponent<TextScript>();
        if (at != null)
            at.ShowText(str);
        else uiText.text = str;
    }

    public static void ShowTextMesh(this TMPro.TextMeshProUGUI uiText, string str)
    {
        TextScript_TextMeshProUGUI at = uiText.GetComponent<TextScript_TextMeshProUGUI>();
        if (at != null)
            at.ShowText(str);
        else uiText.text = str;
    }
}

 
