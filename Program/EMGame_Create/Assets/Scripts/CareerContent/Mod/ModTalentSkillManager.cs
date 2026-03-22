using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

//[CreateAssetMenu(fileName = "ModTalentSkillManager.asset", menuName = "Config/Create ModTalentSkillManager")]
public class ModTalentSkillManager : ScriptableObject
{
    [HideInInspector]
    public UInt32 _currentID;

#if UNITY_EDITOR
    [ListDrawerSettings(HideAddButton = true, NumberOfItemsPerPage = 30, DraggableItems = false, ShowPaging = true, ShowItemCount = true, Expanded = true, IsReadOnly = true)]
    [ReadOnly]
#endif
    public List<CfgCareerTalentSkill> _values = new List<CfgCareerTalentSkill>();

    public List<CfgCareerTalentSkill> Values
    {
        get
        {
            return _values;
        }
    }

    public ModTalentSkillManager Clone()
    {
        return (ModTalentSkillManager)this.MemberwiseClone();
    }

    public UInt32 GetID()
    {
        return ++_currentID;
    }

    #region Singleton
    private static ModTalentSkillManager _instance;
    public static ModTalentSkillManager Instance
    {
        get
        {
            if (_instance == null)
                _instance = new ModTalentSkillManager();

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

    public static void LoadAssetBundle(ModTalentSkillManager source)
    {
        _instance = source.Clone();
    }

    public Dictionary<uint, CfgCareerTalent> _valuesDic = new Dictionary<uint, CfgCareerTalent>();
    public void ResetDic()
    {
        _instance = this;

        _valuesDic = new Dictionary<uint, CfgCareerTalent>();
        foreach (var item in Values)
        {
            if(null != item._talnet)
            {
                if (_valuesDic.ContainsKey(item._talnet.ID))
                    Debug.LogError("英雄技巧ID 重复:" + item._talnet.ID.ToString());
                else _valuesDic.Add(item._talnet.ID, item._talnet);
            }
                
        }
    }

    public CfgCareerTalentSkill GetTalentSkill(uint id)
    {
        foreach (var item in _values)
        {
            if (item._talnet.ID == id)
                return item;
        }

        return null;
    }

    public List<CfgCareerTalentSkill> GetTargetTypeSkills(EMMobaSkillType type)
    {
        List<CfgCareerTalentSkill> result = new List<CfgCareerTalentSkill>();
        foreach (var item in _values)
        {
            if (item._type == type)
                result.Add(item);
        }

        return result;
    }

    public List<CfgCareerTalentSkill> GetTargetTypeAndTagSkills(EMMobaSkillType type, EMMobaChampionTag tag)
    {
        List<CfgCareerTalentSkill> result = new List<CfgCareerTalentSkill>();
        foreach (var item in _values)
        {
            if (item._type == type && item._talnet._tag == tag)
                result.Add(item);
        }

        return result;
    }

    public void Save()
    {
#if UNITY_EDITOR
        _values = new List<CfgCareerTalentSkill>();

        List<string> dirs = new List<string>();
        ModCfgManager.GetDirs(Application.dataPath + "/Resources/Career/TalentSkill", ref dirs);

        for (int i = 0; i < dirs.Count; i++)
        {
            CfgCareerTalent talent = Resources.Load<CfgCareerTalent>(dirs[i]);
            if (talent != null)
            {
                if (talent != null)
                {
                    if (null == _values.Find((n) => (null != n._talnet && n._talnet.ID == talent.ID)))
                        _values.Add(new CfgCareerTalentSkill(talent));
                }
            }
        }
        ResetDic();
#endif
    }
}