using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerSaveLoad : UICareerBase
{
    public enum SaveLoadType
    {
        Save,
        Load,
    }

    public Text _title;

    private UICareerSaveLoadPanel _panel;
    private Action _callback;

    protected override void Awake()
    {
        base.Awake();
        _panel = (UICareerSaveLoadPanel)Instantiate(Resources.Load<UICareerSaveLoadPanel>("UIPrefabs/Career/UICareerSaveLoadPanel"));
        Utility.SetParent(_panel.transform, transform);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);
        this.GetComponent<CanvasGroup>().alpha = 0F;
        this.GetComponent<CanvasGroup>().DOFade(1, 0.5F);

        string arg = "Save";
        if (argument.Length > 0)
            arg = argument[0].ToString();

        SaveLoadType type = SaveLoadType.Save;
        if (arg == "Save")
        {
            type = SaveLoadType.Save;
            _title.ShowText("STRINGS.UI.CAREERUI.SAVELOAD.SAVEGAME");
        }
        else if (arg == "Load")
        {
            type = SaveLoadType.Load;
            _title.ShowText("STRINGS.UI.CAREERUI.SAVELOAD.LOADGAME");
        }

        if (argument.Length > 1)
            _callback = argument[1] as Action;

        GameManager.Instance._saveSystemCareer.Refresh();
        Career.SaveLoad.SaveFileInfo[] gameDatafilesCloud = GameManager.Instance._saveSystemCareer._saveFileListCloud;
        _panel.Show(gameDatafilesCloud, type);
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);
        if (_callback != null)
            _callback();

        _callback = null;
    }

    protected override bool UpdateHotKey()
    {
        if (!base.UpdateHotKey())
            return false;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            UIManager.Instance.Command(UIOperation.Hide, this._modleName, this._canvasType);
        }
        return true;
    }
}
