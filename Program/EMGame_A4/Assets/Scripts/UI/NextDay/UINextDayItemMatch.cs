using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;

public class UINextDayItemMatch : MonoBehaviour
{
    public UICompetitionIcon _competition;
    public UIClubIcon _team1;
    public Text _score;
    public UIClubIcon _team2; 

    public void ShowMatch(EMMatch matchData)
    {
        _team1.ShowIcon(matchData.Team1.GetClub());
        _team2.ShowIcon(matchData.Team2.GetClub());

        if(matchData.IsFriendMatch)
        {
            _competition.GetComponent<Image>().enabled = false;
            _competition._textMeshName.text =Language.Instance.GetText("STRINGS.UI.NEXTDAY.FRIENDLYMATCH");
        }
        else
        {
            _competition.GetComponent<Image>().enabled = true;
            _competition.Show( GameManager.Instance._game.GetCompetition(matchData.CompetitionId));
        }
    }
}
