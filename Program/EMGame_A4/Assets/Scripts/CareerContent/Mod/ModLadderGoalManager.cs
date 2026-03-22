using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

//[CreateAssetMenu(fileName = "ModLadderGoalManager.asset", menuName = "Config/Create ModLadderGoalManager")]
public class ModLadderGoalManager : ScriptableObject
{
    [HideInInspector]
    public UInt32 _currentID;

#if UNITY_EDITOR
    [ListDrawerSettings(HideAddButton = true, Expanded = false)]
#endif
    public List<CfgCareerLadderGoal> _values = new List<CfgCareerLadderGoal>();

    public List<CfgCareerLadderGoal> Values
    {
        get
        {
            return _values;
        }
    }

    public ModLadderGoalManager Clone()
    {
        return (ModLadderGoalManager)this.MemberwiseClone();
    }

    public UInt32 GetID()
    {
        return ++_currentID;
    }

    #region Singleton
    private static ModLadderGoalManager _instance;
    public static ModLadderGoalManager Instance
    {
        get
        {
            if (_instance == null)
                _instance = new ModLadderGoalManager();

            return _instance;
        }
    }
    public static bool Exist
    {
        get
        {
            return _instance != null;
        }
    }
    #endregion

    public static void LoadAssetBundle(ModLadderGoalManager source)
    {
        _instance = source.Clone();
    }

    public CfgCareerLadderGoal GetLadderGoal(int socre)
    {
        foreach (var item in _values)
        {
            if (item._scoreRequire == socre)
                return item;
        }

        return null;
    }

    public void Save()
    {
#if UNITY_EDITOR
        _values = new List<CfgCareerLadderGoal>();

        List<string> dirs = new List<string>();
        ModCfgManager.GetDirs(Application.dataPath + "/Resources/Career/LadderGoals", ref dirs);

        for (int i = 0; i < dirs.Count; i++)
        {
            CfgCareerLadderGoal goal = Resources.Load<CfgCareerLadderGoal>(dirs[i]);
            if (goal != null)
            {
                if (goal != null)
                {
                    _values.Add(goal);
                }
            }
        }
#endif
    }
}