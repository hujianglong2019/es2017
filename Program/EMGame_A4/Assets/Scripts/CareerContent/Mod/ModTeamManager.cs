using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

//[CreateAssetMenu(fileName = "ModTeamManager.asset", menuName = "Config/Create ModTeamManager")]
public class ModTeamManager : ScriptableObject
{
#if UNITY_EDITOR
    [PropertyOrder(20)]
    [SerializeField]
    [DisableContextMenu(true, false)]
    [ListDrawerSettings(HideAddButton = true, DraggableItems = true, ShowPaging = false, ShowItemCount = false, Expanded = true, IsReadOnly = true)]
    [CfgTeam]
#endif
    public List<CfgCareerTeam> _values = new List<CfgCareerTeam>();

    private Dictionary<UInt32, CfgCareerTeam> _allTeams;

    public List<CfgCareerTeam> Values
    {
        get
        {
            return _values;
        }
    }

    public ModTeamManager Clone()
    {
        return (ModTeamManager)this.MemberwiseClone();
    }

    public void ResetDic()
    {
        _allTeams = new Dictionary<uint, CfgCareerTeam>();
        foreach (var item in Values)
        {
            if(_allTeams.ContainsKey(item.ID))
                Debug.LogError("战队 ID 重复:" + item.ID.ToString() );
            else _allTeams.Add(item.ID, item);

            Dictionary<uint, CfgCareerRole>  allMembers = new Dictionary<uint, CfgCareerRole>();
            foreach (var m in item._members)
            {
                if(m==null)
                    Debug.LogError("战队选手 引用丢失:" + item.ID.ToString());

                if (!allMembers.ContainsKey(m.ID))
                    allMembers.Add(m.ID, m);
                else
                {
                    Debug.LogError("战队" + item.ID.ToString()+"选手 有重复ID:" + m.ID.ToString() );
                }
            }
        }
    }

    public CfgCareerTeam GetTeam(UInt32 id)
    {
        CfgCareerTeam result;
        _allTeams.TryGetValue(id, out result);
        return result;
    }


    public void Save()
    {
#if UNITY_EDITOR
        _values = new List<CfgCareerTeam>();

        List<string> dirs = new List<string>();
        ModCfgManager.GetDirs(Application.dataPath + "/Resources/Career/Team", ref dirs);
        for (int i = 0; i < dirs.Count; i++)
        {
            CfgCareerTeam team = Resources.Load<CfgCareerTeam>(dirs[i]);
            if (team != null)
            {
                _values.Add(team);
            }
        }
        ResetDic();
#endif
    }
}