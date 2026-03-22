using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using XL.Game.Language;

[Serializable]
public class EMTacticManager
{
    public int _currentTacticIndex;

    /// <summary>
    /// 玩家战术
    /// </summary>
    public List<MobaTaskSequence> _userTactics;

    [NonSerialized]
    public List<MobaTaskSequence> _tactics;

    [NonSerialized]
    protected int _templateCount;
    public int TemplateCount { get { return _templateCount; } }

    public void Init()
    {
        _tactics = new List<MobaTaskSequence>();
        if(null != GameManager.Instance._game.GetPlayerTeam())
        {
            if (GameManager.Instance._game.GetPlayerTeam()._data.game == EMGameType.MOBA) //暂时只有moba去获取战术信息
            {
                if (_userTactics == null)
                    _userTactics = new List<MobaTaskSequence>();

                if (_userTactics.Count>0)
                {
                    _tactics.AddRange(_userTactics);
                }

                InitTemplateTactics();
            }
        }
    }

    void InitTemplateTactics()
    {
        _templateCount = 0;
        foreach (var t in LuaManager.Instance._cfgMobaTactic)
        {
            if (t.Value.playerUse == 1)
            {
                MobaTaskSequence tactic = LoatTacticData(t.Key);
                if (null != tactic)
                {
                    _tactics.Add(tactic);
                    _templateCount++;
                }
            }
        }
    }

    public MobaTaskSequence GetCurentTactic()
    {
        if (_currentTacticIndex < _tactics.Count)
            return (_tactics[_currentTacticIndex].Clone() as MobaTaskSequence);

        _currentTacticIndex = 0;
        if(_tactics.Count > 0)
            return (_tactics[_currentTacticIndex].Clone() as MobaTaskSequence);
        return null;
    }

    public List<string> GetPlayerCustomTacticNames()
    {
        List<string> result = new List<string>();
        for (int i = 0; i < _tactics.Count - _templateCount; i++)
        {
            result.Add(_tactics[i]._tacticName);
        }
        return result;
    }

    public void AddUserTactic(MobaTaskSequence tactic)
    {
        _userTactics.Add(tactic);
        _tactics.Insert(_tactics.Count - _templateCount, tactic);
    }

    public void DeleteUserTactic(int index)
    {
        if(_tactics.Count > index)
            _tactics.RemoveAt(index);

        if (_userTactics.Count > index)
            _userTactics.RemoveAt(index);
    }

    public static MobaTaskSequence LoatDefaultTacticData()
    {
        return LoatTacticData("T00000");
    }

    public static MobaTaskSequence LoatTacticData(string tacticName)
    {

        string dataPath = GameConst.GameMobaMapDataFilePath;

        string fileName = "file://" + Path.Combine(dataPath, tacticName).Replace('/', Path.DirectorySeparatorChar);

        WWW www = new WWW(fileName);
        while (!www.isDone)
        {

        }

        MemoryStream fStream = null;
        fStream = new MemoryStream(www.bytes);

        MobaTaskSequence tactics = new MobaTaskSequence();
        try
        {
            if (fStream.Length > 0)
            {
                BinaryFormatter binFormat = new BinaryFormatter();//创建二进制序列化器
                tactics = (MobaTaskSequence)binFormat.Deserialize(fStream);//反序列化对象

                LuaManager.CfgMobaTactic cfg;
                if(LuaManager.Instance._cfgMobaTactic.TryGetValue(tacticName, out cfg))
                {
                    tactics._tacticFileName = tacticName;
                    tactics._tacticName = cfg.localization;
                }
                else
                    tactics._tacticName = tacticName;
            }

        }
        catch (SerializationException e)
        {
            Utility.LogError("Failed to deserialize. Reason: " + e.Message);
            throw;
        }
        finally
        {
            fStream.Close();
        }

        return tactics;
    }

    public static void SaveTacticData(MobaTaskSequence taskSquence, string tacticName)
    {
        taskSquence._tacticFileName = tacticName;

        string dataPath = GameConst.GameMobaMapDataFilePath;
        if (!Directory.Exists(dataPath))
            Extension.RecursivelyCreateDirectory(dataPath);

        //使用二进制序列化对象
        string fileName = Path.Combine(dataPath, tacticName).Replace('/'
                , Path.DirectorySeparatorChar);

        Stream fStream = new FileStream(fileName, FileMode.Create, FileAccess.ReadWrite);

        try
        {
            BinaryFormatter binFormat = new BinaryFormatter();//创建二进制序列化器
            binFormat.Serialize(fStream, taskSquence);

#if UNITY_EDITOR
            ////使用二进制反序列化对象 测试
            fStream.Position = 0;//重置流位置
            MobaTaskSequence loadDMTS = (MobaTaskSequence)binFormat.Deserialize(fStream);//反序列化对象
            fStream.Position = 0;//重置流位置
#endif
        }
        catch (SerializationException e)
        {
            Console.WriteLine("Failed to serialize. Reason: " + e.Message);
            throw;
        }
        finally
        {
            fStream.Close();
        }
    }
}
