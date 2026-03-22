using UnityEngine;
using System.Collections;

public class PlayerData
{
    public string name;
    public string country;
    public string logo;
    public ClubData clubData;
    public TeamData[] teamDatas;

    public PlayerData(string clubName,string clubCountry, string clubLogo)
    {
        this.name = clubName;
        this.country = clubCountry;
        this.logo = clubLogo;

        teamDatas = new TeamData[1];
        teamDatas[0] = new TeamData();
        teamDatas[0].id = 1000000;
    }
}


public class EMPlayer
{
    
}
