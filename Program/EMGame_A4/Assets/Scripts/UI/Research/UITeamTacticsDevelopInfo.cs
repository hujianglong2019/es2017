using UnityEngine;
using System.Collections.Generic;

public class UITeamTacticsDevelopInfo : MonoBehaviour
{
    public float _height = 128;

    public RectTransform _totalMine, _total, _totalBest;
    public RectTransform[] _mine, _average, _best;

    public UITeamTacticsDevelopInfoDetail _hintDetail;

    private List<EMTeam> _teams;
    private List<List<float>> _ability;

    public void Show()
    {
        EMTeam playerTeam = GameManager.Instance._game.GetPlayerTeam();
        _teams = new List<EMTeam>();
        foreach(var t in playerTeam.GetCurrentLeague().GetCurrentSeason()._teams)
        {
            _teams.Add(GameManager.Instance._game.GetTeam(t));
        }
        _ability = new List<List<float>>();
        for (int i = 0; i < 5; i++)
        {
            List<float> posAbility = new List<float>();
            _ability.Add(posAbility);
            if (i < playerTeam._data.members.Count)
            {
                float h = _height * GameManager.Instance._game.GetTeamMember(playerTeam._data.members[i]).MemberSkillCost / 100;
                if (h > _height) h = _height;
                _mine[i].sizeDelta = new Vector2(h, _mine[i].sizeDelta.y);
            }
            else
                _mine[i].sizeDelta = new Vector2(0, _mine[i].sizeDelta.y);
            float value = 0;
            foreach (var team in _teams)
            {
                float v = 0; 
                if (team._data.members.Count > i)
                    v = GameManager.Instance._game.GetTeamMember(team._data.members[i]).MemberSkillCost;

                if (v > 100)
                    v = 100;

                value += v;
                posAbility.Add(v);
            }
            _average[i].sizeDelta = new Vector2(_height * value / 100 / _teams.Count, _average[i].sizeDelta.y);
        }

        float mineHeight = 0;
        foreach(var item in _mine)
        {
            mineHeight += item.sizeDelta.x;
        }
        float mainH = mineHeight / _mine.Length;
        if (mainH > _height) mainH = _height;
        _totalMine.sizeDelta = new Vector2(mainH, _totalMine.sizeDelta.y);

        float averageHeight = 0;
        foreach (var item in _average)
        {
            averageHeight += item.sizeDelta.x;
        }
        _total.sizeDelta = new Vector2(averageHeight / _average.Length, _total.sizeDelta.y);

        for(int i = 0; i < _best.Length; i ++)
        {
            float best = 0;
            foreach (var item in _ability[i])
            {
                if (item > best)
                    best = item;
            }
            float h = _height * best / 100;
            if (h > _height) h = _height;
            _best[i].sizeDelta = new Vector2(h, _best[i].sizeDelta.y);
        }
        float bestTeam = 0;
        for (int i = 0; i < _teams.Count; i++)
        {
            float value = 0;
            foreach (var item in _ability)
            {
                value += item[i];
            }
            if (value > bestTeam)
                bestTeam = value;
        }
        float bestH = _height * bestTeam / 5 / 100;
        if (bestH > _height) bestH = _height;
        _totalBest.sizeDelta = new Vector2(bestH, _totalBest.sizeDelta.y);
    }

    public void ShowHint(Transform target, int index)
    {
        List<int> rank = new List<int>();
        List<float> ability = new List<float>();
        for (int i = 0; i < _teams.Count; i++)
        {
            rank.Add(i);
        }

        if(index >= 0)
        {
            List<List<float>> value = Utility.Clone(_ability);
            for (int i = 0; i < value[index].Count - 1; i++)
            {
                for (int j = 0; j < value[index].Count - 1 - i; j++)
                {
                    if (value[index][j] < value[index][j + 1])
                    {
                        float temp = value[index][j + 1];
                        value[index][j + 1] = value[index][j];
                        value[index][j] = temp;
                        int r = rank[j + 1];
                        rank[j + 1] = rank[j];
                        rank[j] = r;
                    }
                }
            }
            ability = value[index];
        }
        else
        {
            ability = new List<float>();
            for (int i = 0; i < _teams.Count; i++)
            {
                float v = 0;
                for (int j = 0; j < 5; j++)
                {
                    v += _ability[j][i];
                }
                ability.Add(v);
            }
            for (int i = 0; i < ability.Count - 1; i++)
            {
                for (int j = 0; j < ability.Count - 1 - i; j++)
                {
                    if (ability[j] < ability[j + 1])
                    {
                        float temp = ability[j + 1];
                        ability[j + 1] = ability[j];
                        ability[j] = temp;
                        int r = rank[j + 1];
                        rank[j + 1] = rank[j];
                        rank[j] = r;
                    }
                }
            }
        }
        _hintDetail.Show(target, _teams, rank, ability);
    }

    public int GetTeamIndex(List<EMTeam> teams, EMTeam team)
    {
        for(int i = 0; i < teams.Count; i ++)
        {
            if (teams[i]._data.id == team._data.id)
                return i;
        }
        return 0;
    }

    public void HideHint()
    {
        _hintDetail.Hide();
    }

    void OnDisable()
    {
        HideHint();
    }
}
