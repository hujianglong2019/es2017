using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class UILoadingMatch : UIBase
{
    public UICompetitionScheduleItem _competition;
    public List<UITeamMemberHead> _playerTeam1, _playerTeam2;
    public Text _hintInfo;
    public Slider _progressSlider;
    public GameObject _result, _bg;
    public Text _tip;

    public float _startY = 277f, _targetY = -57f, _moveSpeed = 40f;

    private RectTransform _boardTrans;

    private EMMatch matchData;
    private MobaGameRecord recordData;
    private bool _onlyStat = false;

    protected override void Awake()
    {
        base.Awake();
        _boardTrans = _competition.GetComponent<RectTransform>();
    }

    public void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.LoadingMatch, UIManager.CanvasType.top);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        matchData = null;
        if (argument.Length>0)
        {
            if (argument[0] is EMMatch)
                matchData = argument[0] as EMMatch;
        }

        recordData = null;
        if (argument.Length > 1)
        {
            if (argument[1] is MobaGameRecord)
                recordData = argument[1] as MobaGameRecord;
        }

        _onlyStat = false;
        if(argument.Length > 2)
        {
            _onlyStat = (bool)argument[2];
        }

        EMTeam team1, team2;
        EMTeamMember[] teammember1,teammember2;

        if(recordData!=null)
        {
            team1 = recordData._team1;
            team2 = recordData._team2;
            teammember1 = recordData._teamMember1;
            teammember2 = recordData._teamMember2;
        }
        else
        {
            if (matchData.Team1.IsPlayerTeam())
            {
                team1 = matchData.Team1;
                team2 = matchData.Team2;
            }
            else
            {
                team2 = matchData.Team1;
                team1 = matchData.Team2;
            }
            teammember1 = new EMTeamMember[5];
            teammember2 = new EMTeamMember[5];
            for (int i=0;i<5;i++)
            {
                teammember1[i] = team1.GetAllTeamMember()[i];
                teammember2[i] = team2.GetAllTeamMember()[i];
            }
        }

        if (recordData == null)
        {
            _competition.ShowMatch(null, matchData);
        }
        else
        {
            _competition.ShowTeam(recordData._club1, recordData._club2);
        }

        for (int i = 0; i < _playerTeam1.Count; i++)
        {
            _playerTeam1[i].Show(teammember1[i]);
        }
        for (int i = 0; i < _playerTeam2.Count; i++)
        {
            _playerTeam2[i].Show(teammember2[i]);
        }

        if (GameManager.Exists && (GameManager.Instance._gameMode != GameMode.Club || GameManager.Instance._game.gameType == EMGameType.MOBA))
            _tip.ShowText("STRINGS.CONFIG.MOBA_TIP.TIPS" + UnityEngine.Random.Range(1, 11));
        else _tip.ShowText("STRINGS.CONFIG.FPS_TIP.TIPS" + UnityEngine.Random.Range(1, 11));

        _boardTrans.anchoredPosition = new Vector2(0, _startY);

        iTween.ColorFrom(_bg, iTween.Hash("color", Color.clear, "time", 0.5f));


        EMGameType gameType = EMGameType.MOBA;
        if (matchData._isCup)
        {
            gameType = matchData._cupGameType;
        }
        else if (matchData.IsFriendMatch)
        {
            gameType = matchData._cupGameType; //(EMGameType)matchData._seasonId;
        }
        else
        {
            EMCompetition cp = GameManager.Instance._game._competition[matchData.CompetitionId];
            gameType = cp.Const.game;
        }

        StartCoroutine("Loading", gameType);
    }

    IEnumerator Loading(EMGameType gameType)
    {
        if (!_onlyStat)
        {
            _progressSlider.value = 0;
            yield return new WaitForSeconds(0.1f);
            _progressSlider.value = 0.1f;
            yield return new WaitForSeconds(0.1f);
            _progressSlider.value = 0.3f;
            yield return new WaitForSeconds(0.2f);
            _progressSlider.value = 0.8f;
            yield return new WaitForSeconds(0.1f);
            _progressSlider.value = 0.9f;
            yield return new WaitForSeconds(0.1f);
            _progressSlider.value = 1f;
        }

        if (GameManager.Instance._build3D)
            FacilityManager3D.Instance.Hide();

        if (gameType == EMGameType.FPS)
        {
            SceneManager.LoadScene("SimFPS", LoadSceneMode.Additive);

            yield return new WaitForSeconds(0.01f);

            CSGameManager.Instance.StartGame_Normal(matchData);

        }
        else if (gameType == EMGameType.MOBA)
        {
            if(GameManager.Instance._gameMode == GameMode.Club)
                SceneManager.LoadScene("SimMOBA", LoadSceneMode.Additive);
            else if (GameManager.Instance._gameMode == GameMode.Career)
                SceneManager.LoadScene("SimMOBANew", LoadSceneMode.Additive);
            yield return new WaitForSeconds(0.01f);

            if (recordData != null)
                MobaGame.Instance.StartGame_Replay(matchData, recordData);
            else MobaGame.Instance.StartGame_Normal(matchData);

            if(_onlyStat)
            {
                MobaUIController.Instance.OnFinish(true);
            }
        }

        BtnClose();
        UIManager.Instance.ClearAllUI();

    }

    void OnDisable()
    {
        BtnClose();
    }

    protected override void Update()
    {
        Vector2 pos = Vector2.MoveTowards(_boardTrans.anchoredPosition, new Vector2(0, _targetY), _moveSpeed);
        _boardTrans.anchoredPosition = pos;
    }
}
