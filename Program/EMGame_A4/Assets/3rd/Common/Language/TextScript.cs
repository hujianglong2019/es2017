using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using XL.Game.Language;

 
public class TextScript: MonoBehaviour
{
    //public float width;
    //public float height;
    //public int visible;
    //public int length;
    private UIHintCustom _hint;

    private int _currentLanguage;
    private Text _textControl;
    private Text TextControl
    {
        get
        {
            if (_textControl == null)
                _textControl = GetComponent<Text>();
            return _textControl;
        }
    }

#if UNITY_EDITOR
    [SelectLocalization]
#endif
    public string _textKey;

    private string _lastTextKey;

    public bool _hasGeneratedHint;
    void Start()
    {
        _currentLanguage = Language.Instance.CurrentLanguage;
        _lastTextKey = "";
        _hasGeneratedHint = false;

#if !UNITY_EDITOR
        if (string.IsNullOrEmpty(_textKey))
            _textKey = TextControl.text;
#endif

        if (!string.IsNullOrEmpty(_textKey))
            ShowText(_textKey);
    }

    void Update()
    {
        int language = Language.Instance._languageIndex;
        if(language!= _currentLanguage)
        {
            _currentLanguage = language;
            // if language changed, need to update hint
            _hasGeneratedHint = false;
            _lastTextKey = "";
            if (!string.IsNullOrEmpty(_textKey))
                ShowText(_textKey);
        }

        if(!_hasGeneratedHint && !string.IsNullOrEmpty(_textKey))
        {
            _hasGeneratedHint = true;
            StopCoroutine("TruncateText");
            StartCoroutine("TruncateText", _textKey);
        }
    }

    public void ShowText(string key)
    {
        // if hint is already generated, return without updating
        if (_lastTextKey == key)
            return;

        _lastTextKey = key;
        _textKey = key;
        TextControl.text = Language.Instance.GetText(_textKey);
    }

    IEnumerator TruncateText(string key)
    {
        yield return new WaitForSeconds(0.1f);

        float width = LayoutUtility.GetPreferredWidth(TextControl.rectTransform);
        float height = LayoutUtility.GetPreferredHeight(TextControl.rectTransform);

        // truncated and needs to display hint
        if (TextControl.rectTransform.rect.width > 0 && TextControl.rectTransform.rect.width < width && TextControl.rectTransform.rect.height > 0 && TextControl.rectTransform.rect.height < height)
        {
            if (_hint == null && GetComponent<UIHintCustom>() == null)
            {
                _hint = gameObject.AddComponent<UIHintCustom>();
            }

            if (_hint != null)
            {
                _hint._content = TextControl.text;
            }

            // add "..." to the end of the string to be truncated
            int visible = TextControl.cachedTextGenerator.characterCountVisible;
            int length = TextControl.text.Length;
            if (visible > 1 && visible - 1 <= TextControl.text.Length)
            {
                TextControl.text = TextControl.text.Substring(0, visible - 1) + "...";
            }

        }
        else if (_hint != null)
        {
            Destroy(_hint);
        }

        yield break;

    } 

    public void ChangeTextAlpha(float alpha)
    {
        Color color = TextControl.color;
        color.a = alpha;
        TextControl.color = color;
    }
}
