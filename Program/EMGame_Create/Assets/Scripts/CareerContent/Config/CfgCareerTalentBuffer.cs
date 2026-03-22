using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities;
using Sirenix.Utilities.Editor;
#endif

[Serializable]
public class CfgCareerTalentBuffer
{
    public CfgCareerTalent.TalentEffectType _type;

#if UNITY_EDITOR
    [SelectLocalization]
#endif
    public string _name;

#if UNITY_EDITOR
    [PreviewField(64, Sirenix.OdinInspector.ObjectFieldAlignment.Left)]
#endif
    public Sprite _imageIcon;
}
