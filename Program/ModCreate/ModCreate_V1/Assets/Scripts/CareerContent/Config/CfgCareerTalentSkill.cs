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
public class CfgCareerTalentSkill
{
    public EMMobaSkillType  _type = EMMobaSkillType.Dart;

    public CfgCareerTalent _talnet;

    public CfgCareerTalentSkill(CfgCareerTalent talnet)
    {
        _talnet = talnet;

        if(_talnet!=null)
        {
            if (_talnet._effects[0]._type == CfgCareerTalent.TalentEffectType.SkillAttack_Dart_AD)
                _type = EMMobaSkillType.Dart;
            else if (_talnet._effects[0]._type == CfgCareerTalent.TalentEffectType.SkillAttack_Dart_AP)
                _type = EMMobaSkillType.Dart;
            else if (_talnet._effects[0]._type == CfgCareerTalent.TalentEffectType.SkillAttack_MeleeAttack_AD)
                _type = EMMobaSkillType.MeleeAttack;
            else if (_talnet._effects[0]._type == CfgCareerTalent.TalentEffectType.SkillAttack_MeleeAttack_AP)
                _type = EMMobaSkillType.MeleeAttack;
            else if (_talnet._effects[0]._type == CfgCareerTalent.TalentEffectType.SkillAttack_RemotePoke_AD)
                _type = EMMobaSkillType.RemotePoke;
            else if (_talnet._effects[0]._type == CfgCareerTalent.TalentEffectType.SkillAttack_RemotePoke_AP)
                _type = EMMobaSkillType.RemotePoke;
            else if (_talnet._effects[0]._type == CfgCareerTalent.TalentEffectType.SkillAttack_Protect_AD)
                _type = EMMobaSkillType.Protect;
            else if (_talnet._effects[0]._type == CfgCareerTalent.TalentEffectType.SkillAttack_Protect_AP)
                _type = EMMobaSkillType.Protect;
            else
                _type = EMMobaSkillType.Common;
        }
    }

    //#if UNITY_EDITOR
    //    int DrawSkill(int value, GUIContent label)
    //    {
    //        SirenixEditorGUI.BeginIndentedHorizontal();

    //        var hideLabel = label == null;
    //        if (hideLabel == false)
    //        {
    //            GUILayout.Label(label, GUILayoutOptions.Width(EditorGUIUtility.labelWidth - 4).ExpandWidth(false));
    //        }
    //        else
    //        {
    //            GUILayout.Space(5);
    //        }

    //        List<int> indexs = new List<int>() { 101, 102, 103, 104, 201, 202, 203, 204, 205, 301, 302, 303, 304, 401, 402, 403, 404};
    //        List<string> names = new List<string>() { "突进·重击", "突进·致命打击", "突进·猛袭", "突进·凶猛", "远程消耗·乱箭", "远程消耗·齐发", "远程消耗·精准射击", "远程消耗·致命射击", "远程消耗·冷箭",
    //            "近身·迎面痛击", "近身·重袭", "近身·蛮横", "近身·恶霸", "支援·默默支持","支援·攻击专注","支援·团队输出","支援·团队屏障" };

    //        int index = 0;
    //        for(int i = 0; i < indexs.Count; i ++)
    //        {
    //            if(indexs[i] == value)
    //            {
    //                index = i;
    //                break;
    //            }
    //        }

    //        index = EditorGUILayout.Popup(index, names.ToArray());

    //        SirenixEditorGUI.EndIndentedHorizontal();

    //        return indexs[index];
    //    }
    //#endif
}
