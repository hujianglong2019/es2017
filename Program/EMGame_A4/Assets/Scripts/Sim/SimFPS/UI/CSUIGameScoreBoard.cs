using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class CSUIGameScoreBoard : MonoBehaviour  {

    public Image _teambg1;
    public Image _teambg2;

    public UIClubIcon _teamIcon1;
    public Text _teamName1;
    public Text _teamSide1;
    public Text _teamScore1;
    public Image _bomb;

    public UIClubIcon _teamIcon2;
    public Text _teamName2;
    public Text _teamSide2;
    public Text _teamScore2;

    public Text _bigScore;

    public RectTransform _ct_win;
    public RectTransform _t_win;

    public Image _ct_win_img;
    public Image _t_win_img;

    private List<Image> _ct_wim_imgList;
    private List<Image> _t_wim_imgList;

    public Text _time;

    public Text _halfTile;
    public bool _secondHalf;

    private int _roundHistoryCount;

    public void Init()
    {
       float ct_w =  _ct_win.rect.width / 16;
       _ct_win_img.GetComponent<RectTransform>().sizeDelta = new Vector2(ct_w-5, _ct_win.rect.height);
       _ct_win_img.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, 0);

        float t_w = _t_win.rect.width / 16;
        _t_win_img.GetComponent<RectTransform>().sizeDelta = new Vector2(t_w-5, _t_win.rect.height);
        _t_win_img.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, 0);

        _ct_wim_imgList = new List<Image>();
        _ct_wim_imgList.Add(_ct_win_img);
        _t_wim_imgList = new List<Image>();
        _t_wim_imgList.Add(_t_win_img);

        for (int i=0;i<15;i++)
        {
            Image img = Instantiate(_ct_win_img);
            img.rectTransform.SetParent(_ct_win);
            img.rectTransform.localScale = Vector3.one;
            img.rectTransform.anchoredPosition = new Vector3((i + 1) * ct_w, 0);
            _ct_wim_imgList.Add(img);

            img = Instantiate(_t_win_img);
            img.rectTransform.SetParent(_t_win);
            img.rectTransform.localScale = Vector3.one;
            img.rectTransform.anchoredPosition = new Vector3((i + 1) *t_w, 0);
            _t_wim_imgList.Add(img);
        }

        if (! CSGameManager.Instance._inGameMode)
        {
            _teamName1.ShowText( CSGameManager.Instance._teams[0]._teamData.GetName());
            _teamName2.ShowText( CSGameManager.Instance._teams[1]._teamData.GetName());
            CSUIFpsSimMain.Instance._teamBtn[0].GetComponentInChildren<Text>().text = CSGameManager.Instance._teams[0]._teamData.GetName();
            CSUIFpsSimMain.Instance._teamBtn[1].GetComponentInChildren<Text>().text = CSGameManager.Instance._teams[1]._teamData.GetName();
            _teamIcon1.ShowIcon( CSGameManager.Instance._teams[0]._teamData.GetClub());
            _teamIcon2.ShowIcon( CSGameManager.Instance._teams[1]._teamData.GetClub());
        }

        //UpdateRoundHistory();
    }

    void Update()
    {
        if (CSGameManager.Exists && CSGameManager.Instance._game != null)
        {
            int realTime = CSGameManager.Instance._game._stat.FakeCurrentRountTime;

            if (CSGameManager.Instance._game._stat._c4Installed)
            {
                _bomb.gameObject.SetActive(true);
                realTime = CSGameManager.Instance._game._stat._c4ExplodeLeftTime  * 40 / CSGameCfg._c4ExplodeTime;
            }
            else
            {
                _bomb.gameObject.SetActive(false);
            }

            int min = realTime / 60;
            int second = realTime % 60;
            _time.text = string.Format("{0:D2}'{1:D2}''", min, second);

            if ( CSGameManager.Instance._teams[0]._side== CSTeamSide.CT)
            {
                _teamSide1.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.COMMON.CT");
                _teamSide2.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.COMMON.T");
                //_teambg1.sprite = ResourceManager.FindSprite("UI/fps", "ct_title_bg");
                //_teambg2.sprite = ResourceManager.FindSprite("UI/fps", "t_title_bg");
            }
            else
            {
                _teamSide1.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.COMMON.T");
                _teamSide2.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.COMMON.CT");
                //_teambg1.sprite = ResourceManager.FindSprite("UI/fps", "t_title_bg");
                //_teambg2.sprite = ResourceManager.FindSprite("UI/fps", "ct_title_bg");
            }

            _teamScore1.text = CSGameManager.Instance._teams[0]._gameStatistics._winRound.ToString();
            _teamScore2.text = CSGameManager.Instance._teams[1]._gameStatistics._winRound.ToString();

            /*
            _secondHalf = _player._game._stat._winHistory.Count >= _player._game._stat._totalRound / 2;
            if (_player._game._stat._totalRoundCount == _player._game._stat._totalRound)
            {
                if (_secondHalf)
                {
                    _halfTile.text = "[Second Half]";
                }
                else
                {
                    _halfTile.text = "[Frist Half]";
                }
            }
            else
            {
                if (_secondHalf)
                {
                    _halfTile.text = "[OverTime][Second Half]";
                }
                else
                {
                    _halfTile.text = "[OverTime][Frist Half]";
                }
            }

            if (_roundHistoryCount != _player._game._stat._winHistory.Count)
                UpdateRoundHistory();
            */
        }
    }

    void UpdateRoundHistory()
    {
        foreach(var item in _ct_wim_imgList)
        {
            item.gameObject.SetActive(false);
        }

        foreach (var item in _t_wim_imgList)
        {
            item.gameObject.SetActive(false);
        }

        if(CSGameManager.Exists)
        {
            _roundHistoryCount = CSGameManager.Instance._game._stat._winHistory.Count;

            for (int i = 0; i < CSGameManager.Instance._game._stat._winHistory.Count; i++)
            {
                if (_secondHalf && i < 15)
                    continue;

                switch (CSGameManager.Instance._game._stat._winHistory[i])
                {
                    case CSGameStat.RoundWin.win_ct_defuse:
                        _ct_wim_imgList[i % 15].gameObject.SetActive(true);
                        _ct_wim_imgList[i % 15].sprite = ResourceManager.FindSprite("UI/fps", CSGameManager.Instance._game._stat._winHistory[i].ToString());
                        break;
                    case CSGameStat.RoundWin.win_ct_time:
                        _ct_wim_imgList[i % 15].gameObject.SetActive(true);
                        _ct_wim_imgList[i % 15].sprite = ResourceManager.FindSprite("UI/fps", CSGameManager.Instance._game._stat._winHistory[i].ToString());
                        break;
                    case CSGameStat.RoundWin.win_ct_kill:
                        _ct_wim_imgList[i % 15].gameObject.SetActive(true);
                        _ct_wim_imgList[i % 15].sprite = ResourceManager.FindSprite("UI/fps", CSGameManager.Instance._game._stat._winHistory[i].ToString());
                        break;
                    case CSGameStat.RoundWin.win_t_bomb:
                        _t_wim_imgList[i % 15].gameObject.SetActive(true);
                        _t_wim_imgList[i % 15].sprite = ResourceManager.FindSprite("UI/fps", CSGameManager.Instance._game._stat._winHistory[i].ToString());
                        break;
                    case CSGameStat.RoundWin.win_t_kill:
                        _t_wim_imgList[i % 15].gameObject.SetActive(true);
                        _t_wim_imgList[i % 15].sprite = ResourceManager.FindSprite("UI/fps", CSGameManager.Instance._game._stat._winHistory[i].ToString());
                        break;
                }
            }
        }

    }
     
}
