using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities;
using Sirenix.Utilities.Editor;
#endif

public class UIMapSite : MonoBehaviour
{
#if UNITY_EDITOR
    [SelectScene]
    [OnValueChanged("ChangeScene")]
#endif
    public uint _sceneID;

    protected TextMesh _text;

    void ChangeScene()
    {
        if (null == _text)
            _text = GetComponentInChildren<TextMesh>();

#if UNITY_EDITOR
    CfgCareerScene cfg = ModCfgManager.GetCfgScene(_sceneID);
        if (null == cfg)
            _text.text = "Null";
        else
            _text.text = LocalizationWindow.GetString(cfg._name);
#endif
    }
}
