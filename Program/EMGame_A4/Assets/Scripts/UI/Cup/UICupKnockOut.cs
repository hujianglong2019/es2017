using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UICupKnockOut : MonoBehaviour
{
    public bool _isDET;
    public float _titleHeight;

    public ScrollRect _scroll;
    public UICupKnockOutRoundTitle _title;
    public RectTransform _roundContainer;
    public RectTransform _pairs, _winner;

    private Transform _mainContainer;
    private List<RectTransform> _roundRectTransforms;
    private List<List<int>> _roundTeams;

    private bool _init;
    protected Vector2 _minSize;

    void Init()
    {
        if(!_init)
        {
            _minSize = _scroll.content.sizeDelta;
            _mainContainer = _scroll.content.Find("Container");
            _init = true;
        }
    }

    public void Show(EMCup cup, int phaseIndex, int groupIndex)
    {
        Init();

        ReBuild(cup, phaseIndex, groupIndex);
    }

    void ReBuild(EMCup cup, int phaseIndex, int groupIndex)
    {
        if (null == _roundRectTransforms)
            _roundRectTransforms = new List<RectTransform>();

        for (int i = 0; i < _roundRectTransforms.Count; i ++)
        {
            DestroyImmediate(_roundRectTransforms[i].gameObject);
        }

        _roundRectTransforms = new List<RectTransform>();

        LuaManager.CfgCup cfgCup = cup.Const;
        LuaManager.CfgCupPhase cfgCupPhase = cup.PhaseConst(cfgCup.phase[phaseIndex][groupIndex]);

        //数据
        int rounds = 0;
        int total = Utility.GetMinPowerOf2(cfgCupPhase.teamCount / (cfgCupPhase.type == EMCupCompetitionType.TIDET ? 2 : 1), out rounds);
        int totalRound = rounds;
        if (cfgCupPhase.rounds > 0 && cfgCupPhase.rounds <= rounds)
            rounds = cfgCupPhase.rounds;

        GenerateEmptyRoundTeams(rounds, totalRound);
        _title.Show(cfgCupPhase, rounds, totalRound, _isDET);
        if (cup.phases.Count <= phaseIndex || cup.phases[phaseIndex]._group.Count == 0 || cup.phases[phaseIndex]._group[groupIndex]._team.Count == 0) //未确定参赛队伍，全部显示待定
        {
        }
        else
        {
            if (cup.phases[phaseIndex]._group[groupIndex]._commonMatch.Count == 0)
            {
                int tCount = cfgCupPhase.type == EMCupCompetitionType.TIDET ? cup.phases[phaseIndex]._group[groupIndex]._team.Count / 2 : cup.phases[phaseIndex]._group[groupIndex]._team.Count;
                for (int i = 0; i < tCount; i++)
                {
                    _roundTeams[0][i] = cup.phases[phaseIndex]._group[groupIndex]._team[i]._teamId;
                }
            }
            else
            {
                for (int i = 0; i < cup.phases[phaseIndex]._group[groupIndex]._commonMatch.Count; i++) //显示确定比赛的队伍
                {
                    int index = 0;
                    for (int j = 0; j < cup.phases[phaseIndex]._group[groupIndex]._commonMatch[i].Count; j++)
                    {
                        _roundTeams[i][index] = cup.phases[phaseIndex]._group[groupIndex]._commonMatch[i][j]._team1IdIndex;
                        index++;
                        _roundTeams[i][index] = cup.phases[phaseIndex]._group[groupIndex]._commonMatch[i][j]._team2IdIndex;
                        index++;
                    }
                }

                int r = _isDET ? rounds + 1 : rounds;
                for (int i = 0; i < cup.phases[phaseIndex]._group[groupIndex]._commonMatch[r - 1].Count; i++)
                {
                    if(cup.phases[phaseIndex]._group[groupIndex]._commonMatch[r - 1][i].IsEnd)
                    {
                        int[] score = cup.phases[phaseIndex]._group[groupIndex]._commonMatch[r - 1][i].Result.scroe;
                        _roundTeams[r][i] = score[0] > score[1] ? cup.phases[phaseIndex]._group[groupIndex]._commonMatch[r - 1][i].Team1Id : cup.phases[phaseIndex]._group[groupIndex]._commonMatch[r - 1][i].Team2Id;
                    }
                }
            } 
        }

        //UI
        int mCount = _isDET ? _roundTeams.Count - 1 : _roundTeams.Count;
        float width = UICupSchedule.RoundRectWidth * _roundTeams.Count;
        float height = UICupSchedule.RoundRectHeight * _roundTeams[0].Count / 2 + _titleHeight;
        if (width < _minSize.x) width = _minSize.x;
        if (height < _minSize.y) height = _minSize.y;
        _scroll.content.sizeDelta = new Vector2(width, height);
        for (int i = 0; i < mCount; i++) //轮
        {
            if (i < mCount - 1)
            {
                RectTransform r = Instantiate(_roundContainer, Vector3.zero, Quaternion.identity) as RectTransform;
                _roundRectTransforms.Add(r);
                r.SetParent(_mainContainer);
                r.localScale = Vector3.one;
                r.localPosition = Vector3.zero;
                r.anchoredPosition = new Vector2(UICupSchedule.RoundRectWidth * i, 0);
                r.sizeDelta = new Vector2(UICupSchedule.RoundRectWidth, UICupSchedule.RoundRectHeight * _roundTeams[0].Count / 2);
                r.gameObject.SetActive(true);
                for (int j = 0; j < _roundTeams[i].Count; j += 2)
                {
                    RectTransform t = Instantiate(_pairs, Vector3.zero, Quaternion.identity) as RectTransform;
                    t.SetParent(r);
                    t.localScale = Vector3.one;
                    t.localPosition = Vector3.zero;
                    t.gameObject.SetActive(true);
                    t.sizeDelta = new Vector2(UICupSchedule.RoundRectWidth, UICupSchedule.RoundRectHeight * Mathf.Pow(2, i));
                    t.anchoredPosition = new Vector2(0, -t.sizeDelta.y * j / 2);
                    if(phaseIndex < cup.phases.Count && groupIndex < cup.phases[phaseIndex]._group.Count && i < cup.phases[phaseIndex]._group[groupIndex]._match.Count)
                        t.GetComponent<UICupKnockOutPair>().Show(cup.phases[phaseIndex]._group[groupIndex]._match[i], phaseIndex, groupIndex, i, _roundTeams[i][j], _roundTeams[i][j + 1]);
                    else
                        t.GetComponent<UICupKnockOutPair>().Show(null, phaseIndex, groupIndex, i, _roundTeams[i][j], _roundTeams[i][j + 1]);
                }
            }
            else
            {
                if (rounds == totalRound)
                {
                    int num = i;
                    if (_isDET)
                    {
                        RectTransform final = Instantiate(_roundContainer, Vector3.zero, Quaternion.identity) as RectTransform;
                        _roundRectTransforms.Add(final);
                        final.SetParent(_mainContainer);
                        final.localPosition = Vector3.zero;
                        final.localScale = Vector3.one;
                        final.anchoredPosition = new Vector2(UICupSchedule.RoundRectWidth * num, 0);
                        final.gameObject.SetActive(true);
                        RectTransform t = Instantiate(_pairs, Vector3.zero, Quaternion.identity) as RectTransform;
                        t.SetParent(final);
                        t.localScale = Vector3.one;
                        t.localPosition = Vector3.zero;
                        t.gameObject.SetActive(true);
                        t.anchoredPosition = new Vector2(0, -UICupSchedule.RoundRectHeight * _roundTeams[0].Count / 4 + 40);
                        if (phaseIndex < cup.phases.Count && groupIndex < cup.phases[phaseIndex]._group.Count && 0 < cup.phases[phaseIndex]._group[groupIndex]._match.Count)
                        {
                            List<EMMatch> ml = cup.phases[phaseIndex]._group[groupIndex]._match[cup.phases[phaseIndex]._group[groupIndex]._match.Count - 1];
                            t.GetComponent<UICupKnockOutPair>().ShowDETFinal(ml[ml.Count - 1]);
                        }
                        else
                            t.GetComponent<UICupKnockOutPair>().ShowEmptyDETFinal();
                        num++;
                    }
                    RectTransform wr = Instantiate(_roundContainer, Vector3.zero, Quaternion.identity) as RectTransform;
                    _roundRectTransforms.Add(wr);
                    wr.SetParent(_mainContainer);
                    wr.localPosition = Vector3.zero;
                    wr.localScale = Vector3.one;
                    wr.anchoredPosition = new Vector2(UICupSchedule.RoundRectWidth * num, 0);
                    wr.sizeDelta = new Vector2(UICupSchedule.RoundRectWidth, UICupSchedule.RoundRectHeight * _roundTeams[0].Count / 2);
                    wr.gameObject.SetActive(true);
                    RectTransform w = Instantiate(_winner, Vector3.zero, Quaternion.identity) as RectTransform;
                    w.SetParent(wr);
                    w.localScale = Vector3.one;
                    //w.sizeDelta = new Vector2(UICupSchedule.RoundRectWidth, UICupSchedule.RoundRectHeight * Mathf.Pow(2, i));
                    if (_isDET)
                        w.anchoredPosition = new Vector2(0, -40);
                    else
                        w.anchoredPosition = Vector2.zero;
                    w.GetComponent<UICupKnockOutWinner>().Show(_roundTeams[num][0]);
                    w.gameObject.SetActive(true);
                }
            }
        }
    }

    void GenerateEmptyRoundTeams(int rounds, int totalRound)
    {
        _roundTeams = new List<List<int>>();
        for (int i = totalRound; i >= totalRound - rounds; i--)
        {
            List<int> teams = new List<int>();
            for(int j = 0; j < Mathf.Pow(2, i); j ++)
            {
                teams.Add(0);
            }
            _roundTeams.Add(teams);
        }

        if(totalRound > rounds)
        {
            List<int> teams = new List<int>();
            for (int j = 0; j < Mathf.Pow(2, totalRound - rounds - 1); j++)
            {
                teams.Add(0);
            }
            _roundTeams.Add(teams);
        }
        else
        {
            if(_isDET)
            {
                _roundTeams[_roundTeams.Count - 1].Add(0);
                _roundTeams.Add(new List<int> { 0 });
            }
        }
    }

    void GenerateEmptyDETLoserRoundTeams(int rounds, out int realRounds)
    {
        _roundTeams = new List<List<int>>();

        //第一轮
        realRounds = 1;
        _roundTeams.Add(new List<int>());
        for (int i = 0; i < Mathf.Pow(2, rounds - 1); i++)
        {
            _roundTeams[0].Add(0);
        }

        //中间轮
        for (int i = 1; i < rounds - 1; i++)
        {
            List<int> r1 = new List<int>();
            for (int j = 0; j < _roundTeams[_roundTeams.Count - 1].Count; j++)
            {
                r1.Add(0);
            }
            _roundTeams.Add(r1);

            r1 = new List<int>();
            for (int j = 0; j < _roundTeams[_roundTeams.Count - 1].Count / 2; j++)
            {
                r1.Add(0);
            }
            _roundTeams.Add(r1);

            realRounds += 2;
        }

        //最后一轮
        _roundTeams.Add(new List<int>());
        _roundTeams[_roundTeams.Count - 1].Add(0);
        _roundTeams[_roundTeams.Count - 1].Add(0);
        realRounds++;
    }
}
