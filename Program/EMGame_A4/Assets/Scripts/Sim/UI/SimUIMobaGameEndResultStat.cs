using UnityEngine;
using System.Collections;

public class SimUIMobaGameEndResultStat : MonoBehaviour
{

    public SimUIMobaGameEndResultStatItem[] _team1, _team2;

    public void Show()
    {
        float maxEco = float.MinValue, maxLastHit = float.MinValue, maxOutPut = float.MinValue, maxSuffer = float.MinValue, maxRating = float.MinValue, maxRating1 = float.MinValue, maxRating2 = float.MinValue;
        int indexEco = -1, indexLastHit = -1, indexOutPut = -1, indexSuffer = -1, indexRating = -1, indexRating1 = -1, indexRating2 = -1;

        EMMatch.DMatchResultPerson[] team1 = MobaGame.Instance._match.Result.GetTargetTeam1Player(MobaGame.Instance._match.Result.history.Count - 1);
        EMMatch.DMatchResultPerson[] team2 = MobaGame.Instance._match.Result.GetTargetTeam2Player(MobaGame.Instance._match.Result.history.Count - 1);

        for (int i = 0; i < 10; i++)
        {
            int index = i >= 5 ? i - 5 : i;

            float eco = i >= 5 ? MobaGame.Instance.GetPlayer(1, index).GoldHave : MobaGame.Instance.GetPlayer(0, index).GoldHave;
            if (eco > maxEco)
            {
                maxEco = eco;
                indexEco = i;
            }
            

            float lastHit = i >= 5 ? MobaGame.Instance.GetPlayer(1, index)._playerStatistics.killCreep : MobaGame.Instance.GetPlayer(0, index)._playerStatistics.killCreep;
            if (lastHit > maxLastHit)
            {
                maxLastHit = lastHit;
                indexLastHit = i;
            }

            float outPut = i >= 5 ? MobaGame.Instance.GetPlayer(1, index).OutPut : MobaGame.Instance.GetPlayer(0, index).OutPut;
            if(outPut > maxOutPut)
            {
                maxOutPut = outPut;
                indexOutPut = i;
            }

            float suffer = i >= 5 ? MobaGame.Instance.GetPlayer(1, index).SufferDamage : MobaGame.Instance.GetPlayer(0, index).SufferDamage;
            if (suffer > maxSuffer)
            {
                maxSuffer = suffer;
                indexSuffer = i;
            }

            float rating = i >= 5 ? MobaGame.Instance.GetPlayer(1, index)._playerStatistics.Rating : MobaGame.Instance.GetPlayer(0, index)._playerStatistics.Rating;
            if (rating > maxRating)
            {
                maxRating = rating;
                indexRating = i;
            }
            if(i < 5)
            {
                if (rating > maxRating1)
                {
                    maxRating1 = rating;
                    indexRating1 = index;
                }
                else if(rating == maxRating1)
                {
                    if(MobaGame.Instance.GetPlayer(0, index).GoldHave > MobaGame.Instance.GetPlayer(0, indexRating1).GoldHave)
                    {
                        maxRating1 = rating;
                        indexRating1 = index;
                    }
                }
            }
            else
            {
                if (rating > maxRating2)
                {
                    maxRating2 = rating;
                    indexRating2 = index;
                }
                else if (rating == maxRating2)
                {
                    if (MobaGame.Instance.GetPlayer(1, index).GoldHave > MobaGame.Instance.GetPlayer(1, indexRating2).GoldHave)
                    {
                        maxRating2 = rating;
                        indexRating2 = index;
                    }
                }
            }
        }

        for (int i = 0; i < _team1.Length; i++)
        {
            _team1[i].Show(MobaGame.Instance.GetPlayer(0, i), new bool[] {i == indexEco, i== indexLastHit, i == indexOutPut, i == indexSuffer, i == indexRating, i == indexRating1}, team1);
        }

        for (int i = 0; i < _team2.Length; i++)
        {
            _team2[i].Show(MobaGame.Instance.GetPlayer(1, i), new bool[] {i + 5 == indexEco, i +5 == indexLastHit, i + 5 == indexOutPut, i + 5 == indexSuffer, i + 5 == indexRating, i == indexRating2}, team2);
        }
    }
}
