using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UICupRoundRobinRecordItem : MonoBehaviour
{
    public UIClubIcon _club1, _club2;
    public GameObject _undetermined1, _undetermined2;
    public Text _score;
    public Text _competitionSystem;
    public Text _time;
    public Image _bg;
    public Color _normal, _isPlayer;
    public GameObject _player;

    public void Show(int index, EMMatch match, LuaManager.CfgCupPhase cfgPhase)
    {
        if (match._team1IdIndex > 0)
        {
            _club1.ShowIcon(GameManager.Instance._game.GetTeam(match._team1IdIndex).GetClub());
            _club1.gameObject.SetActive(true);
            _undetermined1.SetActive(false);
        }
        else
        {
            _club1.gameObject.SetActive(false);
            _undetermined1.SetActive(true);
        }

        if(match._team2IdIndex > 0)
        {
            _club2.ShowIcon(GameManager.Instance._game.GetTeam(match._team2IdIndex).GetClub());
            _club2.gameObject.SetActive(true);
            _undetermined2.SetActive(false);
        }
        else
        {
            _club2.gameObject.SetActive(false);
            _undetermined2.SetActive(true);
        }

        bool team2IsPlayer = GameManager.Instance._game.IsPlayerTeam(match._team2IdIndex);
        if (GameManager.Instance._game.IsPlayerTeam(match._team1IdIndex) || team2IsPlayer)
        {
            _player.SetActive(true);
        }
        else
        {
            _player.SetActive(false);
        }
        _bg.color = index % 2 == 0 ? _normal : _isPlayer;

        if (null != match.Result)
        {
            if (team2IsPlayer)
                _score.text = match.Result.scroe[1].ToString() + "-" + match.Result.scroe[0].ToString();
            else
                _score.text = match.Result.scroe[0].ToString() + "-" + match.Result.scroe[1].ToString();
        }
        else
            _score.text = "0-0";

        _competitionSystem.text = cfgPhase.system[0].ToString();
        _time.text = Utility.FormatDateTime(match._date);
    }
}
