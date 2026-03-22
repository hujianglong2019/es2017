using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using XL.Game.Language;

 
public class TextScript_TextMeshProUGUI : MonoBehaviour
{
    private int _currentLanguage;
    private TMPro.TextMeshProUGUI _textControl;
    private TMPro.TextMeshProUGUI TextControl
    {
        get
        {
            if (_textControl == null)
                _textControl = GetComponent<TMPro.TextMeshProUGUI>();
            return _textControl;
        }
    }

#if UNITY_EDITOR
    [SelectLocalization]
#endif
    public string _textKey;
 
    void Start()
    {
        _currentLanguage = Language.Instance.CurrentLanguage;
        //为了确保有些在start前，执行了showtext
        if (_textKey=="")
            _textKey = TextControl.text;
        TextControl.text = Language.Instance.GetText(_textKey);
    }

    void Update()
    {

        int language = Language.Instance._languageIndex;
        if(language!= _currentLanguage)
        {
            _currentLanguage = language;
            ShowText(_textKey);
        }
    }

    public void ShowText(string key)
    {
        _textKey = key;
        TextControl.text = Language.Instance.GetText(_textKey);
    }

}
