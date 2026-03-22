using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;
using rail;
using DG.Tweening;

public class UILogin : UIBase {

    public RectTransform _panelMain;
    public Button _btnEnterGame,_btnMode, _btnSetting, _btnRegister, _btnExit;

    public RectTransform _panelGame;
    public Button _btnManagerMode, _btnChallengeMode, _btnNetworkMode, _btnGameBack;

    public RectTransform _panelManager;
    public Button _btnManagerContinue, _btnManagerLoad, _btnManagerNew, _btnManagerBack;

    public RectTransform _panelManagerNew;
    public Button _btnManagerNew_Mode, _btnManagerNew_Normal, _btnManagerNew_Back;

    public RectTransform _panelChallenge;
    public Button _btnChallengeContinue, _btnChallengeLoad, _btnChallengeNew, _btnChallengeBack;

    public Image _englishLogin;
    public Image _chineseLogin;

    public Text _lastGameFile;
    private SaveFileInfo _continue;

    public Text _lastGameFile_challenge;
    private Career.SaveLoad.SaveFileInfo _continue_challenge;

    private IRailBrowser _browser_render = null;

    public Ease _ease;
    public float _time;

    protected override void Awake()
    {
        base.Awake();

        if (GameManager.Instance._isSteam)
        {
            _englishLogin.gameObject.SetActive(true);
            _chineseLogin.gameObject.SetActive(false);
        }
        else
        {
            _englishLogin.gameObject.SetActive(false);
            _chineseLogin.gameObject.SetActive(true);
        }

        #region Game
        _btnEnterGame.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, EnterGame);
        EventTriggerListener.Get(_btnEnterGame.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_btnEnterGame.gameObject).onExit += ExitButton;

