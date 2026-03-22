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
            //CfgCareerDialog dialog = GameManager.Instance._careerGame._dialogManager.GetDialog(_dialog);
            if (_dialog != null)
                ModDialogManager.StartDialogue(_dialog, "");

            EndAction();
        }

    }
}