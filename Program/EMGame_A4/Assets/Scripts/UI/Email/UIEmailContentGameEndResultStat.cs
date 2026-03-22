using UnityEngine;
using System.Collections.Generic;

public class UIEmailContentGameEndResultStat : MonoBehaviour {

    public UIEmailContentGameEndResultStatItem[] _team1;
    public UIEmailContentGameEndResultStatItem[] _team2;

    public void Show(EMMatch.DMatchResultPerson[] team1, EMMatch.DMatchResultPerson[] team2)
    {
        int maxK = int.MinValue, minD = int.MaxValue, maxA = int.MinValue;
        List<int> indexK = new List<int>(), indexD = new List<int>(), indexA = new List<int>(); ;

        for (int i = 0; i < 10; i++)
        {
            int index = i >= 5 ? i - 5 : i;

            int k = i >= 5 ? team2[index].kill : team1[index].kill;
            if (k > maxK)
            {
                indexK.Clear();
                indexK.Add(i);
                maxK = k;
            }
            else if(k == maxK)
            {
                indexK.Add(i);
            }
            int d = i >= 5 ? team2[index].dead : team1[index].dead;
            if (d < minD)
            {
                indexD.Clear();
                indexD.Add(i);
                minD = d;
            }
            else if (d == minD)
            {
                indexD.Add(i);
            }
            int a = i >= 5 ? team2[index].assist : team1[index].assist;
            if (a > maxA)
            {
                indexA.Clear();
                indexA.Add(i);
                maxA = a;
            }
            else if (a == maxA)
            {
                indexA.Add(i);
            }
        }

        for (int i = 0; i < _team1.Length; i++)
        {
            _team1[i].Show(0 ,i, team1[i], new bool[] { indexK.Contains(i), indexD.Contains(i), indexA.Contains(i)});
        }

        for (int i = 0; i < _team2.Length; i++)
        {
            _team2[i].Show(1, i, team2[i], new bool[] { indexK.Contains(i+5), indexD.Contains(i+5), indexA.Contains(i+5)});
        }
    }
}
