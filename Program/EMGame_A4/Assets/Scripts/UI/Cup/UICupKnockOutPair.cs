using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UICupKnockOutPair : MonoBehaviour
{
    public RectTransform _team1Rect, _team2Rect;
    public RectTransform _lineLeft1, _lineLeft2, _lineDown;
    public UIClubIcon _team1Icon, _team2Icon;
    public Text _noTeam1, _noTeam2;
    public Text _score1, _score2;
    public Image _bg1, _bg2;
    public GameObject _isPlayer1, _isPlayer2;
    public GameObject _lineLoser;

    public Color _normal, _win;

	public void Show(List<EMMatch> matches, int phaseIndex, int groupIndex, int round, int team1, int team2)
    {
        _team1Rect.anchoredPosition = new Vector2(0, -UICupSchedule.RoundRectHeight / 4 * Mathf.Pow(2, round));
        _team2Rect.anchoredPosition = -_team1Rect.anchoredPosition;
        _lineLeft1.gameObject.SetActive(round > 0);
        _lineLeft2.gameObject.SetActive(round > 0);
        _lineDown.sizeDelta = new Vector2(81f * Mathf.Pow(2, round), 1.9f);

        _score1.text = "0";
        _score2.text = "0";
        _bg1.color = _normal;
        _bg2.color = _normal;

        if (team1 == 0) //待定
        {
            _team1Icon.gameObject.SetActive(false);
            _noTeam1.ShowText("STRINGS.UI.CHAMPION.UNDETERMINED");
        }
        else if(team1 < 0) //轮空
        {
            _team1Icon.gameObject.SetActive(false);
            _noTeam1.ShowText("STRINGS.UI.CHAMPION.KNOCKOUTBYE");
        }
        else
        {
            _noTeam1.ShowText("");
            _team1Icon.gameObject.SetActive(true);
            _team1Icon.ShowIcon(GameManager.Instance._game.GetTeam(team1).GetClub());
        }

        if (team2 == 0) //待定
        {
            _team2Icon.gameObject.SetActive(false);
            _noTeam2.ShowText("STRINGS.UI.CHAMPION.UNDETERMINED");
        }
        else if (team2 < 0) //轮空
        {
            _team2Icon.gameObject.SetActive(false);
            _noTeam2.ShowText("STRINGS.UI.CHAMPION.KNOCKOUTBYE");
        }
        else
        {
            _noTeam2.ShowText("");
            _team2Icon.gameObject.SetActive(true);
            _team2Icon.ShowIcon(GameManager.Instance._game.GetTeam(team2).GetClub());
        }

        if(team1 > 0 && team2 > 0)
        {
            if (null != matches)
            {
                foreach (var match in matches)
                {
                    if (match._team1IdIndex == team1 && match._team2IdIndex == team2)
                    {
                        if (match.IsEnd)
                        {
                            if (team1 == match.Team1Id)
                            {
                                _score1.text = match.Result.scroe[0].ToString();
                                _score2.text = match.Result.scroe[1].ToString();

                                if (match.Result.scroe[0] > match.Result.scroe[1])
                                    _bg1.color = _win;
                                else
                                    _bg2.color = _win;
                            }
                            else
                            {
                                _score1.text = match.Result.scroe[1].ToString();
                                _score2.text = match.Result.scroe[0].ToString();

                                if (match.Result.scroe[1] > match.Result.scroe[0])
                                    _bg1.color = _win;
                                else
                                    _bg2.color = _win;
                            }
                        }
                        else if(null != match.Result)
                        {
                            if (team1 == match.Team1Id)
                            {
                                _score1.text = match.Result.scroe[0].ToString();
                                _score2.text = match.Result.scroe[1].ToString();
                            }
                            else
                            {
                                _score1.text = match.Result.scroe[1].ToString();
                                _score2.text = match.Result.scroe[0].ToString();
                            }
                        }
                        break;
                    }
                }
            }
        }
        else if(team1 > 0 && team2 < 0)
        {
            _bg1.color = _win;
        }
        else if(team2 > 0 && team1 < 0)
        {
            _bg2.color = _win;
        }

        _isPlayer1.SetActive(GameManager.Instance._game.IsPlayerTeam(team1));
        _isPlayer2.SetActive(GameManager.Instance._game.IsPlayerTeam(team2));
        if (null != _lineLoser)
            _lineLoser.SetActive(false);
    }

    public void ShowDETFinal(EMMatch match)
    {
        Show(match);
        _lineLeft2.gameObject.SetActive(false);
        _lineLoser.SetActive(true);
    }

    public void ShowEmptyDETFinal()
    {
        ShowEmpty();
        _lineLeft2.gameObject.SetActive(false);
        _lineLoser.SetActive(true);
    }

    public void Show(EMMatch match)
    {
        _score1.text = "0";
        _score2.text = "0";
        _bg1.color = _normal;
        _bg2.color = _normal;

        int team1 = match.RealTeam1Id;
        int team2 = match.RealTeam2Id;

        if (team1 == 0) //待定
        {
            _team1Icon.gameObject.SetActive(false);
            _noTeam1.ShowText("STRINGS.UI.CHAMPION.UNDETERMINED");
        }
        else if (team1 < 0) //轮空
        {
            _team1Icon.gameObject.SetActive(false);
            _noTeam1.ShowText("STRINGS.UI.CHAMPION.KNOCKOUTBYE");
        }
        else
        {
            _noTeam1.ShowText("");
            _team1Icon.gameObject.SetActive(true);
            _team1Icon.ShowIcon(GameManager.Instance._game.GetTeam(team1).GetClub());
        }

        if (team2 == 0) //待定
        {
            _team2Icon.gameObject.SetActive(false);
            _noTeam2.ShowText("STRINGS.UI.CHAMPION.UNDETERMINED");
        }
        else if (team2 < 0) //轮空
        {
            _team2Icon.gameObject.SetActive(false);
            _noTeam2.ShowText("STRINGS.UI.CHAMPION.KNOCKOUTBYE");
        }
        else
        {
            _noTeam2.ShowText("");
            _team2Icon.gameObject.SetActive(true);
            _team2Icon.ShowIcon(GameManager.Instance._game.GetTeam(team2).GetClub());
        }


        if (match.IsEnd)
        {
            if (team1 == match.Team1Id)
            {
                _score1.text = match.Result.scroe[0].ToString();
                _score2.text = match.Result.scroe[1].ToString();

                if (match.Result.scroe[0] > match.Result.scroe[1])
                    _bg1.color = _win;
                else
                    _bg2.color = _win;
            }
            else
            {
                _score1.text = match.Result.scroe[1].ToString();
                _score2.text = match.Result.scroe[0].ToString();

                if (match.Result.scroe[1] > match.Result.scroe[0])
                    _bg1.color = _win;
                else
                    _bg2.color = _win;
            }
        }
        else if (team1 > 0 && team2 < 0)
        {
            _bg1.color = _win;
        }
        else if (team2 > 0 && team1 < 0)
        {
            _bg2.color = _win;
        }
        else if (null != match.Result)
        {
            if (team1 == match.Team1Id)
            {
                _score1.text = match.Result.scroe[0].ToString();
                _score2.text = match.Result.scroe[1].ToString();
            }
            else
            {
                _score1.text = match.Result.scroe[1].ToString();
                _score2.text = match.Result.scroe[0].ToString();
            }
        }

        _isPlayer1.SetActive(GameManager.Instance._game.IsPlayerTeam(team1));
        _isPlayer2.SetActive(GameManager.Instance._game.IsPlayerTeam(team2));
        if (null != _lineLoser)
            _lineLoser.SetActive(false);
    }

    public void ShowEmpty()
    {
        _score1.text = "0";
        _score2.text = "0";
        _bg1.color = _normal;
        _bg2.color = _normal;
        _team1Icon.gameObject.SetActive(false);
        _team2Icon.gameObject.SetActive(false);
        _noTeam1.ShowText("STRINGS.UI.CHAMPION.UNDETERMINED");
        _noTeam2.ShowText("STRINGS.UI.CHAMPION.UNDETERMINED");

        _isPlayer1.SetActive(false);
        _isPlayer2.SetActive(false);
        if(null != _lineLoser)
            _lineLoser.SetActive(false);
    }
}