        _btnMode.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, ShowMod);
        EventTriggerListener.Get(_btnMode.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_btnMode.gameObject).onExit += ExitButton;

        _btnSetting.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, ShowUISetting);
        EventTriggerListener.Get(_btnSetting.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_btnSetting.gameObject).onExit += ExitButton;

        _btnRegister.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, ShowRegsiter);
        EventTriggerListener.Get(_btnRegister.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_btnRegister.gameObject).onExit += ExitButton;

        _btnExit.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, ExitGame);
        EventTriggerListener.Get(_btnExit.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_btnExit.gameObject).onExit += ExitButton;
        #endregion

        #region Main

        _btnManagerMode.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, ManagerMode);
        EventTriggerListener.Get(_btnManagerMode.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_btnManagerMode.gameObject).onExit += ExitButton;

        _btnChallengeMode.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, ChallengeMode);
        EventTriggerListener.Get(_btnChallengeMode.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_btnChallengeMode.gameObject).onExit += ExitButton;

        _btnNetworkMode.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Disable, NetworkMode);
        EventTriggerListener.Get(_btnNetworkMode.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_btnNetworkMode.gameObject).onExit += ExitButton;
        //_btnNetworkMode.interactable = false;

        _btnGameBack.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, GameBack);
        EventTriggerListener.Get(_btnGameBack.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_btnGameBack.gameObject).onExit += ExitButton;

        #endregion

        #region Manager
        _btnManagerContinue.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, ManagerContinue);
        EventTriggerListener.Get(_btnManagerContinue.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_btnManagerContinue.gameObject).onExit += ExitButton;

        _btnManagerNew.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, ManagerNew);
        EventTriggerListener.Get(_btnManagerNew.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_btnManagerNew.gameObject).onExit += ExitButton;

        _btnManagerLoad.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, ManagerLoad);
        EventTriggerListener.Get(_btnManagerLoad.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_btnManagerLoad.gameObject).onExit += ExitButton;

        _btnManagerBack.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, ManagerBack);
        EventTriggerListener.Get(_btnManagerBack.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_btnManagerBack.gameObject).onExit += ExitButton;
        #endregion

        #region Manager NewGame

        _btnManagerNew_Mode.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, ManagerNew_Mode);
        EventTriggerListener.Get(_btnManagerNew_Mode.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_btnManagerNew_Mode.gameObject).onExit += ExitButton;

        _btnManagerNew_Normal.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, ManagerNew_Normal);
        EventTriggerListener.Get(_btnManagerNew_Normal.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_btnManagerNew_Normal.gameObject).onExit += ExitButton;

        _btnManagerNew_Back.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, ManagerNew_Back);
        EventTriggerListener.Get(_btnManagerNew_Back.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_btnManagerNew_Back.gameObject).onExit += ExitButton;

        #endregion

        #region Challenge

        _btnChallengeContinue.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, ChallengeContinue);
        EventTriggerListener.Get(_btnChallengeContinue.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_btnChallengeContinue.gameObject).onExit += ExitButton;

        _btnChallengeNew.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, () => { UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerChapter, UIManager.CanvasType.top); });//ChallengeNew);
        EventTriggerListener.Get(_btnChallengeNew.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_btnChallengeNew.gameObject).onExit += ExitButton;

        _btnChallengeLoad.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, ChallengeLoad);
        EventTriggerListener.Get(_btnChallengeLoad.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_btnChallengeLoad.gameObject).onExit += ExitButton;

        _btnChallengeBack.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, ChallengeBack);
        EventTriggerListener.Get(_btnChallengeBack.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_btnChallengeBack.gameObject).onExit += ExitButton;

        #endregion
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);
        UIManager.Instance.GetUI(UIModelName.SaveGames, UIManager.CanvasType.normal).GetComponent<UISaveGames>().OnCancel = (UnityAction)Delegate.Remove(UIManager.Instance.GetUI(UIModelName.SaveGames, UIManager.CanvasType.normal).GetComponent<UISaveGames>().OnCancel, new UnityAction(this.OnCancelLoadGame));
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        OpenMain();
        FacilityManager3D.Instance.Hide();
        AudioManager.Instance.PlayerMusicBg(false, AudioNameEnum.bg1, true);
    }


    void HideAll()
    {
        Utility.SetActive(_panelManager.gameObject, false);
        Utility.SetActive(_panelManagerNew.gameObject, false);
        Utility.SetActive(_panelChallenge.gameObject, false);
        Utility.SetActive(_panelGame.gameObject, false);
        Utility.SetActive(_panelMain.gameObject, false);
    }

    void RefreshButton()
    {
        ExitButton(_btnEnterGame.gameObject);
        ExitButton(_btnMode.gameObject);
        ExitButton(_btnSetting.gameObject);
        ExitButton(_btnRegister.gameObject);
        ExitButton(_btnExit.gameObject);

        ExitButton(_btnManagerMode.gameObject);
        ExitButton(_btnChallengeMode.gameObject);
        ExitButton(_btnNetworkMode.gameObject);
        ExitButton(_btnGameBack.gameObject);


        ExitButton(_btnManagerContinue.gameObject);
        ExitButton(_btnManagerLoad.gameObject);
        ExitButton(_btnManagerNew.gameObject);
        ExitButton(_btnManagerBack.gameObject);

        ExitButton(_btnManagerNew_Mode.gameObject);
        ExitButton(_btnManagerNew_Normal.gameObject);
        ExitButton(_btnManagerNew_Back.gameObject);

        ExitButton(_btnChallengeContinue.gameObject);
        ExitButton(_btnChallengeLoad.gameObject);
        ExitButton(_btnChallengeNew.gameObject);
        ExitButton(_btnChallengeBack.gameObject);
    }

    #region Main Btn

    void OpenMain()
    {
        HideAll();
        Utility.SetActive(_panelMain.gameObject, true);
        _panelMain.anchoredPosition = new Vector2(0, _panelMain.anchoredPosition.y);
        _panelMain.DOAnchorPosX(470, _time).SetEase(_ease);
        RefreshButton();
    }

    void EnterGame()
    {
        HideAll();
        Utility.SetActive(_panelGame.gameObject, true);
        _panelGame.anchoredPosition = new Vector2(0, _panelGame.anchoredPosition.y);
        _btnNetworkMode.transform.Find("Lock").gameObject.SetActive(false);
        _panelGame.DOAnchorPosX(470, _time).SetEase(_ease).OnComplete(delegate { _btnNetworkMode.transform.Find("Lock").gameObject.SetActive(true); });
        RefreshButton();
    }

    void ShowUISetting()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Setting, UIManager.CanvasType.top);
    }

    void ShowMod()
    {
        if (SteamManager.Initialized)
            UIManager.Instance.Command(UIOperation.Show, UIModelName.WorkshopMods, UIManager.CanvasType.top);
        else if (WeGameManager.Initialized)
            UIManager.Instance.Command(UIOperation.Show, UIModelName.WorkshopMods_Wegame, UIManager.CanvasType.top);
        else
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "STRINGS.UI.MOD.WORKSHOP.STEAMCONNECTERROR", UIDialogBtnStat.ok, null);
        }
    }

    void ExitGame()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "STRINGS.UI.LOGIN.EXITGAME_DIALOG", UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(ExitGameCallback));
    }

    void ExitGameCallback(UIDialogBtnStat stat)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            Application.Quit();
        }
    }

    void ShowRegsiter()
    {
        if (GameManager.Instance._isSteam)
        {
            SteamManager.Instance.CreateBrowser("http://120.79.70.203:8090/index.html", 1600, 900);
        }
        else
        {
            IRailBrowserHelper browser_helper = rail_api.RailFactory().RailBrowserHelper();

            if (Screen.width > 1600)
                _browser_render = browser_helper.AsyncCreateBrowser("http://120.79.70.203:8090/index.html", 1600, 900, "");
            else if (Screen.width > 1280)
                _browser_render = browser_helper.AsyncCreateBrowser("http://120.79.70.203:8090/index.html", 1280, 720, "");
            else
                _browser_render = browser_helper.AsyncCreateBrowser("http://120.79.70.203:8090/index.html", 1024, 720, "");

            if (_browser_render != null)
            {
                Debug.Log("CreateRender success!");
            }
            else
            {
                Debug.Log("CreateRender failed!");
            }
        }
    }
    #endregion

    #region Main Btn

    void ManagerMode()
    {
        GameManager.Instance._gameMode = GameMode.Club;
        GameManager.Instance._saveSystem.Refresh();
        List<SaveFileInfo> gameDatafiles = GameManager.Instance._saveSystem._saveFileList;
        List<SaveFileInfo> gameDatafilesCloud = GameManager.Instance._saveSystem._saveFileListCloud;
        if ((gameDatafiles == null || gameDatafiles.Count == 0) && (gameDatafilesCloud == null || gameDatafilesCloud.Count == 0))
        {
            _btnManagerContinue.interactable = false;
            _btnManagerLoad.interactable = false;
            _lastGameFile.text = "";
        }
        else
        {
            _btnManagerContinue.interactable = true;
            _btnManagerLoad.interactable = true;
            if (null != gameDatafiles && gameDatafiles.Count > 0 && null != gameDatafilesCloud && gameDatafilesCloud.Count > 0)
            {
                if (gameDatafiles[0]._saveInfo.date > gameDatafilesCloud[0]._saveInfo.date)
                {
                    _continue = gameDatafiles[0];
                    _lastGameFile.text = gameDatafiles[0].GetDisplayName();
                }
                else
                {
                    _continue = gameDatafilesCloud[0];
                    _lastGameFile.text = Language.Instance.GetText("STRINGS.UI.LOGIN.CLOUDSAVE:") + gameDatafilesCloud[0].GetDisplayName();
                }
            }
            else
            {
                if (null != gameDatafiles && gameDatafiles.Count > 0)
                {
                    _continue = gameDatafiles[0];
                    _lastGameFile.text = gameDatafiles[0].GetDisplayName();
                }
                else
                {
                    _continue = gameDatafilesCloud[0];
                    _lastGameFile.text = Language.Instance.GetText("STRINGS.UI.LOGIN.CLOUDSAVE:") + gameDatafilesCloud[0].GetDisplayName();
                }
            }
        }

        HideAll();
        Utility.SetActive(_panelManager.gameObject, true);
        _panelManager.anchoredPosition = new Vector2(0, _panelManager.anchoredPosition.y);
        _panelManager.DOAnchorPosX(470, _time).SetEase(_ease);
        RefreshButton();
    }

    public void ChallengeMode()
    {
//#if !UNITY_EDITOR
//        if(SteamManager.Exists)
//        {
//            if(!SteamManager.Instance.IsCareerDLCOwn())
//            {
//                UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top,"DLC", "TODO 翻译我：未拥有生涯模式DLC，是否前去商店解锁？", UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack((stat)=> {

//                    if (stat == UIDialogBtnStat.ok)
//                        SteamManager.Instance.JumpToCareerDLCStore();
//                }));
//                return;
//            }
//        }
//        else if(WeGameManager.Exists)
//        {
//            if(WeGameManager.Instance.IsCareerDLCOwn())
//            {
//                UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "DLC", "TODO 翻译我：未拥有生涯模式DLC，是否前去商店解锁？", UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack((stat) => {
//                    if (stat == UIDialogBtnStat.ok)
//                        WeGameManager.Instance.JumpToCareerDLCStore();
//                }));
//                return;
//            }
//        }
//#endif

        GameManager.Instance._gameMode = GameMode.Career;
        GameManager.Instance._saveSystemCareer.Refresh();
        Career.SaveLoad.SaveFileInfo[] gameDatafilesCloud = GameManager.Instance._saveSystemCareer._saveFileListCloud;

        List<Career.SaveLoad.SaveFileInfo> files = new List<Career.SaveLoad.SaveFileInfo>();
        foreach (var item in gameDatafilesCloud)
        {
            if (item != null)
            {
                files.Add(item);
            }
        }

        if (files.Count == 0)
        {
            _btnChallengeContinue.interactable = false;
            _btnChallengeLoad.interactable = false;
            _lastGameFile_challenge.text = "";
        }
        else
        {
            _btnChallengeContinue.interactable = true;
            _btnChallengeLoad.interactable = true;
            _continue_challenge = GameManager.Instance._saveSystemCareer._mostRecentSave;
            _lastGameFile_challenge.text = Language.Instance.GetText("STRINGS.UI.LOGIN.CLOUDSAVE:") + _continue_challenge.GetDisplayName();
        }

        HideAll();
        Utility.SetActive(_panelChallenge.gameObject, true);
        _panelChallenge.anchoredPosition = new Vector2(0, _panelChallenge.anchoredPosition.y);
        _panelChallenge.DOAnchorPosX(470, _time).SetEase(_ease);
        RefreshButton();
    }

    void NetworkMode()
    {
        GameManager.Instance._gameMode = GameMode.Online;
    }
 
    void GameBack()
    {
        OpenMain();
    }

