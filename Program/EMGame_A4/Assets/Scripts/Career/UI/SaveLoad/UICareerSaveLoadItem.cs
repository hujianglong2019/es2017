using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UICareerSaveLoadItem : MonoBehaviour
{
    public Text _id,_date,_week,_time,_playerName,_playerLevel,_saveTime,_noSave,_mod;
    public GameObject _select;

    public GameObject _noSaveFile;
    public GameObject _haveSaveFile;
    private int _index;
    private UICareerSaveLoad.SaveLoadType _type;
    private Career.SaveLoad.SaveFileInfo _file;
    private UICareerSaveLoadPanel _parent;
    private Button _btn;
    private Color _normalColor;

    private void Awake()
    {
        _btn = this.GetComponent<Button>();
        _btn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnConfirm);
        _normalColor = _btn.colors.normalColor;
    }

    private void Update()
    {
        if (_select.activeSelf)
            _btn.Select();
    }

    public void Show(int index, Career.SaveLoad.SaveFileInfo file, UICareerSaveLoad.SaveLoadType type)
    {
        _parent = this.GetComponentInParent<UICareerSaveLoadPanel>();
        _index = index;
        _type = type;
        _file = file;
        Utility.SetActive(_noSaveFile, false);
        Utility.SetActive(_haveSaveFile, false);
        _id.text = (index+1).ToString();

        Select(false);

        if (file!=null && file._gameInfo!=null)
        {
            Utility.SetActive(_haveSaveFile, true);
            Show(file._gameInfo.gameTime, file._gameInfo.gameTimeBlock, file._gameInfo.playerName, file._gameInfo.playerLevel.ToString(), GameConst.CurrentTimeFormat(file._gameInfo.lastModifyDate, true), file._gameInfo.modName);
        }
        else
        {
            Utility.SetActive(_noSaveFile, true);
            if (_type == UICareerSaveLoad.SaveLoadType.Load)
            {
                _noSave.ShowText("STRINGS.UI.CAREERUI.SAVELOAD.NOSAVEDATA");
                this.GetComponent<Button>().interactable = false;
            }
            else if (_type == UICareerSaveLoad.SaveLoadType.Save)
            {
                _noSave.ShowText("STRINGS.UI.CAREERUI.SAVELOAD.NEWSAVE");
                this.GetComponent<Button>().interactable = true;
            }
        }
    }

    void Show(DateTime date, string time, string playerName, string playerLevel, string saveTime,string modName)
    {
        this.GetComponent<Button>().interactable = true;
        _date.text = date.ToString("MM/dd");
        _week.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CALENDAR." + date.DayOfWeek.ToString().ToUpper());
        _time.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.COMMON.TIME" + time);
        _playerName.text = playerName;
        _playerLevel.text ="LV " + playerLevel;
        _mod.text = "";
        if (modName!=null && modName!="")
            _mod.text = LanguageManager.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.NAME")+":"+ modName;
        _saveTime.text = saveTime;
    }

    public void Select(bool select)
    {
        if (_noSaveFile.activeSelf == true && _type == UICareerSaveLoad.SaveLoadType.Load)
        {
            Utility.SetActive(_select, false);
            return;
        }
        Utility.SetActive(_select, select);
    }

    public void OnConfirm()
    {
        if (_parent._currentIndex != _index)
        {
            _parent.SelectIndex(_index);
            return;
        }

        List<UICareerDialogueCustom.DialogData> data = new List<UICareerDialogueCustom.DialogData>();

        UICareerDialogueCustom.DialogData dataItem = new UICareerDialogueCustom.DialogData();
        if (_type == UICareerSaveLoad.SaveLoadType.Save)
            dataItem._content = "STRINGS.UI.CAREERUI.SAVELOAD.SAVEGAME";
        else if (_type == UICareerSaveLoad.SaveLoadType.Load)
        {
            dataItem._content = "STRINGS.UI.CAREERUI.SAVELOAD.LOADGAME";
            if (_file == null)
                return;
        }

        dataItem._type = UICareerDialogueCustom.DialogDataType.MultipleChoice;
        dataItem._choices = new List<string>();
        dataItem._choices.Add(LanguageManager.Instance.GetText("STRINGS.WORD.CONFIRM"));
        dataItem._choices.Add(LanguageManager.Instance.GetText("STRINGS.WORD.CANCEL"));
        dataItem._choiceEffect = new List<UICareerDialogueCustom.DialogAction>();
        UICareerDialogueCustom.DialogAction action1 = new UICareerDialogueCustom.DialogAction();
        action1._type = UICareerDialogueCustom.DialogActionType.DoMethod;
        action1._method = new UICareerDialogueCustom.OnDialogComplete(OnConfirmCallBack);
        dataItem._choiceEffect.Add(action1);

        UICareerDialogueCustom.DialogAction action2 = new UICareerDialogueCustom.DialogAction();
        action2._type = UICareerDialogueCustom.DialogActionType.DoMethod;
        action2._method = null;
        dataItem._choiceEffect.Add(action2);

        data.Add(dataItem);
        UICareerDialogueCustom.ShowTop(data, null);
    }

    void OnConfirmCallBack(bool value)
    {
        if (_type == UICareerSaveLoad.SaveLoadType.Save)
        {
            GameManager.Instance._saveSystemCareer.SaveAs(_index.ToString(), _index);
            GameManager.Instance._saveSystemCareer.OnSaveComplete = OnSaveComplete;
        }
        else if (_type == UICareerSaveLoad.SaveLoadType.Load)
        {
            GameManager.Instance.ClearCareerGameData();
            EMCareerGameRender.Instance.Hide();
            UIManager.Instance.ClearAllUI();
            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerLoadingGame, UIManager.CanvasType.top, false);
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.Login, UIManager.CanvasType.normal);
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerSaveLoad, UIManager.CanvasType.normal);
            GameManager.Instance._saveSystemCareer.Load(_file);
        }
    }

    void OnSaveComplete()
    {
        _parent.Refresh();
    }

    public void OnDelete()
    {
        if (_file == null)
            return;

        string t = LanguageManager.Instance.GetText("STRINGS.UI.SAVELOAD.DELETEFILE");
        t = string.Format(t, _file.GetDisplayName());

        List<UICareerDialogueCustom.DialogData> data = new List<UICareerDialogueCustom.DialogData>();
        UICareerDialogueCustom.DialogData dataItem = new UICareerDialogueCustom.DialogData();
        dataItem._content = t;

        dataItem._type = UICareerDialogueCustom.DialogDataType.MultipleChoice;
        dataItem._choices = new List<string>();
        dataItem._choices.Add(LanguageManager.Instance.GetText("STRINGS.WORD.CONFIRM"));
        dataItem._choices.Add(LanguageManager.Instance.GetText("STRINGS.WORD.CANCEL"));
        dataItem._choiceEffect = new List<UICareerDialogueCustom.DialogAction>();
        UICareerDialogueCustom.DialogAction action1 = new UICareerDialogueCustom.DialogAction();
        action1._type = UICareerDialogueCustom.DialogActionType.DoMethod;
        action1._method = new UICareerDialogueCustom.OnDialogComplete(OnDeleteCallBack);
        dataItem._choiceEffect.Add(action1);

        UICareerDialogueCustom.DialogAction action2 = new UICareerDialogueCustom.DialogAction();
        action2._type = UICareerDialogueCustom.DialogActionType.DoMethod;
        action2._method = null;
        dataItem._choiceEffect.Add(action2);

        data.Add(dataItem);
        UICareerDialogueCustom.ShowTop(data, null);
    }

    void OnDeleteCallBack(bool value)
    {
        GameManager.Instance._saveSystemCareer.Delete(_file);
        _parent.Refresh();
    }
}
