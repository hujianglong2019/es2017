using UnityEngine;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;
using XL.Game.Language;

[Serializable]
public class HeroManager
{
    //ban
    public List<int> _banList = new List<int>();
    //pick
    public Dictionary<int, List<int>> _pickDic = new Dictionary<int, List<int>>();
    public bool isHand = false;
    public void Init()
    {
        _banList = new List<int>();
        _pickDic = new Dictionary<int, List<int>>();
    }

    public void ResrtPickDic(int key,List<int> list)
    {
        if (!_pickDic.ContainsKey(key))
            _pickDic.Add(key, new List<int>());
        else
            _pickDic[key] = new List<int>();
        for (int i = 0; i < list.Count; i++)
        {
            bool haveIt = false;
            for (int j = 0; j < _pickDic[key].Count; j++)
            {
                if (_pickDic[key][j] == list[i])
                    haveIt = true;
            }
            if(!haveIt)
                _pickDic[key].Add(list[i]);
        }
    }

    public void RestBanList(List<int> list)
    {
        _banList = new List<int>();
        for (int i = 0; i < list.Count; i++)
        {
            _banList.Add(list[i]);
        }
    }
}