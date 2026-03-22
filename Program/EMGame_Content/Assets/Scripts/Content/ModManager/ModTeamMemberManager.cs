using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

[CreateAssetMenu(fileName = "ModTeamMemberManager.asset", menuName = "Config/Create ModTeamMemberManager")]
public class ModTeamMemberManager : ScriptableObject
{
    [HideInInspector]
    public UInt32 _currentID;

#if UNITY_EDITOR
    [PropertyOrder(20)]
    [SerializeField]
    [DisableContextMenu(true, false)]
    [ListDrawerSettings(DraggableItems = true, ShowPaging = false, ShowItemCount = false, Expanded = true, AlwaysAddDefaultValue = true, OnElementRemove = "OnElementRemove")]
    [CfgTeamMember]
#endif
    public List<CfgTeamMember> _teamMembers = new List<CfgTeamMember>();

    public List<CfgTeamMember> TeamMembers
    {
        get { return this._teamMembers; }
    }

    public UInt32 GetID()
    {
        return ++_currentID;
    }

    void OnElementRemove(int index)
    {
#if UNITY_EDITOR
#endif
    }

    #region Used In Game

    #region Singleton
    private static ModTeamMemberManager _instance;
    public static ModTeamMemberManager Instance
    {
        get
        {
            if (_instance == null)
                _instance = new ModTeamMemberManager();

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

    private Dictionary<UInt32, CfgTeamMember> _allTeamMembers;

    public void ResetDic()
    {
        _allTeamMembers = new Dictionary<uint, CfgTeamMember>();
        foreach (var item in TeamMembers)
        {
            _allTeamMembers.Add(item.ID, item);
        }
    }

    public CfgTeamMember GetTeamMember(UInt32 id)
    {
        CfgTeamMember result;
        _allTeamMembers.TryGetValue(id, out result);
        return result;
    }

    public static void LoadAssetBundle(AssetBundle ab)
    {
        _instance = ab.LoadAsset<ModTeamMemberManager>("ModTeamMemberManager");
        _instance.ResetDic();
    }

    #endregion
}