using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using XL.Game.Language;
 
public class UIFpsRoundEnd : SingletonMonoBehaviour<UIFpsRoundEnd>
{
    /// <summary>
    /// 新手引导序列
    /// </summary>
    public UITutorialSequence _tutorialSquence;

    public Color _ctColor;
    public Color _tColor;
    public Color _disableColor;
    public Button _pause;

    public UIClubIcon _teamIcon1;
    public Text _teamSide1;
    public Text _teamScore1;

    public UIClubIcon _teamIcon2;
    public Text _teamSide2;
    public Text _teamScore2;

    public Image _win;
    public Image _lose;

    public Text _roundCount;
    public Text _whoWinThisRound;

    public Text _tacticName1;
    public Text _tacticName2;

    public RectTransform _ablility11;
    public RectTransform _ablility12;
    public RectTransform _ablility21;
    public RectTransform _ablility22;
    public RectTransform _ablility31;
    public RectTransform _ablility32;
    public RectTransform _ablility41;
    public RectTransform _ablility42;

    public Text _ablilityValue11;
    public Text _ablilityValue12;
    public Text _ablilityValue21;
    public Text _ablilityValue22;
    public Text _ablilityValue31;
    public Text _ablilityValue32;
    public Text _ablilityValue41;
    public Text _ablilityValue42;

    public UIClubIcon _mvpTeam;
    public UITeamMemberHead _mvpHead;
    public Text _mvpSummary;

    public Text _roundSummary;
    public Button _btnFinish;
    public Text _btnFinishText;
    public bool _gameEnd;

    public Button _btnSetting;

    public Image _win_img1;
    public Image _win_img2;
    public RectTransform _halfCenter;

    private List<Image> _win_img1List;
    private List<Image> _win_img2List;

