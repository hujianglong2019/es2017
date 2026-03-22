using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using NodeCanvas.Editor;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class CfgTalentAttribute : Attribute
{
    public CfgTalentAttribute()
    {
    }
}

[OdinDrawer]
public class CfgTalentAttributeDrawer : OdinAttributeDrawer<CfgTalentAttribute, CfgCareerTalent>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgCareerTalent> entry, CfgTalentAttribute attribute, GUIContent label)
    {

        SirenixEditorGUI.BeginIndentedHorizontal();
        {
            var hideLabel = label == null;
            if (hideLabel == false)
            {
                GUILayout.Label(label, GUILayoutOptions.Width(EditorGUIUtility.labelWidth - 19).ExpandWidth(false));
            }
            else
            {
                GUILayout.Space(5);
            }
            SirenixEditorGUI.BeginIndentedHorizontal();

            if (entry.SmartValue == null)
                return;

            GUILayout.Label(entry.SmartValue.ID.ToString());

            if (string.IsNullOrEmpty(entry.SmartValue._name))
            {
                GUILayout.Label("<color=red>NULL</color>");
            }
            else
            {
                GUILayout.Label(LocalizationWindow.GetString(entry.SmartValue._name));
            }

            SirenixEditorGUI.EndIndentedHorizontal();

            GUILayout.Space(4);

            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                CfgTalentWindow itemWindow = CfgTalentWindow.OpenInEditor();
                if (entry.SmartValue == null)
                    entry.SmartValue = new CfgCareerTalent();
                itemWindow.Talent = entry.SmartValue;
                entry.Values.ForceMarkDirty();
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

public class CfgTalentWindow : OdinEditorWindow
{
    public static CfgTalentWindow OpenInEditor()
    {
        CfgTalentWindow window = OdinEditorWindow.GetWindow<CfgTalentWindow>();
        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);
        return window;
    }

    [SerializeField]
    private CfgCareerTalent _Talent;

    public CfgCareerTalent Talent
    {
        set { this._Talent = value; }
        get { return this._Talent; }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
}

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class CfgTalentSkillEffectAttribute : Attribute
{
    public CfgTalentSkillEffectAttribute()
    {
    }
}

[OdinDrawer]
public class CfgTalentSkillEffectAttributeDrawer : OdinAttributeDrawer<CfgTalentSkillEffectAttribute, CfgCareerTalentSkillEffect>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgCareerTalentSkillEffect> entry, CfgTalentSkillEffectAttribute attribute, GUIContent label)
    {

        SirenixEditorGUI.BeginIndentedHorizontal();
        {
            var hideLabel = label == null;
            if (hideLabel == false)
            {
                GUILayout.Label(label, GUILayoutOptions.Width(EditorGUIUtility.labelWidth - 19).ExpandWidth(false));
            }
            else
            {
                GUILayout.Space(5);
            }
            SirenixEditorGUI.BeginIndentedHorizontal();

            if (entry.SmartValue == null)
                return;

            //if (null == entry.SmartValue._talnet)
            //{
            //    GUILayout.Label("<color=red>NULL</color>");
            //}
            //else
            {
                GUILayout.Label(entry.SmartValue.ID + "_" + LocalizationWindow.GetString(entry.SmartValue._name));
            }

            SirenixEditorGUI.EndIndentedHorizontal();

            GUILayout.Space(4);

            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                CfgTalentSkillEffectWindow itemWindow = CfgTalentSkillEffectWindow.OpenInEditor();
                if (entry.SmartValue == null)
                    entry.SmartValue = new CfgCareerTalentSkillEffect();
                itemWindow.Talent = entry.SmartValue;
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

public class CfgTalentSkillEffectWindow : OdinEditorWindow
{
    public static CfgTalentSkillEffectWindow OpenInEditor()
    {
        CfgTalentSkillEffectWindow window = OdinEditorWindow.GetWindow<CfgTalentSkillEffectWindow>();
        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);
        return window;
    }

    [SerializeField]
    private CfgCareerTalentSkillEffect _Talent;

    public CfgCareerTalentSkillEffect Talent
    {
        set { this._Talent = value; }
        get { return this._Talent; }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
}

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class CfgTalentEffectParamAttribute : Attribute
{
    public CfgTalentEffectParamAttribute()
    {
    }
}

[OdinDrawer]
public class CfgTalentEffectParamAttributeDrawer : OdinAttributeDrawer<CfgTalentEffectParamAttribute, string>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<string> entry, CfgTalentEffectParamAttribute attribute, GUIContent label)
    {
        SirenixEditorGUI.BeginIndentedHorizontal();
        {
            var hideLabel = label == null;
            if (hideLabel == false)
            {
                GUILayout.Label(label, GUILayoutOptions.Width(EditorGUIUtility.labelWidth - 19).ExpandWidth(false));
            }
            else
            {
                GUILayout.Space(5);
            }

            string param = entry.SmartValue;
            if (string.IsNullOrEmpty(param))
            {
                param = EMCombatBuffType.AddDamage.ToString() + "_0.1";
            }

            string[] ps = param.Split('_');

            EMCombatBuffType type = (EMCombatBuffType)Enum.Parse(typeof(EMCombatBuffType), ps[0]);

            EMCombatBuffType newType = (EMCombatBuffType)EditorGUILayout.EnumPopup(type);
            if(newType != type)
            {
                 switch(newType)
                {
                    case EMCombatBuffType.AddDamage:
                    case EMCombatBuffType.AttractDamage:
                    case EMCombatBuffType.AddDamageByTick:
                    case EMCombatBuffType.Protect:
                        ps = new string[2] { newType.ToString(), "0" };
                        break;
                    case EMCombatBuffType.IgnoreAttractToPosition:
                        ps = new string[2] { newType.ToString(), "Adc" };
                        break;
                    case EMCombatBuffType.ProtectPosition:
                    case EMCombatBuffType.AddDamageToPosition:
                        ps = new string[3] { newType.ToString(), "0",  "Adc" };
                        break;
                    default:
                        ps = new string[1] { newType.ToString()};
                        break;
                }

                type = newType;
            }

            List<string> strings = new List<string>();

            switch (type)
            {
                //1 float param
                case EMCombatBuffType.AddDamage:
                case EMCombatBuffType.AttractDamage:
                case EMCombatBuffType.AddDamageByTick:
                case EMCombatBuffType.Protect:
                    strings.Add(EditorGUILayout.FloatField(float.Parse(ps[1])).ToString());
                    break;
                //1 position param
                case EMCombatBuffType.IgnoreAttractToPosition:
                    EMGamePositionMoba position = (EMGamePositionMoba)Enum.Parse(typeof(EMGamePositionMoba), ps[1]);
                    strings.Add(EditorGUILayout.EnumPopup(position).ToString());
                    break;
                //mixed 1 float and 1 position
                case EMCombatBuffType.AddDamageToPosition:
                case EMCombatBuffType.ProtectPosition:
                    strings.Add(EditorGUILayout.FloatField(float.Parse(ps[1])).ToString());
                    EMGamePositionMoba floatPosition = (EMGamePositionMoba)Enum.Parse(typeof(EMGamePositionMoba), ps[2]);
                    strings.Add(EditorGUILayout.EnumPopup(floatPosition).ToString());
                    break;
            }

            string result = type.ToString();
            foreach (var item in strings)
            {
                result += "_" + item;
            }

            entry.SmartValue = result;
            entry.ApplyChanges();
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}


[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class CfgTalentConditionParamAttribute : Attribute
{
    public CfgTalentConditionParamAttribute()
    {
    }
}

[OdinDrawer]
public class CfgTalentConditionParamAttributeDrawer : OdinAttributeDrawer<CfgTalentConditionParamAttribute, string>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<string> entry, CfgTalentConditionParamAttribute attribute, GUIContent label)
    {
        SirenixEditorGUI.BeginIndentedHorizontal();
        {
            var hideLabel = label == null;
            if (hideLabel == false)
            {
                GUILayout.Label(label, GUILayoutOptions.Width(EditorGUIUtility.labelWidth - 19).ExpandWidth(false));
            }
            else
            {
                GUILayout.Space(5);
            }

            string param = entry.SmartValue;
            if (string.IsNullOrEmpty(param))
            {
                param = EMCombatBuffCondition.StressMoreOrEqual.ToString() + "_0";
            }

            string[] ps = param.Split('_');

            EMCombatBuffCondition type = (EMCombatBuffCondition)Enum.Parse(typeof(EMCombatBuffCondition), ps[0]);

            EMCombatBuffCondition newType = (EMCombatBuffCondition)EditorGUILayout.EnumPopup(type);
            if (newType != type)
            {
                switch (newType)
                {
                    case EMCombatBuffCondition.StressMoreOrEqual:
                    case EMCombatBuffCondition.StressLessOrEqual:
                        ps = new string[2] { newType.ToString(), "0" };
                        break;

                    default:
                        ps = new string[1] { newType.ToString() };
                        break;
                }

                type = newType;
            }

            List<string> strings = new List<string>();

            switch(type)
            {
                //single float param
                case EMCombatBuffCondition.StressMoreOrEqual:
                case EMCombatBuffCondition.StressLessOrEqual:
                    strings.Add(EditorGUILayout.FloatField(float.Parse(ps[1])).ToString());
                    break;
            }

            string result = type.ToString();
            foreach (var item in strings)
            {
                result += "_" + item;
            }

            entry.SmartValue = result;
            entry.ApplyChanges();
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}
#endif