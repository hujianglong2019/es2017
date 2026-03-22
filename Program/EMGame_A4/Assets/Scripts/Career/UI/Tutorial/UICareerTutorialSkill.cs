using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NodeCanvas.DialogueTrees;

public class UICareerTutorialSkill : UICareerBase
{
    public UITutorialSequence _tutorialSequence;

    protected override void ShowBottomBar()
    {
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerMain, UIManager.CanvasType.normal);
        if (_tutorialSequence == null)
        {
            Transform tutorial = this.transform.Find("Tutorial");
            if (tutorial != null)
            {
                _tutorialSequence = tutorial.GetComponent<UITutorialSequence>();
            }
        }

        if (_tutorialSequence != null)
        {
            if (_tutorialSequence.StartTutorial(this.gameObject, this._canvasType))
            {
            }
        }
    }

    public void OnTutorialClickCoach()
    {
        DialogueTree dialog = GameManager.Instance._careerGame.GetCareerNPCDialogue(GameManager.Instance._careerGame._player._cocahID);
        if (dialog != null)
        {
            ModDialogManager.StartDialogue(dialog, "");
            (UIManager.Instance.GetUI(UIModelName.CareerDialogue) as UICareerDialogue).Skip();
        }
    }

    public void OnTutorialClickSkillResearch()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerResearch, UIManager.CanvasType.top);
        (UIManager.Instance.GetUI(UIModelName.CareerDialogue) as UICareerDialogue)._dialogueTreeController.StopBehaviour();
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerDialogue, UIManager.CanvasType.normal);
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerTutorialSkill, UIManager.CanvasType.normal);
    }
}