    protected override void Awake()
    {
        base.Awake();

        _pause.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Pause);
        _btnSetting.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Setting);
        _win_img1List = new List<Image>();
        _win_img1List.Add(_win_img1);

        _win_img2List = new List<Image>();
        _win_img2List.Add(_win_img2);

        for (int i = 0; i < 31; i++)
        {
            Image img = Instantiate(_win_img1);
            img.rectTransform.SetParent(_win_img1.transform.parent);
            img.rectTransform.localScale = Vector3.one;
            _win_img1List.Add(img);

            img = Instantiate(_win_img2);
            img.rectTransform.SetParent(_win_img2.transform.parent);
            img.rectTransform.localScale = Vector3.one;
            _win_img2List.Add(img);
        }

        _btnFinish.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Close);

        Utility.SetActive(this.gameObject, false);

    }

    public void ShowRoundEnd(bool gameEnd)
    {
        _gameEnd = gameEnd;
        Utility.SetActive(this.gameObject, true);

        if (!MobaGame.Exists)
            CSUIFpsSimMain.Instance.UpdateCameraState();

        _teamIcon1.ShowIcon(CSGameManager.Instance._teams[0]._teamData.GetClub());
        _teamIcon2.ShowIcon(CSGameManager.Instance._teams[1]._teamData.GetClub());

        _teamScore1.text = CSGameManager.Instance._teams[0]._gameStatistics._winRound.ToString();
        _teamScore2.text = CSGameManager.Instance._teams[1]._gameStatistics._winRound.ToString();


        CSTeam winTeam = CSGameManager.Instance._teams[0];
        CSGameStat.RoundWin winType = CSGameManager.Instance._game._stat._winHistory[CSGameManager.Instance._game._stat._winHistory.Count - 1];

        _win.gameObject.SetActive(true);
        _lose.gameObject.SetActive(false);

        if (winType == CSGameStat.RoundWin.win_ct_defuse || winType == CSGameStat.RoundWin.win_ct_time || winType == CSGameStat.RoundWin.win_ct_kill)
        {
            if (CSGameManager.Instance._teams[0]._side != CSTeamSide.CT)
            {
                _win.gameObject.SetActive(false);
                _lose.gameObject.SetActive(true);
            }
        }
        else
        {
            if (CSGameManager.Instance._teams[0]._side != CSTeamSide.T)
            {
                _win.gameObject.SetActive(false);
                _lose.gameObject.SetActive(true);
            }
        }

        if (CSGameManager.Instance._teams[0]._side == CSTeamSide.CT)
        {
            _teamSide1.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.COMMON.CT");
            _teamSide2.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.COMMON.T");

            _teamSide1.color = _ctColor;
            _teamSide2.color = _tColor;
            _teamScore1.color = _ctColor;
            _teamScore2.color = _tColor;

            _ablility11.GetComponent<Image>().color = _ctColor;
            _ablility12.GetComponent<Image>().color = _tColor;

            _ablility21.GetComponent<Image>().color = _ctColor;
            _ablility22.GetComponent<Image>().color = _tColor;

            _ablility31.GetComponent<Image>().color = _ctColor;
            _ablility32.GetComponent<Image>().color = _tColor;

            _ablility41.GetComponent<Image>().color = _ctColor;
            _ablility42.GetComponent<Image>().color = _tColor;

        }
        else
        {
            _teamSide1.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.COMMON.T");
            _teamSide2.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.COMMON.CT");

            _teamSide1.color = _tColor;
            _teamSide2.color = _ctColor;
            _teamScore1.color = _tColor;
            _teamScore2.color = _ctColor;

            _ablility11.GetComponent<Image>().color = _tColor;
            _ablility12.GetComponent<Image>().color = _ctColor;

            _ablility21.GetComponent<Image>().color = _tColor;
            _ablility22.GetComponent<Image>().color = _ctColor;

            _ablility31.GetComponent<Image>().color = _tColor;
            _ablility32.GetComponent<Image>().color = _ctColor;

            _ablility41.GetComponent<Image>().color = _tColor;
            _ablility42.GetComponent<Image>().color = _ctColor;
        }

        _roundCount.text = string.Format(Language.Instance.GetText("STRINGS.UI.SIM_FPS.ROUNDEND.ROUND_COUNT"), CSGameManager.Instance._game._stat._currentRound.ToString());

        if(winType== CSGameStat.RoundWin.win_ct_defuse || winType == CSGameStat.RoundWin.win_ct_time || winType == CSGameStat.RoundWin.win_ct_kill)
        {
            _whoWinThisRound.text = string.Format(Language.Instance.GetText("STRINGS.UI.SIM_FPS.ROUNDEND.ROUND_WINER"), Language.Instance.GetText("STRINGS.UI.SIM_FPS.COMMON.CT"));
        }
        else
        {
            _whoWinThisRound.text = string.Format(Language.Instance.GetText("STRINGS.UI.SIM_FPS.ROUNDEND.ROUND_WINER"), Language.Instance.GetText("STRINGS.UI.SIM_FPS.COMMON.T"));
        }


        _tacticName1.ShowText(CSGameManager.Instance._teams[0]._currentTactic._name);
        _tacticName2.ShowText(CSGameManager.Instance._teams[1]._currentTactic._name);

        _ablility11.localScale = new Vector3(CSGameManager.Instance._teams[0].GetCurrentTacticEffect(), 1, 1);
        _ablility12.localScale = new Vector3(CSGameManager.Instance._teams[1].GetCurrentTacticEffect(), 1, 1);

        if (_ablility11.localScale.x > _ablility12.localScale.x)
        {
            _ablility12.GetComponent<Image>().color = _disableColor;
        }
        else
        {
            _ablility11.GetComponent<Image>().color = _disableColor;
        }

        _ablility21.localScale = new Vector3(CSGameManager.Instance._teams[0].GetCurrentRoundEco(), 1, 1);
        _ablility22.localScale = new Vector3(CSGameManager.Instance._teams[1].GetCurrentRoundEco(), 1, 1);

        if (_ablility21.localScale.x > _ablility22.localScale.x)
        {
            _ablility22.GetComponent<Image>().color = _disableColor;
        }
        else
        {
            _ablility21.GetComponent<Image>().color = _disableColor;
        }

        _ablility31.localScale = new Vector3(CSGameManager.Instance._teams[0].GetAllPlayerAblility(), 1, 1);
        _ablility32.localScale = new Vector3(CSGameManager.Instance._teams[1].GetAllPlayerAblility(), 1, 1);

        if (_ablility31.localScale.x > _ablility32.localScale.x)
        {
            _ablility32.GetComponent<Image>().color = _disableColor;
        }
        else
        {
            _ablility31.GetComponent<Image>().color = _disableColor;
        }

        _ablility41.localScale = new Vector3(CSGameManager.Instance._teams[0].GetCurrentRoundOverall(), 1, 1);
        _ablility42.localScale = new Vector3(CSGameManager.Instance._teams[1].GetCurrentRoundOverall(), 1, 1);

        if (_ablility41.localScale.x > _ablility42.localScale.x)
        {
            _ablility42.GetComponent<Image>().color = _disableColor;
        }
        else
        {
            _ablility41.GetComponent<Image>().color = _disableColor;
        }

        _ablilityValue11.text = (CSGameManager.Instance._teams[0].GetCurrentTacticEffect() * 100).ToString("F0");
        _ablilityValue12.text= (CSGameManager.Instance._teams[1].GetCurrentTacticEffect() *100).ToString("F0");
 
        _ablilityValue21.text= (CSGameManager.Instance._teams[0].GetCurrentRoundEco() * 16000).ToString("F0");
        _ablilityValue22.text= (CSGameManager.Instance._teams[1].GetCurrentRoundEco() * 16000).ToString("F0");
 
        _ablilityValue31.text= (CSGameManager.Instance._teams[0].GetAllPlayerAblility() * 100).ToString("F0"); 
        _ablilityValue32.text= (CSGameManager.Instance._teams[1].GetAllPlayerAblility() * 100).ToString("F0");
 
        _ablilityValue41.text= (CSGameManager.Instance._teams[0].GetCurrentRoundOverall() * 100).ToString("F0");
        _ablilityValue42.text = (CSGameManager.Instance._teams[1].GetCurrentRoundOverall() * 100).ToString("F0");

        UpdateRoundHistory();
        UpdateMvp();

        //Round Summary 语句的产生规则
        _roundSummary.text = "";

        if(gameEnd)
        {
            _btnSetting.interactable = false;
            _btnFinishText.text = Language.Instance.GetText("STRINGS.WORD.CONFIRM");
        }
        else
        {
            _btnSetting.interactable = true;
            StopCoroutine("CloseRoundEnd");
            StartCoroutine("CloseRoundEnd");

            //Pause();

            //List<string> words = new List<string>();
            //words.Add(Language.Instance.GetText("STRINGS.UI.TUTORIADIALOG.FPS_SIM.ROUNDEND.ROUNDEND_TIP1"));
            //words.Add(Language.Instance.GetText("STRINGS.UI.TUTORIADIALOG.FPS_SIM.ROUNDEND.ROUNDEND_TIP2"));
            //UIManager.Instance.Command(UIOperation.Show, UIModelName.TutoriaDialog, UIManager.CanvasType.fps_top, words, new UnityAction(OnCloseTutoriaDialog));

            //if (!MobaGame.Exists)
            //    CSUIFpsSimMain.Instance.UpdateCameraState();

        }

    }

    void OnCloseTutoriaDialog()
    {
        //StopCoroutine("CloseRoundEnd");
        //StartCoroutine("CloseRoundEnd");

        if (!MobaGame.Exists)
            CSUIFpsSimMain.Instance.UpdateCameraState();

        if (_tutorialSquence != null)
            _tutorialSquence.StartTutorial(this.gameObject,UIManager.CanvasType.fps_top);
    }
 

    void UpdateMvp()
    {
        CSGameStat.RoundWin winType = CSGameManager.Instance._game._stat._winHistory[CSGameManager.Instance._game._stat._winHistory.Count - 1];

        CSTeam winTeam = CSGameManager.Instance._teams[0];

        if (winType == CSGameStat.RoundWin.win_ct_defuse || winType == CSGameStat.RoundWin.win_ct_time || winType == CSGameStat.RoundWin.win_ct_kill)
        {
            if (CSGameManager.Instance._teams[0]._side != CSTeamSide.CT)
                winTeam = CSGameManager.Instance._teams[1];
        }
        else
        {
            if (CSGameManager.Instance._teams[0]._side != CSTeamSide.T)
                winTeam = CSGameManager.Instance._teams[1];
        }

        _mvpTeam.ShowIcon(winTeam._teamData.GetClub());

        CSPlayer mvpPlayer = winTeam.GetRoundMvp();
        _mvpHead.Show(mvpPlayer._teamMember);

        _mvpSummary.text = winTeam.GetRoundMvpDesc(mvpPlayer);
        _roundSummary.text = winTeam.GetRoundDesc();
    }

    void UpdateRoundHistory()
    {
        foreach (var item in _win_img1List)
        {
            item.gameObject.SetActive(false);
        }

        foreach (var item in _win_img2List)
        {
            item.gameObject.SetActive(false);
        }

        int half = CSGameManager.Instance._game._stat._totalRoundCount / 2;
        _halfCenter.anchoredPosition = new Vector2(half*30+(half-1)*10+5, _halfCenter.anchoredPosition.y);

        if (CSGameManager.Exists)
        {
            int endIndex = CSGameManager.Instance._game._stat._winHistory.Count % CSGameCfg._totalRound;
            if (CSGameManager.Instance._game._stat._winHistory.Count > CSGameCfg._totalRound)
            {
                endIndex = (CSGameManager.Instance._game._stat._winHistory.Count - CSGameCfg._totalRound) % CSGameCfg._totalOvertimeRound;
            }
            int startIndex = CSGameManager.Instance._game._stat._winHistory.Count - endIndex;

            for (int i = 0; i < endIndex; i++)
            {
                _win_img1List[i].gameObject.SetActive(true);
                _win_img2List[i].gameObject.SetActive(true);

                _win_img1List[i].sprite = ResourceManager.FindSprite("UI/fps", CSGameManager.Instance._game._stat._winHistory[startIndex + i].ToString());
                _win_img2List[i].sprite = ResourceManager.FindSprite("UI/fps", CSGameManager.Instance._game._stat._winHistory[startIndex + i].ToString());

                switch (CSGameManager.Instance._game._stat._winHistory[startIndex + i])
                {
                    case CSGameStat.RoundWin.win_ct_defuse:
                    case CSGameStat.RoundWin.win_ct_time:
                    case CSGameStat.RoundWin.win_ct_kill:

                        if (CSGameManager.Instance._teams[0]._side == CSTeamSide.CT && CSGameManager.Instance._game._stat._currentRound <= CSGameManager.Instance._game._stat._totalRoundCount / 2)
                        {
                            _win_img1List[i].enabled = true;
                            _win_img2List[i].enabled = false;
                        }
                        else if (CSGameManager.Instance._teams[0]._side == CSTeamSide.CT && CSGameManager.Instance._game._stat._currentRound > CSGameManager.Instance._game._stat._totalRoundCount / 2 && i - startIndex >= CSGameManager.Instance._game._stat._totalRoundCount / 2)
                        {
                            _win_img1List[i].enabled = true;
                            _win_img2List[i].enabled = false;
                        }

                        else if (CSGameManager.Instance._teams[0]._side == CSTeamSide.T && CSGameManager.Instance._game._stat._currentRound > CSGameManager.Instance._game._stat._totalRoundCount / 2  
                            && i - startIndex < CSGameManager.Instance._game._stat._totalRoundCount / 2)
                        {
                            _win_img1List[i].enabled = true;
                            _win_img2List[i].enabled = false;
                        }
                        else
                        {
                            _win_img2List[i].enabled = true;
                            _win_img1List[i].enabled = false;
                        }

                        break;

                    case CSGameStat.RoundWin.win_t_bomb:
                    case CSGameStat.RoundWin.win_t_kill:

                        if (CSGameManager.Instance._teams[0]._side == CSTeamSide.T && CSGameManager.Instance._game._stat._currentRound <= CSGameManager.Instance._game._stat._totalRoundCount / 2)
                        {
                            _win_img1List[i].enabled = true;
                            _win_img2List[i].enabled = false;
                        }
                        else if (CSGameManager.Instance._teams[0]._side == CSTeamSide.T && CSGameManager.Instance._game._stat._currentRound > CSGameManager.Instance._game._stat._totalRoundCount / 2 && i - startIndex >=CSGameManager.Instance._game._stat._totalRoundCount / 2)
                        {
                            _win_img1List[i].enabled = true;
                            _win_img2List[i].enabled = false;
                        }
                        else if (CSGameManager.Instance._teams[0]._side == CSTeamSide.CT && CSGameManager.Instance._game._stat._currentRound > CSGameManager.Instance._game._stat._totalRoundCount / 2 && i - startIndex < CSGameManager.Instance._game._stat._totalRoundCount / 2)
                        {
                            _win_img1List[i].enabled = true;
                            _win_img2List[i].enabled = false;
                        }
                        else
                        {
                            _win_img2List[i].enabled = true;
                            _win_img1List[i].enabled = false;
                        }
                        break;
                }
            }
        }

    }

    IEnumerator CloseRoundEnd()
    {
        _btnFinishText.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.ROUNDEND.ROUND_NEXT") + "(5)";
        yield return new WaitForSeconds(1);
        _btnFinishText.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.ROUNDEND.ROUND_NEXT") + "(4)";
        yield return new WaitForSeconds(1);
        _btnFinishText.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.ROUNDEND.ROUND_NEXT") + "(3)";
        yield return new WaitForSeconds(1);
        _btnFinishText.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.ROUNDEND.ROUND_NEXT") + "(2)";
        yield return new WaitForSeconds(1);
        _btnFinishText.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.ROUNDEND.ROUND_NEXT") + "(1)";
        yield return new WaitForSeconds(1);
        Close();
    }

    void Close()
    {
        CSGameManager.Instance._bRoundPause = false;
        Utility.SetActive(this.gameObject, false);

        if (!MobaGame.Exists)
            CSUIFpsSimMain.Instance.UpdateCameraState();
    }

    void Pause()
    {
        StopCoroutine("CloseRoundEnd");
        _btnFinishText.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.ROUNDEND.ROUND_NEXT");

        if (_gameEnd)
        {
            _btnFinishText.text = Language.Instance.GetText("STRINGS.WORD.CONFIRM");
        }
    }

    void Setting()
    {
        Utility.SetActive(this.gameObject, false);
        UIFpsRoundTacticSetting.Instance.ShowTacticSetting(true);
    }
}
