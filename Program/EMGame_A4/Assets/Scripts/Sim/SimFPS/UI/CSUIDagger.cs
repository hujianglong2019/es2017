using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;
using TMPro;

public class CSUIDagger : SingletonMonoBehaviour<CSUIDagger>
{

    public MyTween _myTween, _daggerPanelTween;
    public GameObject _chooseSidePanel, _cover;

    public TMPro.TMP_Text _text;
    public Text _counter, _score1, _score2;
    public Text _win, _lose;

    public Button _ct, _t;
    public GameObject _ctIcon, _tIcon;

    public UIClubIcon _club1, _club2;
    public Toggle _tacticSetting;
    public Button _btnVS;

    private List<string> _teamNames;
    private List<List<string>> _teams;
    private List<string> _teamDaggers;

    private bool _daggerFinish;
    public bool DaggerFinish { get { return _daggerFinish; } }

    protected override void Awake()
    {
        base.Awake();
        _btnVS.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnVS);
    }

    public void Init()
    {
        _teams = new List<List<string>>();
        for (int i = 0; i < 2; i++)
        {
            List<string> team = new List<string>();
            foreach (var player in CSGameManager.Instance._teams[i]._players)
            {
                team.Add(player.GetPlayerName());
            }
            _teams.Add(team);
        }

        _teamNames = new List<string>();
        if ( CSGameManager.Instance._inGameMode)
        {
            _teamNames.Add("team0");
            _teamNames.Add("team1");
        }
        else
        {
            _teamNames.Add( CSGameManager.Instance._teamData1.GetClub()._data.name);
            _teamNames.Add( CSGameManager.Instance._teamData2.GetClub()._data.name);
        }

        _teamDaggers = new List<string>();
        _teamDaggers.Add("dagger-CT");
        _teamDaggers.Add("dagger-T");

        if (! CSGameManager.Instance._inGameMode)
        {
            _club1.ShowIcon( CSGameManager.Instance._teamData1.GetClub());
            _club2.ShowIcon( CSGameManager.Instance._teamData2.GetClub());
        }

        _score1.text = "0";
        _score2.text = "0";

        StartCoroutine("Dagger");

        _tacticSetting.isOn = false;

        CSUIFpsSimMain.Instance.UpdateCameraState();
    }

    IEnumerator Dagger()
    {
        _text.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.KNIFEFIGHT.KNIFEFIGHT_WILLSTART") + "...\n";
        yield return new WaitForSeconds(_myTween._tweenTime + 0.5f);

        _text.text += Language.Instance.GetText("STRINGS.UI.SIM_FPS.KNIFEFIGHT.KNIFEFIGHT_START") + ".\n";
        yield return new WaitForSeconds(Utility.Random(CSGameManager.Instance._game._random,0.1f, 0.5f));

        int win, killer, dead;

        while (_teams[0].Count > 0 && _teams[1].Count > 0)
        {
            win = Utility.Random(CSGameManager.Instance._game._random,0, 2);
            killer = Utility.Random(CSGameManager.Instance._game._random,0, _teams[win].Count);
            dead = Utility.Random(CSGameManager.Instance._game._random,0, _teams[1-win].Count);

            //bool crit = Utility.RandomValid(CSGameManager.Instance._game._random,0f, 1f, 0.3f);
            bool crit = false;//刀局无爆头
            if (!crit)
                _text.text += _teams[win][killer] + "    <sprite=\"fps\" name=\"" + _teamDaggers[win] + "\">   " + _teams[1 - win][dead] + ".\n";
                //_text.text += _teams[win][killer] + "(" + _teamNames[win] + ")    <sprite=\"fps\" name=\"" + _teamDaggers[win] + "\">   " + _teams[1 - win][dead] + "(" + _teamNames[1 - win] + ").\n";
            else
                _text.text += _teams[win][killer] + "    <sprite=\"fps\" name=\"" + _teamDaggers[win] + "\"> <sprite=\"fps\" name=\"HeadBoom\">   " + _teams[1 - win][dead] + ".\n";

            _teams[1 - win].RemoveAt(dead);

            _score1.text = (5 - _teams[1].Count).ToString();
            _score2.text = (5 - _teams[0].Count).ToString();

           CSGameManager.Instance.PlaySound(CSGameManager.CSSoundType.Dagger, null);

            yield return new WaitForSeconds(Utility.Random(CSGameManager.Instance._game._random,0f, 0.5f));
        }

        bool playerWin = false;
        if (_teams[0].Count > 0)
        {
            _text.text += _teamNames[0] + " " + Language.Instance.GetText("STRINGS.UI.SIM_FPS.COMMON.WIN") + " !";
            playerWin = true;
        }
        else
        {
            _text.text += _teamNames[1] + " " + Language.Instance.GetText("STRINGS.UI.SIM_FPS.COMMON.WIN") + " !";
        }

        yield return new WaitForSeconds(1);

        _daggerPanelTween.enabled = true;

        if(playerWin) //玩家选边
        {

        }
        else //AI选边
        {
            int side = Utility.Random(CSGameManager.Instance._game._random,0, 2);
            string word = side == 0 ? "STRINGS.UI.SIM_FPS.COMMON.CT" : "STRINGS.UI.SIM_FPS.COMMON.T";

            _lose.text = string.Format(Language.Instance.GetText("STRINGS.UI.SIM_FPS.KNIFEFIGHT.KNIFEFIGHT_LOSE"),Language.Instance.GetText(word));
            if (side == 0)
            {
                ChooseT();
            }
            else
            {
                ChooseCT();
            }
        }
        _win.gameObject.SetActive(playerWin);
        _lose.gameObject.SetActive(!playerWin);
        _cover.SetActive(!playerWin);

        _chooseSidePanel.SetActive(true);

        _daggerFinish = true;
    }

    public void FinishDagger()
    {
        if (gameObject.activeSelf)
        {
            _myTween._tweenType = TweenType.MoveTo;
            _myTween._vector3 *= -1;
            _myTween.SetActionEvent(() => {
                gameObject.SetActive(false);
                CSGameManager.Instance._preMatchSetting = _tacticSetting.isOn;
                CSGameManager.Instance.PlayGame(!_ct.interactable);
                CSUIFpsSimMain.Instance.UpdateCameraState();
            });
            _myTween.enabled = false;
            _myTween.enabled = true;
        }
    }

    public void FinishDaggerImmediately()
    {
        if (gameObject.activeSelf)
        {
            gameObject.SetActive(false);
            CSGameManager.Instance._preMatchSetting = _tacticSetting.isOn;
            CSGameManager.Instance.PlayGame(!_ct.interactable);

            CSUIFpsSimMain.Instance.UpdateCameraState();
        }
    }

    public void StartCounter()
    {
        //List<string> words = new List<string>();
        //words.Add(Language.Instance.GetText("STRINGS.UI.TUTORIADIALOG.FPS_SIM.DAGGER.DAGGEREND_TIP1"));
        //UIManager.Instance.Command(UIOperation.Show, UIModelName.TutoriaDialog, UIManager.CanvasType.fps_top, words, new UnityAction(OnCloseTutoriaDialog));

        //if (!MobaGame.Exists)
        //    CSUIFpsSimMain.Instance.UpdateCameraState();

        StartCoroutine("Counter");
    }

    void OnCloseTutoriaDialog()
    {
        StartCoroutine("Counter");

        if (!MobaGame.Exists)
            CSUIFpsSimMain.Instance.UpdateCameraState();
    }

    IEnumerator Counter()
    {
        int timer = 10;
        while (timer > 0)
        {
            timer--;
            _counter.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.KNIFEFIGHT.KNIFEFIGHT_STARTGAME") + "(" + timer.ToString() + ")";
            yield return new WaitForSeconds(1);
        }

        FinishDagger();
    }

    public void ChooseCT()
    {
        _ct.interactable = false;
        _t.interactable = true;

        _ctIcon.SetActive(false);
        _ctIcon.SetActive(true);
        _tIcon.SetActive(false);
    }

    public void ChooseT()
    {
        _t.interactable = false;
        _ct.interactable = true;

        _tIcon.SetActive(false);
        _tIcon.SetActive(true);
        _ctIcon.SetActive(false);
    }

    void OnVS()
    {
        StopCoroutine("Counter");
        _counter.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.KNIFEFIGHT.KNIFEFIGHT_STARTGAME");

        UIManager.Instance.Command(UIOperation.Show, UIModelName.FpsTeamTacticVS, UIManager.CanvasType.fps_top,CSGameManager.Instance._game._teams[0]._teamData, CSGameManager.Instance._game._teams[1]._teamData, CSGameManager.Instance._game._teams[0]._teamData.GetAllFpsMapTacticDataPower(CSGameManager.Instance._game._map._id), CSGameManager.Instance._game._teams[1]._teamData.GetAllFpsMapTacticDataPower(CSGameManager.Instance._game._map._id), false);

        CSUIFpsSimMain.Instance.UpdateCameraState();
    }

    public void PlayAudioEffect()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
    }
}
