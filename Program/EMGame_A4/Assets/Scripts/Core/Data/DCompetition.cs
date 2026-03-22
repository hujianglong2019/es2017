using System;
using System.Collections.Generic;


[Serializable]
public class DCompetition
{
    public int competitionId;
}

[Serializable]
public class DLeague : DCompetition
{
    public List<DSeasonLeague> season = new List<DSeasonLeague>(); 
}
