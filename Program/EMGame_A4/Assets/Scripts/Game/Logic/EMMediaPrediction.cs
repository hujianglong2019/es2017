using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;
using LuaInterface;


public class EMMediaPredictionData
{
    public int team1Id;
    public int team2Id;
    public int team1Score;//比分预测暂时不用
    public int team2Score;
    public string mediaName;
    public string descriptionStr;

    //媒体预测
    public EMMediaPredictionData(EMMatch matchData)
    {
        int seed = matchData.Team1Id + matchData.Team2Id + matchData._date.DayOfYear;
        team1Id = matchData.Team1Id;
        team2Id = matchData.Team2Id;
        mediaName = LuaManager.Instance.GetMediaName(seed);

        EMTeam Team1 = GameManager.Instance._game.GetTeam(team1Id);
        EMTeam Team2 = GameManager.Instance._game.GetTeam(team2Id);
        bool isMoba = Team1._data.game == EMGameType.MOBA;

        int winType = 1;

        float t1Overall = Team1.GetTeamOverall();
        float t2Overall = Team2.GetTeamOverall();

        //float current = UnityEngine.Random.Range(0f, t1Overall + t2Overall);
        //t1 win
        if (t2Overall < t1Overall)
        {
            if (isMoba)
            {
                team1Score = 1;
                team2Score = 0;
            }
            else
            {
                team1Score = 16;
                team2Score = UnityEngine.Random.Range(0, 16);
            }
            float num = (t1Overall - t2Overall) / t2Overall;
            if (num <= 0.025f)
            {
                winType = 3;
            }
            else if (num > 0.025f && num <= 0.05f)
            {
                winType = 2;
            }
            else
            {
                winType = 1;
            }
        }
        //t2 win
        else
        {
            if (isMoba)
            {
                team1Score = 0;
                team2Score = 1;
            }
            else
            {
                team2Score = 16;
                team1Score = UnityEngine.Random.Range(0, 16);
            }
            float num = (t2Overall - t1Overall) / t1Overall;
            if (num <= 0.025f)
            {
                winType = 3;
            }
            else if (num >= 0.025f && num <= 0.05f)
            {
                winType = 2;
            }
            else
            {
                winType = 1;
            }
        }

        bool win = true;
        if(team1Score > team2Score)
        {
            //if(isMoba)
            //{
            //    winType = (new System.Random(seed)).Next(1, 3);
            //}
            //else
            //{
            //    if(team1Score - team2Score >= 8) //大胜
            //    {
            //        winType = 1;
            //    }
            //    else if(team1Score - team2Score >= 3) //胜
            //    {
            //        winType = 2;
            //    }
            //    else //险胜
            //    {
            //        winType = 3;
            //    }
            //}
        }
        else
        {
            win = false;
            //if (isMoba)
            //{
            //    winType = (new System.Random(seed)).Next(1, 3);
            //}
            //else
            //{
            //    if (team2Score - team1Score >= 8) //大胜
            //    {
            //        winType = 1;
            //    }
            //    else if (team2Score - team1Score >= 3) //胜
            //    {
            //        winType = 2;
            //    }
            //    else //险胜
            //    {
            //        winType = 3;
            //    }
            //}
        }

        //经测试 FPS的胜负主要是由枪法属性决定的 所以预测改为基于枪法属性总和来判断 zjq
        if (!isMoba)
        {
            float marksmanship1 = Team1.GetTeamSingleAbilityAll(0);
            float marksmanship2 = Team2.GetTeamSingleAbilityAll(0);
            float diff = 0;

            if(marksmanship1 > marksmanship2)
            {
                win = true;
                diff = (marksmanship1 - marksmanship2) / marksmanship2;
                //Debug.LogError("枪法差距 : " + diff);
                if(diff > 0.2f)
                {
                    winType = 1;
                }
                else if(diff > 0.1f && diff <= 0.2f)
                {
                    winType = 2;
                }
                else
                {
                    winType = 3;
                }
            }
            else
            {
                win = false;
                diff = (marksmanship2 - marksmanship1) / marksmanship1;
                //Debug.LogError("枪法差距 : " + diff);
                if (diff > 0.2f)
                {
                    winType = 1;
                }
                else if (diff > 0.1f && diff <= 0.2f)
                {
                    winType = 2;
                }
                else
                {
                    winType = 3;
                }
            }
        }

        LuaManager.CfgMediaPrediction data = LuaManager.Instance.GetMediaPrediction(winType,seed);
        string str = Language.Instance.GetText(data.description);
        string desStr;
        if(win)
            desStr = string.Format(str, matchData.Team1.GetName(), matchData.Team2.GetName());
        else
            desStr = string.Format(str, matchData.Team2.GetName(), matchData.Team1.GetName());
        this.descriptionStr = desStr;
    }
}

public class EMMediaPrediction : SingletonSpawningMonoBehaviour<EMMediaPrediction>
{
    protected override void Awake()
    {
        base.Awake();
    }

    public List<EMMediaPredictionData> GetMediaPrediction(EMMatch matchData)
    {
        List<EMMediaPredictionData> media = new List<EMMediaPredictionData>();
        EMMediaPredictionData data1 = new EMMediaPredictionData(matchData);
        media.Add(data1);
        return media;
    }

    public string GetMatchStatus(EMMatch matchData)
    {
        return "";
    }
}
