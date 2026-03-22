using System;
using System.Collections.Generic;


 
public partial class EMTeamMember
{
    public List<int> moraleTeamBuildingJoined; //最近参加过的士气团建
    public List<int> emotionTeamBuildingJoined; //最近参加的情绪调解团建

    public void ResetTeamBuilding()
    {
        moraleTeamBuildingJoined = new List<int>();
        emotionTeamBuildingJoined = new List<int>();
    }

    public void ContinueTeamBuilding()
    {
        ///团建
        for (int i = moraleTeamBuildingJoined.Count - 1; i >= 0; i--)
        {
            moraleTeamBuildingJoined[i]++;
            if (moraleTeamBuildingJoined[i] >= 5) //记录最近5天内的士气团建数量
            {
                moraleTeamBuildingJoined.RemoveAt(i);
            }
        }
    }

}