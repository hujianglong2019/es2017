using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

//[CreateAssetMenu(fileName = "ModTrainPlanManager.asset", menuName = "Config/Create ModTrainPlanManager")]
public class ModTrainPlanManager : ScriptableObject
{
    #region Singleton
    private static ModTrainPlanManager _instance;
    public static ModTrainPlanManager Instance
    {
        get
        {
            if (_instance == null)
                _instance = new ModTrainPlanManager();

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

    public List<CfgCareerTrainPlan> _TrainPlans = new List<CfgCareerTrainPlan>();

    public List<CfgCareerTrainPlan> TrainPlans
    {
        get
        {
            return _TrainPlans;
        }
    }

    public ModTrainPlanManager Clone()
    {
        return (ModTrainPlanManager)this.MemberwiseClone();
    }

    public CfgCareerTrainPlan GetTrainPlan(uint id)
    {
        foreach (var item in _TrainPlans)
        {
            if (item.ID == id)
                return item;
        }

        return null;
    }


    public void Save()
    {
#if UNITY_EDITOR
        _TrainPlans = new List<CfgCareerTrainPlan>();
        List<string> dirs = new List<string>();
        ModCfgManager.GetDirs(Application.dataPath + "/Resources/Career/TrainPlans", ref dirs);

        for (int i = 0; i < dirs.Count; i++)
        {
            CfgCareerTrainPlan plan = Resources.Load<CfgCareerTrainPlan>(dirs[i]);
            if (plan != null)
            {
                _TrainPlans.Add(plan);
            }
        }
#endif
    }
}