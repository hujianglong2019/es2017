using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UICupRoundRobinTeamItem : MonoBehaviour
{
    public GameObject _no;
    public UIClubIcon _clubIcon;
    public Text _rank;
    public Image _rankBg;
    public Text _record;
    public Text _score;
    public Text _result;
    public GameObject _isPlayer;

    public Color _bgPromotion, _bgElimination, _textPromotion, _textElimination;

    public void Show(EMCup.EMCupPhaseTeam team, int rank, bool finished, bool promote, bool lastPhase, int bonusRank)
    {
        if (lastPhase)
        {
            if(finished)
            {
                _rankBg.color = _bgPromotion;
                _result.color = _textPromotion;
                if (rank == 1)
                    _result.ShowText("1st");
                else if(rank == 2)
                    _result.ShowText("2nd");
                else if(bonusRank >= 3 && rank == 3)
                    _result.ShowText("3rd");
                else
                    _result.ShowText("");
            }
            else
            {
                _rankBg.color = _bgElimination;
                _result.ShowText("");
            }
        }
        else
        {
            if (promote)
            {
                _rankBg.color = _bgPromotion;
                _result.color = _textPromotion;
                if (finished)
                {
                    _result.ShowText("STRINGS.UI.CHAMPION.PROMOTED");
                }
                else
                {
                    _result.ShowText("STRINGS.UI.CHAMPION.TOBEPROMOTED");
                }
            }
            else
            {
                _rankBg.color = _bgElimination;
                _result.color = _textElimination;
                if (finished)
                {
                    _result.ShowText("STRINGS.UI.CHAMPION.ELIMINATE");
                }
                else
                {
                    _result.ShowText("STRINGS.UI.CHAMPION.TOBEELIMINATED");
                }
            }
        }

        _rank.text = rank.ToString();
        if (team._teamId == 0)
        {
            _no.SetActive(true);
            _clubIcon.gameObject.SetActive(false);
            _score.text = "";
            _record.text = "";
        }
        else
        {
            _no.SetActive(false);
            _clubIcon.gameObject.SetActive(true);
            _clubIcon.ShowIcon(GameManager.Instance._game.GetTeam(team._teamId).GetClub());
            _score.text = team._score.ToString();
            _record.text = team._win.ToString() + "-" + team._lose.ToString();
        }

        _isPlayer.SetActive(GameManager.Instance._game.IsPlayerTeam(team._teamId));
    }
}
