using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
#endif

[CreateAssetMenu(fileName = "Team.asset", menuName = "Config/Create Team")]
[Serializable]
public class CfgCareerTeam : ScriptableObject
{
#if UNITY_EDITOR
    [LabelText("ID 不可重复")]
#endif
    public uint ID;

#if UNITY_EDITOR
    [LabelText("战队名")]
    [SelectLocalization]
#endif
    public string _name;

#if UNITY_EDITOR
    [LabelText("战胜后获得的称号")]
    [SelectLocalization]
#endif
    public string _title;

#if UNITY_EDITOR
    [LabelText("战队LOGO")]
    [PreviewField(64, Sirenix.OdinInspector.ObjectFieldAlignment.Left)]
#endif
    public Sprite _imageIcon;

#if UNITY_EDITOR
    [LabelText("战队队员")]
    [ListDrawerSettings(HideAddButton = true, DraggableItems = false, ShowPaging = false, ShowItemCount = true, Expanded = true, IsReadOnly = true)]
#endif
    public CfgCareerRole[] _members = new CfgCareerRole[5];

#if UNITY_EDITOR
    [LabelText("首胜奖励（练习赛对手有效）")]
#endif
    public List<CfgCareerItem> _rewards;

    public CfgCareerTeam Clone()
    {
        return (CfgCareerTeam)this.MemberwiseClone();
    }
}
