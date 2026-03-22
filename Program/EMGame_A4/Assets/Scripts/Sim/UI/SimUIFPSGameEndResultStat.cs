using UnityEngine;
using System.Collections;

public class SimUIFPSGameEndResultStat : MonoBehaviour
{

    public SimUIFPSGameEndResultStatItem[] _team1, _team2;
    EMMatch.DMatchResultPerson[] team1;
    EMMatch.DMatchResultPerson[] team2;

    public void Show()
    {
        float maxAllDamage = float.MinValue, maxAllSpend = float.MinValue, maxCritRate = float.MinValue, maxHitRate = float.MinValue, maxAWPHitRate = float.MinValue, maxRating = float.MinValue;
        int indexAllDamage = -1, indexAllSpend = -1, indexCritRate = -1, indexAWPHitRate = -1, indexHitRate = -1, indexRating = -1;

        EMMatch.DMatchResult result = GameManager.Instance._game.CurrentMatch.Result;
        team1 = result.GetTargetTeam1Player(result.history.Count - 1);
        team2 = result.GetTargetTeam2Player(result.history.Count - 1);

        for (int i = 0; i < 10; i++)
        {
            int index = i >= 5 ? i - 5 : i;

            float damage = i >= 5 ? CSGameManager.Instance._teams[1]._players[index]._playerStatistics._allDamage : CSGameManager.Instance._teams[0]._players[index]._playerStatistics._allDamage;
            if (damage > maxAllDamage)
            {
                maxAllDamage = damage;
                indexAllDamage = i;
            }

            float spend = i >= 5 ? CSGameManager.Instance._teams[1]._players[index]._playerStatistics._allSpend : CSGameManager.Instance._teams[0]._players[index]._playerStatistics._allSpend;
            if (spend > maxAllSpend)
            {
                maxAllSpend = spend;
                indexAllSpend = i;
            }

            float hitRate = i >= 5 ? CSGameManager.Instance._teams[1]._players[index]._playerStatistics.GetHitRate() : CSGameManager.Instance._teams[0]._players[index]._playerStatistics.GetHitRate();
            if (hitRate > maxHitRate)
            {
                maxHitRate = hitRate;
                indexHitRate = i;
            }

            float awpHitRate = i >= 5 ? CSGameManager.Instance._teams[1]._players[index]._playerStatistics.GetAWPHitRate() : CSGameManager.Instance._teams[0]._players[index]._playerStatistics.GetAWPHitRate();
            if (awpHitRate > maxAWPHitRate)
            {
                maxAWPHitRate = awpHitRate;
                indexAWPHitRate = i;
            }

            float critRate = i >= 5 ? CSGameManager.Instance._teams[1]._players[index]._playerStatistics.GetCritRate() : CSGameManager.Instance._teams[0]._players[index]._playerStatistics.GetCritRate();
            if (critRate > maxCritRate)
            {
                maxCritRate = critRate;
                indexCritRate = i;
            }

            float rating = i >= 5 ? GetPlayerRating(1, index) : GetPlayerRating(0, index);
            if (rating > maxRating)
            {
                maxRating = rating;
                indexRating = i;
            }
        }

        for (int i = 0; i < _team1.Length; i++)
        {
            _team1[i].Show( CSGameManager.Instance._teams[0]._players[i], new bool[] { i == indexAllDamage, i == indexAllSpend, i == indexCritRate, i == indexHitRate, i == indexAWPHitRate, i == indexRating }, team1);
        }

        for (int i = 0; i < _team2.Length; i++)
        {
            _team2[i].Show( CSGameManager.Instance._teams[1]._players[i], new bool[] { i + 5 == indexAllDamage, i + 5 == indexAllSpend, i + 5 == indexCritRate, i + 5 == indexHitRate, i + 5 == indexAWPHitRate, i + 5 == indexRating }, team2);
        }
    }

    float GetPlayerRating(int teamIndex, int playerIndex)
    {
        if (teamIndex == 0)
            return team1[playerIndex].rating;
        else
            return team2[playerIndex].rating;
    }
}
