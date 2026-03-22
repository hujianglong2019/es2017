using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityStandardAssets.ImageEffects;

public class CSUIFpsSimMain : SingletonMonoBehaviour<CSUIFpsSimMain>
{
    public CSUIPlayerInfo _uiPlayerInfo1;
    public CSUIPlayerInfo _uiPlayerInfo2;
    public CSUIPlayerInfo[,] _playerInfoUIs;
    public Button[] _teamBtn;
    public Color[] _teamBtnColors;

    public CSUIGameLogger _uiGameLogger;
    public CSUIGameScoreBoard _uiGameScoreBoard;

    public CSUIPlayerAlility _ablility2UI;

    public Text _tips;

    public Button _btnFinish, _btnSetting;
    public Text _settingText;
    public GameObject _settingDesc;

    public UIFinishMatch _uiFinishMatch;

    public UIClubIcon _team1, _team2;
    public SimUIGameEndResult _endResult;

    public RectTransform _top2Canvans;
    public RectTransform _topCanvans;

    public Camera _cameraTopUI;
    public Camera _cameraNormalUI;
    public Camera _cameraGame;

    private bool _end;
    public bool End { get { return _end; } }

    protected override void Awake()
    {
        base.Awake();

        _btnFinish.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnFinish);
        _btnSetting.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnSetting);

        _playerInfoUIs = new CSUIPlayerInfo[2, 5];

        _uiPlayerInfo1.gameObject.SetActive(false);

        for (int i = 0; i < 5; i++)
        {
            CSUIPlayerInfo playerInfo = GameObject.Instantiate(_uiPlayerInfo1);
            playerInfo.transform.SetParent(this.transform);
            playerInfo.transform.localScale = Vector3.one;
            float height = _uiPlayerInfo1.GetComponent<RectTransform>().rect.height + 5;
            playerInfo.transform.localPosition = new Vector3(_uiPlayerInfo1.transform.localPosition.x, _uiPlayerInfo1.transform.localPosition.y - i * height, _uiPlayerInfo1.transform.localPosition.z);
            playerInfo.gameObject.SetActive(true);
            playerInfo._team = 0;
            playerInfo._playerIndex = i;
            _playerInfoUIs[0, i] = playerInfo;
        }

        _uiPlayerInfo2.gameObject.SetActive(false);

        for (int i = 0; i < 5; i++)
        {
            CSUIPlayerInfo playerInfo = GameObject.Instantiate(_uiPlayerInfo2);
            playerInfo.transform.SetParent(this.transform);
            playerInfo.transform.localScale = Vector3.one;
            float height = _uiPlayerInfo2.GetComponent<RectTransform>().rect.height + 5;
            playerInfo.transform.localPosition = new Vector3(_uiPlayerInfo2.transform.localPosition.x, _uiPlayerInfo2.transform.localPosition.y - i * height, _uiPlayerInfo1.transform.localPosition.z);
            playerInfo.gameObject.SetActive(true);
            playerInfo._team = 1;
            playerInfo._playerIndex = i;
            _playerInfoUIs[1, i] = playerInfo;
        }
    }

    void Start()
    {
      
    }

    public void UpdateCameraState()
    {
        bool isTopShow = false;
        for(int i=0;i< _topCanvans.childCount;i++)
        {
            if( _topCanvans.GetChild(i).gameObject.activeSelf)
            {
                isTopShow = true;
                break;
            }
        }

        _cameraNormalUI.GetComponent<BlurOptimized>().enabled = isTopShow;
        _cameraGame.GetComponent<BlurOptimized>().enabled = isTopShow;

        bool isTop2Show = false;
        for (int i = 0; i < _top2Canvans.childCount; i++)
        {
            if (_top2Canvans.GetChild(i).gameObject.activeSelf)
            {
                isTop2Show = true;
                break;
            }
        }
        _cameraTopUI.GetComponent<BlurOptimized>().enabled = isTop2Show;
    }

    public void Init()
    {
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                _playerInfoUIs[i, j].Init(i, j);
            }
        }
        _uiGameScoreBoard.Init();
        ShowTips("");
    }

    public void ShowAblility2(CSPlayer player, float posY)
    {
        _ablility2UI.Show(player, posY);
    }

    public void HideAbility()
    {
        _ablility2UI.Hide();
    }

    //"Counter Terrorist Win!"
    public void ShowTips(string tip)
    {
        if (_tips != null)
        {
            _tips.gameObject.SetActive(false);
            _tips.gameObject.SetActive(true);
            _tips.text = tip;
        }
    }

    public void ShowTeamMember(int index)
    {
        _teamBtn[index].interactable = false;
        _teamBtn[1 - index].interactable = true;

        for (int i = 0; i < 5; i++)
        {
            _playerInfoUIs[index, i].gameObject.SetActive(true);
            _playerInfoUIs[1 - index, i].gameObject.SetActive(false);
        }
    }

    public void ChangeTeamBtnColor(int index1, int index2)
    {
        _teamBtn[0].targetGraphic.color = _teamBtnColors[index1];
        _teamBtn[1].targetGraphic.color = _teamBtnColors[index2];
    }

    public void RefreshScoreOnSimFinish(int score1, int score2)
    {
        _score1 = score1;
        _score2 = score2;

        if (_uiFinishMatch.gameObject.activeSelf)
        {
            _uiFinishMatch.RefreshScoreOnSimFinish(score1, score2);
        }
    }

    int _score1, _score2;

    private bool _finishing;
    public bool Finishing { get { return _finishing; } }
    void OnFinish()
    {
        _finishing = true;
        Time.timeScale = 1;
        _uiFinishMatch.OnFinishMatch=OnFinishMatch;
        _uiFinishMatch.Open(false);
        UpdateCameraState();
        RefreshScoreOnSimFinish(_score1, _score2);
    }

    void OnSetting()
    {
        CSGameManager.Instance._preMatchSetting = true;
        ResetSetting(false);
    }

    public void ResetSetting(bool enable)
    {
        if (_btnSetting.interactable == enable)
            return;

        _btnSetting.interactable = enable;
        _settingDesc.SetActive(!enable);
        _settingText.ShowText(enable ? "word.tacticpause" : "word.tacticpausecalled");
    }

    void OnFinishMatch()
    {
        CSGameManager.Instance._roundTickTime = 0;
        CSGameManager.Instance.BtnPlay(true);
    }

    public void OnFinishMatchEnd()
    {
        _end = true;

        _team1.ShowIcon(GameManager.Instance._game.CurrentMatch.Team1.GetClub());
        _team2.ShowIcon(GameManager.Instance._game.CurrentMatch.Team2.GetClub());

        _uiFinishMatch.gameObject.SetActive(false);
        CSGameManager.Instance.ShowBlurEffect(false);

        _endResult.transform.SetAsLastSibling();
        _btnFinish.transform.SetAsLastSibling();

        _endResult.Show();
    }


}
