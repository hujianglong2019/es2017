using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections;
using XL.Game.Language;

public class UIFinishMatch : MonoBehaviour
{
    public UnityAction OnFinishMatch;

    public float _startY = 277f, _targetY = -57f, _moveSpeed = 40f;
    public RectTransform _boardTrans;

    public Slider _progressSlider;

    public UIClubIcon _club1;
    public UIClubIcon _club2;

    public UITeamMemberHead[] _members1;
    public UITeamMemberHead[] _members2;

    public Text _score;

    public Text _tip;

    public Image _bg;

    private bool _isMoba;

    public void Open(bool isMoba = true, bool quickFinish = false)
    {
        _isMoba = isMoba;

        try
        {
            if (_isMoba)
            {
                this.transform.SetAsLastSibling();
                this.transform.SetParent(UITeamDetailsDynamicManager.Instance.transform.parent);
            }

            this.gameObject.SetActive(true);
            _score.text = "";

            if (GameManager.Exists && ((MobaGame.Exists && !MobaGame.Instance._inReplay) || !MobaGame.Exists))
            {
                if (isMoba)
                {
                    _club1.ShowIcon(MobaGame.Instance.GetTeam(0)._team.GetClub());
                    _club2.ShowIcon(MobaGame.Instance.GetTeam(1)._team.GetClub());
                }
                else
                {
                    _club1.ShowIcon( CSGameManager.Instance._teams[0]._teamData.GetClub());
                    _club2.ShowIcon( CSGameManager.Instance._teams[1]._teamData.GetClub());
                }
            }

            if (MobaGame.Exists && MobaGame.Instance._inReplay)
            {
                _club1.ShowIcon(MobaGame.Instance._recordData._club1);
                _club2.ShowIcon(MobaGame.Instance._recordData._club2);
            }

            if (isMoba)
            {
                for (int i = 0; i < MobaGame.Instance.GetTeam(0)._players.Length; i++)
                {
                    EMTeamMember m = MobaGame.Instance.GetPlayer(0,i)._teamMember;
                    _members1[i].Show(m);
                }

                for (int i = 0; i < MobaGame.Instance.GetTeam(1)._players.Length; i++)
                {
                    EMTeamMember m = MobaGame.Instance.GetPlayer(1, i)._teamMember;
                    _members2[i].Show(m);
                }
                MobaGame.Instance.ShowBlurEffect(true);
            }
            else
            {
                for (int i = 0; i < CSGameManager.Instance._teams[0]._players.Length; i++)
                {
                    EMTeamMember m = CSGameManager.Instance._teams[0]._players[i]._teamMember;
                    _members1[i].Show(m);
                }

                for (int i = 0; i < CSGameManager.Instance._teams[1]._players.Length; i++)
                {
                    EMTeamMember m = CSGameManager.Instance._teams[1]._players[i]._teamMember;
                    _members2[i].Show(m);
                }
                CSGameManager.Instance.ShowBlurEffect(true);
            }

            if (GameManager.Exists && (GameManager.Instance._gameMode != GameMode.Club || GameManager.Instance._game.gameType == EMGameType.MOBA))
                _tip.ShowText("STRINGS.CONFIG.MOBA_TIP.TIPS" + UnityEngine.Random.Range(1, 11));
            else _tip.ShowText("STRINGS.CONFIG.FPS_TIP.TIPS" + UnityEngine.Random.Range(1, 11));

            if (!quickFinish)
            {
                _bg.color = new Color(0, 0, 0, 0.8f);
                _progressSlider.value = 0;
                _boardTrans.anchoredPosition = new Vector2(0, _startY);
                StartCoroutine("Loading");
            }
            else
            {
                _bg.color = Color.black;
                _progressSlider.value = 1;
                _boardTrans.anchoredPosition = new Vector2(0, _targetY);
                if (OnFinishMatch != null)
                    OnFinishMatch();
            }
        }
        catch(System.Exception e)
        {
            if (OnFinishMatch != null)
                OnFinishMatch();

            Utility.LogError(e.Message + "\n" + e.StackTrace);
        }
    }

    public void RefreshScoreOnSimFinish(int score1, int score2)
    {
        if (!_isMoba)
        {
            if(score1 < 10 && score2 < 10)
                _score.text = score1 + "    -    " + score2;
            else if(score1 >= 10 && score2 >= 10)
            {
                _score.text = score1 + "  -  " + score2;
            }
            else if (score1 >= 10 && score2 < 10)
            {
                _score.text = score1 + "    -    " + score2 + "  ";
            }
            else if (score1 < 10 && score2 >= 10)
            {
                _score.text = score1 + "    -  " + score2;
            }
        }
    }

    IEnumerator Loading()
    {

        yield return new WaitForSeconds(1f);
        if (OnFinishMatch != null)
            OnFinishMatch();
        _progressSlider.value = 0;
        yield return new WaitForSeconds(0.1f);
        _progressSlider.value = 0.1f;
        yield return new WaitForSeconds(0.1f);
        _progressSlider.value = 0.3f;
        yield return new WaitForSeconds(0.2f);
        _progressSlider.value = 0.8f;
        yield return new WaitForSeconds(0.1f);
        _progressSlider.value = 0.9f;
    }

    public void Close()
    {
        if (_isMoba)
        {
            MobaGame.Instance.ShowBlurEffect(false);
            UITeamDetailsDynamicManager.Instance.Close();
            this.transform.SetParent(UITeamDetailsDynamicManager.Instance.transform);
        }
    }

    void Update()
    {
        Vector2 pos = Vector2.MoveTowards(_boardTrans.anchoredPosition, new Vector2(0, _targetY), _moveSpeed);
        _boardTrans.anchoredPosition = pos;
    }
}
