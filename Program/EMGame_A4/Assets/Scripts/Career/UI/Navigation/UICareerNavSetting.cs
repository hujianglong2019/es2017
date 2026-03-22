using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using DG.Tweening;

public class UICareerNavSetting : MonoBehaviour
{
    public Button _load, _quitToMain, _quitGame;

    private void Awake()
    {
        _load.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnClickLoad);
        _quitToMain.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnClickQuitToMain);
        _quitGame.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnClickQuitGame);
    }

    public void Show()
    {
        Utility.SetActive(gameObject, true);
    }

    public void Hide()
    {
        Utility.SetActive(gameObject, false);
    }

    void OnClickLoad()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerSaveLoad, UIManager.CanvasType.top, "Load");
        GameManager.Instance._saveSystemCareer.OnLoadComplete = OnLoadComplete;
    }

    void OnClickQuitToMain()
    {
        List<UICareerDialogueCustom.DialogData> data = new List<UICareerDialogueCustom.DialogData>();

        UICareerDialogueCustom.DialogData dataItem = new UICareerDialogueCustom.DialogData();
        dataItem._content = "STRINGS.UI.CAREERUI.SETTING.QUITTOLOGIN";
        dataItem._type = UICareerDialogueCustom.DialogDataType.MultipleChoice;
        dataItem._choices = new List<string>();
        dataItem._choices.Add(XL.Game.Language.Language.Instance.GetText("STRINGS.WORD.CONFIRM"));
        dataItem._choices.Add(XL.Game.Language.Language.Instance.GetText("STRINGS.WORD.CANCEL"));
        dataItem._choiceEffect = new List<UICareerDialogueCustom.DialogAction>();

        UICareerDialogueCustom.DialogAction action1 = new UICareerDialogueCustom.DialogAction();
        action1._type = UICareerDialogueCustom.DialogActionType.DoMethod;
        action1._method = new UICareerDialogueCustom.OnDialogComplete(QuitToMain);
        dataItem._choiceEffect.Add(action1);

        UICareerDialogueCustom.DialogAction action2 = new UICareerDialogueCustom.DialogAction();
        action2._type = UICareerDialogueCustom.DialogActionType.DoMethod;
        dataItem._choiceEffect.Add(action2);

        data.Add(dataItem);
        UICareerDialogueCustom.ShowTop(data, null);
    }

    void QuitToMain(bool value)
    {
        GameManager.Instance.ClearCareerGameData();
        EMCareerGameRender.Instance.Hide();
        UIManager.Instance.ClearAllUI();
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Login, UIManager.CanvasType.normal);
    }

    void OnClickQuitGame()
    {
        List<UICareerDialogueCustom.DialogData> data = new List<UICareerDialogueCustom.DialogData>();

        UICareerDialogueCustom.DialogData dataItem = new UICareerDialogueCustom.DialogData();
        dataItem._content = "STRINGS.UI.CAREERUI.SETTING.QUITGAME";
        dataItem._type = UICareerDialogueCustom.DialogDataType.MultipleChoice;
        dataItem._choices = new List<string>();
        dataItem._choices.Add(XL.Game.Language.Language.Instance.GetText("STRINGS.WORD.CONFIRM"));
        dataItem._choices.Add(XL.Game.Language.Language.Instance.GetText("STRINGS.WORD.CANCEL"));
        dataItem._choiceEffect = new List<UICareerDialogueCustom.DialogAction>();
        UICareerDialogueCustom.DialogAction action1 = new UICareerDialogueCustom.DialogAction();
        action1._type = UICareerDialogueCustom.DialogActionType.DoMethod;
        action1._method = new UICareerDialogueCustom.OnDialogComplete(ExitGame);
        dataItem._choiceEffect.Add(action1);

        UICareerDialogueCustom.DialogAction action2 = new UICareerDialogueCustom.DialogAction();
        action2._type = UICareerDialogueCustom.DialogActionType.DoMethod;
        dataItem._choiceEffect.Add(action2);

        data.Add(dataItem);
        UICareerDialogueCustom.ShowTop(data, null);
    }

    void ExitGame(bool value)
    {
        Application.Quit();
    }

    void OnLoadComplete()
    {
        GameManager.Instance.LoadCareerGame(GameManager.Instance._saveSystemCareer._loadGame);
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerSaveLoad, UIManager.CanvasType.top);
    }
}
