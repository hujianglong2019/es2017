using UnityEngine;
using ParadoxNotion.Design;
using NodeCanvas.Framework;
using NodeCanvas.DialogueTrees;

#if UNITY_EDITOR
using UnityEditor;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using NodeCanvas.Editor;
#endif

namespace NodeCanvas.Tasks.Actions
{

    public enum ConditionType
    {
        Game,
        NPC,
        Creature,
    }

    [Category("Game")]
    [Name("Condition Check")]
    [Icon("Dialogue")]
    public class CustomCondition : ConditionTask
    {

        protected override string info
        {
            get
            {
                if(null != _gameRequirement)
                {
                    //return (_gameRequirementSatisfy ? "" : "<color=red>NOT</color> ") + GetRequirementDecs(_gameRequirement);
                    return GetRequirementDecs(_gameRequirement);
                }
                return "<color=red>NULL Check</color>";
            }
        }

        public CfgCareerCondition _gameRequirement;

        string GetRequirementDecs(CfgCareerCondition requirement)
        {
            string result = requirement._type.ToString();
#if UNITY_EDITOR
            switch(requirement._type)
            {
                case CareerConditionType.RelationLevel:
                    CfgCareerNPC cfgNpc = ModCfgManager.GetCfgNPC(requirement._relationNPC);
                    if(null != cfgNpc)
                        result = "与 " + LocalizationWindow.GetString(cfgNpc._roleData._name) + " 好感等级达到 " + requirement._quantity;
                    else
                        result = "与 <color=red>Null</color> 好感等级达到 " + requirement._quantity;
                    break;

                case CareerConditionType.QuestionCheck:
                    result = "问题" + requirement._indexQuestion.ToString() + "回答正确";
                    if(requirement._quantity==0)
                        result = "问题" + requirement._indexQuestion.ToString() + "回答错误";
                    break;

                case CareerConditionType.QuestionResult:
                    result = "问答成绩：" + requirement._quantity.ToString() + "个回答正确"; ;
                    break;

                case CareerConditionType.RelationValue:
                    CfgCareerNPC cfgValueNpc = ModCfgManager.GetCfgNPC(requirement._relationValueNPC);
                    if (null != cfgValueNpc)
                        result = "与 " + LocalizationWindow.GetString(cfgValueNpc._roleData._name) + " 好感度达到 " + requirement._quantity;
                    else
                        result = "与 <color=red>Null</color> 好感度达到 " + requirement._quantity;
                    break;
                case CareerConditionType.HaveNpc:
                    CfgCareerNPC haveNPC = ModCfgManager.GetCfgNPC(requirement._requiredNpcID);
                    if (null != haveNPC)
                        result = LocalizationWindow.GetString(haveNPC._roleData._name) + " 存在 ";
                    else
                        result = "<color=red>" + requirement._requiredNpcID.ToString()+"</color> 不存在 ";
                    break;
                case CareerConditionType.TimeRequire:
                    result = "要求时段为 ";
                    for(int i = 0; i <  requirement._requiredTime.Count; i ++)
                    {
                        result += requirement._requiredTime[i].ToString();
                        if (i != requirement._requiredTime.Count - 1)
                            result += "/";
                    }
                    break;
                case CareerConditionType.DateRequire:
                    result = "要求日期达到 " + requirement._requiredDate.ToDateTime().ToShortDateString();
                    break;
                case CareerConditionType.WeedDayRequire:
                    result = "要求" + requirement._requiredWeekday.ToString();
                    break;
                case CareerConditionType.InDayIndex:
                    result = "要求在第几天" + requirement._requiredInDayIndex.ToString();
                    break;
                case CareerConditionType.CharacterAbilityLevel:
                    result = "品格: " + requirement._characterAbilityLevel.ToString() + " 等级到达 " + requirement._quantity;
                    break;
                case CareerConditionType.CharacterAbilityValue:
                    result = "品格: " + requirement._characterAbilityValue.ToString() + " 数值到达 " + requirement._quantity;
                    break;
                case CareerConditionType.GameLevel:
                    result = "比赛能力等级到达 " + requirement._quantity;
                    break;
                case CareerConditionType.GameAbility:
                    result = "比赛: " + requirement._gameAbility.ToString() + " 数值到达 " + requirement._quantity;
                    break;
                case CareerConditionType.Item:
                    if(null != requirement._item)
                        result = "物品: " + LocalizationWindow.GetString(requirement._item._name) + " 数量达到 " + requirement._quantity;
                    else
                        result = "物品: <color=red>NULL</color> 数量达到 " + requirement._quantity;
                    break;
                case CareerConditionType.HaveTrainPlan:
                    if(null != requirement._trainPlan)
                    {
                        result = "拥有 " + LocalizationWindow.GetString(requirement._trainPlan._name) + " 训练计划";
                    }
                    else
                    {
                        result = "拥有 <color=red>NULL</color> 训练计划 ";
                    }
                    break;
                case CareerConditionType.SkillCheck:
                    if(null != requirement._skillCheck)
                    {
                        string[] skillParams = new string[]
                        {
                            requirement._quantity.ToString(),
                            requirement._skillCheck._level.ToString(),
                            requirement._skillCheck._allType ? "任何":requirement._skillCheck._character.ToString(),
                            requirement._skillCheck._common ? "通用" : "专用"
                        };
                        result = string.Format("检查player有没有{0:S}个{1:S}等级的{2:S}英雄{3:S}技巧", skillParams);
                    }
                    else
                    {
                        result = "检查 <color=red>NULL</color> 技巧";
                    }
                    break;
            }
#endif
            return result;
        }

        protected override bool OnCheck()
        {
            return !invert;
        }

        ////////////////////////////////////////
        ///////////GUI AND EDITOR STUFF/////////
        ////////////////////////////////////////
#if UNITY_EDITOR

        protected override void OnTaskInspectorGUI()
        {
            UnityEditor.EditorGUILayout.BeginHorizontal();
            UnityEditor.EditorGUILayout.PrefixLabel((null == _gameRequirement ? "Null" : GetRequirementDecs(_gameRequirement)));
            GUILayout.Space(4);
            if (Sirenix.Utilities.Editor.SirenixEditorGUI.IconButton(Sirenix.Utilities.Editor.EditorIcons.SettingsCog))
            {
                CfgRequirementWindow window = CfgRequirementWindow.OpenInEditor();
                if (_gameRequirement == null)
                    _gameRequirement = new CfgCareerCondition();
                window.Requirement = _gameRequirement;
            }
            UnityEditor.EditorGUILayout.EndHorizontal();
        }
#endif
    }
}

#if UNITY_EDITOR
public class CfgRequirementWindow : OdinEditorWindow
{
    public static CfgRequirementWindow OpenInEditor()
    {
        CfgRequirementWindow window = OdinEditorWindow.GetWindow<CfgRequirementWindow>();
        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);
        return window;
    }

    [SerializeField]
    private CfgCareerCondition _Requirement;

    public CfgCareerCondition Requirement
    {
        set { this._Requirement = value; }
        get { return this._Requirement; }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
}
#endif