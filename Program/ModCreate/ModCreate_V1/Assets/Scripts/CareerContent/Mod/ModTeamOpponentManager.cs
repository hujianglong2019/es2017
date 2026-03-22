using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

//[CreateAssetMenu(fileName = "ModTeamOpponentManager.asset", menuName = "Config/Create ModTeamOpponentManager")]
public class ModTeamOpponentManager : ScriptableObject
{
#if UNITY_EDITOR
    [PropertyOrder(20)]
    [SerializeField]
    [DisableContextMenu(true, false)]
    [ListDrawerSettings(HideAddButton = true, NumberOfItemsPerPage = 30, DraggableItems = false, ShowPaging = true, ShowItemCount = true, Expanded = true, IsReadOnly = true)]
    [CfgTeamOpponent]
#endif
    public List<CfgCareerTeamOpponent> _values = new List<CfgCareerTeamOpponent>();

    private Dictionary<UInt32, CfgCareerTeamOpponent> _valuesDic;

    public List<CfgCareerTeamOpponent> Values
    {
        get
        {
            return _values;
        }
    }

    public ModTeamOpponentManager Clone()
    {
        return (ModTeamOpponentManager)this.MemberwiseClone();
    }

    public void Save()
    {
#if UNITY_EDITOR
        List<string> dirs = new List<string>();
        ModCfgManager.GetDirs(Application.dataPath + "/Resources/Career/TeamOpponent", ref dirs);
        _values = new List<CfgCareerTeamOpponent>();
        for (int i = 0; i < dirs.Count; i++)
        {
            CfgCareerTeamOpponent opponent = Resources.Load<CfgCareerTeamOpponent>(dirs[i]);
            if (opponent != null)
            {
                _values.Add(opponent);
            }
        }
        ResetDic();
#endif
    }


    public void ResetDic()
    {
        _valuesDic = new Dictionary<uint, CfgCareerTeamOpponent>();
        foreach (var item in Values)
        {
            _valuesDic.Add(item._roleDataID, item);
        }
    }

    public CfgCareerTeamOpponent GetTeamMember(UInt32 id)
    {
        CfgCareerTeamOpponent result;
        _valuesDic.TryGetValue(id, out result);
        return result;
    }
}