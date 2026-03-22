using UnityEngine;
using ParadoxNotion.Design;
using NodeCanvas.Framework;
using NodeCanvas.DialogueTrees;

namespace NodeCanvas.Tasks.Actions
{

    [Category("Game")]
    [Name("Start a Dialog")]
    [Icon("Dialogue")]
    public class DialogStart : ActionTask
    {
        public DialogueTree _dialog;

        protected override string info
        {
            get
            {
#if UNITY_EDITOR
                //CfgCareerDialog dialog = ModCfgManager.GetCfgDialog(_dialog);
                return string.Format("{0} <i>' {1} '</i>", "Start dialog", _dialog == null ? "<color=red>Null</color>" : _dialog.graphComments);
#endif
                return "Start a dialog";
            }
        }

        protected override void OnExecute()
        {
            //CfgCareerDialog dialog = ModDialogManager.Instance.GetDialog(_dialog);
            //if (dialog != null)
            //    ModDialogManager.StartDialogue(dialog, "");

            //EndAction();
        }


        ////////////////////////////////////////
        ///////////GUI AND EDITOR STUFF/////////
        ////////////////////////////////////////
#if UNITY_EDITOR

        //protected override void OnTaskInspectorGUI()
        //{
        //    UnityEditor.EditorGUILayout.BeginHorizontal();
        //    UnityEditor.EditorGUILayout.PrefixLabel("Dialog");

        //    //CfgCareerDialog dialog = ModCfgManager.GetCfgDialog(_dialog);
        //    if (null == _dialog)
        //        GUILayout.Label("Null");
        //    else
        //        GUILayout.Label(_dialog.graphComments);

        //    GUILayout.Space(4);
        //    if (Sirenix.Utilities.Editor.SirenixEditorGUI.IconButton(Sirenix.Utilities.Editor.EditorIcons.SettingsCog))
        //    {
        //        ModDialogSelectWindow itemWindow = ModDialogSelectWindow.OpenWindow((id) =>
        //        {
        //            _dialog = id;
        //        });
        //    }
        //    UnityEditor.EditorGUILayout.EndHorizontal();
        //}

#endif
    }
}