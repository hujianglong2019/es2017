using System;
using UnityEngine;
using ParadoxNotion.Design;
using NodeCanvas.Framework;
using NodeCanvas.DialogueTrees;
using System.Collections.Generic;

#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
#endif

namespace NodeCanvas.Tasks.Actions
{

    [Category("Game")]
    [Name("Start Action")]
    [Icon("Dialogue")]
    public class TakeAction : ActionTask
    {
        public CfgCareerAction _effect;

        protected override string info
        {
            get
            {
#if UNITY_EDITOR
                if (null != _effect)
                {
                    if(string.IsNullOrEmpty(_effect._summary))
                        return string.Format("{0} <i>' {1} '</i>", "Start ", _effect._type.ToString());
                    else
                        return string.Format("{0} <i>' {1} '</i>", "Start ", _effect._summary);
                }
#endif
                return "Start an effect";
            }
        }

#if UNITY_EDITOR
        protected override void OnTaskInspectorGUI()
        {
            if (null == _effect)
                _effect = new CfgCareerAction();

            _effect._summary = UnityEditor.EditorGUILayout.TextField("Summary", _effect._summary);
            _effect._type = (CareerActionType)UnityEditor.EditorGUILayout.EnumPopup("Type", _effect._type);

            if(_effect._type == CareerActionType.GetItem)
            {
                _effect._showDialog = EditorGUILayout.Toggle("Show Dialog", _effect._showDialog);
            }
            else if(_effect._type == CareerActionType.NPCGetItem)
            {
                _effect._showNPCDialog = EditorGUILayout.Toggle("Show Dialog", _effect._showNPCDialog);
            }
            else if (_effect._type == CareerActionType.TeamGetItem)
            {
                _effect._showTeamDialog = EditorGUILayout.Toggle("Show Dialog", _effect._showTeamDialog);
            }

            switch (_effect._type)
            {
                case CareerActionType.ChangeScene:
                    UnityEditor.EditorGUILayout.BeginHorizontal();
                    UnityEditor.EditorGUILayout.PrefixLabel("Change scene to ");
                    CfgCareerScene scene = ModCfgManager.GetCfgScene(_effect._scene);
                    if (null == scene)
                        GUILayout.Label("Null");
                    else
                        GUILayout.Label(LocalizationWindow.GetString(scene._name));
                    GUILayout.Space(4);
                    if (Sirenix.Utilities.Editor.SirenixEditorGUI.IconButton(Sirenix.Utilities.Editor.EditorIcons.SettingsCog))
                    {
                        ModSceneSelectWindow itemWindow = ModSceneSelectWindow.OpenWindow((id) =>
                        {
                            _effect._scene = id;
                        });
                    }
                    UnityEditor.EditorGUILayout.EndHorizontal();
                    _effect._sceneEffect = EditorGUILayout.Toggle("Show Effect", _effect._sceneEffect);
                    break;

                case CareerActionType.StartQuestion:
                    _effect._indexQuestion = EditorGUILayout.IntField("Index Question(1-3)", _effect._indexQuestion);
                    break;

                case CareerActionType.OpenMap:
                    UnityEditor.EditorGUILayout.BeginHorizontal();
                    UnityEditor.EditorGUILayout.PrefixLabel("OpenMap to scene ");
                    CfgCareerScene Openscene = ModCfgManager.GetCfgScene(_effect._openSceneID);
                    if (null == Openscene)
                        GUILayout.Label("Null");
                    else
                        GUILayout.Label(LocalizationWindow.GetString(Openscene._name));
                    GUILayout.Space(4);
                    if (Sirenix.Utilities.Editor.SirenixEditorGUI.IconButton(Sirenix.Utilities.Editor.EditorIcons.SettingsCog))
                    {
                        ModSceneSelectWindow itemWindow = ModSceneSelectWindow.OpenWindow((id) =>
                        {
                            _effect._openSceneID = id;
                        });
                    }
                    UnityEditor.EditorGUILayout.EndHorizontal();
                    break;

                case CareerActionType.StartDialog:
                    _effect._dialog = (NodeCanvas.DialogueTrees.DialogueTree)EditorGUILayout.ObjectField("Start Dialog", _effect._dialog, typeof(NodeCanvas.DialogueTrees.DialogueTree), false);
                    break;

                case CareerActionType.OpenUIPhone:

                    UnityEditor.EditorGUILayout.BeginHorizontal();
                    UnityEditor.EditorGUILayout.PrefixLabel("Phone NPC ID");
                    CfgCareerNPC Phonenpc = ModCfgManager.GetCfgNPC(_effect._phoneNpcID);
                    if (null == Phonenpc)
                        GUILayout.Label("Null");
                    else
                        GUILayout.Label(LocalizationWindow.GetString(Phonenpc._roleData._name));
                    GUILayout.Space(4);
                    if (Sirenix.Utilities.Editor.SirenixEditorGUI.IconButton(Sirenix.Utilities.Editor.EditorIcons.SettingsCog))
                    {
                        SelectNPCWindow itemWindow = SelectNPCWindow.OpenWindow((id) =>
                        {
                            _effect._phoneNpcID = id;
                        });
                    }
                    UnityEditor.EditorGUILayout.EndHorizontal();

                    _effect._phoneDialog = (NodeCanvas.DialogueTrees.DialogueTree)EditorGUILayout.ObjectField("Say Dialog", _effect._phoneDialog, typeof(NodeCanvas.DialogueTrees.DialogueTree), false);

                    break;

                case CareerActionType.NPCGetItem:
                    if (null == _effect._npcItem)
                        _effect._npcItem = new CfgCareerItem();

                    UnityEditor.EditorGUILayout.BeginHorizontal();
                    UnityEditor.EditorGUILayout.PrefixLabel("Target NPC ");
                    CfgCareerNPC npc = ModCfgManager.GetCfgNPC(_effect._npcGetItem);
                    if (null == npc)
                        GUILayout.Label("Null");
                    else
                        GUILayout.Label(LocalizationWindow.GetString(npc._roleData._name));
                    GUILayout.Space(4);
                    if (Sirenix.Utilities.Editor.SirenixEditorGUI.IconButton(Sirenix.Utilities.Editor.EditorIcons.SettingsCog))
                    {
                        SelectNPCWindow itemWindow = SelectNPCWindow.OpenWindow((id) =>
                        {
                            _effect._npcGetItem = id;
                        });
                    }
                    UnityEditor.EditorGUILayout.EndHorizontal();

                    UnityEditor.EditorGUILayout.BeginHorizontal();
                    UnityEditor.EditorGUILayout.PrefixLabel("NPC get item ");
                    GUILayout.Space(4);
                    if (Sirenix.Utilities.Editor.SirenixEditorGUI.IconButton(Sirenix.Utilities.Editor.EditorIcons.SettingsCog))
                    {
                        CfgActionGetItemWindow itemWindow = CfgActionGetItemWindow.OpenInEditor("Get Item Action");
                        itemWindow.Item = _effect._npcItem;
                    }
                    UnityEditor.EditorGUILayout.EndHorizontal();
                    break;
                case CareerActionType.TeamGetItem:
                    if (null == _effect._teamItem)
                        _effect._teamItem = new CfgCareerItem();

                    UnityEditor.EditorGUILayout.BeginHorizontal();
                    UnityEditor.EditorGUILayout.PrefixLabel("Team get item ");
                    GUILayout.Space(4);
                    if (Sirenix.Utilities.Editor.SirenixEditorGUI.IconButton(Sirenix.Utilities.Editor.EditorIcons.SettingsCog))
                    {
                        CfgActionGetItemWindow itemWindow = CfgActionGetItemWindow.OpenInEditor("Get Item Action");
                        itemWindow.Item = _effect._teamItem;
                    }
                    UnityEditor.EditorGUILayout.EndHorizontal();
                    break;
                case CareerActionType.GetItem:
                    if (null == _effect._item)
                        _effect._item = new CfgCareerItem();

                    _effect._item._type = (CareerItemType)UnityEditor.EditorGUILayout.EnumPopup("Item Type", _effect._item._type);
                    switch (_effect._item._type)
                    {
                        case CareerItemType.Relation:
                            UnityEditor.EditorGUILayout.BeginHorizontal();
                            UnityEditor.EditorGUILayout.PrefixLabel("Target NPC ");
                            CfgCareerNPC npcGEtItem = ModCfgManager.GetCfgNPC(_effect._item._npc);
                            if (null == npcGEtItem)
                                GUILayout.Label("Null");
                            else
                                GUILayout.Label(LocalizationWindow.GetString(npcGEtItem._roleData._name));
                            GUILayout.Space(4);
                            if (Sirenix.Utilities.Editor.SirenixEditorGUI.IconButton(Sirenix.Utilities.Editor.EditorIcons.SettingsCog))
                            {
                                SelectNPCWindow itemWindow = SelectNPCWindow.OpenWindow((id) =>
                                {
                                    _effect._item._npc = id;
                                });
                            }
                            UnityEditor.EditorGUILayout.EndHorizontal();

                            _effect._item._relationEffect = (CareerItemRelationEffect)EditorGUILayout.EnumPopup("Effect", _effect._item._relationEffect);

                            break;
                        case CareerItemType.RelationLevel:
                            UnityEditor.EditorGUILayout.BeginHorizontal();
                            UnityEditor.EditorGUILayout.PrefixLabel("Target NPC ");
                            CfgCareerNPC npcRelationLevel = ModCfgManager.GetCfgNPC(_effect._item._npcRelationLevel);
                            if (null == npcRelationLevel)
                                GUILayout.Label("Null");
                            else
                                GUILayout.Label(LocalizationWindow.GetString(npcRelationLevel._roleData._name));
                            GUILayout.Space(4);
                            if (Sirenix.Utilities.Editor.SirenixEditorGUI.IconButton(Sirenix.Utilities.Editor.EditorIcons.SettingsCog))
                            {
                                SelectNPCWindow itemWindow = SelectNPCWindow.OpenWindow((id) =>
                                {
                                    _effect._item._npcRelationLevel = id;
                                });
                            }
                            UnityEditor.EditorGUILayout.EndHorizontal();

                            break;
                        case CareerItemType.Item:
                            EditorGUILayout.BeginHorizontal();
                            UnityEditor.EditorGUILayout.PrefixLabel("Item ");

                            CfgCareerGoods goods = ModCfgManager.GetCfgGoods(_effect._item._item);
                            if (null == goods)
                                GUILayout.Label("Null");
                            else
                                GUILayout.Label(LocalizationWindow.GetString(goods._name));

                            if (Sirenix.Utilities.Editor.SirenixEditorGUI.IconButton(Sirenix.Utilities.Editor.EditorIcons.SettingsCog))
                            {
                                ModGoodsSelectWindow itemWindow = ModGoodsSelectWindow.OpenWindow((id) =>
                                {
                                    _effect._item._item = id;
                                });
                            }
                            
                            EditorGUILayout.EndHorizontal();
                            break;
                        case CareerItemType.Skill:
                            if (null == _effect._item._skill)
                                _effect._item._skill = new CfgCareerRoleHeroSkill();

                            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
                            {
                                CfgSkillWindow itemWindow = CfgSkillWindow.OpenInEditor();
                                itemWindow.Skill = _effect._item._skill;
                            }
                            break;
                        case CareerItemType.HeroUnderstand:
                            if (null == _effect._item._understand)
                                _effect._item._understand = new CfgCareerRoleHeroUnderstand();

                            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
                            {
                                CfgUnderstandWindow itemWindow = CfgUnderstandWindow.OpenInEditor();
                                itemWindow.Understand = _effect._item._understand;
                            }
                            break;
                        case CareerItemType.Talent:
                            UnityEditor.EditorGUILayout.BeginHorizontal();
                            UnityEditor.EditorGUILayout.PrefixLabel("Talent ");
                            //CfgCareerTalent talent = ModCfgManager.GetCfgTalent(_effect._item._talent);
                            CfgCareerTalent talent = _effect._item._talent;
                            if (null == talent)
                                GUILayout.Label("Null");
                            else
                                GUILayout.Label(LocalizationWindow.GetString(talent._name));
                            //GUILayout.Space(4);
                            //if (Sirenix.Utilities.Editor.SirenixEditorGUI.IconButton(Sirenix.Utilities.Editor.EditorIcons.SettingsCog))
                            //{
                            //    ModTalentSelectWindow itemWindow = ModTalentSelectWindow.OpenWindow((id) =>
                            //    {
                            //        _effect._item._talent = id;
                            //    });
                            //}
                            UnityEditor.EditorGUILayout.EndHorizontal();
                            break;
                        case CareerItemType.Ability_Character:
                            _effect._item._characterAbility = (EMCareerCharacter)EditorGUILayout.EnumPopup("Character", _effect._item._characterAbility);
                            break;
                        case CareerItemType.Ability_Battle:
                            _effect._item._battleAbility = (EMGameAblilityMoba)EditorGUILayout.EnumPopup("Battle", _effect._item._battleAbility);
                            break;
                        case CareerItemType.Buff:
                            if (null == _effect._item._buff)
                                _effect._item._buff = new CfgCareerItemBuff();

                            _effect._item._buff._timeType = (CfgCareerItemBuff.TimeType)EditorGUILayout.EnumPopup("TimeType", _effect._item._buff._timeType);
                            _effect._item._buff._time = EditorGUILayout.IntField("Time", _effect._item._buff._time);
                            _effect._item._buff._type = (CfgCareerItemBuff.Type)EditorGUILayout.EnumPopup("BuffType", _effect._item._buff._type);

                            if(_effect._item._buff._type == CfgCareerItemBuff.Type.AbilityPercent || _effect._item._buff._type == CfgCareerItemBuff.Type.AbilityValue)
                                _effect._item._buff._ability = (EMGameAblilityMoba)EditorGUILayout.EnumPopup("Ability", _effect._item._buff._ability);

                            _effect._item._buff._param = EditorGUILayout.FloatField("Param", _effect._item._buff._param);

                            break;
                        case CareerItemType.PracticeTeam:
                            _effect._item._practiceTeam = (CfgCareerTeam)EditorGUILayout.ObjectField("Team", _effect._item._practiceTeam, typeof(CfgCareerTeam), false);
                            break;
                        case CareerItemType.TrainPlan:
                            _effect._item._trainPlan = (CfgCareerTrainPlan)EditorGUILayout.ObjectField("Team", _effect._item._trainPlan, typeof(CfgCareerTrainPlan), false);
                            break;
                        case CareerItemType.Fans:
                            _effect._item._fansRandom = EditorGUILayout.Toggle("Fans Random", _effect._item._fansRandom);
                            _effect._item._addSNSNotice = EditorGUILayout.Toggle("Add SNS Notice", _effect._item._addSNSNotice);
                            if(_effect._item._addSNSNotice)
                            {
                                UnityEditor.EditorGUILayout.BeginHorizontal();
                                UnityEditor.EditorGUILayout.PrefixLabel("SNS Notice Text");
                                string statementText = LocalizationWindow.GetString(_effect._item._SNSNoticeText);
                                if (string.IsNullOrEmpty(statementText))
                                {
                                    GUILayout.Label("Null");
                                }
                                else
                                {
                                    if (statementText.Length > 15) statementText = statementText.Substring(0, 15) + "...";
                                    GUILayout.Label(statementText);
                                }
                                if (Sirenix.Utilities.Editor.SirenixEditorGUI.IconButton(Sirenix.Utilities.Editor.EditorIcons.SettingsCog))
                                {
                                    LocalizationWindow.OpenWindow(_effect._item._SNSNoticeText).Init((str) => {
                                        _effect._item._SNSNoticeText = str;
                                    });
                                }
                                UnityEditor.EditorGUILayout.EndHorizontal();
                            }
                            break;
                        default:
                            break;
                    }

                    if (_effect._item._type != CareerItemType.Buff && _effect._item._type != CareerItemType.TrainPlan)
                    {
                        _effect._item._useLocalVariable = GUILayout.Toggle(_effect._item._useLocalVariable, "useLocalVariable");

                        if (_effect._item._useLocalVariable)
                        {
                            string[] values = blackboard.GetVariableNames();
                            if (values.Length > 0)
                            {
                                int index = 0;
                                for (int i = 0; i < values.Length; i++)
                                {
                                    if (values[i] == _effect._item._localVariable)
                                    {
                                        index = i;
                                        break;
                                    }
                                }
                                index = EditorGUILayout.Popup("Value", index, values);
                                _effect._item._localVariable = values[index];
                            }
                            else
                            {
                                GUILayout.Label("No Variable");
                            }
                        }
                        else
                        {
                            _effect._item._itemCount = UnityEditor.EditorGUILayout.FloatField("Count", _effect._item._itemCount);
                        }
                    }
                    break;

                case CareerActionType.AddPracticeTeam:
                    _effect._practiceTeam = (CfgCareerTeam)EditorGUILayout.ObjectField("Add Practice Team", _effect._practiceTeam, typeof(CfgCareerTeam), false);
                    break;

                case CareerActionType.OpenUITeamMember:
                    _effect._showTeam = (CfgCareerTeam)EditorGUILayout.ObjectField("Show Team", _effect._showTeam, typeof(CfgCareerTeam), false);
                    break;

                case CareerActionType.PlayMatch:

                    UnityEditor.EditorGUILayout.BeginHorizontal();
                    UnityEditor.EditorGUILayout.PrefixLabel("Target Team ");
                    //CfgCareerTeam team = ModCfgManager.GetCfgTeam(_effect._team);
                    CfgCareerTeam team = _effect._team;
                    if (null == team)
                        GUILayout.Label("Null");
                    else
                        GUILayout.Label(LocalizationWindow.GetString(team._name));
                    //GUILayout.Space(4);
                    //if (Sirenix.Utilities.Editor.SirenixEditorGUI.IconButton(Sirenix.Utilities.Editor.EditorIcons.SettingsCog))
                    //{
                    //    ModTeamSelectWindow itemWindow = ModTeamSelectWindow.OpenWindow((id) =>
                    //    {
                    //        _effect._team = id;
                    //    });
                    //}
                    UnityEditor.EditorGUILayout.EndHorizontal();

                    EditorGUILayout.BeginHorizontal();
                    EditorGUILayout.PrefixLabel("Lose Will End");
                    _effect._loseEndDialogue = (NodeCanvas.DialogueTrees.DialogueTree)EditorGUILayout.ObjectField("Lose End Dialog", _effect._phoneDialog, typeof(NodeCanvas.DialogueTrees.DialogueTree), false);
                    EditorGUILayout.EndHorizontal();
                    _effect._bo = (EMCupCompetitionSystem)UnityEditor.EditorGUILayout.EnumPopup("BO Type", _effect._bo);

                    break;

                case CareerActionType.PracticeMatch:
                    _effect._practiceOnce = UnityEditor.EditorGUILayout.Toggle("Practice Once", _effect._practiceOnce);
                    break;

                case CareerActionType.Train:
                    _effect._trainAddHeroUnderstand = UnityEditor.EditorGUILayout.IntField("Train Add HeroUnderstand", _effect._trainAddHeroUnderstand);
                    break;

                case CareerActionType.OpenStore:
                    //_effect._storeTpye = (EMCareerStoreType)UnityEditor.EditorGUILayout.EnumPopup("Store Type", _effect._storeTpye);

                    UnityEditor.EditorGUILayout.BeginHorizontal();
                    UnityEditor.EditorGUILayout.PrefixLabel("Open Store ");
                    CfgCareerStore store = ModCfgManager.GetCfgStore(_effect._store);
                    if (null == store)
                        GUILayout.Label("Null");
                    else
                        GUILayout.Label(LocalizationWindow.GetString(store._name));
                    GUILayout.Space(4);
                    if (Sirenix.Utilities.Editor.SirenixEditorGUI.IconButton(Sirenix.Utilities.Editor.EditorIcons.SettingsCog))
                    {
                        ModStoreSelectWindow itemWindow = ModStoreSelectWindow.OpenWindow((name) =>
                        {
                            _effect._store = name;
                        });
                    }
                    UnityEditor.EditorGUILayout.EndHorizontal();

                    _effect._forceRefresh = UnityEditor.EditorGUILayout.Toggle("Force Refresh", _effect._forceRefresh);

                    break;
                case CareerActionType.OpenUIRelation:
                    UnityEditor.EditorGUILayout.BeginHorizontal();
                    UnityEditor.EditorGUILayout.PrefixLabel("Target NPC ");
                    CfgCareerNPC npcUIRaltion = ModCfgManager.GetCfgNPC(_effect._npcRelation);
                    if (null == npcUIRaltion)
                        GUILayout.Label("Null");
                    else
                        GUILayout.Label(LocalizationWindow.GetString(npcUIRaltion._roleData._name));
                    GUILayout.Space(4);
                    if (Sirenix.Utilities.Editor.SirenixEditorGUI.IconButton(Sirenix.Utilities.Editor.EditorIcons.SettingsCog))
                    {
                        SelectNPCWindow itemWindow = SelectNPCWindow.OpenWindow((id) =>
                        {
                            _effect._npcRelation = id;
                        });
                    }
                    UnityEditor.EditorGUILayout.EndHorizontal();
                    break;
            }

        }
#endif
    }
}