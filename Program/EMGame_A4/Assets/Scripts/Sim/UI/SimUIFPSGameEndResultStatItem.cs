using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SimUIFPSGameEndResultStatItem : MonoBehaviour
{

    public Text _allDamage, _allSpend, _headShot, _accuracy, _awpAccuracy, _rating;
    
    public void Show(CSPlayer player, bool[]highLight, EMMatch.DMatchResultPerson[] team)
    {
        _allDamage.text = ((int)player._playerStatistics._allDamage).ToString("N0");
        _allSpend.text = player._playerStatistics._allSpend.ToString("N0");
        _headShot.text = (player._playerStatistics.GetCritRate() * 100).ToString("0.00") + "%";
        _accuracy.text = (player._playerStatistics.GetHitRate() * 100).ToString("0.00") + "%";
        _awpAccuracy.text = (player._playerStatistics.GetAWPHitRate() * 100).ToString("0.00") + "%";

        _rating.text = team[player._index].rating.ToString("0.00");

        _allDamage.color = highLight[0] ? Color.yellow : Color.white;
        _allSpend.color = highLight[1] ? Color.yellow : Color.white;
        _headShot.color = highLight[2] ? Color.yellow : Color.white;
        _accuracy.color = highLight[3] ? Color.yellow : Color.white;
        _awpAccuracy.color = highLight[4] ? Color.yellow : Color.white;
        _rating.color = highLight[5] ? Color.yellow : Color.white;
    } 
}
