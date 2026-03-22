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
                    return string.Format("{0} <i>' {1} '</i>", "Start ", _effect._summary);
#endif
                return "Start an effect";
            }
        }

        protected override void OnExecute()
        {
            float variable = 0;
            if(_effect._type == CareerActionType.GetItem && _effect._item._useLocalVariable)
            {
                Variable v = blackboard.GetVariable(_effect._item._localVariable);
                if(null != v)
                {
                    float.TryParse(v.value.ToString(), out variable);
                }
            }

            if (_effect._type == CareerActionType.GetItem && _effect._showDialog)
            {
                if (_effect._item._type == CareerItemType.RelationLevel)
                {
                    UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerRelationLevelResult, UIManager.CanvasType.top, _effect._item._npcRelationLevel,
                        new Action(()=> {
                        UICareerDialogueCustom.Show(new List<UICareerDialogueCustom.DialogData>() { new UICareerDialogueCustom.DialogData() { _content = EMCareerActionManager.GetActionDesc(_effect, false, variable) } },
                        (b) => {
                        UIManager.Instance.GetUI(UIModelName.CareerDialogue).gameObject.SetActive(true);
                        EndAction();
                        })._single = true;
                        }));
                }
                else
                {
                    UICareerDialogueCustom.Show(new List<UICareerDialogueCustom.DialogData>() { new UICareerDialogueCustom.DialogData() { _npc = _effect._item._npc,  _content = EMCareerActionManager.GetActionDesc(_effect, false, variable) } },
                                       (b) => {
                                           UIManager.Instance.GetUI(UIModelName.CareerDialogue).gameObject.SetActive(true);
                                           EndAction();
                                       })._single = true;
                }

                EMCareerActionManager.TakeAction(_effect, null, variable);
                UIManager.Instance.GetUI(UIModelName.CareerDialogue).gameObject.SetActive(false);
            }
            else if((_effect._type == CareerActionType.NPCGetItem && _effect._showNPCDialog) || (_effect._type == CareerActionType.TeamGetItem && _effect._showTeamDialog))
            {
                UICareerDialogueCustom.Show(new List<UICareerDialogueCustom.DialogData>() { new UICareerDialogueCustom.DialogData() { _content = EMCareerActionManager.GetActionDesc(_effect, false, variable) } },
                                      (b) => {
                                          UIManager.Instance.GetUI(UIModelName.CareerDialogue).gameObject.SetActive(true);
                                          EndAction();
                                      })._single = true;

                EMCareerActionManager.TakeAction(_effect, null, variable);
                UIManager.Instance.GetUI(UIModelName.CareerDialogue).gameObject.SetActive(false);
            }
            else
                EMCareerActionManager.TakeAction(_effect, ()=> { EndAction(); }, variable);
                //EndAction();
        }
    }
}