#endregion

#region Manager

    void ManagerNew()
    {
        if (SteamManager.Initialized)
        {
            bool createModEnable = false;
            List<ModBase> mods = SteamManager.Instance.ModManager.ModLoader.GetAchivedMods();
            for (int i = 0; i < mods.Count; i++)
            {
                if (mods[i] is ModSteam && (mods[i] as ModSteam).Tags.Contains("CreateTeam"))
                {
                    createModEnable = true;
                    break;
                }
                if (mods[i] is ModStaging && (mods[i] as ModStaging).Tags.Contains("CreateTeam"))
                {
                    createModEnable = true;
                    break;
                }
            }

            if (createModEnable)
            {
                EnterManagerNew();
            }
            else
            {
                ManagerNew_Normal();
            }
        }
        else if (WeGameManager.Initialized)
        {
            bool createModEnable = false;
            List<ModBase> mods = WeGameManager.Instance.ModManager.ModLoader.GetAchivedMods();
            for (int i = 0; i < mods.Count; i++)
            {
                if (mods[i].Tags.Contains("CreateTeam"))
                {
                    createModEnable = true;
                    break;
                }
            }

            if (createModEnable)
            {
                EnterManagerNew();
            }
            else
            {
                ManagerNew_Normal();
            }
        }
        else
        {
            ManagerNew_Normal();
        }
    }

    void EnterManagerNew()
    {
        HideAll();
        Utility.SetActive(_panelManagerNew.gameObject, true);
        _panelManagerNew.anchoredPosition = new Vector2(0, _panelManagerNew.anchoredPosition.y);
        _panelManagerNew.DOAnchorPosX(470, _time).SetEase(_ease);
        RefreshButton();
    }

    void ManagerContinue()
    {
        //List<SaveFileInfo> gameDatafiles = GameManager.Instance._saveSystem._saveFileList;
        if (null != _continue)
        {
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.Login, UIManager.CanvasType.normal);
            UIManager.Instance.Command(UIOperation.Show, UIModelName.LoginLoading, UIManager.CanvasType.normal, false);
            GameManager.Instance._saveSystem.Load(_continue, true);
        }
    }

    void ManagerLoad()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.SaveGames, UIManager.CanvasType.top, false);
        UIManager.Instance.GetUI(UIModelName.SaveGames, UIManager.CanvasType.normal).GetComponent<UISaveGames>().OnCancel = (UnityAction)Delegate.Remove(UIManager.Instance.GetUI(UIModelName.SaveGames, UIManager.CanvasType.normal).GetComponent<UISaveGames>().OnCancel, new UnityAction(this.OnCancelLoadGame));
        UIManager.Instance.GetUI(UIModelName.SaveGames, UIManager.CanvasType.normal).GetComponent<UISaveGames>().OnCancel = (UnityAction)Delegate.Combine(UIManager.Instance.GetUI(UIModelName.SaveGames, UIManager.CanvasType.normal).GetComponent<UISaveGames>().OnCancel, new UnityAction(this.OnCancelLoadGame));
    }

    void OnCancelLoadGame()
    {
        //Open();
    }

    void ManagerBack()
    {
        EnterGame();
    }

