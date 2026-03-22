using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

//[CreateAssetMenu(fileName = "ModTalentSkillEffectManager.asset", menuName = "Config/Create ModTalentSkillEffectManager")]
public class ModTalentSkillEffectManager : ScriptableObject
{
    [HideInInspector]
    public UInt32 _currentID;

#if UNITY_EDITOR
    [PropertyOrder(20)]
    [SerializeField]
    [DisableContextMenu(true, false)]
    [ListDrawerSettings(HideAddButton = true, NumberOfItemsPerPage = 30, DraggableItems = false, ShowPaging = true, ShowItemCount = true, Expanded = true, IsReadOnly = true)]
    [CfgTalentSkillEffect]
#endif
    public List<CfgCareerTalentSkillEffect> _values = new List<CfgCareerTalentSkillEffect>();

    public List<CfgCareerTalentSkillEffect> Values
    {
        get
        {
            return _values;
        }
    }

    public ModTalentSkillEffectManager Clone()
    {
        return (ModTalentSkillEffectManager)this.MemberwiseClone();
    }

    public UInt32 GetID()
    {
        return ++_currentID;
    }

    #region Singleton
    private static ModTalentSkillEffectManager _instance;
    public static ModTalentSkillEffectManager Instance
    {
        get
        {
            if (_instance == null)
                _instance = new ModTalentSkillEffectManager();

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

    public static void LoadAssetBundle(ModTalentSkillEffectManager source)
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
            if (_valuesDic.ContainsKey(item.ID))
                Debug.LogError("英雄技巧效果 ID 重复:" + item.ID.ToString());
            else _valuesDic.Add(item.ID, item);
        }
    }

    public CfgCareerTalentSkillEffect GetSkillEffect(uint id)
    {
        foreach (var item in _values)
        {
            if (item.ID == id)
                return item;
        }

        return null;
    }

    public void Save()
    {
#if UNITY_EDITOR
        _values = new List<CfgCareerTalentSkillEffect>();

        List<string> dirs = new List<string>();
        ModCfgManager.GetDirs(Application.dataPath + "/Resources/Career/TalentSkillEffect", ref dirs);

        for (int i = 0; i < dirs.Count; i++)
        {
            CfgCareerTalentSkillEffect talent = Resources.Load<CfgCareerTalentSkillEffect>(dirs[i]);
            if (talent != null)
            {
                _values.Add(talent);
            }
        }
        ResetDic();
#endif
    }
}