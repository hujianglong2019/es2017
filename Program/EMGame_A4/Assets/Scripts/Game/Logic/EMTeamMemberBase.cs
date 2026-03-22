using System;
using System.Collections.Generic;


public enum TeamLineupType
{
    starting,
    bench
}

public partial class EMTeamMember
{
    public int leagueLevel;
    public bool follow;//关注

    public int mobaWarchessPosition = 0; //比赛 战棋站位
    public int mobaGameUseHero = 0;//比赛 用到的英雄ID
    public int mobaGameUseHeroSkill; //比赛 用到的英雄技巧ID
    public int mobaGameUseHeroSkillIndex;

    public EMGamePositionMoba MobaPosition
    {
        get
        {
            EMGamePositionMoba p = (EMGamePositionMoba)Enum.Parse(typeof(EMGamePositionMoba), _data.position[0]);
            return p;
        }
    }

    public List<EMGamePositionFPS> FpsPositon
    {
        get
        {
            List<EMGamePositionFPS> ps = new List<EMGamePositionFPS>();
            for (int i = 0; i < _data.position.Length; i++)
            {
                EMGamePositionFPS p = (EMGamePositionFPS)Enum.Parse(typeof(EMGamePositionFPS), _data.position[i]);
                ps.Add(p);
            }
            return ps;
        }
    }

    [NonSerialized]
    public Action OnMemberFollowChanged;

    public int Followers
    {
        get
        {
            return _data.fans;
        }

        set
        {
            _data.fans = value;

            if (_data.fans <= 0)
                _data.fans = 0;

            if (OnMemberFollowChanged != null)
                OnMemberFollowChanged();
        }
    }

    public int Age
    {
        get
        {
            string[] str = _data.birth.Split('.');

            int year = 0;
            int.TryParse(str[0],out year);

            if (GameManager.Exists && GameManager.Instance._game != null)
            {
                return GameManager.Instance._game.CurrentDate.Year - year;
            }

            return 2017 - year;

        }
    }


    /// <summary>
    /// 选手所在联赛等级
    /// </summary>
    /// <returns></returns>
    public int GetLeagueLevel()
    {
        if (GetTeam() == null)
            return leagueLevel;

        leagueLevel = GetTeam().GetCurrentLeague().Const.level;
        return leagueLevel;
    }

}