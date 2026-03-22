using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
#endif

[Serializable]
public class LocalizationKey : ScriptableObject
{
    public LocalizationKey(string key)
    {
        _key = key.Replace('/','.');

        string[] names = _key.Split('.');
        _name = names[names.Length - 1];
    }

    [ReadOnly]
    [TextArea(2, 5)]
    public string _key;

    [TextArea(2, 5)]
    public string _name;

    public string GetKey()
    {
        int start = _key.LastIndexOf('.');
        if (start >= 0)
        {
            string key = _key.Substring(0, _key.LastIndexOf('.') + 1);
            key += _name;
            _key = key;
            return _key;
        }

        return _name;
    }

#if UNITY_EDITOR
    [Button(ButtonSizes.Large), HorizontalGroup("row1")]
    private void Save()
    {
        LocalizationWindow._window.Save();
    }
#endif
}

[Serializable]
public class Localization : ScriptableObject
{
    public Localization(string key,string value)
    {
        _key = key;
        _value = value;

        string[] names = _key.Split('.');
        _name = names[names.Length - 1];
    }

    [ReadOnly]
    [TextArea(2, 5)]
    public string _key;

    [TextArea(2, 5)]
    public string _name;

    [TextArea(10, 20)]
    public string _value; 

    public string GetKey()
    {
        int start = _key.LastIndexOf('.');
        if(start>=0)
        {
            string key = _key.Substring(0, _key.LastIndexOf('.') + 1);
            key += _name;
            _key = key;
            return _key;
        }

        return _name;
    }

    public string GetPath()
    {
        return GetKey().Replace('.', '/');
    }

#if UNITY_EDITOR
    [Button(ButtonSizes.Large), HorizontalGroup("row1")]
    private void Save()
    {
        LocalizationWindow._window.Save();
    }
#endif
}