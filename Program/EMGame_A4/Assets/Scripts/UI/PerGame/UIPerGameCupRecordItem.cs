using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIPerGameCupRecordItem : MonoBehaviour
{

    public UIClubIcon _team1, _team2;
    public GameObject _team1Win, _team2Win;
    public Text _index;

    public void Show(EMMatch match, int index)
    {
        _team1.ShowIcon(match.Team1.GetClub());
        _team2.ShowIcon(match.Team2.GetClub());
        _index.text = (index + 1).ToString();

        bool team1Win = match.Result.history[index] == 0;
        _team1Win.SetActive(team1Win);
        _team2Win.SetActive(!team1Win);
    }
}
