using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LanguageTextComponent : MonoBehaviour
{
#if UNITY_EDITOR
    [SelectLocalization]
#endif
    public string _languageKey;
	
    void OnEnable()
    {
        Text text = GetComponent<Text>();
        if (null != text && LanguageManager.Exist)
            text.text = LanguageManager.Instance.GetText(_languageKey);
    }

    public void ShowText(string key)
    {
        _languageKey = key;
        OnEnable();
    }
}