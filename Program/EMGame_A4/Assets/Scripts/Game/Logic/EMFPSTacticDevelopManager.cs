using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class EMFPSTacticDevelopManager
{
    [Serializable]
    public class TacticDevelop
    {
        public int mapID;
        public int tacticID;
        public int time;
        public int currentTime;
    }

    private List<TacticDevelop> _develops;
    public List<TacticDevelop> Develops
    {
        get
        {
            if (null == _develops)
                _develops = new List<TacticDevelop>();
            return _develops;
        }
    }

    #region 地图战术的自由经验
    private Dictionary<int, int> _mapTacticExp;

    public int GetMapTacticExp(int mapID)
    {
        if (_mapTacticExp == null)
            _mapTacticExp = new Dictionary<int, int>();
        if (!_mapTacticExp.ContainsKey(mapID))
            _mapTacticExp.Add(mapID, 1000);
        return _mapTacticExp[mapID];
    }

    public int GetMapTacticExpNeed(int mapID,int tacticID,int nextPoint)
    {
        return nextPoint * 12;
    }

    public void AddMapTacticExp(int mapID,int addExp)
    {
        if (_mapTacticExp == null)
            _mapTacticExp = new Dictionary<int, int>();
        if (!_mapTacticExp.ContainsKey(mapID))
            _mapTacticExp.Add(mapID, 1000);
        _mapTacticExp[mapID] += addExp;
    }
    #endregion

    public EMFPSTacticDevelopManager()
    {
        _develops = new List<TacticDevelop>();
    }

    public void Continue()
    {
        for(int i = _develops.Count - 1; i >= 0; i --)
        {
            if(null == _develops[i])
            {
                _develops.RemoveAt(i);
                continue;
            }

            _develops[i].currentTime -= 1;
            if(_develops[i].currentTime <= 0)
            {
                _develops.RemoveAt(i);
            }
        }
    }

    public void StartDevelop(int mapID, int tacticID, int days)
    {
        if(null == _develops.Find((a)=>(a.mapID == mapID && a.tacticID == tacticID)))
        {
            TacticDevelop research = new TacticDevelop();
            research.mapID = mapID;
            research.tacticID = tacticID;
            research.time = days;
            research.currentTime = days;
            _develops.Add(research);
        }
    }
}