#endregion

#region Manager New

    void ManagerNew_Mode()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.Login, UIManager.CanvasType.normal);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamSelect, UIManager.CanvasType.normal);
    }

    void ManagerNew_Normal()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.Login, UIManager.CanvasType.normal);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CreateClub, UIManager.CanvasType.normal);
    }

    void ManagerNew_Back()
    {
        ManagerMode();
    }

#endregion

#region Challenge

    void ChallengeContinue()
    {
        if (null != _continue_challenge)
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerLoadingGame, UIManager.CanvasType.top, false);
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.Login, UIManager.CanvasType.normal);
            GameManager.Instance._saveSystemCareer.Load(_continue_challenge, true);
        }
    }

    void ChallengeNew()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerLoadingGame, UIManager.CanvasType.top, true);
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.Login, UIManager.CanvasType.normal);
    }

    void ChallengeLoad()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerSaveLoad, UIManager.CanvasType.top, "Load", new Action(ChallengeMode));
    }

    void ChallengeBack()
    {
        EnterGame();
    }

#endregion

    void EnterButton(GameObject g)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_MouseIn, false, 0);
        g.transform.localScale = new Vector3(1.07f, 1.07f, 1.07f);
        g.transform.Find("Newgame1").GetComponent<Text>().color = Color.white;
    }

    void ExitButton(GameObject g)
    {
        g.transform.localScale = new Vector3(1, 1, 1);
        g.transform.Find("Newgame1").GetComponent<Text>().color = new Color(129f / 255f, 192f / 255f, 255f / 255f, 255f / 255f);
    }

}
