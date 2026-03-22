using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;

public class UIPause : UIBase {

    public Button _btnExitTuturial;

    protected override void Awake()
    {
        base.Awake();

        //GameObject bg = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UIBlack") as GameObject);
        //bg.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        //bg.GetComponent<RectTransform>().SetAsFirstSibling();
        //bg.GetComponent<RectTransform>().localPosition = Vector3.zero;
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        if (GameManager.Instance._game._tutorial)
            Utility.SetActive(_btnExitTuturial.gameObject, true);
        else Utility.SetActive(_btnExitTuturial.gameObject, false);
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);
    }

    public void ResumeGame()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.Pause, UIManager.CanvasType.top);
    }

    public void SaveGame()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.Pause, UIManager.CanvasType.top);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.SaveLoadProgress, UIManager.CanvasType.top);
    }

    public void SaveGameAs()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.SaveGames, UIManager.CanvasType.top, true);
    }

    public void LoadGame()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.SaveGames, UIManager.CanvasType.top, false);
    }

    public void GameSetting()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.GameSetting, UIManager.CanvasType.top);
    }

    public void ExitTuturial()
    {
        GameManager.Instance._game._tutorial = false;
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.Pause, UIManager.CanvasType.top);
    }

    public void Setting()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Setting, UIManager.CanvasType.top);
    }

    public void ExitToMenu()
    {
        //UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top,"", "sent.exittomenu", UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(ExitToMenuCallback));

        UIManager.Instance.ClearAllUI();
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Login, UIManager.CanvasType.normal);
    }

    void ExitToMenuCallback(UIDialogBtnStat stat)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            UIManager.Instance.ClearAllUI();
            UIManager.Instance.Command(UIOperation.Show, UIModelName.Login, UIManager.CanvasType.normal);
        }
    }

    public void ExitGame()
    {
        //UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top,"", "sent.exitgame", UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(ExitGameCallback));

        if (SteamManager.Initialized)
        {
            SteamManager.Instance.ShutDown();
        }
        Application.Quit();
    }

    void ExitGameCallback(UIDialogBtnStat stat)
    {
        if(stat== UIDialogBtnStat.ok)
        {
            if(SteamManager.Initialized)
            {
                SteamManager.Instance.ShutDown();
            }
            Application.Quit();
        }
    }
}
