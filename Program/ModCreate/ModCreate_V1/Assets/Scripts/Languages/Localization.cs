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
public class LocalizationKey
{
    public LocalizationKey(string key)
    {
        _key = key.Replace('/', '.');
        _lastKey = _key;

        string[] names = _key.Split('.');
        _name = names[names.Length - 1];
    }

#if UNITY_EDITOR
    [ReadOnly]
#endif
    [TextArea(2, 5)]
    public string _key;

    [TextArea(2, 5)]
    public string _name;

    private string _lastKey;

    public string GetKey()
    {
        int start = _key.LastIndexOf('.');
        if (start >= 0)
        {
            string key = _key.Substring(0, _key.LastIndexOf('.') + 1);
            key += _name;
            _key = key.ToUpper();
            return _key;
        }

        return _name;
    }

#if UNITY_EDITOR
    [Button(ButtonSizes.Large), HorizontalGroup("row1")]
    private void Save()
    {
        string newKey = GetKey();
        bool change = newKey != _lastKey;

        //if(change)
        //{
        //    UnityEditor.EditorUtility.DisplayDialog("Warning", "Cannot delete or modify dir while mod window opening", "ok");

        //    change = false;

        //    string[] names = _lastKey.Split('.');
        //    _name = names[names.Length - 1];
        //}

        if (change)
        {
            if (UnityEditor.EditorUtility.DisplayDialog("Key Changed", "Are U Sure To Replace All The Modified Key?", "Apply", "Cancel"))
            {
                LocalizationWindow._window.ReplaceContentKey(_lastKey, newKey);
                _lastKey = newKey;
            }
            else
            {
                string[] names = _lastKey.Split('.');
                _name = names[names.Length - 1];
            }
        }

        LocalizationWindow._window.Save();
        LocalizationWindow._window.JumpToTarget(_key);

        if(change)
        {
            UnityEditor.AssetDatabase.SaveAssets();
            UnityEditor.AssetDatabase.Refresh();
        }
    }
#endif
}

[Serializable]
public class Localization
{
    public Localization(string key, string value)
    {
        _key = key;
        _lastKey = _key;
        _value = value;

        string[] names = _key.Split('.');
        _name = names[names.Length - 1];
    }
#if UNITY_EDITOR
    [ReadOnly]
#endif
    [TextArea(2, 5)]
    public string _key;

    [TextArea(2, 5)]
    public string _name;

    private string _lastKey;

    [TextArea(10, 20)]
    public string _value;

    public string GetKey()
    {
        int start = _key.LastIndexOf('.');
        if (start >= 0)
        {
            string key = _key.Substring(0, _key.LastIndexOf('.') + 1);
            key += _name;
            _key = key.ToUpper();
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
        string newKey = GetKey();
        bool change = newKey != _lastKey;

        //if (change)
        //{
        //    UnityEditor.EditorUtility.DisplayDialog("Warning", "Cannot delete or modify dir while mod window opening", "ok");

        //    change = false;

        //    string[] names = _lastKey.Split('.');
        //    _name = names[names.Length - 1];
        //}

        if (change)
        {
            if (UnityEditor.EditorUtility.DisplayDialog("Dir Changed", "Are you sure to replace all the modified dir? (Only current dir's change will be applied. PLEASE change dir and save it ONE BY ONE!)", "Apply", "Cancel"))
            {
                LocalizationWindow._window.ReplaceContentKey(_lastKey, newKey);
                _lastKey = newKey;
            }
            else
            {
                string[] names = _lastKey.Split('.');
                _name = names[names.Length - 1];
            }
        }

        LocalizationWindow._window.Save();
        LocalizationWindow._window.JumpToTarget(_key);

        if (change)
        {
            UnityEditor.AssetDatabase.SaveAssets();
            UnityEditor.AssetDatabase.Refresh();
        }
    }
#endif
}