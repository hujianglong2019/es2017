using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UILoginMode : UIBase {

    public GameObject _mainPanel;
    public GameObject _modPanel;

    public Button _careerBtn;
    public Button _networkBtn;
    public Button _challengeBtn;
    public Button _backBtn;

    public Button _modModeBtn;
    public Button _modNormalBtn;
    public Button _modBackBtn;

    public Image _englishLogin;
    public Image _chineseLogin;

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

        _careerBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, EnterGame);
        EventTriggerListener.Get(_careerBtn.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_careerBtn.gameObject).onExit += ExitButton;

        _networkBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, GameNet);
        EventTriggerListener.Get(_networkBtn.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_networkBtn.gameObject).onExit += ExitButton;
        if(!GameManager.Instance._gameNet)
        _networkBtn.interactable = false;
        else _networkBtn.interactable = true;

        _challengeBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, EnterChallengeGame);
        EventTriggerListener.Get(_challengeBtn.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_challengeBtn.gameObject).onExit += ExitButton;
//#if !UNITY_EDITOR
//        _challengeBtn.interactable = false;
//#endif

        _modModeBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, ModMode);
        EventTriggerListener.Get(_modModeBtn.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_modModeBtn.gameObject).onExit += ExitButton;

        _modNormalBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, CareerMode);
        EventTriggerListener.Get(_modNormalBtn.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_modNormalBtn.gameObject).onExit += ExitButton;

        _backBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Back);
        EventTriggerListener.Get(_backBtn.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_backBtn.gameObject).onExit += ExitButton;

        _modBackBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BackToMain);
        EventTriggerListener.Get(_modBackBtn.gameObject).onEnter += EnterButton;
        EventTriggerListener.Get(_modBackBtn.gameObject).onExit += ExitButton;

    }
    public override void Open(params object[] argument)
    {
        base.Open(argument);

        if(argument.Length >= 1 && ((bool)argument[0]))
        {
            Utility.SetActive(_mainPanel, true);
            Utility.SetActive(_modPanel, false);
        }
    }

    void GameNet()
    {
        ExitButton(_networkBtn.gameObject);
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.LoginMode, UIManager.CanvasType.normal);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.GameNetCockpit, UIManager.CanvasType.normal);
    }

    public void CareerMode()
    {
        ExitButton(_modNormalBtn.gameObject);
        ExitButton(_careerBtn.gameObject);
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.LoginMode, UIManager.CanvasType.normal);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CreateClub, UIManager.CanvasType.normal);
    }

    public void Back()
    {
        ExitButton(_backBtn.gameObject);
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.LoginMode, UIManager.CanvasType.normal);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Login, UIManager.CanvasType.normal);
    }

    void EnterGame()
    {
        ExitButton(_careerBtn.gameObject);
        if (SteamManager.Initialized)
        {
            bool createModEnable = false;
            List<ModBase> mods = SteamManager.Instance.ModManager.ModLoader.GetAchivedMods();
            for (int i = 0; i < mods.Count; i++)
            {
                if(mods[i] is ModSteam && (mods[i] as ModSteam).Tags.Contains("CreateTeam"))
                {
                    createModEnable = true;
                    break;
                }
                if(mods[i] is ModStaging && (mods[i] as ModStaging).Tags.Contains("CreateTeam"))
                {
                    createModEnable = true;
                    break;
                }
            }

            if(createModEnable)
            {
                Utility.SetActive(_mainPanel, false);
                Utility.SetActive(_modPanel, true);
            }
            else
            {
                CareerMode();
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
                Utility.SetActive(_mainPanel, false);
                Utility.SetActive(_modPanel, true);
            }
            else
            {
                CareerMode();
            }
        }
        else
        {
            CareerMode();
        }
    }

    void ModMode()
    {
        ExitButton(_modModeBtn.gameObject);
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.LoginMode, UIManager.CanvasType.normal);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamSelect, UIManager.CanvasType.normal);
    }

    void BackToMain()
    {
        ExitButton(_modBackBtn.gameObject);
        Utility.SetActive(_mainPanel, true);
        Utility.SetActive(_modPanel, false);
    }

    void EnterChallengeGame()
    {
        GameManager.Instance.NewCareerGame();
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.LoginMode, UIManager.CanvasType.normal);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerMain, UIManager.CanvasType.normal);
    }

    void EnterButton(GameObject g)
    {
        g.transform.localScale = new Vector3(1.07f, 1.07f, 1.07f);
        g.transform.Find("Newgame1").GetComponent<Text>().color = Color.white;
    }

    void ExitButton(GameObject g)
    {
        g.transform.localScale = new Vector3(1, 1 ,1);
        g.transform.Find("Newgame1").GetComponent<Text>().color = new Color(129f/ 255f, 192f / 255f, 255f / 255f, 255f / 255f);
    }

}
