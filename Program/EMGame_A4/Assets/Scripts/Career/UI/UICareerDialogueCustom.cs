using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using NodeCanvas.DialogueTrees;
using XL.Game.Language;
using DG.Tweening;

public class UICareerDialogueCustom : UICareerBase
{
    public enum DialogDataType
    {
        Subtitles,
        MultipleChoice,
        StartDialog,
        OpenUITrainSelect,
        OpenUITrainResult,
        OpenUIPractice,
        OpenPhone,
        OpenAllocatePoints,
        TakeAction,
    }

    public enum DialogActionType
    {
        TakeAction,
        DoMethod,
        ChangeCallbackBool,
    }

    public class DialogData
    {
        public DialogDataType _type;
        public uint _npc;
        public string _content;
        public DialogueTree _dialog;
        public List<string> _choices;
        public List<DialogAction> _choiceEffect;
        public Action _action; 
    }

    public class DialogAction
    {
        public DialogActionType _type;
        public List<CfgCareerAction> _actions;
        //public List<Action> _actionCallback;
        public OnDialogComplete _method;
    }

    public delegate void OnDialogComplete(bool b);

    public static UICareerDialogueCustomItem Show(List<DialogData> data, OnDialogComplete callback, UIManager.CanvasType canvasType = UIManager.CanvasType.normal)
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerDialogueCustom, canvasType);
        return (UIManager.Instance.GetUI(UIModelName.CareerDialogueCustom, canvasType) as UICareerDialogueCustom).ShowDialogue(data, callback, canvasType);
    }

    public static UICareerDialogueCustomItem ShowTop(List<DialogData> data, OnDialogComplete callback)
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerDialogueCustom, UIManager.CanvasType.top);
        UICareerDialogueCustomItem item =  (UIManager.Instance.GetUI(UIModelName.CareerDialogueCustom, UIManager.CanvasType.top) as UICareerDialogueCustom).ShowDialogue(data, callback, UIManager.CanvasType.top);
        item._single = true;
        return item;
    }

    public static void ShowWithPhone(uint npc)
    {
        List<DialogData> data = new List<DialogData>() { new DialogData() { _type = DialogDataType.Subtitles, _content = string.Format(Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.NPCAPPOINTMENT_MESSAGE"), GameManager.Instance._careerGame.GetNPC(npc)._nickName) },
        new DialogData() {_type = DialogDataType.OpenPhone }, new DialogData() { _type = DialogDataType.Subtitles, _content = string.Format(Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.NPCAPPOINTMENT"), GameManager.Instance._careerGame.GetNPC(npc)._nickName)} };

        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerDialogueCustom, UIManager.CanvasType.normal);
        (UIManager.Instance.GetUI(UIModelName.CareerDialogueCustom, UIManager.CanvasType.normal) as UICareerDialogueCustom).ShowDialogue(data, null)._appointment.npc = npc;
    }


    public static void ShowWithPhone(uint npc,NodeCanvas.DialogueTrees.DialogueTree phoneWords,NodeCanvas.DialogueTrees.DialogueTree dialog,Action callback)
    {
        List<DialogData> data = new List<DialogData>() { new DialogData() { _type = DialogDataType.Subtitles, _content = string.Format(Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.NPCAPPOINTMENT_MESSAGE"), GameManager.Instance._careerGame.GetNPC(npc)._nickName) },
        new DialogData() {_type = DialogDataType.OpenPhone }, new DialogData() { _type = DialogDataType.StartDialog, _dialog = dialog} };

        List<string> words = new List<string>();
        for(int i=0;i<  phoneWords.allNodes.Count;i++)
        {
            if(phoneWords.allNodes[i] is StatementNode)
            {
                words.Add(LanguageManager.Instance.GetText((phoneWords.allNodes[i] as StatementNode).statement.text));
            }
        }

        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerDialogueCustom, UIManager.CanvasType.normal);
        UICareerDialogueCustom dialogueCustom = (UIManager.Instance.GetUI(UIModelName.CareerDialogueCustom, UIManager.CanvasType.normal) as UICareerDialogueCustom);
        UICareerDialogueCustomItem item = dialogueCustom.ShowDialogue(data, new UICareerDialogueCustom.OnDialogComplete((b) => { if (null != callback) callback(); }));
        item._appointment.npc = npc;
        item._appointment._talksWord = words;
    }

    public List<UICareerDialogueCustomItem> _dialogues;
    [HideInInspector]
    public List<UICareerDialogueCustomItem> _activcedDialogues;

    public UICareerDialogueCustomItem ShowDialogue(List<DialogData> data, OnDialogComplete callback, UIManager.CanvasType canvasType = UIManager.CanvasType.normal)
    {
        if (null == _activcedDialogues)
            _activcedDialogues = new List<UICareerDialogueCustomItem>();

        foreach (var item in _activcedDialogues)
        {
            item.Pause();
        }

        UICareerDialogueCustomItem dialogue = GetDialogue();
        dialogue.Init(data, callback, canvasType);

        _activcedDialogues.Add(dialogue);
        dialogue.RegisterEndCallback(OnDialogueItemEnd);

        DialogueCheck(false);

        return dialogue;
    }

    public void DialogueCheck(bool resume)
    {
        if (_activcedDialogues.Count > 0)
        {
            if (_canvasType != _activcedDialogues[_activcedDialogues.Count - 1].canvasType)
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerDialogueCustom, _activcedDialogues[_activcedDialogues.Count - 1].canvasType);
            _activcedDialogues[_activcedDialogues.Count - 1].Show(resume);
        }
        else
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerDialogueCustom, _canvasType);
    }

    void OnDialogueItemEnd(UICareerDialogueCustomItem item)
    {
        _activcedDialogues.Remove(item);
        if(!item._single && _activcedDialogues.Count > 0)
        {
            bool needCheck = true;
            foreach (var d in _activcedDialogues)
            {
                if(d.gameObject.activeSelf)
                {
                    needCheck = false;
                    break;
                }
            }

            if(needCheck)
                DialogueCheck(true);
        }
        else
        {
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerDialogueCustom, _canvasType);
        }
    }

    UICareerDialogueCustomItem GetDialogue()
    {
        foreach (var item in _dialogues)
        {
            if (!item.inited)
                return item;
        }

        UICareerDialogueCustomItem dialogue = Instantiate(_dialogues[0]);
        Utility.SetParent(dialogue.transform, _dialogues[0].transform.parent);
        _dialogues.Add(dialogue);

        return dialogue;
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        EMCareerGameRender.Instance.ShowPersons(false);
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);

        EMCareerGameRender.Instance.ShowPersons(true);
    }
    
    protected override void ShowBottomBar()
    {
    }

    protected override void HideBottomBar()
    {
    }
}
