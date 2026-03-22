using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;



public enum CSPlayerTacticState
{
    NotBegin = -1,
    UnderWay = 0,
    Done = 1,
}

public partial class CSPlayer
{
    public CSTeamTactic _tactic;
    public CSPlayerTacticState _tacticDone;
}